namespace MMXOnline;

public class VileMK2Grabbed : GenericGrabbedState
{
	public const float maxGrabTime = 4f;

	public VileMK2Grabbed(Character grabber)
		: base(grabber, 4f, "vilemk2_grab")
	{
	}
}
