using System.Collections.Generic;

namespace MMXOnline;

public class MagnetMine : Weapon
{
	public const int maxMinesPerPlayer = 10;

	public MagnetMine()
	{
		shootSounds = new List<string> { "magnetMine", "magnetMine", "magnetMine", "magnetMineCharged" };
		rateOfFire = 0.75f;
		index = 15;
		weaponBarBaseIndex = 15;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 15;
		killFeedIndex = 20 + (index - 9);
		weaknessIndex = 11;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			int yDir = 0;
			if (player.input.isHeld("down", player))
			{
				yDir = 1;
			}
			else if (player.input.isHeld("up", player))
			{
				yDir = -1;
			}
			MagnetMineProj magnetMineProj = new MagnetMineProj(this, pos, xDir, yDir, player, netProjId);
			player.magnetMines.Add(magnetMineProj);
			if (player.magnetMines.Count > 10)
			{
				player.magnetMines[0].destroySelf();
			}
		}
		else
		{
			new MagnetMineProjCharged(this, pos, xDir, player, netProjId);
		}
	}
}
