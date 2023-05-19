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
	}

	public override void update()
	{
		base.update();
		frame++;
		if (frame > 0 && frame <= 1 && base.player.isStriker()) {
			if (player.input.isHeld("up", player)) {
				maverick.startMoveControl = "U";
			}
			else if (player.input.isHeld("down", player)) { 
				maverick.startMoveControl = "D";
			}
			else if (player.input.isHeld("left", player) || player.input.isHeld("right", player)) {
				maverick.startMoveControl = "LR";
			} else {
				maverick.startMoveControl = "S";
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
