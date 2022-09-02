namespace MMXOnline;

public class JumpToMovingPlatformNTP : NodeTransitionPhase
{
	private int yDir;

	private int currentPlatformMoveDir;

	public JumpToMovingPlatformNTP(FindPlayer findPlayer, int yDir)
		: base(findPlayer)
	{
		this.yDir = yDir;
	}

	public override void update()
	{
		base.update();
		Global.debugString1 = "";
		float distToNextNode = findPlayer.nextNode.pos.x - character.pos.x;
		if (MathF.Abs(distToNextNode) < (float)((yDir == -1) ? 60 : ((currentPlatformMoveDir == 0) ? 60 : 120)))
		{
			if (yDir == -1)
			{
				ai.doJump(1f);
			}
			if (distToNextNode > 0f && currentPlatformMoveDir >= 0)
			{
				player.press("right");
			}
			else if (distToNextNode < 0f && currentPlatformMoveDir <= 0)
			{
				player.press("left");
			}
		}
		else
		{
			currentPlatformMoveDir = MathF.Sign(character.deltaPos.x);
		}
	}

	public override bool exitCondition()
	{
		if (yDir == -1)
		{
			if (character.pos.y < findPlayer.nextNode.pos.y + 15f)
			{
				return character.grounded;
			}
			return false;
		}
		if (character.pos.y > findPlayer.nextNode.pos.y - 15f)
		{
			return character.grounded;
		}
		return false;
	}
}
