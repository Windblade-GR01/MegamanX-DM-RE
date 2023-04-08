using System.Collections.Generic;

namespace MMXOnline;

public class DoubleBullet : AxlWeapon
{
	public DoubleBullet()
		: base(0)
	{
		sprite = "axl_arm_pistol";
		flashSprite = "axl_pistol_flash";
		chargedFlashSprite = "axl_pistol_flash_charged";
		shootSounds = new List<string> { "axlBullet", "axlBullet", "axlBullet", "axlBulletCharged" };
		index = 129;
		weaponBarBaseIndex = 31;
		weaponBarIndex = 28;
		weaponSlotIndex = 35;
		killFeedIndex = 34;
		altFireCooldown = 0.2f;
		rateOfFire = 0.1f;
		displayName = "Double Bullets";
		type = 4;
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel == 1)
		{
			return 4f;
		}
		if (chargeLevel == 2)
		{
			return 6f;
		}
		if (chargeLevel >= 3)
		{
			return 8f;
		}
		return 4f;
	}

	public override void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
		Point bulletDir = Point.createFromAngle(angle);
		Projectile bullet = null;
		bullet = ((chargeLevel != 0) ? ((Projectile)new CopyShotProj(weapon, bulletPos, chargeLevel, player, bulletDir, netId)) : ((Projectile)new AxlBulletProj(weapon, bulletPos, player, bulletDir, netId)));
		if (player.ownedByLocalPlayer)
		{
			RPC.axlShoot.sendRpc(player.id, bullet.projId, netId, bulletPos, xDir, angle);
		}
	}

	public override void axlShoot(Player player, AxlBulletType bulletType = 0, int? chargeLevel = null) {
		base.axlShoot(player, bulletType, chargeLevel);
		axlUseAmmo(player);

		// Refer to AxlWeapon.cs for cooldowns

		Character chr = player.character;
		
		float switchCooldown = 0.3f;
		chr.switchTime = switchCooldown;
		chr.altSwitchTime = switchCooldown;
	}

	public override void rechargeAxlBulletAmmo(Player player, Character chr, bool shootHeld, float modifier) {
		if (shootTime != 0f || chr.shootAnimTime != 0f || shootHeld || !(ammo < maxAmmo)) {
			return;
		}
		float waMod = ((!chr.isWhiteAxl()) ? 1 : 0.8f);
		axlRechargeTime += Global.spf * 2f;
		if (axlRechargeTime <= 0.1f * modifier * waMod) {
			return;
		}
		axlRechargeTime = 0f;
		bool canAddAmmo = true;
		if (canAddAmmo) {
			addAmmo(1.2f, player);
		}
	}
}
