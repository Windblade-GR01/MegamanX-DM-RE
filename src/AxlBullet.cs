using System;
using System.Collections.Generic;

namespace MMXOnline;

public class AxlBullet : AxlWeapon
{
	public AxlBullet()
		: base(0)
	{
		shootSounds = new List<string> { "axlBullet", "axlBullet", "axlBullet", "axlBulletCharged" };
		index = 104;
		weaponBarBaseIndex = 28;
		weaponBarIndex = 28;
		weaponSlotIndex = 28;
		killFeedIndex = 28;
		sprite = "axl_arm_pistol";
		flashSprite = "axl_pistol_flash";
		chargedFlashSprite = "axl_pistol_flash_charged";
		altFireCooldown = 0.3f;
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
		return 1f;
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
