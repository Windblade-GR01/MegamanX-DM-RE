namespace MMXOnline;

public class OverdriveOSkidState : MaverickState
{
	private float dustTime;

	private bool once;

	public OverdriveOSkidState()
		: base("skid", "")
	{
		enterSound = "overdriveoSkid";
	}

	public override void update()
	{
		base.update();
		OverdriveOstrich oo = maverick as OverdriveOstrich;
		oo.accSpeed = Helpers.lerp(oo.accSpeed, 0f, Global.spf * 5f);
		Helpers.decrementTime(ref dustTime);
		if (dustTime == 0f)
		{
			new Anim(maverick.pos.addxy(maverick.xDir * 10, 0f), "dust", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true).frameSpeed = 1.5f;
			dustTime = 0.05f;
		}
		if (base.input.getInputDir(base.player).x == (float)(-oo.xDir))
		{
			maverick.frameSpeed = 1.5f;
		}
		else
		{
			maverick.frameSpeed = 1f;
		}
		Point move = new Point(maverick.getRunSpeed() * (float)maverick.xDir, 0f);
		if (move.magnitude > 0f)
		{
			maverick.move(move);
		}
		if (!once)
		{
			if (maverick.loopCount > 2)
			{
				maverick.changeSpriteFromName("skid_end", resetFrame: true);
				once = true;
			}
		}
		else if (maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		(maverick as OverdriveOstrich).accSpeed = 0f;
	}
}
