namespace MMXOnline;

public class CSnailShellSpinDashState : MaverickState
{
	private float spinDist;

	private float angleSpeed = 360f;

	private float chargeDist;

	private float maxChargeDist = 150f;

	private Anim shell;

	private int state;

	private float exhaustTime;

	public CSnailShellSpinDashState() : base("shell", "") {
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		shell.incPos(maverick.deltaPos);
		shell.xDir = maverick.xDir;
		if (state == 0)
		{
			shell.angle += angleSpeed * Global.spf * (float)maverick.xDir;
			spinDist += angleSpeed * Global.spf;
			if ((!base.input.isHeld("shoot", base.player) && spinDist >= 90f) || stateTime > 2f)
			{
				if (MathF.Abs(spinDist - 90f) <= angleSpeed * Global.spf)
				{
					spinDist = 90f;
					shell.angle = 90 * maverick.xDir;
				}
				state = 1;
				maverick.changeSpriteFromName("shell_dash", resetFrame: true);
				maverick.deductAmmo(1);
			}
		}
		else if (state == 1)
		{
			Point chargeDir = Point.createFromAngle(shell.angle.Value - 90f);
			float chargeSpeed = 350f;
			Point chargeDirReversed = chargeDir.times(-1f);
			Point exhaustPos = shell.pos.addxy(chargeDirReversed.x * 16f, chargeDirReversed.y * 16f);
			Helpers.decrementTime(ref exhaustTime);
			if (exhaustTime == 0f)
			{
				exhaustTime = 0.1f;
				maverick.playSound("csnailFlame", forcePlay: false, sendRpc: true);
				new Anim(exhaustPos, "csnail_shell_flame", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true).setzIndex(maverick.zIndex - 1);
			}
			CollideData hit2;
			if (maverick.grounded)
			{
				maverick.move(chargeDir.times(chargeSpeed));
				CollideData hit = checkCollision(chargeDir.x, chargeDir.y);
				if (chargeDist > maxChargeDist || (hit != null && hit.isSideWallHit()) || (hit != null && hit.isCeilingHit()))
				{
					state = 2;
				}
				else
				{
					chargeDist += Global.spf * chargeSpeed;
				}
			}
			else if (chargeDist > maxChargeDist || !maverick.tryMove(chargeDir.times(chargeSpeed), out hit2))
			{
				state = 2;
			}
			else
			{
				chargeDist += Global.spf * chargeSpeed;
			}
		}
		else if (state == 2)
		{
			maverick.changeToIdleOrFall("shell_exit");
		}
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		(maverick as CrystalSnail).isShieldGuard = true;
		maverick.useGravity = false;
		maverick.visible = false;
		maverick.stopMoving();
		shell = new Anim(
			maverick.getCenterPos().addxy(-4 * maverick.xDir, 6f),
			"csnail_shell_spin", maverick.xDir, base.player.getNextActorNetId(),
			destroyOnEnd: false, sendRpc: true
		);
	}

	public override void onExit(MaverickState newState) {
		(maverick as CrystalSnail).isShieldGuard = false;
		base.onExit(newState);
		maverick.useGravity = true;
		maverick.visible = true;
		shell?.destroySelf();
	}
}
