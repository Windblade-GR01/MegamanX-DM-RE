namespace MMXOnline;

public class RAGroundPound : RideArmorState
{
	public RAGroundPound(string transitionSprite = "")
		: base("frog_groundpound")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player != null && rideArmor.grounded)
		{
			rideArmor.changeState(new RAGroundPoundLand(), forceChange: true);
		}
	}

	public override void onEnter(RideArmorState oldState)
	{
		base.onEnter(oldState);
		rideArmor.vel = new Point(0f, 400f);
	}
}
