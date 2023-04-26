namespace MMXOnline;

public class VileMK2Grabbed : GenericGrabbedState
{
	public static float maxGrabTime = 1.6f;

	public VileMK2Grabbed(Character grabber)
		: base(grabber, maxGrabTime, "grab")
	{
	}
}