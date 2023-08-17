using System.Collections.Generic;

namespace MMXOnline;

public class NavMeshNeighbor
{
	public NavMeshNode baseNode;

	public NavMeshNode neighborNode;

	public int ladderDir;

	public int wallDir;

	public int platformJumpDir;

	public int platformJumpDirDist;

	public bool dropFromLadder;

	public string includeJumpZones;

	public bool isDestNodeInAir;

	public bool dash;

	public float movingPlatXDist;

	public NavMeshNeighbor(NavMeshNode baseNode, NavMeshNode neighborNode, dynamic neighborJson)
	{
		this.baseNode = baseNode;
		this.neighborNode = neighborNode;
		ladderDir = Helpers.convertDynamicToDir(neighborJson.ladderDir);
		wallDir = Helpers.convertDynamicToDir(neighborJson.wallDir);
		platformJumpDir = Helpers.convertDynamicToDir(neighborJson.platformJumpDir);
		platformJumpDirDist = neighborJson.platformJumpDirDist ?? ((object)30);
		dropFromLadder = neighborJson.dropFromLadder ?? ((object)false);
		includeJumpZones = neighborJson.includeJumpZones ?? null;
		isDestNodeInAir = neighborJson.isDestNodeInAir ?? ((object)false);
		movingPlatXDist = neighborJson.movingPlatXDist ?? ((object)60);
		dash = neighborJson.dash ?? ((object)false);
	}
 
	public bool isJumpZoneExcluded(string jumpZoneName)
	{
		if (includeJumpZones == null)
		{
			return false;
		}
		if (includeJumpZones == "")
		{
			return true;
		}
		string[] array = includeJumpZones.Split(',');
		foreach (string includeJumpZonePiece in array)
		{
			if (jumpZoneName.EndsWith(includeJumpZonePiece))
			{
				return false;
			}
		}
		return true;
	}

	public List<NodeTransitionPhase> getNodeTransitionPhases(FindPlayer findPlayer)
	{
		List<NodeTransitionPhase> phases = new List<NodeTransitionPhase>();
		if (findPlayer?.player == null || findPlayer.player.character == null)
		{
			return phases;
		}
		if (baseNode.isMovingPlatform || neighborNode.isMovingPlatform)
		{
			phases.Add(new JumpToMovingPlatformNTP(findPlayer, movingPlatXDist));
		}
		else if (ladderDir != 0)
		{
			phases.Add(new EnterLadderNTP(findPlayer, ladderDir));
			phases.Add(new ClimbLadderNTP(findPlayer, ladderDir));
		}
		else if (wallDir != 0)
		{
			phases.Add(new ClimbWallNTP(findPlayer, wallDir));
		}
		else if (platformJumpDir != 0)
		{
			phases.Add(new JumpToPlatformNTP(findPlayer, platformJumpDir, platformJumpDirDist));
		}
		else if (dropFromLadder)
		{
			phases.Add(new DropFromLadderNTP(findPlayer));
		}
		else if (dash)
		{
			phases.Add(new DashNTP(findPlayer));
		}
		return phases;
	}
}
