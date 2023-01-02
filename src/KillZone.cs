using System.Collections.Generic;

namespace MMXOnline;

public class KillZone : Geometry
{
	public bool killInvuln;

	public float damage;

	public bool flinch;

	public float hitCooldown;

	public KillZone(string name, List<Point> points, bool killInvuln, float? damage, bool flinch, float hitCooldown)
		: base(name, points)
	{
		this.killInvuln = killInvuln;
		this.damage = damage ?? 2000f;
		this.flinch = flinch;
		this.hitCooldown = hitCooldown;
		base.collider.isTrigger = true;
	}

	public void applyDamage(IDamagable damagable)
	{
		if (!damagable.actor().ownedByLocalPlayer)
		{
			return;
		}
		if (damage == 2000f)
		{
			damagable.applyDamage(null, null, damage, null);
		}
		else
		{
			if ((damagable.projectileCooldown.ContainsKey("killzone") && damagable.projectileCooldown["killzone"] > 0f) || !damagable.canBeDamaged(-1, null, null) || damagable.isInvincible(null, null))
			{
				return;
			}
			damagable.projectileCooldown["killzone"] = hitCooldown;
			damagable.applyDamage(null, null, damage, null);
			if (damagable is Character chr)
			{
				chr.playSound(flinch ? "hurt" : "hit", forcePlay: false, sendRpc: true);
				chr.addRenderEffect(RenderEffectType.Hit, 0.05f, 0.1f);
				if (flinch)
				{
					chr.changeState(new Hurt(-chr.xDir, flinch ? 26 : 0, 0f));
				}
			}
			else
			{
				damagable.actor().playSound("hit", forcePlay: false, sendRpc: true);
				damagable.actor().addRenderEffect(RenderEffectType.Hit, 0.05f, 0.1f);
			}
		}
	}

	public void move(Point deltaPos)
	{
		Global.level.removeFromGridFast(this);
		for (int i = 0; i < base.collider._shape.points.Count; i++)
		{
			Point point = base.collider._shape.points[i];
			base.collider._shape.points[i] = point.add(deltaPos);
		}
		Global.level.addGameObjectToGrid(this);
	}
}
