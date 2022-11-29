namespace MMXOnline;

public class Taunt : CharState
{
	private float tauntTime = 1f;

	public Taunt()
		: base("win")
	{
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (base.player.charNum == 0)
		{
			tauntTime = 0.75f;
		}
		if (base.player.charNum == 1)
		{
			tauntTime = 0.7f;
		}
		if (base.player.charNum == 3)
		{
			tauntTime = 0.75f;
		}

		if (player.isSigma && Global.level.isHyperDM() && player.hyperSigmaManager != null) {
			player.hyperSigmaManager.SummonMaverick();
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		if (base.player.charNum == 2)
		{
			if (character.isAnimOver())
			{
				character.changeState(new Idle());
			}
		}
		else if (stateTime >= tauntTime)
		{
			character.changeState(new Idle());
		}
	}
}
