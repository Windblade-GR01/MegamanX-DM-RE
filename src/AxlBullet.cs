using System.Collections.Generic;

namespace MMXOnline;

public class AxlBullet : AxlWeapon {
	public AxlBullet(AxlBulletWeaponType type = AxlBulletWeaponType.AxlBullets)
		: base(0) {
		shootSounds = new List<string> { "axlBullet", "axlBullet", "axlBullet", "axlBulletCharged" };
		base.type = (int)type;
		switch (type)
		{
		case AxlBulletWeaponType.AxlBullets:
			index = 126;
			weaponBarBaseIndex = 28;
			weaponBarIndex = 28;
			weaponSlotIndex = 28;
			killFeedIndex = 28;
			sprite = "axl_arm_pistol";
			flashSprite = "axl_pistol_flash";
			chargedFlashSprite = "axl_pistol_flash_charged";
			rateOfFire = 0.16f;
			altFireCooldown = 0.32f;
			displayName = "Axl Bullets";
			break;
		case AxlBulletWeaponType.MetteurCrash:
			index = 138;
			weaponBarBaseIndex = 48;
			weaponBarIndex = 28;
			weaponSlotIndex = 99;
			killFeedIndex = 127;
			sprite = "axl_arm_metteurcrash";
			flashSprite = "axl_pistol_flash";
			chargedFlashSprite = "axl_pistol_flash_charged";
			displayName = "Auto Bullets";
			rateOfFire = 0.175f;
			altFireCooldown = 0.3f;
			shootSounds = new List<string> { "mettaurCrash", "axlBullet", "axlBullet", "axlBulletCharged" };
			break;
		case AxlBulletWeaponType.BeastKiller:
			index = 139;
			weaponBarBaseIndex = 46;
			weaponBarIndex = 28;
			weaponSlotIndex = 97;
			killFeedIndex = 128;
			sprite = "axl_arm_beastkiller";
			flashSprite = "axl_pistol_flash";
			chargedFlashSprite = "axl_pistol_flash_charged";
			altFireCooldown = 0.75f;
			rateOfFire = 0.75f;
			displayName = "Triangle Gun";
			shootSounds = new List<string> { "beastKiller", "axlBullet", "axlBullet", "axlBulletCharged" };
			break;
		case AxlBulletWeaponType.MachineBullets:
			index = 140;
			weaponBarBaseIndex = 45;
			weaponBarIndex = 28;
			weaponSlotIndex = 96;
			killFeedIndex = 129;
			sprite = "axl_arm_machinebullets";
			flashSprite = "axl_pistol_flash";
			chargedFlashSprite = "axl_pistol_flash_charged";
			altFireCooldown = 0.3f;
			rateOfFire = 0.19f;
			displayName = "Machine Bullets";
			shootSounds = new List<string> { "revolverBarrel", "axlBullet", "axlBullet", "axlBulletCharged" };
			break;
		case AxlBulletWeaponType.RevolverBarrel:
			index = 141;
			weaponBarBaseIndex = 47;
			weaponBarIndex = 28;
			weaponSlotIndex = 98;
			killFeedIndex = 130;
			sprite = "axl_arm_revolverbarrel";
			flashSprite = "axl_pistol_flash";
			chargedFlashSprite = "axl_pistol_flash_charged";
			altFireCooldown = 0.3f;
			rateOfFire = 0.6f;
			displayName = "Revolver Barrel";
			shootSounds = new List<string> { "machineBullets", "axlBullet", "axlBullet", "axlBulletCharged" };
			break;
		case AxlBulletWeaponType.AncientGun:
			index = 142;
			weaponBarBaseIndex = 49;
			weaponBarIndex = 28;
			weaponSlotIndex = 100;
			killFeedIndex = 131;
			sprite = "axl_arm_ancientgun";
			flashSprite = "axl_ancientgun_flash";
			chargedFlashSprite = "axl_pistol_flash_charged";
			altFireCooldown = 0.225f;
			rateOfFire = 0.75f;
			displayName = "Ancient Gun";
			shootSounds = new List<string> { "ancientGun", "ancientGun3", "ancientGun3", "axlBulletCharged" };
			//dont worry gacel, i changed the name of the files
			break;
		}
		isSideArm = true;
		cannotHealAmmo = true;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (type == (int)AxlBulletWeaponType.AncientGun) {
			if (chargeLevel == 0) {
				return 12f;
			} else {
				return chargeLevel * 4 + 12f;
			}
		}
		if (chargeLevel == 1) {
			return 4f;
		}
		if (chargeLevel == 2) {
			return 6f;
		}
		if (chargeLevel == 3) {
			return 8f;
		}
		if (chargeLevel == 4) {
			return 10f;
		}
		if (type == (int)AxlBulletWeaponType.RevolverBarrel) {
			return 1.5f;
		}
		if (type == (int)AxlBulletWeaponType.BeastKiller) {
			return 6f;
		}
		return 1f;
	}

	public float getMainAmmoUsage(int chargeLevel) {
		if (index == 141) {
			if (chargeLevel == 0) {
				return getAmmoUsage(chargeLevel) * 4;
			}
			return getAmmoUsage(chargeLevel);
		}

		return getAmmoUsage(chargeLevel);
	}

	public override void axlGetProjectile(
		Weapon weapon, Point bulletPos, int xDir,
		Player player, float angle, IDamagable target,
		Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId
	) {
		Point bulletDir = Point.createFromAngle(angle);
		if (!player.ownedByLocalPlayer) {
			return;
		}

		if (chargeLevel == 0 || chargeLevel == 100) {
			Projectile bullet = null;

			if (type == 0) {
				bullet = new AxlBulletProj(weapon, bulletPos, player, bulletDir, netId);
			} else if (type == 1) {
				bullet = new MettaurCrashProj(weapon, bulletPos, player, bulletDir, netId, sendRpc: true);
			} else if (type == 2) {
				bullet = new BeastKillerProj(weapon, bulletPos, player, Point.createFromAngle(angle - 45f), player.getNextActorNetId(), sendRpc: true);
				bullet = new BeastKillerProj(weapon, bulletPos, player, Point.createFromAngle(angle - 22.5f), player.getNextActorNetId(), sendRpc: true);
				bullet = new BeastKillerProj(weapon, bulletPos, player, bulletDir, player.getNextActorNetId(), sendRpc: true);
				bullet = new BeastKillerProj(weapon, bulletPos, player, Point.createFromAngle(angle + 22.5f), player.getNextActorNetId(), sendRpc: true);
				bullet = new BeastKillerProj(weapon, bulletPos, player, Point.createFromAngle(angle + 45f), player.getNextActorNetId(), sendRpc: true);
			} else if (type == 3) {
				bullet = new RevolverBarrelProj(weapon, bulletPos, player, bulletDir, netId, sendRpc: true);
			} else if (type == 5) {
				bullet = new MachineBulletProj(
					weapon, bulletPos, player,
					Point.createFromAngle(angle + (float)Helpers.randomRange(-20, 20)),
					player.getNextActorNetId(), sendRpc: true
				);
				if (chargeLevel == 0 && player.ownedByLocalPlayer) {
					for (int i = 0; i < 3; i++) {
						Global.level.delayedActions.Add(new DelayedAction(
							delegate { ShootRevolver(player, true, player.getNextActorNetId()); },
							0.07f * (float)(i + 1) + Global.spf
						));
					}
				}
			} else if (type == 6) {
				bullet = new AncientGunProj(
					weapon, bulletPos, player, bulletDir,
					player.getNextActorNetId(),
					sendRpc: true
				);
				/*new AssassinBulletTrailAnim(bulletPos, bullet);*/
				/*bullet = new AncientGunProj(
					weapon, bulletPos, player,
					Point.createFromAngle(angle + (float)Helpers.randomRange(-25, 25)),
					player.getNextActorNetId(), sendRpc: true
				);*/
			}

			if (player.ownedByLocalPlayer && chargeLevel != 100) {
				RPC.axlShoot.sendRpc(player.id, bullet.projId, netId, bulletPos, xDir, angle);
			}
		} else {
			if (chargeLevel > 3)
				chargeLevel = 4;

			if (type == 5) {
				ShootCharge(weapon, bulletPos, chargeLevel - 1, player, xDir, angle, player.getNextActorNetId(),
					Point.createFromAngle(angle + (float)Helpers.randomRange(-25, 25)));
				ShootCharge(weapon, bulletPos, chargeLevel - 1, player, xDir, angle, player.getNextActorNetId(),
					Point.createFromAngle(angle + (float)Helpers.randomRange(-25, 25)));
			} else if (type == 6) {
				new CurseBulletProj(
					weapon, bulletPos, chargeLevel,
					player, bulletDir, netId, sendRpc: true
				);
			} else if (type == 2) {
				ShootCharge(weapon, bulletPos, 0, player, xDir, angle, player.getNextActorNetId(),
					Point.createFromAngle(angle - 45f));
				ShootCharge(weapon, bulletPos, 0, player, xDir, angle, player.getNextActorNetId(),
					Point.createFromAngle(angle - 22.5f));
				ShootCharge(weapon, bulletPos, chargeLevel - 1, player, xDir, angle, player.getNextActorNetId(),
					bulletDir);
				ShootCharge(weapon, bulletPos, 0, player, xDir, angle, player.getNextActorNetId(),
					Point.createFromAngle(angle + 22.5f));
				ShootCharge(weapon, bulletPos, 0, player, xDir, angle, player.getNextActorNetId(),
					Point.createFromAngle(angle + 45f));
			} else {
				ShootCharge(weapon, bulletPos, chargeLevel, player, xDir, angle, netId, bulletDir);
			}
		}

		if (type == 6 && player.character != null && player.character.ownedByLocalPlayer) {
			Character character = player.character;
			if (character.charState is not WallSlide) {
				Point dir = new Point(Helpers.cosd(angle), Helpers.sind(angle));
				dir *= 375;
				float flinchDir = (character.axlXDir == character.xDir) ? 1 : -1;
				character.xDamagerPushVel = -dir.x;
				character.setHurt(-character.axlXDir, 12, 0, true, new Point(100 * flinchDir, -dir.y));
			}
		}
	}

	public override float whiteAxlAmmoMod() {
		return 0.7f;
	}
	public override float whiteAxlFireRateMod() {
		return 1.125f;
	}

	public void ShootCharge(
		Weapon weapon, Point bulletPos, int chargeLevel,
		Player player, int xDir, float angle, ushort netId, Point bulletDir
	) {
		var bullet = new CopyShotProj(weapon, bulletPos, chargeLevel, player, bulletDir, netId);
		if (player.ownedByLocalPlayer) {
			RPC.axlShoot.sendRpc(player.id, bullet.projId, netId, bulletPos, xDir, angle);
		}
	}

	public override void axlShoot(Player player, AxlBulletType bulletType = 0, int? chargeLevel = null) {
		base.axlShoot(player, bulletType, chargeLevel);
		axlUseAmmo(player);
	}

	public void ShootRevolver(Player player, bool isSecond, ushort netId) {
		if (player.character == null) { return; }
		if (isSecond) {
			if (player.axlBulletAmmo[5] <= 0) { return; }
			player.character.recoilTime = 0.2f;
			useAmmo(getAmmoUsage(0), player);
			player.axlBulletAmmo[5]--;
			if (player.axlBulletAmmo[5] < 0) { player.axlBulletAmmo[5] = 0; }
			player.character.playSound("machineBullets");
		}
		float angle = player.character.getShootAngle(true);
		Point bulletPos = player.character.getAxlBulletPos();
		if (isSecond) {
			new Anim(bulletPos, "axl_pistol_flash", 1, null, destroyOnEnd: true) {
				angle = angle,
				frameSpeed = 1f
			};
		}
		var bullet = new MachineBulletProj(
			this, bulletPos, player,
			Point.createFromAngle(angle + (float)Helpers.randomRange(-10, 10)),
			player.getNextActorNetId(), sendRpc: true
		);
		RPC.axlShoot.sendRpc(player.id, bullet.projId, netId, bulletPos, player.character.axlXDir, angle);
	}
}
