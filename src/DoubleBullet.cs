using System.Collections.Generic;

namespace MMXOnline;

public class DoubleBullet : AxlWeapon {
	public float spreadPercentage = 0;

	public DoubleBullet() : base(0) {
		sprite = "axl_arm_pistol";
		flashSprite = "";
		chargedFlashSprite = "axl_pistol_flash_charged";
		shootSounds = new List<string> { "", "", "", "" };
		index = 129;
		weaponBarBaseIndex = 31;
		weaponBarIndex = 28;
		weaponSlotIndex = 35;
		killFeedIndex = 34;
		rateOfFire = 0.25f;
		altFireCooldown = 0.5f;
		displayName = "Double Bullets";
		type = 4;
		isSideArm = true;
		cannotHealAmmo = true;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel == 1) {
			return 4f;
		}
		if (chargeLevel == 2) {
			return 6f;
		}
		if (chargeLevel >= 3) {
			return 8f;
		}
		return 2f;
	}

	public override void axlGetProjectile(
		Weapon weapon, Point bulletPos, int xDir, Player player,
		float angle, IDamagable target, Character headshotTarget,
		Point cursorPos, int chargeLevel, ushort netId
	) {
		if (!player.ownedByLocalPlayer || player.character == null) {
			return;
		}
		if (chargeLevel > 0) {
			shootTime = altFireCooldown;
			ShootCharge(player, chargeLevel, false, netId);
			Global.level.delayedActions.Add(new DelayedAction(
				delegate { ShootCharge(player, chargeLevel, true, player.getNextActorNetId()); },
				Global.spf2 * 4
			));
		} else {
			shootBullet(player, false, netId);
			Global.level.delayedActions.Add(new DelayedAction(
				delegate {
					shootBullet(player, true, player.getNextActorNetId());
				},
				Global.spf2 * 6
			));
		}
	}

	public override void axlShoot(Player player, AxlBulletType bulletType = 0, int? chargeLevel = null) {
		base.axlShoot(player, bulletType, chargeLevel);
		axlUseAmmo(player);
	}

	public override void rechargeAxlBulletAmmo(Player player, Character chr, bool shootHeld, float modifier) {
		if (shootTime != 0f ||
			altShootTime != 0 ||
			chr.shootAnimTime != 0f ||
			ammo >= maxAmmo
		) {
			return;
		}
		float waMod = (!chr.isWhiteAxl() ? 1 : 0.8f);
		axlRechargeTime += Global.spf * 2f;
		if (axlRechargeTime <= 0.1f * modifier * waMod) {
			return;
		}
		axlRechargeTime = 0f;
		addAmmo(1);
	}

	public void shootBullet(
		Player player, bool isSecond, ushort netId
	) {
		if (player.character == null) {
			return;
		}
		if (isSecond) {
			player.character.recoilTime = 0.2f;
			useAmmo(getAmmoUsage(0), player);
			player.axlBulletAmmo[4]--;
			if (player.axlBulletAmmo[4] < 0) { player.axlBulletAmmo[4] = 0; }
		}
		float angle = player.character.getShootAngle(true);
		float precisionLoss = 15;
		if (isSecond) {
			precisionLoss = 25;
		}
		Point bulletDir = Point.createFromAngle(angle + (float)Helpers.randomRange(-precisionLoss, precisionLoss));
		Point bulletPos = player.character.getAxlBulletPos(0, isSecond);
		Projectile bullet = new DoubleBulletProj(
				this, bulletPos, player, bulletDir, netId, sendRpc: true
			);
		RPC.axlShoot.sendRpc(player.id, bullet.projId, netId, bulletPos, player.character.axlXDir, angle);

		player.character.playSound("axlBullet");
		new Anim(bulletPos, "axl_pistol_flash", 1, null, destroyOnEnd: true) {
			angle = angle,
			frameSpeed = 1f
		};
	}

	public void ShootCharge(
		Player player, int chargeLevel, bool isSecond, ushort netId
	) {
		if (player.character == null) { return; }
		if (player.axlBulletAmmo[4] <= 0) { return; }
		if (isSecond) {
			player.character.recoilTime = 0.2f;
			useAmmo(getAmmoUsage(chargeLevel), player);
			player.axlBulletAmmo[4]--;
			if (player.axlBulletAmmo[4] < 0) { player.axlBulletAmmo[4] = 0; }
			chargeLevel -= 1;
			if (chargeLevel < 1) {
				chargeLevel = 1;
			}
		}
		float angle = player.character.getShootAngle(true);
		float precisionLoss = 15;
		if (isSecond) {
			precisionLoss = 25;
		}
		Point bulletDir = Point.createFromAngle(angle + (float)Helpers.randomRange(-precisionLoss, precisionLoss));
		Point bulletPos = player.character.getAxlBulletPos(0, isSecond);

		var bullet = new CopyShotProj(this, bulletPos, chargeLevel-1, player, bulletDir, netId);
		RPC.axlShoot.sendRpc(player.id, bullet.projId, netId, bulletPos, player.character.axlXDir, angle);

		player.character.playSound("axlBulletCharged");
		new Anim(bulletPos, "axl_pistol_flash_charged", 1, null, destroyOnEnd: true) {
			angle = angle,
			frameSpeed = 1f
		};
	}
}
