namespace MMXOnline;

public class MagnaCDrainGrabbed : GenericGrabbedState
{
	public static float maxGrabTime = 2f;

	public MagnaCDrainGrabbed(MagnaCentipede grabber, int projId)
		: base(grabber, maxGrabTime, "_drain", projId)
	{
		base.grabber = grabber;
		grabTime = maxGrabTime;
	}
}
