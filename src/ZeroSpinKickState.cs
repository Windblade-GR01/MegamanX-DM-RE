namespace MMXOnline;

public class ZeroSpinKickState : CharState
{
	public float dashTime;

	public float soundTime;

	public ZeroSpinKickState()
		: base("spinkick")
	{
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.isDashing = true;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.dashAttackCooldown = 0.5f;
	}

	public override void update()
	{
		base.update();
		groundCode();
		soundTime -= Global.spf;
		if (soundTime <= 0f)
		{
			soundTime = 0.15f;
			character.playSound("spinkick", forcePlay: false, sendRpc: true);
		}
		if ((base.player.input.isPressed("left", base.player) && character.xDir == 1) || (base.player.input.isPressed("right", base.player) && character.xDir == -1) || base.player.input.isPressed("dash", base.player))
		{
			changeToIdle();
			return;
		}
		dashTime += Global.spf;
		float modifier = 1f;
		if ((double)dashTime > 0.6 * (double)modifier)
		{
			changeToIdle();
			return;
		}
		Point move = new Point(0f, 0f);
		move.x = character.getRunSpeed() * character.getDashSpeed() * modifier * (float)character.xDir;
		character.move(move);
	}
}
