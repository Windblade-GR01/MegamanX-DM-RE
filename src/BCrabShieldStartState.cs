namespace MMXOnline;

public class BCrabShieldStartState : MaverickState
{
	private bool once;

	public BCrabShieldStartState()
		: base("shield_start", "")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (!once)
		{
			Point? shootPos = maverick.getFirstPOI("shield");
			if (!once && shootPos.HasValue)
			{
				once = true;
				maverick.deductAmmo(8);
				maverick.playSound("bcrabShield", forcePlay: false, sendRpc: true);
				BCrabShieldProj shield = new BCrabShieldProj(maverick.weapon, shootPos.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
				(maverick as BubbleCrab).shield = shield;
			}
		}
		if (maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}
}
