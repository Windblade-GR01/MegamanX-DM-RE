namespace MMXOnline;

public class FStagGrabState : MaverickState
{
	private float xVel = 400f;

	public Character victim;

	private float endLagTime;

	private float waitTime;

	public FStagGrabState(bool fromDash)
		: base("dash_grab", "")
	{
		if (!fromDash)
		{
			xVel = 0f;
		}
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		xVel = Helpers.lerp(xVel, 0f, Global.spf * 2f);
		maverick.move(new Point((float)maverick.xDir * xVel, 0f));
		maverick.turnToInput(base.input, base.player);
		if (victim == null && maverick.frameIndex >= 6)
		{
			maverick.changeToIdleOrFall();
		}
		else
		{
			if (!maverick.isAnimOver())
			{
				return;
			}
			if (victim != null)
			{
				endLagTime += Global.spf;
				if (endLagTime > 0.25f)
				{
					maverick.changeState(new FStagUppercutState(victim));
				}
			}
			else
			{
				maverick.changeToIdleOrFall();
			}
		}
	}

	public override bool trySetGrabVictim(Character grabbed)
	{
		if (victim == null)
		{
			victim = grabbed;
			return true;
		}
		return false;
	}
}
