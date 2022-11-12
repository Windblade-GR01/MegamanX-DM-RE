namespace MMXOnline;

public class RAHurt : RideArmorState
{
	public int hurtDir;

	public float hurtSpeed;

	public float flinchTime;

	public RAHurt(int dir, int flinchFrames)
		: base("ridearmor_idle", "", "", "")
	{
		hurtDir = dir;
		hurtSpeed = dir * 200;
		flinchTime = (float)flinchFrames * (1f / 60f);
	}

	public override void update()
	{
		base.update();
		if (hurtSpeed != 0f)
		{
			hurtSpeed = Helpers.toZero(hurtSpeed, 400f * Global.spf, hurtDir);
			rideArmor.move(new Point(hurtSpeed, 0f));
		}
		if (stateTime >= flinchTime)
		{
			rideArmor.changeState(new RAIdle());
		}
	}

	public override void onEnter(RideArmorState oldState)
	{
		base.onEnter(oldState);
		rideArmor.vel.y = 0f;
	}
}
