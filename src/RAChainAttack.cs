namespace MMXOnline;

public class RAChainAttack : RideArmorState
{
	private float frame5Time;

	private MechChainProj mcp;

	private int once;

	public RAChainAttack()
		: base("ridearmor_chain", "", "")
	{
	}

	public Point chainOrigin()
	{
		return rideArmor.pos.addxy(47 * rideArmor.xDir, -25f);
	}

	public override void update()
	{
		base.update();
		if (!rideArmor.ownedByLocalPlayer)
		{
			return;
		}
		if (base.player == null)
		{
			rideArmor.changeState(new RAIdle(), forceChange: true);
			return;
		}
		if (base.player.input.isPressed("shoot", base.player) && rideArmor.frameIndex >= 8 && rideArmor.frameIndex == 8)
		{
			frame5Time = 1f;
		}
		if (rideArmor.frameIndex == 1 && once == 0)
		{
			once = 1;
			mcp = new MechChainProj(new MechChainWeapon(base.player), chainOrigin(), rideArmor.xDir, rideArmor.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (rideArmor.frameIndex == 14 && once == 1)
		{
			once = 2;
			mcp?.destroySelf();
			mcp = null;
		}
		if (mcp != null)
		{
			float xOff = (rideArmor.frameIndex - 2) * 8;
			if (rideArmor.frameIndex > 8)
			{
				xOff = (14 - rideArmor.frameIndex) * 8;
			}
			mcp.changePos(chainOrigin().addxy(xOff * (float)rideArmor.xDir, 0f));
		}
		if (rideArmor.frameIndex == 8)
		{
			if (frame5Time < 0.5f)
			{
				rideArmor.frameTime = 0f;
			}
			frame5Time += Global.spf;
		}
		if (rideArmor.isAnimOver())
		{
			rideArmor.changeState(new RAIdle(), forceChange: true);
		}
	}

	public override void onExit(RideArmorState newState)
	{
		base.onExit(newState);
		mcp?.destroySelf();
	}
}
