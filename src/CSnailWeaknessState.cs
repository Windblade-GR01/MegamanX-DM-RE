namespace MMXOnline;

public class CSnailWeaknessState : MaverickState
{
	private float hurtSpeed;

	private float soundTime;

	public bool wasMagnetMine;

	public CSnailWeaknessState(bool wasMagnetMine)
		: base(wasMagnetMine ? "weakness" : "hurt", "")
	{
		this.wasMagnetMine = wasMagnetMine;
		if (!wasMagnetMine)
		{
			once = true;
			stateTime = 1f;
		}
	}

	public override void update()
	{
		base.update();
		if (base.player == null || inTransition())
		{
			return;
		}
		maverick.removeRenderEffect(RenderEffectType.Flash);
		if (!once)
		{
			Helpers.decrementTime(ref soundTime);
			if (soundTime == 0f)
			{
				maverick.playSound("csnailWeakness", forcePlay: false, sendRpc: true);
				soundTime = 0.29f;
			}
			if (stateTime < 1f)
			{
				if (Global.isOnFrameCycle(4))
				{
					maverick.addRenderEffect(RenderEffectType.Flash);
				}
			}
			else
			{
				once = true;
				maverick.changeSpriteFromName("hurt", resetFrame: true);
				maverick.frameIndex = 2;
			}
		}
		else
		{
			CrystalSnail cs = maverick as CrystalSnail;
			if (!cs.noShell && !wasMagnetMine) {
				cs.removeShell();
			}
			hurtSpeed = Helpers.toZero(hurtSpeed, 600f * Global.spf, 1);
			maverick.move(new Point(hurtSpeed * (float)maverick.xDir, 0f));
			if (stateTime > 1.5f)
			{
				maverick.changeToIdleOrFall();
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		maverick.useGravity = false;
		hurtSpeed = 300f;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.removeRenderEffect(RenderEffectType.Flash);
		maverick.useGravity = true;
	}
}
