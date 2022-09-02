namespace MMXOnline;

public class StingCClingShootState : MaverickState
{
	private bool shotOnce;

	public MaverickState oldState;

	public StingCClingShootState()
		: base("cling_shoot", "")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			Point? shootPos = maverick.getFirstPOI();
			if (!shotOnce && shootPos.HasValue)
			{
				shotOnce = true;
				maverick.playSound("stingcSting", forcePlay: false, sendRpc: true);
				new StingCStingProj(new StingCStingWeapon(), shootPos.Value, maverick.xDir, 0, base.player, base.player.getNextActorNetId(), rpc: true);
				new StingCStingProj(new StingCStingWeapon(), shootPos.Value, maverick.xDir, 1, base.player, base.player.getNextActorNetId(), rpc: true);
				new StingCStingProj(new StingCStingWeapon(), shootPos.Value, maverick.xDir, 2, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			if (maverick.isAnimOver())
			{
				maverick.changeState(oldState);
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.useGravity = false;
		this.oldState = oldState;
	}
}
