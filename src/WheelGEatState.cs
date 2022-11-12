namespace MMXOnline;

public class WheelGEatState : MaverickState
{
	private float soundTime;

	public WheelGEatState()
		: base("eat_loop", "")
	{
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref soundTime);
		if (soundTime == 0f)
		{
			maverick.playSound("wheelgBite", forcePlay: false, sendRpc: true);
			soundTime = 0.26f;
		}
		if (maverick.loopCount >= 4)
		{
			maverick.changeToIdleOrFall();
		}
	}
}
