namespace MMXOnline;

public class RAGroundPoundStart : RideArmorState
{
	public RAGroundPoundStart(string transitionSprite = "")
		: base("frog_groundpound_start")
	{
	}

	public override void update()
	{
		base.update();
		rideArmor.incPos(new Point(0f, -200f * Global.spf));
		if (rideArmor.isAnimOver())
		{
			rideArmor.changeState(new RAGroundPound());
		}
	}

	public override void onEnter(RideArmorState oldState)
	{
		base.onEnter(oldState);
		rideArmor.vel = default(Point);
		rideArmor.useGravity = false;
	}

	public override void onExit(RideArmorState newState)
	{
		base.onExit(newState);
		rideArmor.useGravity = true;
	}
}
