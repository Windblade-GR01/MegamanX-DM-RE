namespace MMXOnline;

public class WhirlpoolGrabbed : GenericGrabbedState
{
	public const float maxGrabTime = 4f;

	public WhirlpoolGrabbed(LaunchOctopus grabber)
		: base(grabber, 4f, "_drain")
	{
	}
}
