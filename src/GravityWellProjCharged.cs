using System.Collections.Generic;

namespace MMXOnline;

public class GravityWellProjCharged : Projectile, IDamagable
{
	private float health = 4f;

	public bool started;

	private float velY = -300f;

	public GravityWellProjCharged(Weapon weapon, Point pos, int xDir, int yDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "gravitywell_charged", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 4f;
		projId = 67;
		shouldShieldBlock = false;
		destroyOnHit = false;
		shouldVortexSuck = false;
		base.yDir = yDir;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (Global.level.getTriggerList(this, 0f, velY * Global.spf, null, typeof(Wall)).Count == 0)
		{
			move(new Point(0f, velY));
		}
		velY += Global.spf * 400f;
		if (velY > 0f)
		{
			velY = 0f;
			started = true;
			RPC.actorToggle.sendRpc(netId, RPCActorToggleType.StartGravityWell);
		}
		if (!started)
		{
			return;
		}
		Point gPos = pos.addxy(0f, 112f);
		if (Helpers.randomRange(0, 3) == 0)
		{
			int randomX = Helpers.randomRange(-125, 125);
			new Anim(gPos.addxy(randomX, 130 * yDir), "gravitywell_charged_part", 1, null, destroyOnEnd: false)
			{
				ttl = 0.55f,
				vel = new Point(0f, -450 * yDir),
				frameIndex = Helpers.randomRange(0, 5),
				frameSpeed = 0f
			};
		}
		Rect rect = new Rect(gPos.x - 149f, gPos.y - 112f, gPos.x + 149f, gPos.y + 112f);
		foreach (CollideData item in Global.level.checkCollisionsShape(rect.getShape(), new List<GameObject> { this }))
		{
			Actor actor = item.gameObject as Actor;
			Character chr = item.gameObject as Character;
			RideArmor ra = item.gameObject as RideArmor;
			RideChaser rc = item.gameObject as RideChaser;
			Maverick maverick = item.gameObject as Maverick;
			if (actor == null || !actor.ownedByLocalPlayer || (chr != null && chr.player.alliance == damager.owner.alliance) || (chr != null && chr.isCCImmune()) || (ra != null && ra.character == null) || (ra != null && ra.player != null && ra.player.alliance == damager.owner.alliance) || (rc != null && rc.character == null) || (rc != null && rc.player != null && rc.player.alliance == damager.owner.alliance) || (maverick != null && maverick.player.alliance == damager.owner.alliance) || !actor.gravityWellable)
			{
				continue;
			}
			if (chr != null)
			{
				chr.lastGravityWellDamager = base.owner;
			}
			if (yDir == 1)
			{
				actor.gravityWellModifier = -1f;
				actor.gravityWellTime = 0.15f;
				actor.grounded = false;
				if (actor.vel.y >= 0f)
				{
					actor.vel.y = -1f;
				}
			}
			else
			{
				actor.gravityWellModifier = 2f;
				actor.gravityWellTime = 0.15f;
			}
			if (chr != null)
			{
				chr.damageHistory.Add(new DamageEvent(base.owner, weapon.killFeedIndex, projId, envKillOnly: true, Global.time));
				chr.mk5RideArmorPlatform = null;
			}
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		if (ownedByLocalPlayer && damager.owner.character != null)
		{
			damager.owner.character.chargedGravityWell = null;
		}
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

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return base.owner.alliance != damagerAlliance;
	}

	public bool isInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}
}
