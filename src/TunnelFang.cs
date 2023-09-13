using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class TunnelFang : Weapon
{
	public TunnelFang()
	{
		shootSounds = new List<string> { "buster", "buster", "buster", "tunnelFang" };
		rateOfFire = 1f;
		index = 24;
		weaponBarBaseIndex = 24;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 24;
		killFeedIndex = 47;
		weaknessIndex = 17;
		maxAmmo = 28;
		ammo = maxAmmo;
		allowSmallBar = false;
		forceDefaultXShot = true;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel != 3) {
			if (timeSinceLastShoot.HasValue && timeSinceLastShoot < rateOfFire) {
				return 1f;
			}
			return 2f;
		}
		return 7;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			if (player.character.ownedByLocalPlayer)
			{
				if (timeSinceLastShoot.HasValue && timeSinceLastShoot < rateOfFire)
				{
					new TunnelFangProj(this, pos, xDir, 1, player, netProjId, rpc: true);
					new TunnelFangProj(this, pos, xDir, 2, player, player.getNextActorNetId(), rpc: true);
					timeSinceLastShoot = null;
				}
				else
				{
					new TunnelFangProj(this, pos, xDir, 0, player, netProjId, rpc: true);
					timeSinceLastShoot = 0f;
					shootTime = 0.5f;
				}
			}
		}
		else
		{
			TunnelFangProjCharged ct = new TunnelFangProjCharged(this, pos, xDir, player, netProjId);
			if (player.character.ownedByLocalPlayer)
			{
				player.character.chargedTunnelFang = ct;
			}
			if (player.hasPlasma()) {
				ct.releasePlasma = true;
			}
		}
	}
}
