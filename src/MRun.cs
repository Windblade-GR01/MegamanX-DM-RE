namespace MMXOnline;

public class MRun : MaverickState
{
	private float dustTime;

	private float runSoundTime;

	public MRun()
		: base("run", "")
	{
	}

	public override void update()
	{
		base.update();
		OverdriveOstrich oo = maverick as OverdriveOstrich;
		if (oo != null)
		{
			Helpers.decrementTime(ref dustTime);
			Helpers.decrementTime(ref runSoundTime);
			if (dustTime == 0f && oo.getRunSpeed() >= oo.dustSpeed)
			{
				new Anim(oo.pos.addxy(-oo.xDir * 15, 0f), "dust", oo.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true).frameSpeed = 1.5f;
				dustTime = 0.05f;
			}
			if (runSoundTime == 0f && oo.getRunSpeed() >= oo.dustSpeed)
			{
				oo.playSound("overdriveoRun", forcePlay: false, sendRpc: true);
				runSoundTime = 0.175f;
			}
			if (base.input.isHeld("left", base.player) && oo.xDir == 1 && oo.getRunSpeed() >= oo.skidSpeed)
			{
				oo.changeState(new OverdriveOSkidState(), ignoreCooldown: true);
				return;
			}
			if (base.input.isHeld("right", base.player) && oo.xDir == -1 && oo.getRunSpeed() >= oo.skidSpeed)
			{
				oo.changeState(new OverdriveOSkidState(), ignoreCooldown: true);
				return;
			}
		}
		Point move = new Point(0f, 0f);
		if (base.input.isHeld("left", base.player))
		{
			maverick.xDir = -1;
			move.x = 0f - maverick.getRunSpeed();
		}
		else if (base.input.isHeld("right", base.player))
		{
			maverick.xDir = 1;
			move.x = maverick.getRunSpeed();
		}
		if (move.magnitude > 0f)
		{
			maverick.move(move);
		}
		else if (oo != null && oo.getRunSpeed() >= 100f)
		{
			oo.accSpeed -= Global.spf * 500f;
			maverick.move(new Point(oo.getRunSpeed() * (float)oo.xDir, 0f));
		}
		else
		{
			maverick.changeState(new MIdle());
		}
		groundCode();
		if (!(maverick is OverdriveOstrich oo2) || move.x == 0f)
		{
			return;
		}
		bool overWallSkidSpeed = oo.getRunSpeed() >= oo.wallSkidSpeed;
		CollideData collideData = checkCollisionSlide(MathF.Sign(move.x), -2f);
		if (collideData != null && collideData.isSideWallHit() && maverick.deltaPos.isZero() && stateFrame > 1)
		{
			if (overWallSkidSpeed)
			{
				oo2.changeState(new OverdriveOSkidState(), ignoreCooldown: true);
			}
			else
			{
				maverick.changeState(new MIdle());
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		flySoundTime = 0f;
	}
}
