using System;
using System.Collections.Generic;

namespace MMXOnline;

public class FindPlayer : AIState
{
	public NavMeshNode destNode;

	public NavMeshNode nextNode;

	public NavMeshNode prevNode;

	public NavMeshNeighbor neighbor;

	public NodeTransition nodeTransition;

	public List<NavMeshNode> nodePath;

	public float stuckTime;

	public float lastX;

	public float runIntoWallTime;

	public FindPlayer(Character character)
		: base(character)
	{
		facePlayer = false;
		shouldAttack = false;
		shouldDodge = false;
		randomlyChangeState = false;
		randomlyDash = true;
		randomlyJump = false;
		randomlyChangeWeapon = false;
		randomlyChargeWeapon = true;
		setDestNodePos();
	}

	public override void update()
	{
		base.update();
		if (nextNode == null)
		{
			base.ai.changeState(new FindPlayer(character));
			return;
		}
		if (nodeTransition != null)
		{
			nodeTransition.update();
			if (nodeTransition.failed)
			{
				base.ai.changeState(new FindPlayer(character));
				return;
			}
			if (!nodeTransition.completed)
			{
				return;
			}
		}
		float xDist = character.pos.x - nextNode.pos.x;
		if (MathF.Abs(xDist) > 2.5f)
		{
			if (xDist < 0f)
			{
				base.player.press("right");
			}
			else if (xDist > 0f)
			{
				base.player.press("left");
			}
			if (character.pos.x == lastX && character.grounded)
			{
				runIntoWallTime += Global.spf;
				if (runIntoWallTime > 2f)
				{
					setDestNodePos();
				}
			}
			lastX = character.pos.x;
			return;
		}
		int num;
		if (!character.grounded)
		{
			NavMeshNeighbor navMeshNeighbor = neighbor;
			if (navMeshNeighbor == null || !navMeshNeighbor.isDestNodeInAir)
			{
				num = ((character.charState is LadderClimb) ? 1 : 0);
				goto IL_0168;
			}
		}
		num = 1;
		goto IL_0168;
		IL_0168:
		bool isValidTransitionState = (byte)num != 0;
		if (Math.Abs(character.abstractedActor().pos.y - nextNode.pos.y) < 30f && isValidTransitionState)
		{
			goToNextNode();
			return;
		}
		stuckTime += Global.spf;
		if (stuckTime > 2f)
		{
			setDestNodePos();
		}
	}

	public void goToNextNode()
	{
		if (nextNode == destNode)
		{
			setDestNodePos();
		}
		else
		{
			prevNode = nextNode;
			nextNode = nodePath.PopFirst();
		}
		neighbor = prevNode?.getNeighbor(nextNode);
		if (neighbor != null)
		{
			List<NodeTransitionPhase> phases = neighbor.getNodeTransitionPhases(this);
			if (phases.Count > 0)
			{
				nodeTransition = new NodeTransition(phases);
			}
			else
			{
				nodeTransition = null;
			}
		}
	}

	public void setDestNodePos()
	{
		runIntoWallTime = 0f;
		stuckTime = 0f;
		if (Global.level.gameMode is Race)
		{
			destNode = Global.level.goalNode;
		}
		else if (Global.level.gameMode is CTF)
		{
			if (character.ctfFlag == null)
			{
				Flag targetFlag = null;
				if (base.player.alliance == 1)
				{
					targetFlag = Global.level.blueFlag;
				}
				else if (base.player.alliance == 0)
				{
					targetFlag = Global.level.redFlag;
				}
				destNode = Global.level.getClosestNodeInSight(targetFlag.pos);
				if (destNode == null)
				{
					destNode = Global.level.getRandomNode();
				}
			}
			else if (base.player.alliance == 0)
			{
				destNode = Global.level.blueFlagNode;
			}
			else if (base.player.alliance == 1)
			{
				destNode = Global.level.redFlagNode;
			}
		}
		else if (Global.level.gameMode is ControlPoints)
		{
			ControlPoint cp2 = Global.level.getCurrentControlPoint();
			if (cp2 == null)
			{
				destNode = Global.level.getRandomNode();
			}
			else
			{
				destNode = cp2.navMeshNode;
			}
		}
		else if (Global.level.gameMode is KingOfTheHill)
		{
			ControlPoint cp = Global.level.hill;
			destNode = cp.navMeshNode;
		}
		else
		{
			destNode = Global.level.getRandomNode();
		}
		if (Global.level.navMeshNodes.Count == 2)
		{
			nextNode = destNode;
		}
		else
		{
			nextNode = Global.level.getClosestNodeInSight(character.getCenterPos());
		}
		prevNode = null;
		if (nextNode != null)
		{
			nodePath = nextNode.getNodePath(destNode);
			nodePath.Remove(nextNode);
		}
	}
}
