using System.Collections.Generic;

namespace MMXOnline;

public class AcidBurst : Weapon
{
	public AcidBurst()
	{
		shootSounds = new List<string> { "acidBurstX3", "acidBurstX3", "acidBurstX3", "acidBurstX3" };
		rateOfFire = 0.5f;
		index = 17;
		weaponBarBaseIndex = 17;
		weaponBarIndex = 17;
		weaponSlotIndex = 17;
		killFeedIndex = 40;
		weaknessIndex = 23;
	}
    public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel < 3)
		{
			return 2f;
		}
		return base.getAmmoUsage(chargeLevel);
	}
	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			new AcidBurstProj(this, pos, xDir, player, netProjId);
			return;
		}
		player.setNextActorNetId(netProjId);
		new AcidBurstProjCharged(this, pos, xDir, 0, player, player.getNextActorNetId(allowNonMainPlayer: true));
		new AcidBurstProjCharged(this, pos, xDir, 1, player, player.getNextActorNetId(allowNonMainPlayer: true));
	}
}
