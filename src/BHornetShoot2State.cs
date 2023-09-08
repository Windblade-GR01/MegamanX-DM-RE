namespace MMXOnline;

public class BHornetShoot2State : MaverickState
{
	private bool shotOnce;

	private Actor target;

	private bool isAIRise;

	public BHornetShoot2State(Actor target)
		: base("fly_wasp_spawn", "")
	{
		this.target = target;
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (!wasFlying) {
			airMove();
			attackJump();
		}
		if (isAIRise)
		{
			if (stateTime < 0.25f)
			{
				maverick.useGravity = false;
				maverick.grounded = false;
				maverick.move(new Point(0f, -200f));
				maverick.frameSpeed = 0f;
			}
			else
			{
				maverick.frameSpeed = 1f;
			}
		}
		Point? shootPos = maverick.getFirstPOI("s");
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			new BHornetHomingBeeProj(maverick.weapon, shootPos.Value, maverick.xDir, target, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (maverick.isAnimOver())
		{
			maverick.changeToIdleFallOrFly();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (wasFlying)
		{
			maverick.useGravity = false;
		}
		if (maverick.grounded && base.isAI)
		{
			isAIRise = true;
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
	}
}
