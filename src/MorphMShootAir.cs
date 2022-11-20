namespace MMXOnline;

public class MorphMShootAir : MaverickState
{
	private bool shotOnce;

	private MorphMBeamProj beam = null;

	public MorphMShootAir()
		: base("shoot", "shoot_start")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			if (!shotOnce)
			{
				maverick.turnToInput(base.input, base.player);
			}
			Point? shootPos = maverick.getFirstPOI();
			if (!shotOnce && shootPos.HasValue)
			{
				shotOnce = true;
				beam = morphMothBeam(shootPos.Value, isGround: false);
			}
			if (maverick.isAnimOver())
			{
				maverick.changeState(new MIdle());
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		maverick.useGravity = false;
	}
	
	public override void onExit(MaverickState oldState)
	{
		base.onExit(oldState);
		if (!maverick.isFlying) {
			maverick.useGravity = true;
		}
	}
}
