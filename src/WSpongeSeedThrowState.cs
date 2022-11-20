namespace MMXOnline;

public class WSpongeSeedThrowState : MaverickState
{
	private bool once;

	private string shootControl;

	private int framesShootHeld;

	private bool frameStopHeld;

	private bool inputDirUpOnce;

	public WSpongeSeedThrowState(string shootControl)
		: base("seedthrow", "")
	{
		this.shootControl = shootControl;
		consecutiveData = new MaverickStateConsecutiveData(0, 4, 0.25f);
	}

	public override void update()
	{
		base.update();
		if (base.input.isHeld(shootControl, base.player) && !frameStopHeld)
		{
			framesShootHeld++;
		}
		if (!base.input.isHeld(shootControl, base.player))
		{
			frameStopHeld = false;
		}
		Point inputDir = base.input.getInputDir(base.player);
		if (!inputDirUpOnce)
		{
			inputDirUpOnce = inputDir.y < 0f;
		}
		if (!once && maverick.getFirstPOI().HasValue)
		{
			once = true;
			float xMod = ((!base.input.isXDirHeld(maverick.xDir, base.player)) ? 1 : 2);
			float mag = 0.5f + (float)framesShootHeld / 19f;
			Point vel = new Point((float)(100 * maverick.xDir) * xMod * mag, -250f * (mag * 0.75f));
			if (inputDirUpOnce && inputDir.x == 0f)
			{
				vel.x = 0f;
				vel.y /= 0.75f;
			}
			if (base.isAI)
			{
				vel = new Point(maverick.xDir * Helpers.randomRange(0, 200), Helpers.randomRange(-250, -200));
			}
			new WSpongeSeedProj(maverick.weapon, maverick.getFirstPOIOrDefault(), maverick.xDir, vel, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (base.isAI)
		{
			if (consecutiveWaitTime > 0f)
			{
				consecutiveWaitTime += Global.spf;
				if (consecutiveWaitTime >= consecutiveData.consecutiveDelay)
				{
					consecutiveData.consecutiveCount++;
					WSpongeSeedThrowState newState = new WSpongeSeedThrowState(shootControl);
					newState.consecutiveData = consecutiveData;
					maverick.changeState(newState, ignoreCooldown: true);
				}
			}
			if (!maverick.isAnimOver())
			{
				return;
			}
			MaverickStateConsecutiveData maverickStateConsecutiveData = consecutiveData;
			if (maverickStateConsecutiveData != null && !maverickStateConsecutiveData.isOver())
			{
				if (consecutiveWaitTime == 0f)
				{
					maverick.changeSpriteFromName("idle", resetFrame: true);
					consecutiveWaitTime = Global.spf;
				}
			}
			else
			{
				maverick.changeToIdleOrFall();
			}
		}
		else if (maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}
}
