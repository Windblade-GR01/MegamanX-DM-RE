using System;
using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class AssassinBullet : AxlWeapon
{
	public AssassinBullet()
		: base(0)
	{
		sprite = "axl_arm_pistol";
		flashSprite = "axl_pistol_flash_charged";
		chargedFlashSprite = "axl_pistol_flash_charged";
		shootSounds = new List<string> { "assassinate", "assassinate", "assassinate", "assassinate" };
		index = 108;
		weaponBarBaseIndex = 28;
		weaponBarIndex = 28;
		weaponSlotIndex = 47;
		killFeedIndex = 61;
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		_ = 3;
		return 0f;
	}

	public override void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
		Point bulletDir = Point.createFromAngle(angle);
		RaycastHitData hitData = player.character.getFirstHitPos(150f);
		AssassinBulletProj bullet = new AssassinBulletProj(weapon, bulletPos, hitData.hitPos, xDir, player, bulletDir, angle, target, headshotTarget, netId);
		bullet.applyDamage(hitData.hitGos.ElementAtOrDefault(0), hitData.isHeadshot);
		if (player.ownedByLocalPlayer)
		{
			new AssassinBulletTrailAnim(bulletPos, bullet);
			byte[] xBytes = BitConverter.GetBytes(bulletPos.x);
			byte[] yBytes = BitConverter.GetBytes(bulletPos.y);
			byte[] netIdBytes = BitConverter.GetBytes(netId);
			Global.serverClient?.rpc(RPC.axlShoot, (byte)player.id, (byte)bullet.projId, netIdBytes[0], netIdBytes[1], xBytes[0], xBytes[1], xBytes[2], xBytes[3], yBytes[0], yBytes[1], yBytes[2], yBytes[3], Helpers.dirToByte(xDir), Helpers.angleToByte(angle));
		}
	}
}
