namespace MMXOnline;

public class RAGoliathShoot : RideArmorState
{
	private bool grounded;

	private bool once;

	public RAGoliathShoot(bool grounded)
		: base(grounded ? "ridearmor_shoot" : "ridearmor_jump_shoot", "", "")
	{
		this.grounded = grounded;
	}

	public override void onEnter(RideArmorState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(RideArmorState newState)
	{
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		if (grounded)
		{
			groundCode();
		}
		else
		{
			airCode();
		}
		if (rideArmor.frameIndex == 3 && !once)
		{
			once = true;
			MechBusterWeapon weapon = new MechBusterWeapon(base.player);
			rideArmor.playSound("buster2X3", forcePlay: false, sendRpc: true);
			new MechBusterProj2(weapon, rideArmor.pos.addxy(15 * rideArmor.xDir, -36f), rideArmor.xDir, 0, base.player, base.player.getNextActorNetId(), rpc: true);
			new MechBusterProj(weapon, rideArmor.pos.addxy(15 * rideArmor.xDir, -36f), rideArmor.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			new MechBusterProj2(weapon, rideArmor.pos.addxy(15 * rideArmor.xDir, -36f), rideArmor.xDir, 1, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (rideArmor.isAnimOver())
		{
			rideArmor.changeState(grounded ? ((RideArmorState)new RAIdle()) : ((RideArmorState)new RAFall()));
		}
	}
}
