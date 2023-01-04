namespace MMXOnline;

public class NeonTAirClawState : MaverickState
{
	private bool wasPounce;

	private bool wasWallPounce;

	public NeonTAirClawState()
		: base("jump_slash", "")
	{
		exitOnAnimEnd = true;
		enterSound = "neontSlash";
	}

	public override void update()
	{
		base.update();
		airCode(!wasPounce);
		if (wasPounce)
		{
			maverick.move(new Point((float)maverick.xDir * (wasWallPounce ? 325f : 275f), 0f));
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (oldState is NeonTPounceState || (maverick as NeonTiger).isDashing)
		{
			wasPounce = true;
			wasWallPounce = (oldState as NeonTPounceState)?.isWallPounce ?? false;
		}
	}
}
