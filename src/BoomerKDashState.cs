namespace MMXOnline;

public class BoomerKDashState : MaverickState
{
	public float dashTime;

	public string initialDashButton;

	public BoomerKDashState(string initialDashButton)
		: base("dash")
	{
		this.initialDashButton = initialDashButton;
		canActGround = true;
		usesDefaultLand = true;
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (maverick is BoomerKuwanger bk && bk.dashSoundCooldown == 0f)
		{
			maverick.playSound("boomerkDash", forcePlay: false, sendRpc: true);
			bk.dashSoundCooldown = 0.25f;
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		groundCode();
		dashTime += Global.spf;
		float modifier = 1f;
		if (!base.input.isHeld(initialDashButton, base.player))
		{
			maverick.changeState(new MIdle());
			return;
		}
		Point move = new Point(0f, 0f);
		move.x = (float)(300 * maverick.xDir) * modifier;
		maverick.move(move);
	}
}
