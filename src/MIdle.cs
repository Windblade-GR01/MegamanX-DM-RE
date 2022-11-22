namespace MMXOnline;

public class MIdle : MaverickState
{
	private float attackCooldown;

	public MIdle(string transitionSprite = "")
		: base("idle", transitionSprite)
	{
	}

	public override void update()
	{
		base.update();
		if (maverick == null)
		{
			return;
		}
		Helpers.decrementTime(ref attackCooldown);
		if ((base.input.isHeld("left", base.player) || base.input.isHeld("right", base.player)) && !maverick.isAttacking() && (maverick.aiBehavior != MaverickAIBehavior.Control || !(maverick is BoomerKuwanger)))
		{
			if (base.input.isHeld("left", base.player))
			{
				maverick.xDir = -1;
			}
			if (base.input.isHeld("right", base.player))
			{
				maverick.xDir = 1;
			}
			bool changeToRun = true;
			if (maverick is OverdriveOstrich)
			{
				Global.breakpoint = true;
				CollideData collideData = Global.level.checkCollisionActor(maverick, maverick.xDir, -2f, new Point(maverick.xDir, 0f));
				Global.breakpoint = false;
				if (collideData != null && collideData.isSideWallHit())
				{
					changeToRun = false;
				}
			}
			if (changeToRun)
			{
				maverick.changeState(new MRun());
			}
		}
		groundCode();
		if (Global.level.gameMode.isOver && base.player != null && maverick != null && Global.level.gameMode.playerWon(base.player))
		{
			maverick.changeState(new MTaunt());
		}
	}
}
