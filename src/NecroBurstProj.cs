using SFML.Graphics;

namespace MMXOnline;

public class NecroBurstProj : Projectile
{
	public float radius = 10f;

	public float attackRadius => radius + 5f;

	public NecroBurstProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 6f, player, "empty", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.5f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		vel = default(Point);
		projId = 183;
		shouldVortexSuck = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();

		foreach (GameObject item in Global.level.getGameObjectArray()) {
			Actor actor = item as Actor;
			IDamagable damagable = item as IDamagable;
			if (actor != null && damagable != null && actor.ownedByLocalPlayer &&
				damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, null) &&
				actor.pos.distanceTo(pos) <= radius + 15f
			) {
				float dist = actor.getCenterPos().distanceTo(pos) - 10f;
				if (dist < 0) {
					dist = 0;
				} else if (dist > 125) {
					dist = 125;
				}
				float overrideDamage = MathF.Round(1f + 5f * (1f - dist / 125f));
				if (overrideDamage > 5) { overrideDamage = 5; }

				int overrideFlinch = 26;
				if (overrideDamage <= 1f) { overrideFlinch = 0; }
				else if (overrideDamage <= 2f) { overrideFlinch = 4; }
				else if (overrideDamage <= 3f) { overrideFlinch = 13; }
				else if (overrideDamage <= 4f) { overrideFlinch = 19; }
				damager.applyDamage(damagable, weakness: false, weapon, this, projId, overrideDamage, overrideFlinch);
			}
		}
		radius += Global.spf * 250f;
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		Color col = new Color(120, 232, 240, (byte)(164f - 164f * (time / maxTime)));
		Color col2 = new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(164f - 164f * (time / maxTime)));
		Color col3 = new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(224f - 224f * (time / maxTime)));
		DrawWrappers.DrawCircle(pos.x + x, pos.y + y, radius, filled: true, col, 5f, zIndex + 1);
		DrawWrappers.DrawCircle(pos.x + x, pos.y + y, radius * 0.5f, filled: true, col2, 5f, zIndex + 1);
		DrawWrappers.DrawCircle(pos.x + x, pos.y + y, radius, filled: false, col3, 5f, zIndex + 1, isWorldPos: true, col3);
	}
}
