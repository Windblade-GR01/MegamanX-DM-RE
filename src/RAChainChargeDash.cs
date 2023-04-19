namespace MMXOnline;

public class RAChainChargeDash : RideArmorState
{
	private string dashControl;

	public float dashTime;

	public bool isSlow;

	public RAChainChargeDash(string dashControl, bool isSlow)
		: base("ridearmor_charge_dash", "", "")
	{
		this.dashControl = dashControl;
		this.isSlow = isSlow;
	}

	public override void onEnter(RideArmorState oldState)
	{
		base.onEnter(oldState);
		if (rideArmor.raNum != 1 && rideArmor.raNum != 2 && rideArmor.raNum != 3 && rideArmor.raNum != 4)
			{
			rideArmor.playSound("ridedash");
			}
		if (rideArmor.raNum == 1 || rideArmor.raNum == 2 || rideArmor.raNum == 3 || rideArmor.raNum == 4 )
			{
			rideArmor.playSound("ridedashX3");
			}
		rideArmor.isDashing = true;
		new Anim(rideArmor.pos, "dash_sparks", rideArmor.xDir, null, destroyOnEnd: true);
	}

	public override void onExit(RideArmorState newState)
	{
		base.onExit(newState);
		if (!(newState is RAChainCharge))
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
		if (!rideArmor.grounded)
		{
			rideArmor.changeState(new RAFall());
			return;
		}
		float modifier = (isSlow ? 0.375f : 0.75f);
		rideArmor.move(new Point((float)rideArmor.xDir * rideArmor.getRunSpeed() * rideArmor.getDashSpeed() * modifier, 0f));
		if (!base.player.input.isHeld(dashControl, base.player))
		{
			rideArmor.changeState(new RAChainCharge(), forceChange: true);
			return;
		}
		if (!base.player.input.isHeld("shoot", base.player))
		{
			rideArmor.changeState(new RAChainAttack(), forceChange: true);
			return;
		}
		if ((double)stateTime > 0.1)
		{
			stateTime = 0f;
			new Anim(rideArmor.pos.addxy(0f, -4f), "dust", rideArmor.xDir, null, destroyOnEnd: true);
		}
		dashTime += Global.spf;
		if (dashTime > 0.6f)
		{
			dashTime = 0f;
			rideArmor.changeState(new RAChainCharge());
		}
		rideArmor.chainSoundTime += Global.spf;
		rideArmor.chainTotalSoundTime += Global.spf;
		if (rideArmor.chainSoundTime > 0.2f && rideArmor.chainTotalSoundTime < 4f)
		{
			rideArmor.playSound("kangarooDrillX3", forcePlay: false, sendRpc: true);
			rideArmor.chainSoundTime = 0f;
		}
	}
}
