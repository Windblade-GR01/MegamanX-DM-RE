using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class StrikeChainProj : Projectile
{
	public int state;

	public Player player;

	public float distMoved;

	public float distRetracted;

	public bool reversed;

	public Point toWallVel;

	public Actor hookedActor;

	public List<Sprite> spriteMids = new List<Sprite>();

	public int maxDist = 120;

	public int origXDir;

	public int type;

	public float hookWaitTime;

	public int upOrDown;

	public Point chainVel;

	public Actor anchorActor;

	public bool isCharged => type == 1;

	public StrikeChainProj(Weapon weapon, Point pos, int xDir, int type, int upOrDown, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 400f, 3f, player, (xDir == 1) ? "strikechain_proj" : "strikechain_proj_left", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		destroyOnHit = false;
		this.player = player;
		this.type = type;
		if (player?.character != null)
		{
			player.character.strikeChainProj = this;
		}
		origXDir = xDir;
		projId = 40;
		if (type == 1)
		{
			changeSprite((xDir == 1) ? "strikechain_charged" : "strikechain_charged_left", resetFrame: true);
			maxDist = 180;
			damager.damage = 4f;
			speed *= 1.5f;
		}
		if (player?.character?.ctfFlag != null)
		{
			maxDist /= 2;
		}
		this.upOrDown = upOrDown;
		switch (upOrDown)
		{
		case 0:
			base.angle = 0f;
			if (xDir == -1)
			{
				base.angle = 180f;
			}
			break;
		case 1:
			base.angle = 45f;
			if (xDir == -1)
			{
				base.angle = 135f;
			}
			break;
		case -1:
			base.angle = -45f;
			if (xDir == -1)
			{
				base.angle = -135f;
			}
			break;
		}
		chainVel.x = Helpers.cosd(base.angle.Value) * speed;
		chainVel.y = Helpers.sind(base.angle.Value) * speed;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir, (byte)type, (byte)(upOrDown + 128));
		}
		for (int i = 0; i < maxDist / 8; i++)
		{
			string sprite = "";
			if (type == 0 && xDir == 1)
			{
				sprite = "strikechain_chain";
			}
			if (type == 0 && xDir == -1)
			{
				sprite = "strikechain_chain_left";
			}
			if (type == 1 && xDir == 1)
			{
				sprite = "strikechain_charged_chain";
			}
			if (type == 1 && xDir == -1)
			{
				sprite = "strikechain_charged_chain_left";
			}
			Sprite midSprite = Global.sprites[sprite].clone();
			spriteMids.Add(midSprite);
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
		if (player.character != null)
		{
			Point shootPos = player.character.getShootPos();
			changePos(new Point(shootPos.x + (distMoved - distRetracted) * Helpers.cosd(base.angle.Value), shootPos.y + (distMoved - distRetracted) * Helpers.sind(base.angle.Value)));
		}
	}

	public override void update()
	{
		base.update();
		base.frameIndex = 1;
		if (player.character == null || (player.character.xDir != origXDir && !(player.character.charState is WallSlide)))
		{
			destroySelf();
			return;
		}
		if (!ownedByLocalPlayer)
		{
			if (!reversed)
			{
				distMoved += MathF.Abs(speed * Global.spf);
			}
			else
			{
				distRetracted += MathF.Abs(speed * Global.spf);
			}
			return;
		}
		if (anchorActor != null && !anchorActor.destroyed)
		{
			incPos(anchorActor.deltaPos);
			player.character.incPos(anchorActor.deltaPos);
		}
		if (hookedActor is Character hookedChar && !hookedChar.ownedByLocalPlayer && !hookedChar.isStrikeChainHookedBS.getValue())
		{
			hookWaitTime += Global.spf;
			if (hookWaitTime < 0.2f)
			{
				return;
			}
		}
		if (state == 0)
		{
			distMoved += MathF.Abs(speed * Global.spf);
			if (distMoved >= (float)maxDist)
			{
				reverseDir();
				chainVel.x *= -1f;
				chainVel.y *= -1f;
				state = 1;
				time = 0f;
			}
		}
		else if (state == 1)
		{
			distRetracted += MathF.Abs(speed * Global.spf);
			if (hookedActor != null && !(hookedActor is Character))
			{
				if (!hookedActor.ownedByLocalPlayer)
				{
					hookedActor.takeOwnership();
					RPC.clearOwnership.sendRpc(hookedActor.netId);
				}
				hookedActor.useGravity = false;
				hookedActor.grounded = false;
				hookedActor.move(hookedActor.pos.directionTo(player.character.getCenterPos()).normalize().times(speed));
			}
			if (distRetracted >= distMoved + 10f)
			{
				if (hookedActor != null && !(hookedActor is Character))
				{
					hookedActor.changePos(player.character.getCenterPos());
					hookedActor.useGravity = true;
				}
				destroySelf();
			}
		}
		else
		{
			if (state != 2)
			{
				return;
			}
			player.character.move(toWallVel);
			distRetracted += MathF.Abs(toWallVel.magnitude * Global.spf);
			CollideData collision = Global.level.checkCollisionActor(player.character, toWallVel.x * Global.spf, toWallVel.y * Global.spf, toWallVel);
			if (distRetracted >= distMoved || collision?.gameObject is Wall)
			{
				destroySelf();
				float momentum = 0.25f * (distRetracted / (float)maxDist);
				player.character.xSwingVel = toWallVel.x * (0.25f + momentum) * 0.5f;
				if (player.character.isDashing && player.bootsArmorNum == 2 && player.character.ctfFlag == null)
				{
					player.character.xSwingVel *= 1.1f;
				}
				player.character.vel.y = toWallVel.y;
			}
		}
	}

	public override void onDestroy()
	{
		if (player.character != null)
		{
			player.character.strikeChainProj = null;
		}
		if (hookedActor is Character hookedChar && hookedChar.charState is StrikeChainHooked)
		{
			hookedChar.changeState(new Idle());
		}
		if (hookedActor is Anim)
		{
			hookedActor.useGravity = true;
			hookedActor.vel.x = xDir * 150;
			hookedActor.vel.y = -100f;
			(hookedActor as Anim).ttl = 0.5f;
		}
	}

	public override void render(float x, float y)
	{
		float length = distMoved - distRetracted;
		int chainFrame = Helpers.clamp((int)(5f * length / (float)maxDist), 0, 5);
		int maxI = MathF.Ceiling(length / 8f);
		for (int i = 0; i < maxI && i < spriteMids.Count && (i != maxI - 1 || xDir != -1); i++)
		{
			float xOff = 0f;
			float yOff = 0f;
			int iOff = ((xDir == -1) ? 1 : 0);
			if (base.angle == 0f || base.angle == 180f)
			{
				xOff = (i + iOff) * xDir * -8;
			}
			else
			{
				xOff = (float)((i + iOff) * xDir) * -5.657f;
				yOff = (float)((i + iOff) * upOrDown) * -5.657f;
			}
			spriteMids[i].draw(5 - chainFrame, pos.x + x + xOff, pos.y + y + yOff, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, -2000001L, null, base.angle.Value);
		}
		base.render(x, y);
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (!ownedByLocalPlayer || hookedActor != null || destroyed || state == 2 || player.character == null || reversed || (state == 1 && time > 0.2f) || (other.gameObject is Wall w && !w.isCracked && (base.angle == 0f || base.angle == 180f) && Global.level.getTriggerList(this, 0f - deltaPos.x, 0f, null, typeof(Wall), typeof(Actor)).Any((CollideData t) => t.gameObject == other.gameObject)))
		{
			return;
		}
		Wall wall = other.gameObject as Wall;
		Actor actor = other.gameObject as Actor;
		bool latchToActor = false;
		if ((wall != null && wall.collider.isClimbable && !wall.topWall) || latchToActor)
		{
			reverseDir();
			state = 2;
			toWallVel = chainVel;
			if (player.character.ctfFlag != null)
			{
				toWallVel.multiply(0.5f);
			}
			chainVel.x = 0f;
			chainVel.y = 0f;
			if (player.character.charState is WallSlide)
			{
				player.character.xDir *= -1;
				player.character.changeState(new Fall(), forceChange: true);
			}
			else if (toWallVel.y < 0f && player.character.grounded)
			{
				player.character.grounded = false;
				player.character.changeState(new Fall(), forceChange: true);
			}
			distMoved = pos.distanceTo(player.character.getShootPos());
			player.character.changeState(new StrikeChainPullToWall(this, player.character.charState.shootSprite, toWallVel.y < 0f), forceChange: true);
			anchorActor = actor;
		}
		else
		{
			if (actor == null)
			{
				return;
			}
			Character chr = actor as Character;
			Pickup pickup = actor as Pickup;
			if (chr == null && pickup == null)
			{
				if (actor is Maverick || actor is RideArmor)
				{
					hookActor(null);
				}
			}
			else
			{
				if (chr != null && (!chr.canBeDamaged(player.alliance, player.id, projId) || isDefenderFavored()))
				{
					return;
				}
				hookActor(actor);
				if (chr != null && chr.canBeDamaged(player.alliance, player.id, projId))
				{
					if (Global.serverClient != null)
					{
						RPC.commandGrabPlayer.sendRpc(
							netId, chr.netId, CommandGrabScenario.StrikeChain, isDefenderFavored: false, projId
						);
					}
					chr.hook(this);
				}
			}
		}
	}

	public void hookActor(Actor actor)
	{
		int reverse = 1;
		if (state == 1 && time <= 0.2f)
		{
			reverse = -1;
		}
		state = 1;
		chainVel.x *= -1 * reverse;
		chainVel.y *= -1 * reverse;
		reverseDir();
		hookedActor = actor;
	}

	public override DamagerMessage onDamage(IDamagable damagable, Player attacker)
	{
		if (isDefenderFavored() && damagable is Character chr)
		{
			if (Global.serverClient != null)
			{
				RPC.commandGrabPlayer.sendRpc(
					netId, chr.netId, CommandGrabScenario.StrikeChain, isDefenderFavored: true, projId
				);
			}
			chr.hook(this);
		}
		return null;
	}

	public void reverseDir()
	{
		reversed = true;
		if (ownedByLocalPlayer)
		{
			Global.serverClient?.rpc(RPC.playerToggle, (byte)player.id, 4);
		}
	}
}
