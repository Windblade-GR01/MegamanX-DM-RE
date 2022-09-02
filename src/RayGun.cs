using System;
using System.Collections.Generic;

namespace MMXOnline;

public class RayGun : AxlWeapon
{
	public int laserChargeLevel;

	public RayGun(int altFire)
		: base(altFire)
	{
		sprite = "axl_arm_raygun";
		flashSprite = "axl_raygun_flash";
		chargedFlashSprite = "axl_raygun_flash";
		shootSounds = new List<string> { "raygun", "raygun", "raygun", "splashLaser" };
		index = 106;
		weaponBarBaseIndex = 30;
		weaponBarIndex = 28;
		weaponSlotIndex = 34;
		killFeedIndex = 33;
		rateOfFire = 0.1f;
		if (altFire == 1)
		{
			shootSounds[3] = "";
		}
	}

	public override float whiteAxlFireRateMod()
	{
		return 2f;
	}

	public override float whiteAxlAmmoMod()
	{
		return 1f;
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel == 0)
		{
			return 1f;
		}
		if (altFire == 1)
		{
			if (laserChargeLevel == 0)
			{
				return 0.1f;
			}
			if (laserChargeLevel == 1)
			{
				return 0.25f;
			}
			return 1f;
		}
		return 0.5f;
	}

	public override void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
		Point bulletDir = Point.createFromAngle(angle);
		Projectile bullet = null;
		if (chargeLevel < 3)
		{
			bullet = new RayGunProj(weapon, bulletPos, xDir, player, bulletDir, netId);
		}
		else
		{
			if (altFire == 0)
			{
				bullet = new SplashLaserProj(weapon, bulletPos, player, bulletDir, netId, sendRpc: true);
				bullet = new SplashLaserProj(weapon, bulletPos.add(bulletDir.times(22f)), player, bulletDir, player.getNextActorNetId(), sendRpc: true);
				if (player.character != null)
				{
					RPC.playSound.sendRpc(shootSounds[3], player.character.netId);
				}
				return;
			}
			if (player.character.rayGunAltProj == null)
			{
				player.character.rayGunAltProj = new RayGunAltProj(weapon, bulletPos, cursorPos, 1, player, netId);
			}
			else
			{
				netId = player.character.rayGunAltProj.netId.Value;
			}
			bullet = player.character.rayGunAltProj;
			laserChargeLevel = player.character.rayGunAltProj.getChargeLevel();
		}
		if (player.ownedByLocalPlayer)
		{
			byte[] xBytes = BitConverter.GetBytes(bulletPos.x);
			byte[] yBytes = BitConverter.GetBytes(bulletPos.y);
			byte[] netIdBytes = BitConverter.GetBytes(netId);
			Global.serverClient?.rpc(RPC.axlShoot, (byte)player.id, (byte)bullet.projId, netIdBytes[0], netIdBytes[1], xBytes[0], xBytes[1], xBytes[2], xBytes[3], yBytes[0], yBytes[1], yBytes[2], yBytes[3], Helpers.dirToByte(xDir), Helpers.angleToByte(angle));
		}
	}
}
