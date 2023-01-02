using System.Collections.Generic;

namespace MMXOnline;

public class GigaCrush : Weapon
{
	public GigaCrush()
	{
		shootSounds = new List<string> { "gigaCrush", "gigaCrush", "gigaCrush", "gigaCrush" };
		rateOfFire = 1f;
		ammo = 0f;
		index = 25;
		weaponBarBaseIndex = 25;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 25;
		killFeedIndex = 13;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (player.character.ownedByLocalPlayer)
		{
			player.character.changeState(new GigaCrushCharState(), forceChange: true);
		}
		new GigaCrushEffect(player.character);
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		return 32f;
	}

	public override bool canShoot(int chargeLevel, Player player)
	{
		if (player.character?.flag == null)
		{
			return ammo >= (float)(player.hasChip(3) ? 16 : 32);
		}
		return false;
	}
}
