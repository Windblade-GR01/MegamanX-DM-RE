namespace MMXOnline;

public class BBuffaloDragged : GenericGrabbedState
{
	public static float maxGrabTime = 2;

	public BBuffaloDragged(BlizzardBuffalo grabber)
		: base(grabber, maxGrabTime, "_dash", reverseZIndex: true, freeOnHitWall: false, lerp: true, "_dash_grab")
	{
	}
}
