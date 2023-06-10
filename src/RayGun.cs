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
		index = 128;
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

	// TODO: Check how unbalanced this is. gsu: is unbalanced as hell and i am balancing it
	/*public override float whiteAxlFireRateMod()
	{
		return 1.25f;
	}*/

	public override float whiteAxlAmmoMod()
	{
		return 0.75f;
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel == 0)
		{
			return 0.6f;
		}
		if (altFire == 1)
		{
			if (laserChargeLevel == 0)
			{
				return 0.3f;
			}
			if (laserChargeLevel == 1)
			{
				return 0.45f;
			}
			return 0.75f;
		}
		return 0.15f;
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
			RPC.axlShoot.sendRpc(player.id, bullet.projId, netId, bulletPos, xDir, angle);
		}
	}
}
