namespace MMXOnline;

public class Sigma3Shoot : CharState
{
	public float limboRACheckTime;

	public RideArmor limboRA;

	public Sigma3Shoot()
		: base("idle", "shoot", "", "")
	{
	}

	public override void update()
	{
		base.update();
		if (character.isAnimOver())
		{
			character.changeToIdleOrFall();
		}
	}
}
