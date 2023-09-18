namespace MMXOnline;

public class DodgeRoll : CharState
{
	public float dashTime;

	public int initialDashDir;

	public DodgeRoll()
		: base("roll", "", "")
	{
	}

	public override void onEnter(CharState oldState)
	{
		character.subTankCooldown = Character.subTankCooldownMax;
		base.onEnter(oldState);
		character.isDashing = true;
		initialDashDir = character.xDir;
		if (base.player.input.isHeld("left", base.player)) {
			initialDashDir = -1;
		} else if (base.player.input.isHeld("right", base.player)) {
			initialDashDir = 1;
		}
		character.specialState = (int)SpecialStateIds.AxlRoll;
		if (character.burnEffectTime > 0) {
			character.burnEffectTime -= 2;
			if (character.burnEffectTime < 0) { character.burnEffectTime = 0; }
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.dodgeRollCooldown = 2f;
		character.specialState = (int)SpecialStateIds.None;
	}

	public override void update()
	{
		base.update();
		groundCode();
		if (character.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
		else if (character.frameIndex < 4)
		{
			dashTime += Global.spf;
			Point move = new Point(0f, 0f);
			move.x = 150f * (float)initialDashDir;
			character.move(move);
			if ((double)stateTime > 0.1)
			{
				stateTime = 0f;
			}
		}
	}
}
