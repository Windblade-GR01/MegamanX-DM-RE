namespace MMXOnline;

public class RAJump : RideArmorState
{
	public bool isLeapFrog;

	public bool isDash;

	public RAJump(bool isLeapFrog = false, bool isDash = false)
		: base("ridearmor_jump", "ridearmor_attack_air", "ridearmor_carry_air")
	{
		enterSound = "jump";
		this.isLeapFrog = isLeapFrog;
		this.isDash = isDash;
	}

	public override void update()
	{
		base.update();
		if (rideArmor.vel.y > 0f)
		{
			rideArmor.changeState(new RAFall());
		}
		else
		{
			airCode();
		}
	}

	public override void onEnter(RideArmorState oldState)
	{
		base.onEnter(oldState);
		if (isDash)
		{
			rideArmor.isDashing = true;
		}
	}

	public override void onExit(RideArmorState newState)
	{
		base.onExit(newState);
	}
}
