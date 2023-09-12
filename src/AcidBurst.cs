using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class AcidBurst : Weapon
{
	public AcidBurst()
	{
		shootSounds = new List<string> { "acidBurst", "acidBurst", "acidBurst", "acidBurst" };
		rateOfFire = 0.5f;
		index = 17;
		weaponBarBaseIndex = 17;
		weaponBarIndex = 17;
		weaponSlotIndex = 17;
		killFeedIndex = 40;
		weaknessIndex = 23;
		maxAmmo = 16;
		ammo = maxAmmo;
		allowSmallBar = false;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 4;
		}
		return 1;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			new AcidBurstProj(this, pos, xDir, player, netProjId);
			int yDir = 0;
			if (player.input.isHeld("down", player))
			{
				yDir = 1;
				xDir = 0;
			}
			else if (player.input.isHeld("up", player))
			{
				yDir = -1;
				yDir = 0;
			}
		}
		/*if (chargeLevel != 3f)
		{
			new AcidBurstProj(this, pos, xDir, player, netProjId);
			return;
		}*/
		else
		{
			player.setNextActorNetId(netProjId);
			var proj = new AcidBurstProjCharged(
				this, pos, xDir, 0, player, player.getNextActorNetId(allowNonMainPlayer: true)
			);
			if (player.hasPlasma()) {
				proj.releasePlasma = true;
			}
			new AcidBurstProjCharged(this, pos, xDir, 1, player, player.getNextActorNetId(allowNonMainPlayer: true));
		}
	}
}
