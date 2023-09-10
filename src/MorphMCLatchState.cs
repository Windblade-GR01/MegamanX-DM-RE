namespace MMXOnline;

public class MorphMCLatchState : MaverickState
{
	private float latchDestY;

	public MorphMCLatchState(float latchDestY)
		: base("latch", "")
	{
		this.latchDestY = latchDestY;
	}

	public override void update()
	{
		base.update();
		maverick.move(new Point(0f, -100f));
		if (maverick.pos.y < latchDestY)
		{
			maverick.incPos(new Point(0f, -14f * maverick.yScale));
			(maverick as MorphMothCocoon).setLatchLen();
			maverick.changeState(new MorphMCHangState());
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (maverick.grounded) {
			maverick.stopMoving();
		} else {
			latchDestY = float.MaxValue;
		}
		maverick.useGravity = false;
		maverick.grounded = false;
		maverick.canBeGrounded = false;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		if (!(newState is MorphMCHangState))
		{
			maverick.useGravity = true;
		}
	}
}
