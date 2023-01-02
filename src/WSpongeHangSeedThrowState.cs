namespace MMXOnline;

public class WSpongeHangSeedThrowState : MaverickState
{
	private WSpongeUpChainProj proj;

	private string shootControl;

	private int framesShootHeld;

	private bool frameStopHeld;

	private bool inputDirUpOnce;

	public WSpongeHangSeedThrowState(WSpongeUpChainProj proj, string shootControl)
		: base("vine_up_seedthrow", "")
	{
		this.proj = proj;
		this.shootControl = shootControl;
	}

	public override void update()
	{
		base.update();
		if (proj == null || proj.destroyed)
		{
			maverick.changeToIdleOrFall();
			return;
		}
		proj.incPos(maverick.deltaPos);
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
			new WSpongeSeedProj(maverick.weapon, maverick.getFirstPOIOrDefault(), maverick.xDir, vel, base.player, base.player.getNextActorNetId(), rpc: true);
			new WSpongeSeedProj(maverick.weapon, maverick.getFirstPOIOrDefault(), maverick.xDir, vel.addxy(-50f, 0f), base.player, base.player.getNextActorNetId(), rpc: true);
			new WSpongeSeedProj(maverick.weapon, maverick.getFirstPOIOrDefault(), maverick.xDir, vel.addxy(50f, 0f), base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (maverick.isAnimOver())
		{
			maverick.changeState(new WSpongeUpChainHangState(proj));
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.useGravity = false;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		if (!(newState is WSpongeUpChainHangState))
		{
			proj?.destroySelf();
			maverick.useGravity = true;
		}
	}
}
