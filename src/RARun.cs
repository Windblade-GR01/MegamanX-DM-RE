namespace MMXOnline;

public class RARun : RideArmorState
{
	private float soundTime = 0.23f;

	public RARun()
		: base("ridearmor_run", "ridearmor_attack_dash", "ridearmor_carry_run")
	{
	}

	public override void update()
	{
		base.update();
		Point move = new Point(0f, 0f);
		if (base.player.input.isHeld("left", base.player))
		{
			rideArmor.xDir = -1;
			move.x = 0f - rideArmor.getRunSpeed();
		}
		else if (base.player.input.isHeld("right", base.player))
		{
			rideArmor.xDir = 1;
			move.x = rideArmor.getRunSpeed();
		}
		if (move.magnitude > 0f)
		{
			soundTime += Global.spf;
			if (soundTime > 0.45f)
			{
				soundTime = 0f;
				if (Helpers.randomRange(0, 1) == 0)
				{
					rideArmor.playSound("rideArmorWalk");
				}
				else
				{
					rideArmor.playSound("rideArmorWalk2");
				}
			}
			rideArmor.move(move);
		}
		else
		{
			rideArmor.changeState(new RAIdle());
		}
		groundCode();
		if (base.player.input.isPressed("dash", base.player) && rideArmor.canDash())
		{
			rideArmor.changeState(new RADash());
		}
	}
}
