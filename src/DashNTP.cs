namespace MMXOnline;

public class DashNTP : NodeTransitionPhase
{
	public DashNTP(FindPlayer findPlayer)
		: base(findPlayer)
	{
	}

	public override void update()
	{
		base.update();
		player.press("dash");
	}

	public override bool exitCondition()
	{
		return true;
	}
}
