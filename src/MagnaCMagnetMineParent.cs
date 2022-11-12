using System.Collections.Generic;

namespace MMXOnline;

public class MagnaCMagnetMineParent : Actor
{
	public List<MagnaCMagnetMineProj> pieces = new List<MagnaCMagnetMineProj>();

	private MagnaCentipede maverick;

	public float radius;

	public float targetRadius = 30f;

	public bool isComingBack;

	public Point originOffset;

	private float lerpProgress;

	public Actor target;

	public float range = 60f;

	public bool controlled;

	public float stabTime;

	public float stabInvert = 1f;

	public float stabInvertTime;

	public bool isStabInverting;

	public float stabInvertDest;

	public MagnaCMagnetMineParent(Point pos, MagnaCentipede maverick, bool ownedByLocalPlayer)
		: base("empty", pos, null, ownedByLocalPlayer, dontAddToLevel: false)
	{
		this.maverick = maverick;
		useGravity = false;
		originOffset = pos.subtract(maverick.pos);
		Player player = maverick.player;
		pieces.Add(new MagnaCMagnetMineProj(maverick.weapon, pos, new Point(-5 * maverick.xDir, -5f), 0f, player, player.getNextActorNetId(), rpc: true));
		pieces.Add(new MagnaCMagnetMineProj(maverick.weapon, pos, new Point(0f, 0f), 90f, player, player.getNextActorNetId(), rpc: true));
		pieces.Add(new MagnaCMagnetMineProj(maverick.weapon, pos, new Point(5 * maverick.xDir, 5f), 180f, player, player.getNextActorNetId(), rpc: true));
		pieces.Add(new MagnaCMagnetMineProj(maverick.weapon, pos, new Point(10 * maverick.xDir, 10f), 270f, player, player.getNextActorNetId(), rpc: true));
	}

	public void enableDamager(bool enable)
	{
		foreach (MagnaCMagnetMineProj piece in pieces)
		{
			piece.updateDamager(enable ? 4 : 0);
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		Helpers.decrementTime(ref stabTime);
		if (stabTime == 0f)
		{
			stabTime = 1f;
			stabInvertTime = Global.spf;
			if (target != null)
			{
				isStabInverting = true;
				stabInvertDest = ((stabInvert != 1f) ? 1 : (-1));
				enableDamager(enable: true);
			}
		}
		if (isStabInverting)
		{
			if (stabInvertDest == 1f)
			{
				stabInvert += Global.spf * 10f;
				if (stabInvert >= 1f)
				{
					stabInvert = 1f;
					isStabInverting = false;
					enableDamager(enable: false);
				}
			}
			else
			{
				stabInvert -= Global.spf * 10f;
				if (stabInvert <= -1f)
				{
					stabInvert = -1f;
					isStabInverting = false;
					enableDamager(enable: false);
				}
			}
		}
		foreach (MagnaCMagnetMineProj piece in pieces)
		{
			float radiusInvert = radius * stabInvert;
			float xOff = Helpers.cosd(piece.spinAngle) * radiusInvert;
			float yOff = Helpers.sind(piece.spinAngle) * radiusInvert;
			Point originalPos = pos.add(piece.originalOffset);
			Point targetPos2 = pos.addxy(xOff, yOff);
			piece.changePos(Point.lerp(originalPos, targetPos2, lerpProgress));
			piece.spinAngle += Global.spf * 360f;
		}
		if (!isComingBack && lerpProgress >= 1f && radius >= targetRadius && !controlled)
		{
			if (target != null)
			{
				if (target.destroyed)
				{
					target = null;
				}
				else if (target is Character chr && chr.player.isDead)
				{
					target = null;
				}
				else if (target.getCenterPos().distanceTo(maverick.getCenterPos()) > range)
				{
					target = null;
				}
			}
			if (target == null)
			{
				target = Global.level.getClosestTarget(maverick.getCenterPos(), maverick.player.alliance, checkWalls: false, range);
			}
			if (target != null)
			{
				Point targetPos = Point.lerp(pos, target.getCenterPos(), Global.spf * 10f);
				changePos(targetPos);
			}
		}
		if (!isComingBack)
		{
			if (radius < targetRadius)
			{
				radius += Global.spf * targetRadius * 2f;
				if (radius >= targetRadius)
				{
					radius = targetRadius;
				}
			}
			lerpProgress += Global.spf * 10f;
			if (lerpProgress > 1f)
			{
				lerpProgress = 1f;
			}
			return;
		}
		if (radius > 0f)
		{
			radius -= Global.spf * targetRadius * 2f;
			if (radius <= 0f)
			{
				radius = 0f;
			}
		}
		lerpProgress -= Global.spf * 10f;
		if (lerpProgress < 0f)
		{
			lerpProgress = 0f;
		}
	}

	public void comeBack()
	{
		isComingBack = true;
		float speed = 500f;
		Point destPos = maverick.pos.add(originOffset);
		moveToPos(destPos, speed);
		if (pos.distanceTo(destPos) < speed * Global.spf * 2f && lerpProgress < 0.25f)
		{
			maverick.playSound("magnacConnect", forcePlay: false, sendRpc: true);
			maverick.setNoTail(val: false);
			destroySelf();
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		foreach (MagnaCMagnetMineProj piece in pieces)
		{
			piece.destroySelf();
		}
		maverick.magnetMineParent = null;
	}
}
