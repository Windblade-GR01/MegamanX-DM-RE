namespace MMXOnline;

public class MagnaCDrainGrabbed : GenericGrabbedState
{
	public static float maxGrabTime = 2f;

	public MagnaCDrainGrabbed(MagnaCentipede grabber)
		: base(grabber, maxGrabTime, "_drain")
	{
		base.grabber = grabber;
		grabTime = maxGrabTime;
	}
}
