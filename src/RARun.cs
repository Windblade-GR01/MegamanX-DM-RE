namespace MMXOnline;

public class RARun : RideArmorState
{
	public RARun()
		: base("ridearmor_run", "ridearmor_attack_dash", "ridearmor_carry_run")
	{
	}

	public override void update() {
		float speedMul = 1;
		
		if (base.character == null) {
			rideArmor.changeState(new RAIdle());
			return;
		}
		if (base.character.flag == null &&
			base.player != null && base.player.isVile
		) {
			if (base.player.input.isHeld("down", base.player)) {
				(base.character.charState as InRideArmor)?.setHiding(isHiding: true);
			} else {
				(base.character.charState as InRideArmor)?.setHiding(isHiding: false);
			}
		}
		
		if (!rideArmor.isNeutral && rideArmor.isMkvPiloting()) {
			if (rideArmor.isHiding()) {
				rideArmor.sprite.frameSpeed = 0.7f;
			} else {
				rideArmor.sprite.frameSpeed = 0.8f;
			}
		} else if (rideArmor.isHiding()) {
			rideArmor.sprite.frameSpeed = 0.8f;
		} else {
			rideArmor.sprite.frameSpeed = 1;
		}
		base.update();
		Point move = new Point(0f, 0f);
		if (base.player.input.isHeld("left", base.player))
		{
			rideArmor.xDir = -1;
			move.x = 0f - rideArmor.getRunSpeed() * speedMul;
		}
		else if (base.player.input.isHeld("right", base.player))
		{
			rideArmor.xDir = 1;
			move.x = rideArmor.getRunSpeed() * speedMul;
		}
		if (move.magnitude > 0f)
		{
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
