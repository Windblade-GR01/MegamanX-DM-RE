namespace MMXOnline;

public class X3SaberProj : Projectile {
	public X3SaberProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 4f, player, "zsaber_shot", 0, 0.5f, netProjId, player.ownedByLocalPlayer) {
		reflectable = false;
		fadeSprite = "zsaber_shot_fade";
		fadeOnAutoDestroy = true;
		destroyOnHit = false;
		projId = (int)NewProjIds.X3Saber;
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
		weapon, pos, xDir, 0, 2, player, "voltc_proj_triadt_deactivated",
		0, 0.5f, netProjId, player.ownedByLocalPlayer
	) {
		projId = (int)ProjIds.TriadThunderBall;
		maxTime = 1.8f;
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
		if (ownedByLocalPlayer && !electrified && (
				time > 0.6f ||
				time > Global.spf2 && character != null &&
				character.player.input.isPressed("shoot", character.player)
			)
		) {
			stopMoving();
			updateDamager(2, 13);
			changeSprite("voltc_proj_triadt_electricity", resetFrame: true);
			electrified = true;
		}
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
	public static int exAmmo = 28;
	public static int minimumAmmo = 16;

	public float ammoUsage {
		get { return getAmmoUsage(0); }
	}

	public ForceNovaStrike(Player player)
	{
		damager = new Damager(player, 2f, 0, 0.5f);
		if (player?.character != null && player.character.trailActive == true) {
			damager.damage = 3f;
			damager.flinch = 26;
		}
		rateOfFire = 1.5f;
		index = (int)NewWeaponIds.ForceNovaStrike;
		weaponBarBaseIndex = 42;
		weaponBarIndex = 36;
		weaponSlotIndex = 95;
		killFeedIndex = 104;
		ammo = 0f;
		maxAmmo = 32f;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (player.character.ownedByLocalPlayer)
		{
			int novaPower = 1;
			if (ammo >= ForceNovaStrike.exAmmo) { novaPower = 2; }
			if (ammo < ForceNovaStrike.minimumAmmo) {novaPower = 0; }
			player.character.changeState(new ForceNovaStrikeState(novaPower), forceChange: true);
		}
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (ammo >= minimumAmmo) {
			return minimumAmmo;
		}
		return 0;
	}

	public override bool canShoot(int chargeLevel, Player player)
	{
		return true;
	}
}