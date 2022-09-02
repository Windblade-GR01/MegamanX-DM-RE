using SFML.Graphics;

namespace MMXOnline;

public class NecroBurstProj : Projectile
{
	public float radius = 10f;

	public float attackRadius => radius + 15f;

	public NecroBurstProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 6f, player, "empty", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.5f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		vel = default(Point);
		projId = 151;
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
				bool isHurtSelf = (item as Character)?.player == damager.owner;
				if (actor == null || damagable == null || (!isHurtSelf && !damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, null)))
				{
					continue;
				}
				float dist = actor.colliderCenterPos.distanceTo(pos);
				if (!(dist > attackRadius))
				{
					float overrideDamage = 4 + MathF.Round(4f * (1f - Helpers.clampMin0(dist / 200f)));
					int overrideFlinch = 26;
					if (overrideDamage == 6f)
					{
						overrideFlinch = 19;
					}
					if (overrideDamage <= 5f)
					{
						overrideFlinch = 13;
					}
					if (overrideDamage == 4f)
					{
						overrideFlinch = 0;
					}
					if (isHurtSelf)
					{
						overrideFlinch = 0;
					}
					damager.applyDamage(damagable, weakness: false, weapon, this, projId, overrideDamage, overrideFlinch);
				}
			}
		}
		radius += Global.spf * 400f;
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
