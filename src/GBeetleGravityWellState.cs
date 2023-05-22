namespace MMXOnline;

public class GBeetleGravityWellState : MaverickState
{
	private int state;

	private float partTime;

	private float chargeTime;

	public GBeetleGravityWellState()
		: base("blackhole_start", "")
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		airMove();
		if (maverick.grounded && maverick.input.isPressed("jump", base.player)) {
			maverick.grounded = false;
			canLandCustom = true;
			maverick.vel.y = -maverick.getJumpPower() * maverick.getYMod();
		}
		if (state == 0)
		{
			Helpers.decrementTime(ref partTime);
			if (partTime <= 0f)
			{
				partTime = 0.2f;
				Point vel = new Point(0f, 50f);
				new Anim(maverick.getFirstPOI().Value, "gbeetle_proj_flare", 1, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
				{
					ttl = partTime,
					vel = vel
				};
				new Anim(maverick.getFirstPOI(1).Value, "gbeetle_proj_flare", 1, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
				{
					ttl = partTime,
					vel = vel
				};
				new Anim(maverick.getFirstPOI(2).Value, "gbeetle_proj_flare", 1, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
				{
					ttl = partTime,
					vel = vel
				};
				new Anim(maverick.getFirstPOI(3).Value, "gbeetle_proj_flare", 1, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
				{
					ttl = partTime,
					vel = vel
				};
				new Anim(maverick.getFirstPOI(4).Value, "gbeetle_proj_flare", 1, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
				{
					ttl = partTime,
					vel = vel
				};
			}
			if (isHoldStateOver(0.5f, 2f, 1f, "special1"))
			{
				maverick.changeSpriteFromName("blackhole", resetFrame: true);
				chargeTime = stateTime;
				state = 1;
			}
		}
		else if (state == 1)
		{
			Point? shootPos = maverick.getFirstPOI();
			if (!once && shootPos.HasValue)
			{
				once = true;
				(maverick as GravityBeetle).well = new GBeetleGravityWellProj(maverick.weapon, shootPos.Value, maverick.xDir, chargeTime, base.player, base.player.getNextActorNetId(), sendRpc: true);
			}
			if (maverick.isAnimOver())
			{
				maverick.changeToIdleOrFall();
			}
		}
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		if (!maverick.grounded) {
			canLandCustom = true;
		}
	}

	public override void onExit(MaverickState newState) {
		canLandCustom = false;
		base.onExit(newState);
	}
}
