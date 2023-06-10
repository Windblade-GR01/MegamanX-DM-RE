namespace MMXOnline;

public class DeadLiftGrabbed : GenericGrabbedState
{
	public Character grabbedChar;

	public bool launched;

	private float launchTime;

	public DeadLiftGrabbed(BoomerKuwanger grabber, int projId)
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
				new BoomerKDeadLiftWeapon((grabber as Maverick).player).applyDamage(
					character, weakness: false,
					character, (int)ProjIds.BoomerKDeadLift
				);
			}
			return;
		}
		Sprite obj = grabber.sprite;
		if (!once) {
			new BoomerKDeadLiftWeapon2((grabber as Maverick)?.player).applyDamage(
				character, false,
				character, (int)ProjIds.BoomerKDeadLift
			);
			once = true;
		}
		if (obj != null && obj.name.EndsWith("_deadlift"))
		{
			if (grabber.frameIndex < 4)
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
