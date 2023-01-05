namespace MMXOnline;

public class TunnelRShootState : MaverickState
{
	private bool shotOnce;

	private bool isSecond;

	public TunnelRShootState(bool isSecond)
		: base("shoot1", "")
	{
		this.isSecond = isSecond;
		exitOnAnimEnd = true;
		canEnterSelf = true;
	}

	public override void update()
	{
		base.update();
		airMove();
		Point? shootPos = maverick.getFirstPOI();
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			maverick.playSound("tunnelrShoot", forcePlay: false, sendRpc: true);
			if (!isSecond)
			{
				new TunnelRTornadoFang(maverick.weapon, shootPos.Value, maverick.xDir, 0, base.player, base.player.getNextActorNetId(), sendRpc: true);
			}
			else
			{
				new TunnelRTornadoFang(maverick.weapon, shootPos.Value, maverick.xDir, 1, base.player, base.player.getNextActorNetId(), sendRpc: true);
				new TunnelRTornadoFang(maverick.weapon, shootPos.Value, maverick.xDir, 2, base.player, base.player.getNextActorNetId(), sendRpc: true);
			}
		}
		if (!isSecond && (base.input.isPressed("shoot", base.player) || base.isAI) && maverick.frameIndex > 6)
		{
			maverick.sprite.restart();
			maverick.changeState(new TunnelRShootState(isSecond: true), ignoreCooldown: true);
		}
	}
}
