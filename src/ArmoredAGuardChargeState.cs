namespace MMXOnline;

public class ArmoredAGuardChargeState : MaverickState
{
	private float damage;

	public ArmoredAGuardChargeState(float damage)
		: base("charge", "")
	{
		this.damage = damage;
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.playSound("armoredaCharge", forcePlay: false, sendRpc: true);
	}

	public override void update()
	{
		base.update();
		if (base.player != null && stateTime > 1.7f)
		{
			maverick.changeState(new ArmoredAGuardReleaseState(damage));
		}
	}
}
