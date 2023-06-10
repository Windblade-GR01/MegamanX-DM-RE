namespace MMXOnline;

public class BBuffaloDragged : GenericGrabbedState
{
	public static float maxGrabTime = 2;

	public BBuffaloDragged(BlizzardBuffalo grabber, int projId)
		: base(grabber, maxGrabTime, "_dash", projId, reverseZIndex: true, freeOnHitWall: false, lerp: true, "_dash_grab")
	{
	}
}
