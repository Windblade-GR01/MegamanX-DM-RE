namespace MMXOnline;

public class CallDownMaverick : CharState
{
	private Maverick maverick;

	private bool isNew;

	private bool isRecall;

	private int frame;

	public CallDownMaverick(Maverick maverick, bool isNew, bool isRecall, string transitionSprite = "")
		: base("summon_maverick", "", "", transitionSprite)
	{
		this.maverick = maverick;
		this.isNew = isNew;
		this.isRecall = isRecall;
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		frame++;
		if (frame > 0 && frame < 10 && (base.player.isStriker() || base.player.isSummoner()))
		{
			if (base.player.input.isPressed("shoot", base.player) && maverick.startMoveControl == "special1")
			{
				maverick.startMoveControl = "dash";
			}
			else if (base.player.input.isPressed("special1", base.player) && maverick.startMoveControl == "shoot")
			{
				maverick.startMoveControl = "dash";
			}
		}
		if (character.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (!isNew)
		{
			if (!(maverick.state is MExit))
			{
				maverick.changeState(new MExit(character.pos, isRecall));
			}
			else
			{
				maverick.changeState(new MEnter(character.pos));
			}
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
