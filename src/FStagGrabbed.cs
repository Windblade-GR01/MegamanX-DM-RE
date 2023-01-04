namespace MMXOnline;

public class FStagGrabbed : GenericGrabbedState
{
	public Character grabbedChar;

	public float timeNotGrabbed;

	private string lastGrabberSpriteName;

	public const float maxGrabTime = 4f;

	public FStagGrabbed(FlameStag grabber)
		: base(grabber, 4f, "_dash_grab")
	{
	}

	public override void update()
	{
		string grabberSpriteName = grabber.sprite?.name ?? "";
		if (grabberSpriteName.EndsWith("_dash_grab"))
		{
			if (!trySnapToGrabPoint(lerp: true))
			{
				character.changeToIdleOrFall();
				return;
			}
		}
		else if (grabberSpriteName.EndsWith("_updash") || grabberSpriteName.EndsWith("_downdash"))
		{
			grabTime -= base.player.mashValue();
			if (grabTime <= 0f)
			{
				character.changeToIdleOrFall();
			}
			if (lastGrabberSpriteName != grabberSpriteName)
			{
				trySnapToGrabPoint(lerp: true);
			}
			else
			{
				character.incPos(grabber.deltaPos);
			}
		}
		else
		{
			timeNotGrabbed += Global.spf;
			if (timeNotGrabbed > 1f)
			{
				character.changeToIdleOrFall();
				return;
			}
		}
		lastGrabberSpriteName = grabberSpriteName;
	}
}
