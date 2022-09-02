namespace MMXOnline;

public class LadderEnd : CharState
{
	public float targetY;

	public LadderEnd(float targetY)
		: base("ladder_end")
	{
		this.targetY = targetY;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		character.stopMoving();
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
	}

	public override void update()
	{
		base.update();
		character.xPushVel = 0f;
		character.vel.x = 0f;
		character.vel.y = 0f;
		if (character.isAnimOver())
		{
			if (character.player == Global.level.mainPlayer)
			{
				Global.level.lerpCamTime = 0.25f;
			}
			character.incPos(new Point(0f, targetY - character.pos.y));
			character.stopCamUpdate = true;
			character.changeState(new Idle());
		}
	}
}
