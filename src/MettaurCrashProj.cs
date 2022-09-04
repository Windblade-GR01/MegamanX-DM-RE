using SFML.Graphics;

namespace MMXOnline;

public class MettaurCrashProj : Projectile
{
	public MettaurCrashProj(Weapon weapon, Point pos, Player player, Point bulletDir, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 600f, 1f, player, "axl_bullet", 0, 0.1f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "axl_bullet_fade";
		projId = 175;
		pixelPerfectRotation = true;
		base.angle = bulletDir.angle;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 0.22f;
		reflectable = true;
		destroyOnHit = false;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void render(float x, float y)
	{
		DrawWrappers.DrawLine(pos.x, pos.y, pos.x + deltaPos.normalize().x * 10f, pos.y + deltaPos.normalize().y * 10f, Color.Yellow, 2f, 0L);
	}
}
