namespace MMXOnline;

public class FakeZeroGroundPunchState : MaverickState
{
	public FakeZeroGroundPunchState()
		: base("groundpunch", "")
	{
	}

	public override void update()
	{
		base.update();
		if (maverick.frameIndex == 3 && !once)
		{
			maverick.deductAmmo(FakeZero.groundPunchAmmo);
			maverick.playSound("crashX2", forcePlay: false, sendRpc: true);
			maverick.shakeCamera(sendRpc: true);
			once = true;
			Weapon w = maverick.weapon;
			new FakeZeroRockProj(w, maverick.pos.addxy(-15f, 0f), maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			new FakeZeroRockProj(w, maverick.pos.addxy(15f, 0f), maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			Global.level.delayedActions.Add(new DelayedAction(delegate
			{
				new FakeZeroRockProj(w, maverick.pos.addxy(-35f, 0f), maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
				new FakeZeroRockProj(w, maverick.pos.addxy(35f, 0f), maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}, 0.075f));
			Global.level.delayedActions.Add(new DelayedAction(delegate
			{
				new FakeZeroRockProj(w, maverick.pos.addxy(-55f, 0f), maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
				new FakeZeroRockProj(w, maverick.pos.addxy(55f, 0f), maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}, 0.15f));
		}
		if (maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}
}
