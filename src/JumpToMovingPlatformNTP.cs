namespace MMXOnline;

public class JumpToMovingPlatformNTP : NodeTransitionPhase
{
	private int currentPlatformMoveDir;

	private float xDistThreshold;

	public int yDir
	{
		get
		{
			if (!(findPlayer.nextNode.pos.y < character.pos.y))
			{
				return 1;
			}
			return -1;
		}
	}

	public JumpToMovingPlatformNTP(FindPlayer findPlayer, float movingPlatXDist)
		: base(findPlayer)
	{
		xDistThreshold = movingPlatXDist;
	}

	public override void update()
	{
		base.update();
		float distToNextNode = findPlayer.nextNode.pos.x - character.pos.x;
		float distThreshold = ((yDir != -1) ? ((currentPlatformMoveDir == 0) ? xDistThreshold : (xDistThreshold * 1.5f)) : xDistThreshold);
		if (MathF.Abs(distToNextNode) < distThreshold)
		{
			ai.doJump(1f);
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
		if (!character.grounded)
		{
			return false;
		}
		if (findPlayer.nextNode.movingPlatform != null)
		{
			return character.checkCollision(0f, 1f)?.gameObject == findPlayer.nextNode.movingPlatform;
		}
		return !(character.checkCollision(0f, 1f)?.gameObject is MovingPlatform);
	}
}
