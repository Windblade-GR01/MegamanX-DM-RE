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
		if (proj == null)
		{
			return;
		}
		if (!proj.latched)
		{
			proj.incPos(maverick.deltaPos);
			if (!proj.reversed && base.input.isPressed("shoot", base.player))
			{
				proj.reverse();
			}
			if (proj.destroyed)
			{
				maverick.changeToIdleOrFall();
			}
		}
		else
		{
			maverick.changeState(new WSpongeUpChainLatchState(proj));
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
