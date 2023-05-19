namespace MMXOnline;

public class HyorogaStartState : CharState
{
	public HyorogaStartState()
		: base("double_jump")
	{
	}

	public override void update()
	{
		base.update();
		if (character.sprite.name == "zero_double_jump")
		{
			if (character.grounded && stateTime > Global.spf)
			{
				if (character.reversedGravity) { character.yDir = 1; }
				else { character.yDir = -1; }
				character.changeSprite("zero_hyoroga_start", resetFrame: true);
				character.sprite.frameIndex = 1;
				character.useGravity = true;
				return;
			}

			if (base.player.input.isHeld("left", base.player)) {
				character.xDir = -1;
				character.move(new Point(-character.getRunSpeed() * 1.5f, 0f));
			} else if (base.player.input.isHeld("right", base.player)) {
				character.xDir = 1;
				character.move(new Point(character.getRunSpeed() * 1.5f, 0f));
			}
		}
		else if (character.sprite.name == "zero_hyoroga_start" && character.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (character.reversedGravity) {
			character.reversedGravity = false;
			character.gravityModifier = 1f;
		} else {
			character.reversedGravity = true;
			character.gravityModifier = -1f;
		}
		character.yScale = 1;
		character.yDir = 1;
		character.vel = new Point(0f, 15 * character.gravityModifier);
		character.dashedInAir = 0;
		character.quakeBlazerBounces = 0;
		character.specialState = (int)SpecialStateIds.ZeroGravityRoll;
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
		character.specialState = (int)SpecialStateIds.None;
	}
}
