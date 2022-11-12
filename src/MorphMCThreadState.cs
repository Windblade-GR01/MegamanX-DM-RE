namespace MMXOnline;

public class MorphMCThreadState : MaverickState
{
	private MorphMCThreadProj proj;

	public MorphMCThreadState()
		: base("idle", "")
	{
	}

	public override void update()
	{
		base.update();
		if (proj == null || proj.destroyed)
		{
			maverick.changeToIdleOrFall();
			return;
		}
		if (base.input.isPressed("special1", base.player))
		{
			proj.reverse();
		}
		if (proj.hitCeiling)
		{
			Point latchPos = new Point(maverick.pos.x, proj.pos.y);
			(maverick as MorphMothCocoon).setLatchPos(latchPos);
			float latchDestY = (maverick.getFirstPOIOrDefault().y + latchPos.y) / 2f + 10f;
			maverick.changeState(new MorphMCLatchState(latchDestY));
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		proj = new MorphMCThreadProj(maverick.weapon, maverick.getFirstPOIOrDefault(), 1, base.player, base.player.getNextActorNetId(), rpc: true);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		proj?.destroySelf();
	}
}
