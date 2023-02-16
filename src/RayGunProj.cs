using SFML.Graphics;

namespace MMXOnline;

public class RayGunProj : Projectile
{
	private float len;

	private float lenDelay;

	private float lastAngle;

	private const float maxLen = 50f;

	public RayGunProj(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, ushort netProjId)
		: base(weapon, pos, xDir, 400f, 1f, player, "axl_raygun_laser", 0, 0.125f, netProjId, player.ownedByLocalPlayer)
	{
		reflectable = true;
		//if (player != null && player.character?.isWhiteAxl() == true) i think these don't even work
		//{
		//	speed = 525f;
		//	damager.hitCooldown = 0f;
		//	maxTime *= 1.5f;
		//	reflectable = false;
		//}
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 0.35f;
		projId = 207;
		updateAngle();
	}

	public void updateAngle()
	{
		base.angle = vel.angle;
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			if (destroyPosSet)
			{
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
			if (len > 50f)
			{
				len = 50f;
			}
		}
		lenDelay += Global.spf;
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer)
		{
			destroySelf();
		}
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

	public override void render(float x, float y)
	{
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
		float sin = MathF.Sin(Global.time * 42.5f);
		if (!Options.main.lowQualityParticles())
		{
			DrawWrappers.DrawLine(pos.x + xOff1, pos.y + yOff1, pos.x, pos.y, col1, 4f + sin, 0L);
			DrawWrappers.DrawLine(pos.x + xOff1, pos.y + yOff1, pos.x, pos.y, col2, 2f + sin, 0L);
			DrawWrappers.DrawLine(pos.x + xOff1, pos.y + yOff1, pos.x, pos.y, col3, 1f + sin, 0L);
		}
		else
		{
			DrawWrappers.DrawLine(pos.x + xOff1, pos.y + yOff1, pos.x, pos.y, col3, 2f + sin, 0L);
		}
	}
}
