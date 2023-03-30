namespace MMXOnline;

public class WSpongeUpChainStartState : MaverickState
{
	private WSpongeUpChainProj proj;

	public WSpongeUpChainStartState()
		: base("vine_up_start", "")
	{
	}

	public override void update()
	{
		base.update();
		if (proj == null && maverick.getFirstPOI().HasValue)
		{
			proj = new WSpongeUpChainProj((maverick as WireSponge).chainWeapon, maverick.getFirstPOIOrDefault(), maverick.xDir, maverick, 1f, base.player, base.player.getNextActorNetId(), rpc: true);
			maverick.playSound("wspongeChain", forcePlay: false, sendRpc: true);
		}
		if (proj != null)
		{
			if (proj.latched)
			{
				maverick.changeState(new WSpongeUpChainLatchState(proj));
				return;
			}
			proj.incPos(maverick.deltaPos);
			if (!proj.reversed && base.input.isPressed("shoot", base.player))
			{
				proj.reverse();
			}
			if (proj.destroyed)
			{
				maverick.changeToIdleOrFall();
				return;
			}
		}
		if (stateTime > 1.5f)
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		if (!(newState is WSpongeUpChainLatchState))
		{
			proj?.destroySelf();
		}
	}
}
