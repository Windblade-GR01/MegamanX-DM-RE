using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class HexaInvoluteProj : Projectile
{
	public Point destPos;

	public float sinDampTime = 1f;

	public Anim muzzle;

	private float radius = 120f;

	public float ang;

	private SoundWrapper sound;

	private float soundCooldown;

	public List<HexaInvolutePart> parts = new List<HexaInvolutePart>();

	private float partCooldown;

	public HexaInvoluteProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "empty", 26, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 187;
		setIndestructableProperties();
		sprite.hitboxes = new List<Collider>();
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && base.owner.character != null)
		{
			incPos(base.owner.character.deltaPos);
		}
		for (int i = parts.Count - 1; i >= 0; i--)
		{
			parts[i].time += Global.spf;
			if (parts[i].time > parts[i].maxTime)
			{
				parts.RemoveAt(i);
			}
		}
		Helpers.decrementTime(ref soundCooldown);
		if (soundCooldown == 0f)
		{
			sound = base.owner.character?.playSound("plasmaGunAlt");
			soundCooldown = 2.259f;
		}
		if (ownedByLocalPlayer)
		{
			ang += Global.spf * 45f;
			ang = Helpers.to360(ang);
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		Helpers.decrementTime(ref partCooldown);
		for (int i = 0; i < 6; i++)
		{
			Point origin = pos;
			Point dest = pos.addxy(Helpers.cosd(ang + (float)(i * 60)) * radius, Helpers.sind(ang + (float)(i * 60)) * radius);
			CollideData hitPoint = Global.level.raycast(pos, dest, Helpers.wallTypeList);
			if (hitPoint != null)
			{
				dest = hitPoint.getHitPointSafe();
			}
			drawLine(origin, dest);
			Collider hitbox = getHitbox(origin, dest);
			if (sprite.hitboxes.InRange(i))
			{
				sprite.hitboxes[i] = hitbox;
			}
			else
			{
				sprite.hitboxes.Add(hitbox);
			}
			if (partCooldown == 0f && !Options.main.lowQualityParticles())
			{
				parts.Add(new HexaInvolutePart(dest));
			}
		}
		if (partCooldown == 0f && !Options.main.lowQualityParticles())
		{
			parts.Add(new HexaInvolutePart(pos));
		}
		foreach (HexaInvolutePart part in parts)
		{
			Point partPos = part.getPos();
			float partSize = part.getRadius();
			if (Global.level.gameMode.isTeamMode && damager.owner.alliance == 1)
			{
				Global.sprites["vilemk5_super_part2"].draw(0, partPos.x, partPos.y, 1, 1, null, part.getAlpha(), partSize, partSize, zIndex + 1);
			}
			else
			{
				Global.sprites["vilemk5_super_part"].draw(0, partPos.x, partPos.y, 1, 1, null, part.getAlpha(), partSize, partSize, zIndex + 1);
			}
		}
	}

	public Collider getHitbox(Point origin, Point dest)
	{
		List<Point> obj = new List<Point> { origin, dest };
		Point dirTo = origin.directionTo(dest);
		dest = dest.add(dirTo.leftNormal().normalize().times(5f));
		obj.Add(dest);
		dest = dest.subtract(dirTo);
		obj.Add(dest);
		return new Collider(obj, isTrigger: true, null, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, Point.zero);
	}

	public List<Point> getNodes(Point origin, Point dest)
	{
		List<Point> nodes = new List<Point>();
		int nodeCount = 8;
		Point dirTo = origin.directionTo(dest).normalize();
		float len = origin.distanceTo(dest);
		Point lastNode = origin;
		for (int i = 0; i <= nodeCount; i++)
		{
			Point node = ((i == 0) ? lastNode : lastNode.add(dirTo.times(len / 8f)));
			Point randNode = node;
			if (i > 0 && i < nodeCount)
			{
				randNode = node.addRand(10, 10);
			}
			nodes.Add(randNode);
			lastNode = node;
		}
		return nodes;
	}

	public void drawLine(Point origin, Point dest)
	{
		Color col1 = new Color(74, 78, 221);
		Color col2 = new Color(61, 113, byte.MaxValue);
		Color col3 = new Color(245, 252, byte.MaxValue);
		if (Global.level.gameMode.isTeamMode && damager.owner.alliance == 1)
		{
			col1 = new Color(221, 78, 74);
			col2 = new Color(byte.MaxValue, 113, 61);
			col3 = new Color(byte.MaxValue, 245, 240);
		}
		float sin = MathF.Sin(Global.time * 30f);
		List<Point> nodes = getNodes(origin, dest);
		for (int i = 1; i < nodes.Count; i++)
		{
			Point startPos = nodes[i - 1];
			Point endPos = nodes[i];
			if (Options.main.lowQualityParticles())
			{
				DrawWrappers.DrawLine(startPos.x, startPos.y, endPos.x, endPos.y, col3, 2f + sin, 0L);
				continue;
			}
			DrawWrappers.DrawLine(startPos.x, startPos.y, endPos.x, endPos.y, col1, 4f + sin, 0L);
			DrawWrappers.DrawLine(startPos.x, startPos.y, endPos.x, endPos.y, col2, 3f + sin, 0L);
			DrawWrappers.DrawLine(startPos.x, startPos.y, endPos.x, endPos.y, col3, 2f + sin, 0L);
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		muzzle?.destroySelf();
		if (sound != null && Global.sounds.Contains(sound))
		{
			sound.sound.Stop();
			sound.sound.Dispose();
			Global.sounds.Remove(sound);
			sound = null;
		}
	}
}
