namespace MMXOnline;

public class BoomerKDeadLiftState : MaverickState
{
	private Actor grabbedChar;

	private float timeWaiting;

	private bool grabbedOnce;

	public BoomerKDeadLiftState()
		: base("deadlift")
	{
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
	}

	public override void update()
	{
		base.update();
		if (!grabbedOnce && grabbedChar != null &&
			getGrabVictim(grabbedChar) == null &&
			maverick.frameIndex > 1 && timeWaiting < 0.5f
		) {
			maverick.frameSpeed = 0f;
			timeWaiting += Global.spf;
		}
		else
		{
			maverick.frameSpeed = 1f;
		}
		if (getGrabVictim(grabbedChar) != null) {
			grabbedOnce = true;
			if (maverick is BoomerKuwanger kuwanger) {
				kuwanger.aiAproachCooldown = 4;
			}
		}
		if (maverick.isAnimOver())
		{
			maverick.changeState(new MIdle());
		}
	}

	public override void onExit(MaverickState newState) {
		base.onExit(newState);
		if (grabbedOnce) {
			MaverickStateCooldown mvrkCooldown = maverick.stateCooldowns[typeof(BoomerKDeadLiftState)];
			if (mvrkCooldown != null) {
				mvrkCooldown.cooldown = mvrkCooldown.maxCooldown;
			}
		}
	}
	public override bool trySetGrabVictim(Actor grabbed)
	{
		if (grabbedChar == null)
		{
			grabbedChar = grabbed;
			return true;
		}
		return false;
	}
}
