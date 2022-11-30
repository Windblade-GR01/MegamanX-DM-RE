using System.Collections.Generic;

namespace MMXOnline;

public class SpeedBurner : Weapon
{
	public SpeedBurner(Player player)
	{
		damager = new Damager(player, 1f, 26, 0.075f);
		shootSounds = new List<string> { "speedBurner", "speedBurner", "speedBurner", "speedBurnerCharged" };
		rateOfFire = 0.75f;
		index = 16;
		weaponBarBaseIndex = 16;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 16;
		killFeedIndex = 27;
		weaknessIndex = 10;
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
			if (!player.character.isUnderwater())
			{
				new SpeedBurnerProj(this, pos, xDir, player, netProjId);
				return;
			}
			player.setNextActorNetId(netProjId);
			new SpeedBurnerProjWater(this, pos, xDir, 0, player, player.getNextActorNetId(allowNonMainPlayer: true));
			new SpeedBurnerProjWater(this, pos, xDir, 1, player, player.getNextActorNetId(allowNonMainPlayer: true));
		}
		else if (player.character.ownedByLocalPlayer)
		{
			player.character.changeState(new SpeedBurnerCharState(), forceChange: true);
		}
	}
}
