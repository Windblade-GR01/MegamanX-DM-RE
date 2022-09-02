using System.Linq;

namespace MMXOnline;

public class ClimbLadderNTP : NodeTransitionPhase
{
	private int yDir;

	public ClimbLadderNTP(FindPlayer findPlayer, int yDir)
		: base(findPlayer)
	{
		this.yDir = yDir;
		maxTimeBeforeAbort = 30f;
	}

	public override void update()
	{
		base.update();
		if (yDir == -1)
		{
			player.press("up");
		}
		else
		{
			player.press("down");
		}
	}

	public override bool exitCondition()
	{
		if (character == null)
		{
			return false;
		}
		if (findPlayer.nodePath.Count >= 1 && findPlayer.nextNode.neighbors.Any((NavMeshNeighbor n) => n.dropFromLadder))
		{
			return true;
		}
		if (!(character.charState is LadderClimb))
		{
			return !character.charState.inTransition();
		}
		return false;
	}
}
