namespace MMXOnline;

public class WhirlpoolGrabbed : GenericGrabbedState
{
	public static float maxGrabTime = 2;

	public WhirlpoolGrabbed(LaunchOctopus grabber)
		: base(grabber, maxGrabTime, "_drain")
	{
	}
}
