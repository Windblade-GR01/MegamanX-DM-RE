using System.Collections.Generic;

namespace MMXOnline;

public class SonicSlicer : Weapon
{
	public SonicSlicer()
	{
		shootSounds = new List<string> { "sonicSlicer", "sonicSlicer", "sonicSlicer", "sonicSlicerCharged" };
		rateOfFire = 1.15f;
		index = 13;
		weaponBarBaseIndex = 13;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 13;
		killFeedIndex = 24;
		weaknessIndex = 9;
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
			new SonicSlicerStart(this, pos, xDir, player, netProjId);
			return;
		}
		new Anim(pos, "sonicslicer_charge_start", xDir, null, destroyOnEnd: true);
		player.setNextActorNetId(netProjId);
		new SonicSlicerProjCharged(this, pos, 0, player, player.getNextActorNetId(allowNonMainPlayer: true));
		new SonicSlicerProjCharged(this, pos, 1, player, player.getNextActorNetId(allowNonMainPlayer: true));
		new SonicSlicerProjCharged(this, pos, 2, player, player.getNextActorNetId(allowNonMainPlayer: true));
		new SonicSlicerProjCharged(this, pos, 3, player, player.getNextActorNetId(allowNonMainPlayer: true));
		new SonicSlicerProjCharged(this, pos, 4, player, player.getNextActorNetId(allowNonMainPlayer: true));
	}
}
