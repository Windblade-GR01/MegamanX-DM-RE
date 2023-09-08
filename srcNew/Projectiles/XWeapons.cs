namespace MMXOnline;

public class X3SaberProj : Projectile {
	public X3SaberProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 3f, player, "zsaber_shot", 0, 0.5f, netProjId, player.ownedByLocalPlayer) {
		reflectable = false;
		fadeSprite = "zsaber_shot_fade";
		fadeOnAutoDestroy = true;
		destroyOnHit = false;
		projId = (int)ProjIds.XSaber; //Adrián: this is for making it so it shares cooldown with the melee attack
		maxTime = 0.5f;
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	/*public override void onHitDamagable(IDamagable damagable)
	{
		if (damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, projId)) {
			if (damagable.projectileCooldown.ContainsKey(projId + "_" + owner.id) &&
				damagable.projectileCooldown[projId + "_" + owner.id] >= damager.hitCooldown
			) {
				new Anim(pos, "x3saberhit", xDir, null, destroyOnEnd: true);
			}
			}
		base.onHitDamagable(damagable);
	}*/
}

public class XTriadMK2 : Projectile {
	public bool electrified;
	public Character character;

	public XTriadMK2(
		Weapon weapon, int type, Point pos, int xDir,
		Player player, ushort netProjId, bool rpc = false
	) : base(
		weapon, pos, xDir, 0, 1, player, "voltc_proj_triadt_deactivated",
		4, 0.25f, netProjId, player.ownedByLocalPlayer
	) {
		projId = (int)ProjIds.TriadThunderBall;
		maxTime = 0.6f;
		collider.wallOnly = true;
		destroyOnHit = false;
		shouldShieldBlock = false;

		Point velDir = new(xDir, 0);
		if (type == 1) {
			velDir.y = -0.5f;
		} else if (type == 2) {
			velDir.y = 0.5f;
		}
		vel = velDir.normalize().times(150f);

		if (player?.character != null && player.character.ownedByLocalPlayer) {
			character = player.character;
		}
	}

	public override void update() {
		base.update();
		/*if (ownedByLocalPlayer && !electrified && time > 0.6f) {
			stopMoving();
			updateDamager(2, 4);
			changeSprite("voltc_proj_triadt_electricity", resetFrame: true);
			electrified = true;
		}*/
	}

	public override void onHitWall(CollideData other) {
		base.onHitWall(other);
		if (ownedByLocalPlayer) {
			if (other.isGroundHit() || other.isCeilingHit()) {
				vel.y = 0f;
			} else {
				vel = Point.zero;
			}
		}
	}
}

public class ForceNovaStrike : Weapon {
	public const float ammoUsage = 16;

	public ForceNovaStrike(Player player) {
		damager = new Damager(player, 3f, 13, 0.5f);
		rateOfFire = 1.5f;
		index = (int)NewWeaponIds.ForceNovaStrike;
		weaponBarBaseIndex = 42;
		weaponBarIndex = 36;
		weaponSlotIndex = 95;
		killFeedIndex = 104;
		ammo = 0f;
		maxAmmo = 32f;
	}
	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		setAttackState(player);
	}

	public void setAttackState(Player player) {
		if (!player.character.ownedByLocalPlayer) {
			return;
		}
		player.character.changeState(new ForceNovaStrikeState(), forceChange: true);
	}

	public override float getAmmoUsage(int chargeLevel) {
		return ammoUsage;
	}

	public override bool canShoot(int chargeLevel, Player player) {
		return player.character?.flag == null && ammo >= ammoUsage;
	}
}
