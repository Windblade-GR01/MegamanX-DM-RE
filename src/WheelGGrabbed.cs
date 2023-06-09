namespace MMXOnline;

public class WheelGGrabbed : GenericGrabbedState
{
	public Character grabbedChar;

	public float timeNotGrabbed;

	private string lastGrabberSpriteName;

	public static float maxGrabTime = 4f;

	public WheelGGrabbed(WheelGator grabber, int projId)
		: base(grabber, maxGrabTime, "grabbed", projId)
	{
	}

	public override void update()
	{
		string grabberSpriteName = grabber.sprite?.name ?? "";
		if (grabberSpriteName.EndsWith("_grab_start"))
		{
			if (lastGrabberSpriteName != grabberSpriteName)
			{
				if (!trySnapToGrabPoint(lerp: true))
				{
					character.changeToIdleOrFall();
					return;
				}
			}
			else
			{
				character.incPos(grabber.deltaPos);
			}
		}
		else
		{
			timeNotGrabbed += Global.spf;
			if (timeNotGrabbed > 0.1f)
			{
				character.changeToIdleOrFall();
				return;
			}
		}
		lastGrabberSpriteName = grabberSpriteName;
		grabTime -= base.player.mashValue();
		if (grabTime <= 0f)
		{
			character.changeToIdleOrFall();
		}
	}
}
