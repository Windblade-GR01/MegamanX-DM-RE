namespace MMXOnline;

public class DrDopplerUncoatState : MaverickState
{
	public DrDopplerUncoatState()
		: base("uncoat", "")
	{
		exitOnAnimEnd = true;
	}

	public override void update()
	{
		base.update();
		if (!once && maverick.frameIndex >= 1)
		{
			once = true;
			new Anim(maverick.getFirstPOIOrDefault(), "drdoppler_coat", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true).vel = new Point(maverick.xDir * 50, 0f);
		}
	}
}
