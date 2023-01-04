namespace MMXOnline;

public class BBuffaloDragged : GenericGrabbedState
{
	public const float maxGrabTime = 4f;

	public BBuffaloDragged(BlizzardBuffalo grabber)
		: base(grabber, 4f, "_dash", reverseZIndex: true, freeOnHitWall: false, lerp: true, "_dash_grab")
	{
	}
}
