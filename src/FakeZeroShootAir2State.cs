namespace MMXOnline;

public class FakeZeroShootAir2State : MaverickState
{
	public FakeZeroShootAir2State()
		: base("shoot_air2", "")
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
			maverick.deductAmmo(FakeZero.shoot2Ammo);
			maverick.playSound("buster3X2", forcePlay: false, sendRpc: true);
			new FakeZeroBuster2Proj(maverick.weapon, shootPos.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			if (maverick is FakeZero fakeZero) {
				fakeZero.shootNum++;
				if (fakeZero.shootNum > 2) {
					fakeZero.shootNum = 0;
				}
			}
		}
		if (maverick.isAnimOver() || maverick.grounded)
		{
			maverick.changeToIdleOrFall();
		}
	}
}
