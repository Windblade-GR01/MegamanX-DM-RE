using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class BeeSwarm
{
	public Character character;

	public List<BeeCursorAnim> beeCursors = new List<BeeCursorAnim>();

	private int currentIndex;

	private float currentTime;

	private const float beeCooldown = 0.5f;

	public BeeSwarm(Character character)
	{
		this.character = character;
		beeCursors = new List<BeeCursorAnim>
		{
			new BeeCursorAnim(getCursorStartPos(0), character),
			new BeeCursorAnim(getCursorStartPos(1), character),
			new BeeCursorAnim(getCursorStartPos(2), character),
			new BeeCursorAnim(getCursorStartPos(3), character)
		};
	}

	public Point getCursorStartPos(int index)
	{
		Point cPos = character.getCenterPos();
		return index switch
		{
			0 => cPos.addxy(-15f, -17f), 
			1 => cPos.addxy(15f, -17f), 
			2 => cPos.addxy(-15f, 17f), 
			_ => cPos.addxy(15f, 17f), 
		};
	}

	public Actor getAvailableTarget()
	{
		Point centerPos = character.getCenterPos();
		foreach (Actor target in Global.level.getTargets(centerPos, character.player.alliance, checkWalls: true, ParasiticBomb.beeRange))
		{
			if (!beeCursors.Any((BeeCursorAnim b) => b.target == target))
			{
				return target;
			}
		}
		return null;
	}

	public void update()
	{
		currentTime -= Global.spf;
		if (currentTime <= 0f)
		{
			Actor target = getAvailableTarget();
			if (target != null)
			{
				beeCursors[currentIndex].target = target;
				currentTime = 0.5f;
				currentIndex++;
				if (currentIndex > 3)
				{
					currentIndex = 0;
				}
			}
		}
		for (int i = 0; i < beeCursors.Count; i++)
		{
			if (beeCursors[i].state < 2)
			{
				beeCursors[i].pos = getCursorStartPos(i);
			}
			if (beeCursors[i].state == 4)
			{
				beeCursors[i] = new BeeCursorAnim(getCursorStartPos(i), character);
			}
		}
		if (shouldDestroy())
		{
			destroy();
		}
	}

	public bool shouldDestroy()
	{
		if (!character.player.input.isHeld("shoot", character.player))
		{
			return true;
		}
		if (!(character.player.weapon is ParasiticBomb) && !(character.player.weapon is HyperBuster))
		{
			return true;
		}
		if (character.player.weapon is ParasiticBomb && character.player.weapon.ammo == 0f)
		{
			return true;
		}
		return false;
	}

	public void destroy()
	{
		foreach (BeeCursorAnim beeCursor in beeCursors)
		{
			beeCursor.destroySelf();
		}
		beeCursors.Clear();
		character.beeSwarm = null;
	}
}
