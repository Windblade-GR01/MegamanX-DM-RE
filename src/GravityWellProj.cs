using System.Collections.Generic;

namespace MMXOnline;

public class GravityWellProj : Projectile, IDamagable
{
	public int state;

	private int wellFrameIndex;

	private float wellFrameTime;

	private float activeTime;

	private float maxActiveTime;

	public Anim wellAnim;

	private float health = 3;

	private float velX;

	public Dictionary<int, float> gravityWellActiveTime = new();
	
	public GravityWellProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "gravitywell_start", 0, 0.4f, netProjId, player.ownedByLocalPlayer)
	{
		maxActiveTime = 2f;
		maxTime = maxActiveTime + 5f;
		projId = (int)ProjIds.GravityWell;
		shouldShieldBlock = false;
		destroyOnHit = false;
		velX = 300 * xDir;
		setzIndex(zIndex + 100);
		Global.level.unchargedGravityWells.Add(this);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		_ = player.isMainPlayer;
		if (!ownedByLocalPlayer)
		{
			vel = default(Point);
		}
	}

	public bool active()
	{
		return sprite?.name == "gravitywell_proj";
	}

	public void startState1()
	{
		velX = 0f;
		state = 1;
		changeSprite("gravitywell_proj", resetFrame: true);
		base.frameIndex = 0;
		base.frameSpeed = 0f;
		playSound("gravityWell", forcePlay: false, sendRpc: true);
		wellAnim = new Anim(pos, "gravitywell_well_start", xDir, base.owner.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
	}

	public bool commandShoot()
	{
		if (base.owner.input.isPressed("shoot", base.owner))
		{
			return base.owner.weapon is GravityWell;
		}
		return false;
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (!ownedByLocalPlayer || destroyed)
		{
			return;
		}
		if (state == 0)
		{
			if (Global.level.getTriggerList(this, velX * Global.spf, 0f, null, typeof(Wall)).Count == 0)
			{
				move(new Point(velX, 0f));
			}
			if (base.xDir == 1)
			{
				velX -= Global.spf * 600f;
				if (velX < 0f)
				{
					velX = 0f;
				}
			}
			else
			{
				velX += Global.spf * 600f;
				if (velX > 0f)
				{
					velX = 0f;
				}
			}
			if (isAnimOver() || commandShoot())
			{
				startState1();
			}
		}
		else if (state == 1)
		{
			wellFrameTime += Global.spf;
			if (wellFrameTime > 0.06f)
			{
				wellFrameTime = 0f;
				wellFrameIndex++;
				if (wellFrameIndex > 3)
				{
					wellFrameIndex = 0;
					state = 2;
					wellAnim.changeSprite("gravitywell_well", resetFrame: true);
				}
			}
		}
		else if (state == 2)
		{
			activeTime += Global.spf;
			int xDir = ((Helpers.randomRange(0, 1) == 0) ? 1 : (-1));
			int yDir = ((Helpers.randomRange(0, 1) == 0) ? 1 : (-1));
			wellAnim.xDir = xDir;
			wellAnim.yDir = yDir;
			if (activeTime > maxActiveTime)// || (activeTime > 0.01f && commandShoot()))
			{
				state = 3;
				wellAnim.changeSprite("gravitywell_well_end", resetFrame: true);
			}
			wellFrameTime += Global.spf;
			if (wellFrameTime > 0.06f)
			{
				wellFrameTime = 0f;
				wellFrameIndex++;
				if (wellFrameIndex > 3)
				{
					wellFrameIndex = 0;
				}
			}
		}
		else if (state == 3)
		{
			damager.damage = 0f;
			wellFrameTime += Global.spf;
			if (wellFrameTime > 0.06f)
			{
				wellFrameTime = 0f;
				wellFrameIndex++;
				if (wellFrameIndex > 3)
				{
					state = 4;
					wellAnim?.destroySelf();
					base.frameIndex = 1;
					time = 0f;
				}
			}
		}
		else if (state == 4)
		{
			if (base.owner.character == null || base.owner.character.destroyed)
			{
				state = 5;
				return;
			}
			Point targetPos = base.owner.character.getCenterPos();
			moveToPos(targetPos, 300f);
			if (pos.distanceTo(targetPos) < 10f)
			{
				state = 5;
			}
		}
		else if (state == 5)
		{
			destroySelf();
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		wellAnim?.destroySelf();
		Global.level.unchargedGravityWells.Remove(this);
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		if (projId == 62 || projId == 64)
		{
			damage *= 2f;
		}
		health -= damage;
		if (health <= 0f)
		{
			fadeSound = "explosion";
			fadeSprite = "explosion";
			destroySelf();
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		Actor actor = damagable.actor();
		if (actor == null || !actor.ownedByLocalPlayer || actor.netId == null) {
			return;
		}
		int actorId = actor.netId.Value;

		if (actor is Character chr && !chr.isCCImmune() ||
			actor is RideArmor ||
			actor is Maverick ||
			actor is Hunter
		) {
			if (!gravityWellActiveTime.ContainsKey(actorId)) {
				gravityWellActiveTime[actorId] = 0;
			}
			float mag = 80;
			if (gravityWellActiveTime[actorId] >= 1.5) {
				mag = 35;
			}

			if (!actor.grounded) {
				actor.vel.y = 0;
			}
			Point normalDirection = actor.getCenterPos().directionToNorm(pos);
			Point velVector = new(
				normalDirection.x * mag,
				normalDirection.y * mag
			);
			actor.move(velVector);

			gravityWellActiveTime[actorId] += Global.spf;

			if (MathF.Abs(actor.getCenterPos().distanceTo(pos)) <= 30) {
				gravityWellActiveTime[actor.netId.Value] += Global.spf;
			}
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return base.owner.alliance != damagerAlliance;
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(float healAmount, bool allowStacking = true)
	{
	}

	public bool isInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}
}
