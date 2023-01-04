namespace MMXOnline;

public class Sigma3ShootAir : CharState
{
	public float limboRACheckTime;

	public RideArmor limboRA;

	public Sigma3ShootAir(Point inputDir)
		: base("fall", getShootSprite(inputDir), "", "")
	{
	}

	public override void update()
	{
		base.update();
		airCode();
	}

	public static string getShootSprite(Point inputDir)
	{
		if (inputDir.x != 0f && inputDir.y > 0f)
		{
			return "jump_shoot_downdiag";
		}
		if (inputDir.x == 0f && inputDir.y > 0f)
		{
			return "jump_shoot_down";
		}
		return "jump_shoot";
	}
}
