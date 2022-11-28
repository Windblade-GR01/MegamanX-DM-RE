using System.Collections.Generic;

namespace MMXOnline;

public class GLauncher : AxlWeapon
{
	public GLauncher(int altFire)
		: base(altFire)
	{
		shootSounds = new List<string> { "grenadeShoot", "grenadeShoot", "grenadeShoot", "rocketShoot" };
		index = 117;
		weaponBarBaseIndex = 29;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 29;
		killFeedIndex = 29;
		switchCooldown = 0.1f;
		rateOfFire = 0.75f;
		sprite = "axl_arm_glauncher";
		flashSprite = "axl_pistol_flash_charged";
		chargedFlashSprite = "axl_pistol_flash_charged";
		altFireCooldown = 1.5f;
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel < 3)
		{
			return 4f;
		}
		return 8f;
	}

	public override float whiteAxlFireRateMod()
	{
		return 2.25f;
	}

	public override float whiteAxlAmmoMod()
	{
		return 0.5f;
	}

	public override void axlGetProjectile(Weapon weapon, Point bulletPos, int xDir, Player player, float angle, IDamagable target, Character headshotTarget, Point cursorPos, int chargeLevel, ushort netId)
	{
		Point bulletDir = Point.createFromAngle(angle);
		Projectile grenade;
		if (chargeLevel < 3)
		{
			grenade = new GrenadeProj(weapon, bulletPos, xDir, player, bulletDir, target, cursorPos, chargeLevel, netId);
			player.grenades.Add(grenade as GrenadeProj);
			if (player.grenades.Count > 8)
			{
				player.grenades[0].destroySelf();
				player.grenades.RemoveAt(0);
			}
		}
		else
		{
			grenade = new GrenadeProjCharged(weapon, bulletPos, xDir, player, bulletDir, target, netId);
		}
		if (player.ownedByLocalPlayer)
		{
			RPC.axlShoot.sendRpc(player.id, grenade.projId, netId, bulletPos, xDir, angle);
		}
	}
}
