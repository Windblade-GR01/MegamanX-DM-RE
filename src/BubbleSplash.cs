using System.Collections.Generic;

namespace MMXOnline;

public class BubbleSplash : Weapon
{
	public float hyperChargeDelay;

	public BubbleSplash()
	{
		shootSounds = new List<string> { "bubbleSplash", "bubbleSplash", "bubbleSplash", "bubbleSplashCharged" };
		rateOfFire = 0.075f;
		isStream = true;
		index = 10;
		weaponBarBaseIndex = 10;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 10;
		killFeedIndex = 21;
		weaknessIndex = 12;
		maxStreams = 7;
		streamCooldown = 1f;
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (chargeLevel == 3)
		{
			return base.getAmmoUsage(chargeLevel);
		}
		return Global.spf * 10f;
	}

	public override bool canShoot(int chargeLevel, Player player)
	{
		if (base.canShoot(chargeLevel, player))
		{
			return hyperChargeDelay == 0f;
		}
		return false;
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref hyperChargeDelay);
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (chargeLevel != 3f)
		{
			new BubbleSplashProj(this, pos, xDir, player, netProjId);
		}
		else if (chargeLevel == 3f)
		{
			player.setNextActorNetId(netProjId);
			player.character.popAllBubbles();
			player.character.chargedBubbles.Add(new BubbleSplashProjCharged(this, pos, xDir, player, 0f, player.getNextActorNetId(allowNonMainPlayer: true)));
			player.character.chargedBubbles.Add(new BubbleSplashProjCharged(this, pos, xDir, player, 0.2f, player.getNextActorNetId(allowNonMainPlayer: true)));
			player.character.chargedBubbles.Add(new BubbleSplashProjCharged(this, pos, xDir, player, 0.4f, player.getNextActorNetId(allowNonMainPlayer: true)));
			player.character.chargedBubbles.Add(new BubbleSplashProjCharged(this, pos, xDir, player, 0.6f, player.getNextActorNetId(allowNonMainPlayer: true)));
			player.character.chargedBubbles.Add(new BubbleSplashProjCharged(this, pos, xDir, player, 0.8f, player.getNextActorNetId(allowNonMainPlayer: true)));
			player.character.chargedBubbles.Add(new BubbleSplashProjCharged(this, pos, xDir, player, 1f, player.getNextActorNetId(allowNonMainPlayer: true)));
		}
	}
}
