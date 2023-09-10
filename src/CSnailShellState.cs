namespace MMXOnline;

public class CSnailShellState : MaverickState
{
	private float jumpDist;

	private float maxJumpDist = 112f;

	private float exhaustTime;

	private bool isFirstTime;

	private bool isRising;

	private int aiChoice;

	public CSnailShellState(bool isFirstTime, int aiAttack = 0) : base("shell", isFirstTime ? "shell_enter" : "") {
		this.isFirstTime = isFirstTime;
		triggerAiCooldown = false;
		aiChoice = aiAttack;
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (base.player == null || inTransition())
		{
			return;
		}
		maverick.useGravity = true;
		maverick.turnToInput(base.input, base.player);
		if (aiChoice == 1 || base.input.isPressed("special1", base.player))
		{
			maverick.changeState(new CSnailShellSpinSlowState());
			return;
		}
		if ((aiChoice == 2 || base.input.isHeld("shoot", base.player)) && maverick.ammo >= 1) {
			maverick.changeState(new CSnailShellSpinDashState());
			return;
		}
		if (base.input.isPressed("jump", base.player))
		{
			if (maverick.grounded && !isRising)
			{
				isRising = true;
			}
			else if (!maverick.grounded && isRising)
			{
				isRising = false;
			}
		}
		if (isRising && jumpDist < maxJumpDist)
		{
			maverick.stopMoving();
			maverick.useGravity = false;
			maverick.grounded = false;
			float riseSpeed = 150f;
			if (!maverick.tryMove(new Point(0f, 0f - riseSpeed), out var _))
			{
				jumpDist = maxJumpDist;
			}
			jumpDist += riseSpeed * Global.spf;
			Helpers.decrementTime(ref exhaustTime);
			if (exhaustTime == 0f)
			{
				exhaustTime = 0.15f;
				Anim anim = new Anim(maverick.pos, "csnail_shell_flame", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				maverick.playSound("csnailFlame", forcePlay: false, sendRpc: true);
				anim.setzIndex(maverick.zIndex - 1);
			}
		}
		if (maverick.grounded)
		{
			jumpDist = 0f;
			isRising = false;
		}
		if (base.isAI)
		{
			if (stateTime > 2f)
			{
				maverick.changeToIdleOrFall("shell_end");
			}
		}
		else if (base.input.isPressed("dash", base.player))
		{
			maverick.changeToIdleOrFall("shell_end");
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		(maverick as CrystalSnail).isShieldGuard = true;
		if (!isFirstTime)
		{
			jumpDist = maxJumpDist;
		}
		if (maverick.commandMode == (int)MaverickModeId.Summoner ||
			maverick.commandMode == (int)MaverickModeId.Striker
		) {
			int num = Helpers.randomRange(0, 1);
			if (num == 0)
			{
				aiChoice = 1;
			}
			if (num == 1 || num == 0 && (maverick as CrystalSnail)?.chargedCrystalHunter != null)
			{
				aiChoice = 2;
			}
		}
	}

	public override void onExit(MaverickState newState) {
		(maverick as CrystalSnail).isShieldGuard = false;
		base.onExit(newState);
		maverick.useGravity = true;
	}
}
