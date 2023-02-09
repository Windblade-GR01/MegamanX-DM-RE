namespace MMXOnline;

public class BHornetShootState : MaverickState
{
	private bool shotOnce;

	public BHornetShootState(bool isGrounded)
		: base(isGrounded ? "attack" : "fly_attack", "")
	{
	}

	public override void update()
	{
		base.update();
		if (!wasFlying) {
			airMove();
		}
		if (maverick.grounded && maverick.sprite.name.EndsWith("fly_attack")) {
			maverick.changeSpriteFromName("attack", false);
		}
		_ = maverick;
		Point? shootPos = maverick.getFirstPOI("s");
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			new BHornetBeeProj(maverick.weapon, shootPos.Value, maverick.xDir, new Point(maverick.xDir, 0f).normalize(), base.player, base.player.getNextActorNetId(), rpc: true);
			new BHornetBeeProj(maverick.weapon, shootPos.Value, maverick.xDir, new Point(maverick.xDir, 0.5f).normalize(), base.player, base.player.getNextActorNetId(), rpc: true);
			new BHornetBeeProj(maverick.weapon, shootPos.Value, maverick.xDir, new Point(maverick.xDir, 1f).normalize(), base.player, base.player.getNextActorNetId(), rpc: true);
			new BHornetBeeProj(maverick.weapon, shootPos.Value, maverick.xDir, new Point(maverick.xDir, 1.5f).normalize(), base.player, base.player.getNextActorNetId(), rpc: true);
			new BHornetBeeProj(maverick.weapon, shootPos.Value, maverick.xDir, new Point(maverick.xDir, 2f).normalize(), base.player, base.player.getNextActorNetId(), rpc: true);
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
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
	}
}
