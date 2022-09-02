using System.Collections.Generic;

namespace MMXOnline;

public class TriadThunder : Weapon
{
	public TriadThunder()
	{
		shootSounds = new List<string> { "triadThunder", "triadThunder", "triadThunder", "" };
		rateOfFire = 2.25f;
		index = 19;
		weaponBarBaseIndex = 19;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 19;
		killFeedIndex = 42;
		weaknessIndex = 24;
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
			player.setNextActorNetId(netProjId);
			TriadThunderProj triadThunderProj = new TriadThunderProj(this, pos, xDir, (!player.input.isHeld("down", player)) ? 1 : (-1), player, player.getNextActorNetId(allowNonMainPlayer: true));
			List<TriadThunderBall> balls = new List<TriadThunderBall>
			{
				new TriadThunderBall(this, pos, xDir, player, player.getNextActorNetId(allowNonMainPlayer: true)),
				new TriadThunderBall(this, pos, xDir, player, player.getNextActorNetId(allowNonMainPlayer: true)),
				new TriadThunderBall(this, pos, xDir, player, player.getNextActorNetId(allowNonMainPlayer: true))
			};
			triadThunderProj.balls = balls;
		}
		else if (player.character != null && player.character.ownedByLocalPlayer)
		{
			player.character.changeState(new TriadThunderChargedState(player.character.grounded), forceChange: true);
		}
	}
}
