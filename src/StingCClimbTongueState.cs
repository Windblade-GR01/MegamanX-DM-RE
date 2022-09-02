namespace MMXOnline;

public class StingCClimbTongueState : MaverickState
{
	public MaverickState oldState;

	public StingCClimbTongueState(Point inputDir)
		: base(getSpriteFromInputDir(inputDir))
	{
	}

	private static string getSpriteFromInputDir(Point inputDir)
	{
		if (inputDir.y == 0f)
		{
			return "cling_tongue";
		}
		if (inputDir.y == 1f)
		{
			if (inputDir.x != 0f)
			{
				return "cling_tongue2";
			}
			return "cling_tongue3";
		}
		if (inputDir.x != 0f)
		{
			return "cling_tongue4";
		}
		return "cling_tongue5";
	}

	public override void update()
	{
		base.update();
		if (base.player != null && maverick.isAnimOver())
		{
			maverick.changeState(oldState);
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		maverick.useGravity = false;
		this.oldState = oldState;
	}
}
