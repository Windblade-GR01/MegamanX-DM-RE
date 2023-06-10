namespace MMXOnline;

public class BeetleGrabbedState : GenericGrabbedState
{
	public Character grabbedChar;

	public bool launched;

	private float launchTime;

	public BeetleGrabbedState(GravityBeetle grabber, int projId)
		: base(grabber, 1f, "", projId)
	{
		customUpdate = true;
	}

	public override void update()
	{
		base.update();
		if (launched)
		{
			launchTime += Global.spf;
			if (launchTime > 0.33f)
			{
				character.changeToIdleOrFall();
			}
			else if (character.stopCeiling())
			{
				(grabber as GravityBeetle).meleeWeapon.applyDamage(character, weakness: false, grabber, 374);
			}
			return;
		}
		Sprite obj = grabber.sprite;
		if (obj != null && obj.name.EndsWith("_dash_lift"))
		{
			if (grabber.frameIndex < 2)
			{
				trySnapToGrabPoint(lerp: true);
			}
			else if (!launched)
			{
				launched = true;
				character.unstickFromGround();
				character.vel.y = -600f;
			}
		}
		else
		{
			notGrabbedTime += Global.spf;
		}
		if (notGrabbedTime > 0.5f)
		{
			character.changeToIdleOrFall();
		}
	}
}
