using System.Collections.Generic;

namespace MMXOnline;

public class ShotgunIce : Weapon
{
	public ShotgunIce()
	{
		index = 8;
		killFeedIndex = 8;
		weaponBarBaseIndex = 8;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 8;
		weaknessIndex = 4;
		shootSounds = new List<string> { "shotgunIce", "shotgunIce", "shotgunIce", "icyWind" };
		rateOfFire = 0.5f;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			new ShotgunIceProj(this, pos, xDir, player, 0, netProjId);
			return;
		}
		pos = pos.addxy(xDir * 25, 0f);
		pos.y = player.character.pos.y;
		player.character.shotgunIceChargeTime = 1.5f;
		new ShotgunIceProjSled(this, pos, xDir, player, netProjId);
	}
}
