namespace MMXOnline;

public class WheelGShootState : MaverickState
{
	private int state;

	private bool shotOnce;

	public WheelGShootState()
		: base("wheelthrow_start", "")
	{
	}

	public override void update()
	{
		base.update();
		maverick.stopOnCeilingHit();

		if (state == 0)
		{
			if (maverick.isAnimOver())
			{
				maverick.changeSpriteFromName("wheelthrow_loop1", resetFrame: true);
				state = 1;
			}
		}
		else if (state == 1)
		{
			Point? shootPos2 = maverick.getFirstPOI();
			if (!shotOnce && shootPos2.HasValue)
			{
				shotOnce = true;
				maverick.playSound("wheelgSpinWheel", forcePlay: false, sendRpc: true);
				new WheelGSpinWheelProj((maverick as WheelGator).weapon, shootPos2.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			if (maverick.isAnimOver())
			{
				maverick.changeSpriteFromName("wheelthrow_loop2", resetFrame: true);
				shotOnce = false;
				state = 2;
			}
		}
		else if (state == 2)
		{
			Point? shootPos = maverick.getFirstPOI();
			if (!shotOnce && shootPos.HasValue)
			{
				shotOnce = true;
				maverick.playSound("wheelgSpinWheel", forcePlay: false, sendRpc: true);
				new WheelGSpinWheelProj((maverick as WheelGator).weapon, shootPos.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			if (maverick.isAnimOver())
			{
				maverick.changeSpriteFromName("wheelthrow_loop2", resetFrame: true);
				shotOnce = false;
				state = 2;
			}
		}
		if (maverick.isAnimOver())
		{
			maverick.changeState(new MIdle());
		}
	}
}
