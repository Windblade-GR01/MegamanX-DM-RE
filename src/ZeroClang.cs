namespace MMXOnline;

public class ZeroClang : CharState
{
	public int hurtDir;

	public float hurtSpeed;

	public ZeroClang(int dir)
		: base("clang")
	{
		hurtDir = dir;
		hurtSpeed = dir * 100;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void update()
	{
		base.update();
		if (hurtSpeed != 0f)
		{
			hurtSpeed = Helpers.toZero(hurtSpeed, 400f * Global.spf, hurtDir);
			character.move(new Point(hurtSpeed, 0f));
		}
		if (hurtSpeed == 0f)
		{
			character.changeState(new Idle());
		}
	}
}
