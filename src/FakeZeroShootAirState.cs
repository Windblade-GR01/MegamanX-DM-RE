namespace MMXOnline;

public class FakeZeroShootAirState : MaverickState
{
	public FakeZeroShootAirState()
		: base("shoot_air", "")
	{
	}

	public override void update()
	{
		base.update();
		airCode();
		Point? shootPos = maverick.getFirstPOI();
		if (shootPos.HasValue && !once)
		{
			once = true;
			maverick.playSound("buster2X2", forcePlay: false, sendRpc: true);
			maverick.deductAmmo(FakeZero.shoot1Ammo);
			new FakeZeroBusterProj(maverick.weapon, shootPos.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (maverick.isAnimOver() || maverick.grounded)
		{
			maverick.changeToIdleOrFall();
		}
	}
}
