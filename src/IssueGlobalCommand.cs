namespace MMXOnline;

public class IssueGlobalCommand : CharState
{
	public IssueGlobalCommand(string transitionSprite = ""

	) : base(
		"summon_maverick", "", "", transitionSprite)
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (character.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
