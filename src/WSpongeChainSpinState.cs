namespace MMXOnline;

public class WSpongeChainSpinState : MaverickState
{
	private WSpongeChainSpinProj proj;

	public WSpongeChainSpinState()
		: base("vine_spin", "")
	{
	}

	public override void update()
	{
		base.update();
		airMove();
		maverick.stopOnCeilingHit();

		maverick.turnToInput(base.input, base.player);
		proj.changePos(maverick.getFirstPOIOrDefault());
		if (base.isAI && maverick.commandMode != (int)MaverickModeId.Striker)
		{
			if (stateTime > 1f)
			{
				maverick.changeState(new WSpongeSideChainState(stateTime));
			}
		}
		else if (!base.input.isHeld("shoot", base.player))
		{
			maverick.changeState(new WSpongeSideChainState(stateTime));
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		proj = new WSpongeChainSpinProj(maverick.weapon, maverick.getFirstPOIOrDefault(), maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		proj.destroySelf();
	}
}
