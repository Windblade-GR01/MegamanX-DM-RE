using System.Linq;

namespace MMXOnline;

public class WSpongeSideChainProj : Projectile
{
	public int state;

	public Player player;

	public float distMoved;

	public float distRetracted;

	public bool reversed;

	public Point toWallVel;

	public Actor hookedActor;

	public int maxDist = 100;

	public int origXDir;

	public int type;

	public float hookWaitTime;

	public Point chainVel;

	public Actor wireSponge;

	public Point netOrigin;

	public bool isCharged => type == 1;

	public WSpongeSideChainProj(Weapon weapon, Point pos, int xDir, Actor wireSponge, float spinTime, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "wsponge_vine_spike", 26, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		setIndestructableProperties();
		this.player = player;
		this.wireSponge = wireSponge;
		origXDir = xDir;
		projId = 292;
		maxDist = 50 + (int)(Helpers.clampMax(spinTime, 1.5f) * 100f);
		vel = new Point(xDir * (300 + maxDist), 0f);
		speed = MathF.Abs(vel.x);
		chainVel = vel;
		netOrigin = pos;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
		if (ownedByLocalPlayer && wireSponge != null)
		{
			Point shootPos = wireSponge.getFirstPOIOrDefault();
			changePos(new Point(shootPos.x + (float)wireSponge.xDir * (distMoved - distRetracted), shootPos.y));
		}
	}

	public override void update()
	{
		base.update();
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
				reversed = true;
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
				hookedActor.move(hookedActor.pos.directionTo(wireSponge.getCenterPos()).normalize().times(speed));
			}
			if (distRetracted >= distMoved + 10f)
			{
				if (hookedActor != null && !(hookedActor is Character))
				{
					hookedActor.changePos(wireSponge.getCenterPos());
					hookedActor.useGravity = true;
				}
				destroySelf();
			}
		}
		else if (state == 2)
		{
			wireSponge.useGravity = false;
			wireSponge.stopMoving();
			wireSponge.move(toWallVel);
			distRetracted += MathF.Abs(toWallVel.magnitude * Global.spf);
			CollideData collision = Global.level.checkCollisionActor(wireSponge, toWallVel.x * Global.spf, toWallVel.y * Global.spf, toWallVel);
			if (distRetracted >= distMoved + 20f || collision?.gameObject is Wall)
			{
				destroySelf();
			}
		}
	}

	public override void onDestroy()
	{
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
		base.render(x, y);
		Point origin = (ownedByLocalPlayer ? wireSponge.getFirstPOIOrDefault() : netOrigin);
		renderGeneric(origin);
		if (ownedByLocalPlayer)
		{
			netOrigin = origin;
		}
	}

	public void renderGeneric(Point origin)
	{
		float pieceCount = MathF.Abs(pos.x - origin.x) / 8f;
		for (int i = 0; (float)i < pieceCount; i++)
		{
			Global.sprites["wsponge_vine_base_left"].draw(0, origin.x + (float)xDir * 8f * (float)i, pos.y, xDir, 1, null, 1f, 1f, 1f, -2999900L);
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (!ownedByLocalPlayer || hookedActor != null || destroyed || state == 2 || wireSponge.destroyed || reversed || (state == 1 && time > 0.2f) || (other.gameObject is Wall w && !w.isCracked && Global.level.getTriggerList(this, 0f - deltaPos.x, 0f, null, typeof(Wall), typeof(Actor)).Any((CollideData t) => t.gameObject == other.gameObject)))
		{
			return;
		}
		Wall wall = other.gameObject as Wall;
		Actor actor = other.gameObject as Actor;
		if (wall != null && wall.collider.isClimbable && !wall.topWall)
		{
			reversed = true;
			state = 2;
			toWallVel = chainVel;
			chainVel.x = 0f;
			chainVel.y = 0f;
			changePos(new Point(other.getHitPointSafe().x - (float)(wireSponge.xDir * 8), pos.y));
			distMoved = pos.distanceTo(wireSponge.getFirstPOIOrDefault());
		}
		else
		{
			if (actor == null)
			{
				return;
			}
			Character chr = actor as Character;
			Pickup pickup = actor as Pickup;
			if ((chr == null && pickup == null) || (chr != null && (!chr.canBeDamaged(player.alliance, player.id, projId) || isDefenderFavored())))
			{
				return;
			}
			if (chr != null) {
				changePos(new Point(chr.pos.x, pos.y));
			}
			distMoved = pos.distanceTo(wireSponge.getFirstPOIOrDefault());
			if (actor != null) {
				hookActor(actor);
			}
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
		reversed = true;
		hookedActor = actor;
		updateDamager(0f);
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
		chainVel.x *= -1f;
		chainVel.y *= -1f;
		state = 1;
		time = 0f;
	}

	public bool isLatched()
	{
		return state == 2;
	}
}
