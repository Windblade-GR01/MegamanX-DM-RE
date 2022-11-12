namespace MMXOnline;

public class SigmaUpDownSlashState : CharState
{
	private bool isUp;

	public SigmaUpDownSlashState(bool isUp)
		: base(isUp ? "upslash" : "downslash", "", "", "")
	{
		this.isUp = isUp;
		enterSound = "sigma2slash";
	}

	public override void update()
	{
		base.update();
		Point moveAmount = new Point(0f, (!isUp) ? 1 : (-1));
		float maxStateTime = (isUp ? 0.35f : 0.5f);
		if (stateTime > maxStateTime || Global.level.checkCollisionActor(character, moveAmount.x, moveAmount.y, moveAmount) != null)
		{
			character.changeState(character.grounded ? ((CharState)new SigmaCooldownState("downslash_land")) : ((CharState)new Fall()), forceChange: true);
		}
		else
		{
			character.move(moveAmount.times(300f));
		}
	}

	public override bool canEnter(Character character)
	{
		if (!base.canEnter(character))
		{
			return false;
		}
		if (isUp && character.dashedInAir > 0)
		{
			return false;
		}
		return true;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		character.stopMoving();
		if (isUp)
		{
			character.unstickFromGround();
			character.dashedInAir++;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
	}
}
