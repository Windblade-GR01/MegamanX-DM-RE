namespace MMXOnline;

public class FStagDashChargeState : MaverickState
{
	private FStagDashChargeProj proj;

	public FStagDashChargeState()
		: base("angry", "")
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		airMove();
		if (base.player == null)
		{
			return;
		}
		proj.incPos(maverick.deltaPos);
		maverick.turnToInput(base.input, base.player);
		if (base.isAI)
		{
			if (stateTime > 0.4f)
			{
				maverick.changeState(new FStagDashState(stateTime));
			}
		}
		else if ((!base.input.isHeld("dash", base.player) && stateTime > 0.2f) || stateTime > 0.6f)
		{
			maverick.changeState(new FStagDashState(stateTime));
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMovingWeak();
		proj = new FStagDashChargeProj(maverick.weapon, maverick.getFirstPOIOrDefault("fire_body"), maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		proj.destroySelf();
	}
}
