namespace MMXOnline;

public class TunnelRShootState : MaverickState
{
	private bool shotOnce;

	private TunnelRTornadoFang mainDrill;

	private bool isSecond;

	public TunnelRShootState(bool isSecond)
		: base("new_shoot1", "")
	{
		this.isSecond = isSecond;
		exitOnAnimEnd = true;
		canEnterSelf = true;
	}

	public override void update()
	{
		base.update();
		airMove();
		attackJump();
		Point? shootPos = maverick.getFirstPOI();
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			maverick.playSound("tunnelrShoot", forcePlay: false, sendRpc: true);
			if (!isSecond)
			{
				mainDrill = new TunnelRTornadoFang(
					maverick.weapon, shootPos.Value, maverick.xDir, 3,
					base.player, base.player.getNextActorNetId(), sendRpc: true
				);
			}
			else
			{
				new TunnelRTornadoFang(maverick.weapon, shootPos.Value, maverick.xDir, 1, base.player, base.player.getNextActorNetId(), sendRpc: true);
				new TunnelRTornadoFang(maverick.weapon, shootPos.Value, maverick.xDir, 2, base.player, base.player.getNextActorNetId(), sendRpc: true);
			}
		}
		if (!isSecond && (base.input.isPressed("shoot", base.player) || base.isAI) && maverick.frameIndex > 6)
		{
			mainDrill.offsetMainDrill = true;
			maverick.sprite.restart();
			maverick.changeState(new TunnelRShootState(isSecond: true), ignoreCooldown: true);
		}
	}

	public override void onExit(MaverickState newState) {
		base.onExit(newState);
		if (isSecond) {
			maverick.stateCooldowns[typeof(TunnelRShootState)].cooldown = 0.75f;
		} else {
			maverick.stateCooldowns[typeof(TunnelRShootState)].cooldown = 0.3f;
		}
	}
}
