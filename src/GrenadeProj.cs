using System;

namespace MMXOnline;

public class GrenadeProj : Projectile, IDamagable {
	public IDamagable target;

	private int type;

	private bool planted;

	private Player player;

	private int framesNotMoved;

	private float health = 2f;

	public GrenadeProj(
		Weapon weapon, Point pos, int xDir, Player player,
		Point bulletDir, IDamagable target, Point cursorPos, int chargeLevel, ushort netProjId
	) : base(
		weapon, pos, xDir, 300f, 2f,
		player, "axl_grenade", 0, 0.5f,
		netProjId, player.ownedByLocalPlayer
	) {
		this.target = target;
		if (player != null && player.axlLoadout?.blastLauncherAlt == 1) {
			type = 1;
			speed = 300f;
		}
		destroyOnHit = true;
		fadeSound = "explosion";
		fadeSprite = "explosion";

		if (type == 1) {
			damager.damage = 0;
			destroyOnHit = false;
		}
		vel.x = speed * bulletDir.x;
		vel.y = speed * bulletDir.y;
		projId = (int)ProjIds.GLauncher;
		useGravity = true;
		shouldShieldBlock = false;
		reflectableByFlameBurner = true;
		this.player = player;
		updateAngle();
	}

	public override void update() {
		base.update();
		updateProjectileCooldown();
		if (!ownedByLocalPlayer) {
			return;
		}
		updateAngle();
		if (MathF.Abs(vel.y) < 0.5f && grounded) {
			vel.y = 0f;
			vel.x *= 0.5f;
		}
		if (MathF.Abs(vel.x) < 1f) {
			vel.x = 0f;
		}
		if (deltaPos.isCloseToZero()) {
			framesNotMoved++;
		}
		if (type == 1 && grounded && (vel.isZero() || framesNotMoved > 1) && !planted) {
			changeSprite("axl_grenade_mine", resetFrame: true);
			planted = true;
			stopMoving();
			useGravity = false;
		}
		if (planted) {
			if (!Global.level.hasMovingPlatforms) {
				isStatic = true;
			}
			moveWithMovingPlatform();
		}
		if (time > 2f && type == 0) {
			health = 0;
			destroySelf();
		}
		if (time > 4f && type == 1) {
			health = 0;
			destroySelf();
		}
	}

	public void updateAngle() {
		if (vel.magnitude > 50f) {
			base.angle = MathF.Atan2(vel.y, vel.x) * 180f / (float)Math.PI;
		}
		xDir = 1;
	}

	public override void onCollision(CollideData other) {
		if (!ownedByLocalPlayer || planted) {
			return;
		}
		base.onCollision(other);
		if (other.gameObject is not Wall) {
			return;
		}
		Point? normal = other.hitData.normal;
		if (normal.HasValue) {
			if (normal.Value.x != 0f) {
				vel.x *= -0.5f;
			}
			if (normal.Value.y != 0f) {
				vel.y *= -0.5f;
			}
			if (type == 1) {
				vel.x = 0f;
				vel.y = MathF.Sign(vel.y);
			}
		}
	}

	public override void onDestroy() {
		if (ownedByLocalPlayer && type == 0 && health > 0) {
			new GrenadeExplosionProj(
				weapon, pos, xDir, player,
				type, target, Math.Sign(vel.x),
				player.getNextActorNetId(), netId.Value
			);
		}
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId) {
		if (ownedByLocalPlayer) {
			health -= damage;
			if (health < 0f && !destroyed) {
				health = 0f;
				destroySelf();
			}
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId) {
		if (owner.alliance != damagerAlliance) {
			return true;
		}
		return false;
	}

	public bool isInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool canBeHealed(int healerAlliance) {
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false) {
	}

	public void detonate() {
		playSound("detonate", forcePlay: false, sendRpc: true);
		new GrenadeExplosionProj(
			weapon, pos, xDir, player,
			type, target, Math.Sign(vel.x),
			player.getNextActorNetId(), netId.Value
		);
		destroySelfNoEffect();
	}

	public override void onHitDamagable(IDamagable damagable) {
		if (type == 0) {
			fadeSound = null;
			fadeSprite = null;
		}
		base.onHitDamagable(damagable);
	}
}
