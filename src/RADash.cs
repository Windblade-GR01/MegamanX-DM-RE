namespace MMXOnline;

public class RADash : RideArmorState
{
	public float dashTime;

	private float dashAttackTime;

	public Character draggedChar;

	public RADash()
		: base("ridearmor_dash", "ridearmor_attack_dash", "ridearmor_carry_dash")
	{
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
		new Anim(rideArmor.pos.addxy(rideArmor.xDir * -15, 0f), "dash_sparks", rideArmor.xDir, null, destroyOnEnd: true);
	}

	public override void onExit(RideArmorState newState)
	{
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		groundCode();
		Point move = getDashVel();
		rideArmor.move(move);
		if (rideArmor.raNum == 4 && base.player.input.isHeld("shoot", base.player))
		{
			dashTime = 0f;
			dashAttackTime += Global.spf;
			if (dashAttackTime > 2f)
			{
				rideArmor.changeState(new RAIdle());
				return;
			}
			if (rideArmor.sprite.name.Contains("attack") && rideArmor.frameIndex == 2)
			{
				rideArmor.frameTime = 0f;
			}
			CollideData collideData = Global.level.checkCollisionActor(rideArmor, move.x * Global.spf * 2f, 0f);
			if (collideData != null && collideData.isSideWallHit())
			{
				rideArmor.playSound("crashX3", forcePlay: false, sendRpc: true);
				rideArmor.shakeCamera(sendRpc: true);
				rideArmor.changeState(new RAIdle());
				if (draggedChar != null)
				{
					new MechGoliathPunchWeapon(base.player).applyDamage(draggedChar, weakness: false, rideArmor, 155);
				}
				return;
			}
		}
		else if (!base.player.input.isHeld("dash", base.player))
		{
			rideArmor.changeState(new RAIdle());
			return;
		}
		dashTime += Global.spf;
		if ((double)dashTime > 0.6)
		{
			rideArmor.changeState(new RAIdle());
		}
		else if ((double)stateTime > 0.1)
		{
			stateTime = 0f;
			new Anim(rideArmor.pos.addxy(rideArmor.xDir * -15, -4f), "dust", rideArmor.xDir, null, destroyOnEnd: true);
		}
	}

	public Point getDashVel()
	{
		return new Point(rideArmor.getRunSpeed() * rideArmor.getDashSpeed() * (float)rideArmor.xDir, 0f);
	}
}

public class RADashMkvFail : RideArmorState {
	public float dashTime;

	public RADashMkvFail()
		: base("ridearmor_dash", "ridearmor_dash", "ridearmor_dash") {
		enterSound = "dash";
	}

	public override void onEnter(RideArmorState oldState) {
		base.onEnter(oldState);
		if (rideArmor.raNum != 1 && rideArmor.raNum != 2 && rideArmor.raNum != 3 && rideArmor.raNum != 4)
			{
			rideArmor.playSound("ridedash");
			}
		if (rideArmor.raNum == 1 || rideArmor.raNum == 2 || rideArmor.raNum == 3 || rideArmor.raNum == 4 )
			{
			rideArmor.playSound("ridedashX3");
			}
		new Anim(rideArmor.pos.addxy(rideArmor.xDir * -15, 0f), "dash_sparks", rideArmor.xDir, null, destroyOnEnd: true);

		if (rideArmor.raNum == 3) {
			rideArmor.changeSprite("ridearmor_land", true);
			rideArmor.sprite.frameSpeed = 0.5f;
			rideArmor.sprite.frameIndex = 1;
		}
	}

	public override void onExit(RideArmorState newState) {
		base.onExit(newState);
	}

	public override void update() {
		base.update();
		groundCode();
		rideArmor.move(new Point(getDashVel() * rideArmor.xDir, 0));
		dashTime += Global.spf;

		if (rideArmor.raNum == 3 && rideArmor.sprite.frameIndex == 2) {
			rideArmor.sprite.frameSpeed = 0;
		}
		if (dashTime > 0.6 || !player.input.isHeld("dash", base.player)) {
			rideArmor.changeState(new RAIdle());
		}
		if (stateTime > 0.1) {
			stateTime = 0f;
			new Anim(rideArmor.pos.addxy(rideArmor.xDir * -15, -4f), "dust", rideArmor.xDir, null, destroyOnEnd: true);
		}
	}

	public float getDashVel() {
		if (rideArmor.raNum == 3) {
			return 60;
		}
		return 15;
	}
}
