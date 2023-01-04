namespace MMXOnline;

public class NeonTClawState : MaverickState
{
	private bool isSecond;

	private bool shootPressed;

	public NeonTClawState(bool isSecond)
		: base(isSecond ? "slash2" : "slash", "")
	{
		this.isSecond = isSecond;
		exitOnAnimEnd = true;
		canEnterSelf = true;
		enterSound = "neontSlash";
	}

	public override void update()
	{
		base.update();
		shootPressed = shootPressed || base.input.isPressed("shoot", base.player);
		if (!isSecond && (shootPressed || base.isAI) && maverick.frameIndex > 2)
		{
			maverick.sprite.restart();
			maverick.changeState(new NeonTClawState(isSecond: true), ignoreCooldown: true);
		}
		else if (!isSecond && base.input.isHeld("shoot", base.player) && maverick.frameIndex > 2 && maverick.frameTime > 0.08f)
		{
			maverick.sprite.restart();
			maverick.changeState(new NeonTClawState(isSecond: false), ignoreCooldown: true);
		}
	}
}
