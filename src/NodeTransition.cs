using System.Collections.Generic;

namespace MMXOnline;

public class NodeTransition
{
	public List<NodeTransitionPhase> phases;

	public int currentPhaseIndex;

	public bool completed;

	public bool failed;

	public NodeTransitionPhase currentPhase => phases[currentPhaseIndex];

	public NodeTransition(List<NodeTransitionPhase> phases)
	{
		this.phases = phases;
	}

	public void update()
	{
		currentPhase.update();
		if (currentPhase.time > currentPhase.maxTimeBeforeAbort)
		{
			failed = true;
		}
		else if (currentPhase.exitCondition())
		{
			if (currentPhaseIndex < phases.Count - 1)
			{
				currentPhaseIndex++;
			}
			else
			{
				completed = true;
			}
		}
	}
}
