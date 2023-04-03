using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class BoundBlasterProj : Projectile
{
	private float len;

	private float lenDelay;

	private float lastAngle;

	private const float circleRadius = 14f;

	private const float maxLen = 60f;

	private float partTime;

	public int bounces = 0;

	public BoundBlasterProj(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 1, player, "boundblaster_proj", 0, 0.1f, netProjId, player.ownedByLocalPlayer)
	{
		reflectable = true;
		reflectableByFlameBurner = true;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 1f;
		Character character = player.character;
		projId = 217;
		updateAngle();
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public void updateAngle()
	{
		base.angle = vel.angle;
	}

	public void reflectSide()
	{
		vel.x *= -1f;
		len = 0f;
		lenDelay = 0f;
		updateAngle();
	}

	public void onDeflect()
	{
		len = 0f;
		lenDelay = 0f;
		updateAngle();
	}

	public override void update()
	{
		if (!ownedByLocalPlayer)
		{
			if (destroyPosSet)
			{
				base.update();
				return;
			}
			vel.x = Helpers.cosd(base.angle.Value);
			vel.y = Helpers.sind(base.angle.Value);
			if (base.angle.Value != lastAngle)
			{
				len = 0f;
				lenDelay = 0f;
			}
			lastAngle = base.angle.Value;
		}
		if (lenDelay > 0.01f)
		{
			len += Global.spf * 300f;
			if (len > 60f)
			{
				len = 60f;
			}
		}
		lenDelay += Global.spf;
		partTime += Global.spf;
		if (partTime > 0.03f)
		{
			partTime = 0f;
			if (!Options.main.lowQualityParticles())
			{
				new BoundBlasterParticle(pos, Global.level.gameMode.isTeamMode && damager.owner.alliance == 1);
			}
		}
		if (ownedByLocalPlayer)
		{
			bool reflected = false;
			if (Global.level.checkCollisionPoint(pos.addxy(vel.x * Global.spf, 0f), new List<GameObject> { this })?.gameObject is Wall)
			{
				vel.x *= -1f;
				reflected = true;
			}
			if (Global.level.checkCollisionPoint(pos.addxy(0f, vel.y * Global.spf), new List<GameObject> { this })?.gameObject is Wall)
			{
				vel.y *= -1f;
				reflected = true;
			}
			if (reflected)
			{
				len = 0f;
				lenDelay = 0f;
				updateAngle();
				Player player = base.owner;
				if (bounces <= 4) {
					maxTime += 0.35f;
				}
				bounces++;
				if (player != null && player.character?.isWhiteAxl() == true)
				{
					increasePower();
				}
			}
		}
		base.update();
	}

	public void increasePower()
	{
		speed += 50f;
		//updateDamager(damager.damage + 0.5f);
	}

	public override void render(float x, float y)
	{
		if (Options.main.lowQualityParticles())
		{
			int oldXDir = xDir;
			xDir = 1;
			base.render(x, y);
			xDir = oldXDir;
			return;
		}
		Point point = vel.normalize();
		Color col1 = new Color(74, 78, 221);
		Color col2 = new Color(61, 113, byte.MaxValue);
		Color col3 = new Color(215, 244, byte.MaxValue);
		if (Global.level.gameMode.isTeamMode && damager.owner.alliance == 1)
		{
			col1 = new Color(221, 78, 74);
			col2 = new Color(byte.MaxValue, 113, 61);
			col3 = new Color(byte.MaxValue, 244, 215);
		}
		float xOff1 = 0f - point.x * len;
		float yOff1 = 0f - point.y * len;
		Point tail = new Point(pos.x + xOff1, pos.y + yOff1);
		Point head = new Point(pos.x, pos.y);
		Point tailToHead = tail.directionToNorm(head);
		Point tail2 = tail.add(tailToHead.times(2f));
		Point head2 = head.add(tailToHead.times(-2f));
		Point tail3 = tail.add(tailToHead.times(4f));
		Point head3 = head.add(tailToHead.times(-4f));
		DrawWrappers.DrawLine(tail3.x, tail3.y, head3.x, head3.y, col1, 6f, 0L);
		DrawWrappers.DrawLine(tail2.x, tail2.y, head2.x, head2.y, col2, 4f, 0L);
		DrawWrappers.DrawLine(tail.x, tail.y, head.x, head.y, col3, 2f, 0L);
	}
}
