using System;
using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class ControlPoint : Actor
{
	public int alliance;

	public int num;

	public bool isInit;

	public bool locked;

	public bool captured;

	public float redCaptureTime;

	public float blueCaptureTime;

	public float redRemainingTime = 180f;

	public float blueRemainingTime = 180f;

	public float captureTime;

	public float maxCaptureTime = 30f;

	public float awardTime;

	public List<Character> chrsOnPoint = new List<Character>();

	public List<Character> defenders = new List<Character>();

	public List<Character> attackers = new List<Character>();

	public NavMeshNode navMeshNode;

	public bool isHill;

	private const float captureSpeed = 1f;

	public float yOff;

	public byte hillAttackerCountSync;

	public int attackerCount;

	public int defenderCount;

	public ControlPoint(int alliance, Point pos, int num, bool isHill, float maxCaptureTime, float awardTime, ushort netId, bool ownedByLocalPlayer)
		: base("capture_point", pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		this.alliance = alliance;
		locked = num != 1;
		this.num = num;
		this.isHill = isHill;
		useGravity = false;
		setzIndex(-2000002L);
		this.maxCaptureTime = maxCaptureTime;
		this.awardTime = awardTime;
		sprite.frameSpeed = 0f;
	}

	public override void onStart()
	{
		isInit = true;
		CollideData hit = Global.level.raycast(pos.addxy(0f, -10f), pos.addxy(0f, 60f), new List<Type> { typeof(Wall) });
		pos = hit.hitData.hitPoint.Value.addxy(0f, 2f + yOff);
	}

	public override void preUpdate()
	{
		base.preUpdate();
		if (ownedByLocalPlayer)
		{
			chrsOnPoint.Clear();
			defenders.Clear();
			attackers.Clear();
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
		if (attacked())
		{
			addRenderEffect(RenderEffectType.InvisibleFlash);
		}
		else
		{
			removeRenderEffect(RenderEffectType.InvisibleFlash);
		}
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (alliance == 1)
		{
			sprite.frameIndex = (locked ? 2 : 0);
		}
		else if (alliance == 0)
		{
			sprite.frameIndex = ((!locked) ? 1 : 3);
		}
		else
		{
			sprite.frameIndex = 8;
		}
		if (captured)
		{
			sync();
			return;
		}
		chrsOnPoint.RemoveAll((Character c) => c?.player == null);
		defenders = chrsOnPoint.Where((Character c) => c.player.alliance == alliance && canDefend(c)).ToList();
		attackers = chrsOnPoint.Where((Character c) => c.player.alliance != alliance && canAttack(c)).ToList();
		if (attacked())
		{
			addRenderEffect(RenderEffectType.InvisibleFlash);
		}
		else
		{
			removeRenderEffect(RenderEffectType.InvisibleFlash);
		}
		if (attacked())
		{
			int attackerAlliance = attackers[0].player.alliance;
			float decisiveCaptureTime = 0f;
			if (alliance == 2)
			{
				switch (attackerAlliance)
				{
				case 1:
					if (blueCaptureTime > 0f)
					{
						blueCaptureTime -= Global.spf * (float)attackers.Count * 1f;
						if (blueCaptureTime < 0f)
						{
							blueCaptureTime = 0f;
						}
						decisiveCaptureTime = blueCaptureTime;
					}
					else
					{
						redCaptureTime += Global.spf * (float)attackers.Count * 1f;
						decisiveCaptureTime = redCaptureTime;
					}
					break;
				case 0:
					if (redCaptureTime > 0f)
					{
						redCaptureTime -= Global.spf * (float)attackers.Count * 1f;
						if (redCaptureTime < 0f)
						{
							redCaptureTime = 0f;
						}
						decisiveCaptureTime = redCaptureTime;
					}
					else
					{
						blueCaptureTime += Global.spf * (float)attackers.Count * 1f;
						decisiveCaptureTime = blueCaptureTime;
					}
					break;
				}
			}
			else
			{
				captureTime += Global.spf * (float)attackers.Count * 1f;
				decisiveCaptureTime = captureTime;
			}
			if (decisiveCaptureTime >= maxCaptureTime)
			{
				if (!isHill)
				{
					captured = true;
					locked = true;
					captureTime = maxCaptureTime;
					Global.level.gameMode.remainingTime += awardTime;
					if (Global.level.gameMode.remainingTime < 120f)
					{
						Global.level.gameMode.remainingTime = 120f;
					}
				}
				else
				{
					captureTime = 0f;
					blueCaptureTime = 0f;
					redCaptureTime = 0f;
					if (attackerAlliance == 1)
					{
						Global.level.gameMode.remainingTime = redRemainingTime;
					}
					else
					{
						Global.level.gameMode.remainingTime = blueRemainingTime;
					}
				}
				int index = Global.level.controlPoints.IndexOf(this);
				if (Global.level.controlPoints.Count > index + 1)
				{
					Global.level.controlPoints[index + 1].locked = false;
				}
				alliance = attackerAlliance;
				Global.level.gameMode.addKillFeedEntry(new KillFeedEntry(GameMode.getTeamName(attackerAlliance) + " captured point", 0), sendRpc: true);
			}
		}
		else if (!contested())
		{
			float overTimeFactor = ((!(Global.level.gameMode.remainingTime <= 0f)) ? 1 : 4);
			redCaptureTime = Helpers.clampMin0(redCaptureTime - Global.spf * overTimeFactor);
			blueCaptureTime = Helpers.clampMin0(blueCaptureTime - Global.spf * overTimeFactor);
			captureTime = Helpers.clampMin0(captureTime - Global.spf * overTimeFactor);
		}
		if (isHill)
		{
			if (alliance == 1)
			{
				Helpers.decrementTime(ref redRemainingTime);
			}
			else if (alliance == 0)
			{
				Helpers.decrementTime(ref blueRemainingTime);
			}
		}
		sync();
	}

	public void sync()
	{
		if (Global.isHost && Global.isOnFrame(30))
		{
			Global.serverClient?.rpc(RPC.syncControlPoints, (byte)(num - 1), (byte)alliance, (byte)MathF.Round(captureTime), (byte)((!captured) ? ((byte)attackers.Count) : 0), (byte)((!captured) ? ((byte)defenders.Count) : 0), (byte)(locked ? 1 : 0), (byte)(captured ? 1 : 0), (byte)MathF.Round(redCaptureTime), (byte)MathF.Round(blueCaptureTime), (byte)MathF.Round(redRemainingTime), (byte)MathF.Round(blueRemainingTime), hillAttackerCountSync);
		}
	}

	public string getHillText()
	{
		if (Global.isHost)
		{
			if (attacked())
			{
				hillAttackerCountSync = (byte)getAttackerCount();
				return $"{getAttackerCount()}x";
			}
			if (contested())
			{
				hillAttackerCountSync = byte.MaxValue;
				return $"blocked";
			}
			hillAttackerCountSync = 0;
			return "";
		}
		if (hillAttackerCountSync == byte.MaxValue)
		{
			return $"blocked";
		}
		if (hillAttackerCountSync > 0)
		{
			return $"{hillAttackerCountSync}x";
		}
		return "";
	}

	public bool contested()
	{
		if (alliance == 2)
		{
			if (attackers.Any((Character a) => a.player.alliance == 1))
			{
				return attackers.Any((Character a) => a.player.alliance == 0);
			}
			return false;
		}
		if (!Global.isHost)
		{
			if (defenderCount > 0)
			{
				return attackerCount > 0;
			}
			return false;
		}
		if (defenders.Count > 0)
		{
			return attackers.Count > 0;
		}
		return false;
	}

	public bool attacked()
	{
		if (isHill && alliance == 2 && contested())
		{
			return false;
		}
		if (!Global.isHost)
		{
			if (defenderCount == 0)
			{
				return attackerCount > 0;
			}
			return false;
		}
		if (defenders.Count == 0)
		{
			return attackers.Count > 0;
		}
		return false;
	}

	public int getAttackerCount()
	{
		if (!Global.isHost)
		{
			return attackerCount;
		}
		return attackers.Count;
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		Collider otherCollider = other.otherCollider;
		if ((otherCollider == null || otherCollider.flag != 0) && ownedByLocalPlayer && !captured && !locked && other.gameObject is Character chr && !chrsOnPoint.Contains(chr))
		{
			chrsOnPoint.Add(chr);
		}
	}

	public bool canDefend(Character c)
	{
		if (c.player.isDisguisedAxl)
		{
			return false;
		}
		return true;
	}

	public bool canAttack(Character c)
	{
		if (c.player.isDisguisedAxl)
		{
			return false;
		}
		return true;
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		float drawX = pos.x + x;
		float drawY = pos.y + y;
		if (alliance == 2)
		{
			sprite.draw(9, drawX, drawY, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
		}
		else
		{
			sprite.draw(base.frameIndex + 4, drawX, drawY, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
		}
	}
}
