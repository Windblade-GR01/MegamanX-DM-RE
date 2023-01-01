namespace MMXOnline;

public class Run : CharState
{
	public Run()
		: base("run", "run_shoot", "attack")
	{
		accuracy = 5;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void update()
	{
		base.update();
		Point move = new Point(0f, 0f);
		if (base.player.input.isHeld("left", base.player))
		{
			character.xDir = -1;
			if (base.player.character.canMove())
			{
				move.x = 0f - character.getRunSpeed();
			}
		}
		else if (base.player.input.isHeld("right", base.player))
		{
			character.xDir = 1;
			if (base.player.character.canMove())
			{
				move.x = character.getRunSpeed();
			}
		}
		if (move.magnitude > 0f)
		{
			character.move(move);
		}
		else
		{
			character.changeState(new Idle());
		}
		groundCode();
		string dashControl;
		if (!Options.main.disableDoubleDash
			&& base.player.input.checkDoubleTap("dash")
			&& character.canDash() && character.dodgeRollCooldown == 0f
			&& base.player.isAxl && base.player.canControl
			&& character.stealthAxlTime <= 0
		) {
			character.changeState(new DodgeRoll(), forceChange: true);
		}
		else if (base.player.dashPressed(out dashControl) && character.canDash())
		{
			character.changeState(new Dash(dashControl), forceChange: true);
		}
	}
}
