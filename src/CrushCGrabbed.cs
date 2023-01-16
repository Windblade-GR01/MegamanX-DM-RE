namespace MMXOnline;

public class CrushCGrabbed : GenericGrabbedState
{
	public const float maxGrabTime = 4f;

	public CrushCGrabbed(CrushCrawfish grabber)
		: base(grabber, 4f, "grab_attack", reverseZIndex: false, freeOnHitWall: true, lerp: true, null, 1f)
	{
	}
}
