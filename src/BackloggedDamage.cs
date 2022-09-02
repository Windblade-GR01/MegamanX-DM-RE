using System;

namespace MMXOnline;

public class BackloggedDamage
{
	public ushort actorId;

	public Action<Actor> damageAction;

	public float time;

	public BackloggedDamage(ushort actorId, Action<Actor> damageAction)
	{
		this.actorId = actorId;
		this.damageAction = damageAction;
	}
}
