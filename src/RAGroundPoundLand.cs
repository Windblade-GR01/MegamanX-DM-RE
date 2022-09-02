namespace MMXOnline;

public class RAGroundPoundLand : RideArmorState
{
	public RAGroundPoundLand(string transitionSprite = "")
		: base("frog_groundpound_land")
	{
	}

	public override void update()
	{
		base.update();
		if (rideArmor.isAnimOver())
		{
			rideArmor.changeState(new RAIdle(), forceChange: true);
		}
	}

	public override void onEnter(RideArmorState oldState)
	{
		base.onEnter(oldState);
		if (base.player != null)
		{
			rideArmor.playSound("crash", forcePlay: false, sendRpc: true);
			new MechFrogStompShockwave(new MechFrogStompWeapon(base.player), rideArmor.pos.addxy(6 * rideArmor.xDir, 0f), rideArmor.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			if (rideArmor.consecutiveJump < 2)
			{
				rideArmor.consecutiveJumpTimeout = 0.25f;
			}
			else
			{
				rideArmor.consecutiveJump = 0;
			}
		}
	}
}
