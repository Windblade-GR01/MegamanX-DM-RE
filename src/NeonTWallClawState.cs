namespace MMXOnline;

public class NeonTWallClawState : MaverickState
{
	private MaverickState prevState;

	public NeonTWallClawState(MaverickState prevState)
		: base("wall_slash", "")
	{
		useGravity = false;
		this.prevState = prevState;
		enterSound = "neontSlash";
	}

	public override void update()
	{
		base.update();
		if (maverick.isAnimOver())
		{
			maverick.changeState(prevState, ignoreCooldown: true);
		}
	}
}
