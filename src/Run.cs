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
		float baseFrameSpeed = 1;
		if (player.isVile && character.isVileMK2) {
			if (character.player.isGrapplerVile()) {
				character.frameSpeed = 0.95f;
				baseFrameSpeed = 0.95f;
			} else {
				character.frameSpeed = 0.9f;
				baseFrameSpeed = 0.9f;
			}
		}
		if (player.isVile && character.shiningSparkStacks > 1) {
			character.frameSpeed = baseFrameSpeed + (character.shiningSparkStacks - 1) / 20f;
			if (character.frameSpeed > 3) {
				character.frameSpeed = 3;
			}
		}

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
	}
}
