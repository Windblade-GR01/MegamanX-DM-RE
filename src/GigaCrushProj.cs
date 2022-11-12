using SFML.Graphics;

namespace MMXOnline;

public class GigaCrushProj : Projectile
{
	public float radius = 10f;

	public GigaCrushProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 12f, player, "empty", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.4f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		vel = default(Point);
		projId = 73;
		shouldVortexSuck = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (isRunByLocalPlayer())
		{
			foreach (GameObject item in Global.level.getGameObjectArray())
			{
				Actor actor = item as Actor;
				IDamagable damagable = item as IDamagable;
				if (actor != null && damagable != null && damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, null) && !(actor.pos.distanceTo(pos) > radius + 15f))
				{
					damager.applyDamage(damagable, weakness: false, weapon, this, projId);
				}
			}
		}
		radius += Global.spf * 400f;
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		DrawWrappers.DrawCircle(pos.x + x, pos.y + y, radius, filled: false, Color.White, 5f, zIndex + 1, isWorldPos: true, Color.White);
	}
}
