using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class ParasiticBomb : Weapon
{
	public static float carryRange = 120f;

	public static float beeRange = 120f;

	public ParasiticBomb()
	{
		shootSounds = new List<string> { "", "", "", "" };
		rateOfFire = 0.75f;
		index = 18;
		weaponBarBaseIndex = 18;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 18;
		killFeedIndex = 41;
		weaknessIndex = 22;
		maxAmmo = 16;
		ammo = maxAmmo;
		allowSmallBar = false;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 1;
		}
		return 1;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			player.character.playSound("buster");
			new ParasiticBombProj(this, pos, xDir, player, netProjId);
		}
		else if (player.character.ownedByLocalPlayer && player.character.beeSwarm == null)
		{
			player.character.beeSwarm = new BeeSwarm(player.character);
		}
	}
}
