namespace MMXOnline;

public class FakeZeroShoot2State : MaverickState
{
	private int shootNum;

	private int lastShootFrame;

	public FakeZeroShoot2State()
		: base("shoot2", "")
	{
	}

	public override void update()
	{
		base.update();
		maverick.stopOnCeilingHit();

		Point? shootPos = maverick.getFirstPOI();
		if (maverick.frameIndex == 4 || maverick.frameIndex == 9)
		{
			maverick.turnToInput(base.input, base.player);
		}
		if (maverick.ammo < 8f && maverick.frameIndex == 4)
		{
			maverick.changeState(new MIdle());
			return;
		}
		if (shootPos.HasValue && maverick.frameIndex != lastShootFrame)
		{
			if (shootNum == 0)
			{
				maverick.deductAmmo(8);
				maverick.playSound("zbuster3", forcePlay: false, sendRpc: true);
				new FakeZeroBuster2Proj(maverick.weapon, shootPos.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			else if (shootNum == 1)
			{
				maverick.deductAmmo(8);
				maverick.playSound("zbuster3", forcePlay: false, sendRpc: true);
				new FakeZeroBuster2Proj(maverick.weapon, shootPos.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			else if (shootNum == 2)
			{
				maverick.playSound("beamsaber", forcePlay: false, sendRpc: true);
				new FakeZeroSwordBeamProj(maverick.weapon, shootPos.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			shootNum++;
			lastShootFrame = maverick.frameIndex;
		}
		if (maverick.isAnimOver())
		{
			maverick.changeState(new MIdle());
		}
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);

		if (!maverick.grounded && maverick.vel.y < 0) {
			maverick.vel.y = 0;
		}
	}
}
