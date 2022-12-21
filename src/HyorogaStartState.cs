namespace MMXOnline;

public class HyorogaStartState : CharState
{
	public HyorogaStartState()
		: base("hyoroga_rise")
	{
	}

	public override void update()
	{
		base.update();
		if (character.sprite.name == "zero_hyoroga_rise")
		{
			if (character.deltaPos.isCloseToZero())
			{
				character.changeSprite("zero_hyoroga_start", resetFrame: true);
				//character.gravityModifier = -1f;
				character.useGravity = true;
			}
		}
		else if (character.sprite.name == "zero_hyoroga_start" && character.isAnimOver())
		{
			character.yDir *= -1;
			character.reversedGravity = !character.reversedGravity;
			character.changeState(new Idle(), forceChange: true);
			//character.changeState(new HyorogaState(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.vel = new Point(0f, 0f);
		character.gravityModifier *= -1f;
		character.dashedInAir = 0;
		character.quakeBlazerBounces = 0;
	}

	public override void onExit(CharState newState)
	{
		if (character.reversedGravity) {
			character.yScale = 1;
			character.gravityModifier = -1f;
			character.yDir = -1;
		} else {
			character.yScale = 1;
			character.gravityModifier = 1f;
			character.yDir = 1;
		}
		character.useGravity = true;
		base.onExit(newState);
	}
}
