using System;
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
		index = 107;
		weaponBarBaseIndex = 31;
		weaponBarIndex = 28;
		weaponSlotIndex = 35;
		killFeedIndex = 34;
		altFireCooldown = 0.15f;
		rateOfFire = 0.075f;
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		Level level = Global.level;
		if (level != null && level.isHyper1v1())
		{
			if (chargeLevel == 3)
			{
				return 3f;
			}
			return 1f;
		}
		return 0f;
	}

	public override void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
		Point bulletDir = Point.createFromAngle(angle);
		Projectile bullet = null;
		bullet = ((chargeLevel != 0) ? ((Projectile)new CopyShotProj(weapon, bulletPos, chargeLevel, player, bulletDir, netId)) : ((Projectile)new AxlBulletProj(weapon, bulletPos, player, bulletDir, netId)));
		if (player.ownedByLocalPlayer)
		{
			byte[] xBytes = BitConverter.GetBytes(bulletPos.x);
			byte[] yBytes = BitConverter.GetBytes(bulletPos.y);
			byte[] netIdBytes = BitConverter.GetBytes(netId);
			Global.serverClient?.rpc(RPC.axlShoot, (byte)player.id, (byte)bullet.projId, netIdBytes[0], netIdBytes[1], xBytes[0], xBytes[1], xBytes[2], xBytes[3], yBytes[0], yBytes[1], yBytes[2], yBytes[3], Helpers.dirToByte(xDir), Helpers.angleToByte(angle));
		}
	}
}
