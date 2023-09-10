namespace MMXOnline;

public class CSnailShellSpinSlowState : MaverickState
{
	private float spinDist;

	private float angleSpeed = 720f;

	private Anim shell;

	private int state;

	private float soundTime;

	private float ammoTime;

	public CSnailShellSpinSlowState() : base("shell", "") {
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref ammoTime);
		Helpers.decrementTime(ref soundTime);
		if (ammoTime <= 0f)
		{
			ammoTime = 0.1f;
			//maverick.deductAmmo(1);
		}
		if (soundTime == 0f)
		{
			maverick.playSound("csnailSlowSpin", forcePlay: false, sendRpc: true);
			soundTime = 0.22f;
		}
		shell.incPos(maverick.deltaPos);
		shell.xDir = maverick.xDir;
		if (state == 0)
		{
			shell.angle += angleSpeed * Global.spf;
			spinDist += angleSpeed * Global.spf;
			if (base.isAI)
			{
				if (spinDist > 360)
				{
					state = 1;
				}
			}
			else if (!base.input.isHeld("special1", base.player) || spinDist > 720)
			{
				state = 1;
			}
		}
		else if (state == 1)
		{
			shell.angle += angleSpeed * Global.spf;
			spinDist += angleSpeed * Global.spf;
			if (MathF.Abs(shell.angle.Value) < angleSpeed * Global.spf * 2f)
			{
				maverick.changeState(new CSnailTimeStopState(spinDist / 180f));
			}
		}
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		(maverick as CrystalSnail).isShieldGuard = true;
		maverick.useGravity = false;
		maverick.visible = false;
		maverick.stopMoving();
		shell = new Anim(maverick.getCenterPos().addxy(
			-4 * maverick.xDir, 6f), "csnail_shell_spin", maverick.xDir,
			base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true
		);
		shell.angle = 0f;
	}

	public override void onExit(MaverickState newState) {
		(maverick as CrystalSnail).isShieldGuard = false;
		base.onExit(newState);
		maverick.useGravity = true;
		maverick.visible = true;
		shell?.destroySelf();
	}
}
