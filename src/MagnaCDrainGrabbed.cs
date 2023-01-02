namespace MMXOnline;

public class MagnaCDrainGrabbed : GenericGrabbedState
{
	public const float maxGrabTime = 4f;

	public MagnaCDrainGrabbed(MagnaCentipede grabber)
		: base(grabber, 4f, "_drain")
	{
		base.grabber = grabber;
		grabTime = 4f;
	}
}
