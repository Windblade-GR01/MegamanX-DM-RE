namespace MMXOnline;

public class RATaunt : RideArmorState
{
	public RATaunt()
		: base("ridearmor_taunt", "", "", "")
	{
	}

	public override void update()
	{
		base.update();
		if (rideArmor.loopCount > 3)
		{
			if (Global.level.gameMode.isOver && base.player != null && base.character != null && Global.level.gameMode.playerWon(base.player))
			{
				rideArmor.frameIndex = 0;
				rideArmor.frameSpeed = 0f;
			}
			else
			{
				rideArmor.changeState(new RAIdle());
			}
		}
	}
}
