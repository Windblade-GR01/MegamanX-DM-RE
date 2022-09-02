namespace MMXOnline;

public class DropFromLadderNTP : NodeTransitionPhase
{
	public DropFromLadderNTP(FindPlayer findPlayer)
		: base(findPlayer)
	{
	}

	public override void update()
	{
		base.update();
		(character.charState as LadderClimb)?.dropFromLadder();
	}

	public override bool exitCondition()
	{
		return !(character.charState is LadderClimb);
	}
}
