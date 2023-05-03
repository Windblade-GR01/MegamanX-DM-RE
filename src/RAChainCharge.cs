namespace MMXOnline;

public class RAChainCharge : RideArmorState
{
	public RAChainCharge()
		: base("ridearmor_charge", "", "")
	{
	}

	public override void onEnter(RideArmorState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(RideArmorState newState)
	{
		base.onExit(newState);
		if (!(newState is RAChainChargeDash))
		{
			rideArmor.chainTotalSoundTime = 0f;
		}
	}

	public override void update()
	{
		base.update();
		if (!rideArmor.ownedByLocalPlayer)
		{
			return;
		}
		if (!base.player.input.isHeld("shoot", base.player))
		{
			rideArmor.changeState(new RAChainAttack(), forceChange: true);
			return;
		}
		if (base.player.input.isHeld("left", base.player))
		{
			rideArmor.xDir = -1;
		}
		else if (base.player.input.isHeld("right", base.player))
		{
			rideArmor.xDir = 1;
		}
		if (base.player.dashPressed(out var dashControl))
		{
			bool isHiding = (base.character.charState as InRideArmor)?.isHiding ?? false;
			rideArmor.changeState(new RAChainChargeDash(dashControl, isHiding), forceChange: true);
			return;
		}
		rideArmor.chainSoundTime += Global.spf;
		rideArmor.chainTotalSoundTime += Global.spf;
		if (rideArmor.chainSoundTime > 1f && rideArmor.chainTotalSoundTime < 4f)
		{
			rideArmor.playSound("kangarooDrillX3", forcePlay: false, sendRpc: true);
			rideArmor.chainSoundTime = 0f;
		}
	}
}
