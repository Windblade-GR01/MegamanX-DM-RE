using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class KaiserSigmaBeamProj : Projectile
{
	public float beamAngle;

	public float beamWidth;

	private const float beamLen = 150f;

	private const float maxBeamTime = 2f;

	public KaiserSigmaBeamProj(Weapon weapon, Point pos, int xDir, bool isUp, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 2f, player, "empty", 13, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 390;
		setIndestructableProperties();
		if (ownedByLocalPlayer)
		{
			if (xDir == 1 && !isUp)
			{
				beamAngle = 45f;
			}
			if (xDir == -1 && !isUp)
			{
				beamAngle = 135f;
			}
			if (xDir == -1 && isUp)
			{
				beamAngle = 225f;
			}
			if (xDir == 1 && isUp)
			{
				beamAngle = 315f;
			}
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (base.globalCollider == null)
		{
			base.globalCollider = new Collider(getPoints(), isTrigger: true, null, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, new Point(0f, 0f));
		}
		else
		{
			changeGlobalCollider(getPoints());
		}
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (time < 1f)
		{
			beamWidth += Global.spf * 20f;
		}
		else if (time >= 1f && time < 3f)
		{
			beamWidth = 20f;
			if (base.owner.input.isPressed("shoot", base.owner))
			{
				time = 3f;
			}
		}
		else if (time >= 3f && time < 4f)
		{
			beamWidth -= Global.spf * 20f;
		}
		else if (time >= 4f)
		{
			destroySelf();
		}
	}

	public List<Point> getPoints()
	{
		float ang1 = beamAngle - beamWidth;
		float ang2 = beamAngle + beamWidth;
		Point pos1 = new Point(150f * Helpers.cosd(ang1), 150f * Helpers.sind(ang1));
		Point pos2 = new Point(150f * Helpers.cosd(ang2), 150f * Helpers.sind(ang2));
		return new List<Point>
		{
			pos,
			pos.add(pos1),
			pos.add(pos2)
		};
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		DrawWrappers.DrawPolygon(color: new Color(132, 132, 231), points: getPoints(), fill: true, depth: -2000000L);
	}
}
