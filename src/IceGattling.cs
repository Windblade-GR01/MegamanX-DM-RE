using System;
using System.Collections.Generic;

namespace MMXOnline;

public class IceGattling : AxlWeapon
{
	public IceGattling(int altFire)
		: base(altFire)
	{
		shootSounds = new List<string> { "iceGattling", "iceGattling", "iceGattling", "gaeaShield" };
		rateOfFire = 0.1f;
		index = 114;
		weaponBarBaseIndex = 37;
		weaponSlotIndex = 57;
		killFeedIndex = 72;
		sprite = "axl_arm_icegattling";
		flashSprite = "axl_pistol_flash";
		chargedFlashSprite = "axl_pistol_flash";
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel == 3)
		{
			return 8f;
		}
		return 0.5f;
	}

	public override void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
		if (player.ownedByLocalPlayer)
		{
			Point bulletDir = Point.createFromAngle(angle);
			Projectile bullet = null;
			switch (chargeLevel)
			{
			case 0:
			{
				bullet = new IceGattlingProj(weapon, bulletPos, xDir, player, bulletDir, netId);
				byte[] xBytes = BitConverter.GetBytes(bulletPos.x);
				byte[] yBytes = BitConverter.GetBytes(bulletPos.y);
				byte[] netIdBytes = BitConverter.GetBytes(netId);
				Global.serverClient?.rpc(RPC.axlShoot, (byte)player.id, (byte)bullet.projId, netIdBytes[0], netIdBytes[1], xBytes[0], xBytes[1], xBytes[2], xBytes[3], yBytes[0], yBytes[1], yBytes[2], yBytes[3], Helpers.dirToByte(xDir), Helpers.angleToByte(angle));
				break;
			}
			case 3:
				player.character.gaeaShield = new GaeaShieldProj(weapon, bulletPos, xDir, player, netId, rpc: true);
				RPC.playSound.sendRpc(shootSounds[3], player.character?.netId);
				break;
			}
		}
	}
}
