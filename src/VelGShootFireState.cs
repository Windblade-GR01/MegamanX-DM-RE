namespace MMXOnline;

public class VelGShootFireState : MaverickState
{
	private float shootTime;

	public VelGShootFireState()
		: base("shoot2", "")
	{
	}

	public override void update()
	{
		base.update();
		airMove();
		maverick.stopOnCeilingHit();

		if (base.player == null)
		{
			return;
		}
		if (maverick.frameIndex == 1)
		{
			Point poi = maverick.getFirstPOIOrDefault();
			shootTime += Global.spf;
			if (shootTime > 0.05f)
			{
				shootTime = 0f;
				maverick.playSound("fireWave", forcePlay: false, sendRpc: true);
				new VelGFireProj(new VelGFireWeapon(), poi, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
		}
		if (maverick.isAnimOver())
		{
			maverick.changeState(new MIdle());
		}
	}
}
