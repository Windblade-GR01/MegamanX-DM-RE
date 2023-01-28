using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class RisingSpecterProj : Projectile
{
	public Point destPos;

	public float sinDampTime = 1f;

	public Anim muzzle;

	public Character character;

	public Point posOffset = new Point(0, 0);
	
	public Point destOffset = new Point(0, 0);

	public RisingSpecterProj(Weapon weapon, Point poi, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, poi, xDir, 0f, 4f, player, "empty", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.5f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		vel = default(Point);
		projId = 185;
		shouldVortexSuck = false;
		float destX = xDir * 150;
		float destY = -100f;
		Point toDestPos = new Point(destX, destY);
		pos = poi.addxy(destX * 0.0225f, destY * 0.0225f);
		destPos = pos.add(toDestPos);
		muzzle = new Anim(poi, "risingspecter_muzzle", xDir, null, destroyOnEnd: false, sendRpc: false, ownedByLocalPlayer: true, player.character);
		muzzle.angle = ((xDir == 1) ? toDestPos.angle : (toDestPos.angle + 180f));
		float ang = poi.directionTo(destPos).angle;
		List<Point> points = new List<Point>();
		if (xDir == 1)
		{
			float sideY2 = 30f * Helpers.cosd(ang);
			float sideX2 = -30f * Helpers.sind(ang);
			points.Add(new Point(poi.x - sideX2, poi.y - sideY2));
			points.Add(new Point(destPos.x - sideX2, destPos.y - sideY2));
			points.Add(new Point(destPos.x + sideX2, destPos.y + sideY2));
			points.Add(new Point(poi.x + sideX2, poi.y + sideY2));
		}
		else
		{
			float sideY = 30f * Helpers.cosd(ang);
			float sideX = 30f * Helpers.sind(ang);
			points.Add(new Point(destPos.x - sideX, destPos.y + sideY));
			points.Add(new Point(destPos.x + sideX, destPos.y - sideY));
			points.Add(new Point(poi.x + sideX, poi.y - sideY));
			points.Add(new Point(poi.x - sideX, poi.y + sideY));
		}
		base.globalCollider = new Collider(points, isTrigger: true, null, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, Point.zero);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		if (ownedByLocalPlayer && player.character != null) {
			character = player.character;
			posOffset.x = pos.x - player.character.pos.x;
			posOffset.y = pos.y - player.character.pos.y;
			destOffset.x = destPos.x - player.character.pos.x;
			destOffset.y = destPos.y - player.character.pos.y;
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		muzzle?.destroySelf();
	}

	public override void update() {
		base.update();
		if (ownedByLocalPlayer && character != null) {
			pos.x = character.pos.x + posOffset.x;
			pos.y = character.pos.y + posOffset.y;
			destPos.x = destOffset.x + character.pos.x;
			destPos.y = destOffset.y + character.pos.y;
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		Color col1 = new Color(116, 11, 237, 128);
		Color col2 = new Color(250, 62, 244, 192);
		Color col3 = new Color(240, 240, 240, byte.MaxValue);
		float sin = MathF.Sin(Global.time * 100f);
		float sinDamp = Helpers.clamp01(1f - time / maxTime);
		Point point = pos.directionToNorm(destPos);
		float jutX = point.x;
		float jutY = point.y;
		DrawWrappers.DrawLine(pos.x, pos.y, destPos.x, destPos.y, col1, (30f + sin * 15f) * sinDamp, 0L);
		DrawWrappers.DrawLine(pos.x - jutX * 2f, pos.y - jutY * 2f, destPos.x + jutX * 2f, destPos.y + jutY * 2f, col2, (20f + sin * 10f) * sinDamp, 0L);
		DrawWrappers.DrawLine(pos.x - jutX * 4f, pos.y - jutY * 4f, destPos.x + jutX * 4f, destPos.y + jutY * 4f, col3, (10f + sin * 5f) * sinDamp, 0L);
	}
}
