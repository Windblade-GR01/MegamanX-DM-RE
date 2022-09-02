using System;

namespace MMXOnline;

public class DelayedAction
{
	public Action action;

	public float time;

	public DelayedAction(Action action, float time)
	{
		this.action = action;
		this.time = time;
	}
}
