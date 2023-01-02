namespace MMXOnline;

public class JumpToPlatformNTP : NodeTransitionPhase
{
	private float platformJumpDir;

	private int state;

	private int platformJumpDirDist;

	public JumpToPlatformNTP(FindPlayer findPlayer, float platformJumpDir, int platformJumpDirDist)
		: base(findPlayer)
	{
		this.platformJumpDir = platformJumpDir;
		this.platformJumpDirDist = platformJumpDirDist;
	}

	public override void update()
	{
		base.update();
		if (character == null)
		{
			return;
		}
		if (state == 0)
		{
			ai.doJump(1f);
			if (platformJumpDir >= 1f)
			{
				CollideData rightWall = Global.level.checkCollisionActor(character, platformJumpDirDist, 0f);
				if (rightWall != null && rightWall.gameObject is Wall && ai.jumpTime > 0.5f)
				{
					state = 1;
				}
			}
			else if (platformJumpDir <= -1f)
			{
				CollideData leftWall = Global.level.checkCollisionActor(character, -platformJumpDirDist, 0f);
				if (leftWall != null && leftWall.gameObject is Wall && ai.jumpTime > 0.5f)
				{
					state = 1;
				}
			}
		}
		else if (state == 1)
		{
			if (!character.grounded)
			{
				ai.doJump();
			}
			if (platformJumpDir == -1f)
			{
				player.press("left");
			}
			else if (platformJumpDir == 1f)
			{
				player.press("right");
			}
		}
	}

	public override bool exitCondition()
	{
		if (character.pos.y < findPlayer.nextNode.pos.y + 15f)
		{
			return character.grounded;
		}
		return false;
	}
}
