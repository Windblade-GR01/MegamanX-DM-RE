namespace MMXOnline;

public class FakeZeroMeleeState : MaverickState
{
	private FakeZeroMeleeProj proj;

	public FakeZeroMeleeState()
		: base("run_attack", "")
	{
	}

	public override void update()
	{
		base.update();
		if (maverick.grounded) {
		Point move = new Point(0f, 0f);
		if (base.input.isHeld("left", base.player))
		{
			if (maverick.xDir != -1)
			{
				maverick.changeState(new MIdle());
				return;
			}
			move.x = 0f - maverick.getRunSpeed();
		}
		else if (base.input.isHeld("right", base.player))
		{
			if (maverick.xDir != 1)
			{
				maverick.changeState(new MIdle());
				return;
			}
			move.x = maverick.getRunSpeed();
		}
		if (move.magnitude > 0f)
		{
			maverick.move(move);
		}
		else
		{
			maverick.changeState(new MIdle());
		}
		}
		if (maverick.grounded) {
			groundCode();
		} else {
			airCode();
		}
		proj.xDir = maverick.xDir;
		proj.changePos(maverick.getFirstPOIOrDefault(1));
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		proj = new FakeZeroMeleeProj(maverick.weapon, maverick.getFirstPOIOrDefault(1), maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		proj?.destroySelf();
	}
}
