namespace MMXOnline;

public class RAGrab : RideArmorState
{
	public RAGrab(string transitionSprite = "")
		: base("ridearmor_grab", "", "", transitionSprite)
	{
	}

	public override void update()
	{
		base.update();
		if (rideArmor.isAnimOver())
		{
			rideArmor.changeState(new RAIdle());
		}
	}
}
