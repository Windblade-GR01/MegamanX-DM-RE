namespace MMXOnline;

public class ArmoredAGuardReleaseState : MaverickState
{
	private float damage;

	public ArmoredAGuardReleaseState(float damage)
		: base("release", "")
	{
		this.damage = damage;
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.playSound("armoredaRelease", forcePlay: false, sendRpc: true);
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (!once && maverick.frameIndex >= 2)
		{
			once = true;
			for (int i = 0; i < 8; i++)
			{
				Point vel = Point.createFromAngle(i * 45);
				new ArmoredAChargeReleaseProj((maverick as ArmoredArmadillo).chargeReleaseWeapon, maverick.getCenterPos(), 1, vel, damage, base.player, base.player.getNextActorNetId(), rpc: true);
			}
		}
		if (maverick.isAnimOver())
		{
			maverick.changeState(new MIdle());
			(maverick as ArmoredArmadillo).aiGuardCooldown = ArmoredArmadillo.maxAiGuardCooldown;
		}
	}
}
