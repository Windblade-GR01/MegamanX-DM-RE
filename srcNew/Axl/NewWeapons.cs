using System.Collections.Generic;

namespace MMXOnline;

public class GangarunLauncher : AxlWeapon {
	public GangarunLauncher(
		int altFire
	) : base(
		altFire
	) {
		shootSounds = new List<string> { "rocketShoot", "rocketShoot", "rocketShoot", "rocketShoot" };
		index = (int)NewWeaponIds.GangarunLauncher;
		weaponBarBaseIndex = 29;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 29;
		killFeedIndex = 29;

		rateOfFire = 0.75f;
		sprite = "axl_arm_glauncher";
		flashSprite = "axl_pistol_flash_charged";
		chargedFlashSprite = "axl_pistol_flash_charged";
		altFireCooldown = 1.5f;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel < 3) {
			return 4f;
		}
		return 4f;
	}

	public override float whiteAxlAmmoMod() {
		return 0.75f;
	}

	public override void axlGetProjectile(
		Weapon weapon, Point bulletPos, int xDir, Player player,
		float angle, IDamagable target, Character headshotTarget,
		Point cursorPos, int chargeLevel, ushort netId
	) {
		
	}
}
