using System.Collections.Generic;

namespace MMXOnline;

public class FrostShield : Weapon
{
	public FrostShield()
	{
		shootSounds = new List<string> { "frostShieldX3", "frostShieldX3", "frostShieldX3", "frostShieldCharged" };
		rateOfFire = 1f;
		index = 23;
		weaponBarBaseIndex = 23;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 23;
		killFeedIndex = 46;
		weaknessIndex = 18;
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel != 3)
		{
			return 3f;
		}
		return 8f;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			new FrostShieldProj(this, pos, xDir, player, netProjId);
			return;
		} else if (!player.character.ownedByLocalPlayer) {
			return;
		}
		Character character = player.character;
		if (character != null && player.input.isHeld("up", player))
		{
			new FrostShieldProjPlatform(this, pos, xDir, player, netProjId, true);
			return;
		}
		FrostShieldProjCharged cfs = new FrostShieldProjCharged(this, pos, xDir, player, netProjId, true);
		if (player.character.ownedByLocalPlayer)
		{
			player.character.chargedFrostShield = cfs;
		}
	}
}
