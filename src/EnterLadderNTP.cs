namespace MMXOnline;

public class EnterLadderNTP : NodeTransitionPhase
{
	private int yDir;

	public EnterLadderNTP(FindPlayer findPlayer, int yDir)
		: base(findPlayer)
	{
		this.yDir = yDir;
	}

	public override void update()
	{
		base.update();
		if (yDir == -1)
		{
			player.press("up");
			ai.doJump(1f);
		}
		else
		{
			player.press("down");
		}
	}

	public override bool exitCondition()
	{
		return character?.charState is LadderClimb;
	}
}
