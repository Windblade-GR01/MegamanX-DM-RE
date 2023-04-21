namespace MMXOnline;

public class CrushCGrabbed : GenericGrabbedState
{
	public static float maxGrabTime = 1;

	public CrushCGrabbed(CrushCrawfish grabber)
		: base(grabber, maxGrabTime, "grab_attack", reverseZIndex: false, freeOnHitWall: true, lerp: true, null, 1f)
	{
	}
}
