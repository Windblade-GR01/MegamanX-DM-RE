using System;

namespace MMXOnline;

public class Command
{
	public string name;

	public bool offlineOnly;

	public Action<string[]> action;

	public Command(string name, Action<string[]> action, bool offlineOnly = true)
	{
		this.name = name;
		this.offlineOnly = offlineOnly;
		this.action = action;
	}
}
