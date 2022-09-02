using System.Collections.Generic;

namespace MMXOnline;

public class BubbleAnim : Anim
{
	public BubbleAnim(Point pos, string spriteName, ushort? netId = null, bool sendRpc = false, bool ownedByLocalPlayer = true)
		: base(pos, spriteName, 1, netId, destroyOnEnd: true, sendRpc, ownedByLocalPlayer)
	{
		vel.y = -50f;
		ttl = 2f;
	}

	public override void update()
	{
		base.update();
		if (!isUnderwater())
		{
			destroySelf();
		}
		else if (sprite.name == "bubbles")
		{
			CollideData col = Global.level.checkCollisionPoint(pos, new List<GameObject>());
			if (col != null && col.gameObject is Wall)
			{
				destroySelf();
			}
		}
	}
}
