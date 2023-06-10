namespace MMXOnline;

public class CrushCGrabbed : GenericGrabbedState
{
	public static float maxGrabTime = 1;

	public CrushCGrabbed(CrushCrawfish grabber, int projId)
		: base(grabber, maxGrabTime, "grab_attack", projId, reverseZIndex: false, freeOnHitWall: true, lerp: true, null, 1f)
	{
	}
}
