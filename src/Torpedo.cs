using System.Collections.Generic;

namespace MMXOnline;

public class Torpedo : Weapon
{
	public Torpedo()
	{
		index = 1;
		killFeedIndex = 1;
		weaponBarBaseIndex = 1;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 1;
		weaknessIndex = 3;
		shootSounds = new List<string> { "torpedo", "torpedo", "torpedo", "buster3" };
		rateOfFire = 0.625f;
		maxAmmo = 22;
		ammo = maxAmmo;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 5;
		}
		return 1;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			new TorpedoProj(this, pos, xDir, player, 0, netProjId);
			return;
		}
		player.setNextActorNetId(netProjId);
		new TorpedoProj(this, pos.addxy(0f, 2f), xDir, player, 1, player.getNextActorNetId(allowNonMainPlayer: true), 30f);
		new TorpedoProj(this, pos.addxy(0f, 1f), xDir, player, 1, player.getNextActorNetId(allowNonMainPlayer: true), 15f);
		new TorpedoProj(this, pos.addxy(0f, 0f), xDir, player, 1, player.getNextActorNetId(allowNonMainPlayer: true), 0f);
		new TorpedoProj(this, pos.addxy(0f, -1f), xDir, player, 1, player.getNextActorNetId(allowNonMainPlayer: true), -15f);
		new TorpedoProj(this, pos.addxy(0f, -2f), xDir, player, 1, player.getNextActorNetId(allowNonMainPlayer: true), -30f);
	}


    public override float getAmmoUsage(int chargeLevel) {
        
		if (chargeLevel != 3) return 1.5f;
		else return 8;
    }
}
