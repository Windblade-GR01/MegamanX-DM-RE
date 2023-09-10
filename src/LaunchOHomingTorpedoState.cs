using System.Collections.Generic;

namespace MMXOnline;

public class LaunchOHomingTorpedoState : MaverickState
{
	public bool shootOnce;

	public LaunchOHomingTorpedoState()
		: base("ht", "")
	{
	}

	public override bool canEnter(Maverick maverick)
	{
		return base.canEnter(maverick);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMovingWeak();
	}

	public override void update()
	{
		base.update();
		airMove();
		if (base.player != null)
		{
			if (maverick.frameIndex == 3 && !shootOnce)
			{
				shootOnce = true;
				maverick.playSound("torpedo", forcePlay: false, sendRpc: true);
				List<Point> pois = maverick.currentFrame.POIs;
				LaunchOctopus lo = maverick as LaunchOctopus;
			if (maverick.ammo >= 4f)
			{
				new TorpedoProj(lo.homingTorpedoWeapon, lo.pos.add(pois[0]), 1, base.player, 3, base.player.getNextActorNetId(), 0f, rpc: true);
			}
			if (maverick.ammo >= 8f)
			{
				new TorpedoProj(lo.homingTorpedoWeapon, lo.pos.add(pois[1]), 1, base.player, 3, base.player.getNextActorNetId(), 0f, rpc: true);
			}
			if (maverick.ammo >= 12f)
			{
				new TorpedoProj(lo.homingTorpedoWeapon, lo.pos.add(pois[2]), 1, base.player, 3, base.player.getNextActorNetId(), 180f, rpc: true);
			}
			if (maverick.ammo >= 16f)
			{
				new TorpedoProj(lo.homingTorpedoWeapon, lo.pos.add(pois[3]), 1, base.player, 3, base.player.getNextActorNetId(), 180f, rpc: true);
			}
			maverick.ammo -= 12f;
			if (maverick.ammo < 0f)
			{
				maverick.ammo = 0f;
			}
			}
			if (maverick.isAnimOver())
			{
				maverick.changeState(new MIdle());
			}
		}
	}
}
