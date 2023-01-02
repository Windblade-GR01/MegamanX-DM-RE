namespace MMXOnline;

public class ClimbWallNTP : NodeTransitionPhase
{
	private int xDir;

	public ClimbWallNTP(FindPlayer findPlayer, int xDir)
		: base(findPlayer)
	{
		this.xDir = xDir;
		maxTimeBeforeAbort = 30f;
	}

	public override void update()
	{
		base.update();
		if (character.pos.y > findPlayer.nextNode.pos.y)
		{
			ai.doJump();
		}
		if (xDir == -1)
		{
			player.press("left");
		}
		else
		{
			player.press("right");
		}
	}
}
