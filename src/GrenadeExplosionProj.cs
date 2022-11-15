using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class GrenadeExplosionProj : Projectile
{
	public IDamagable directHit;

	public int directHitXDir;

	public int type;

	public List<int> rands;

	public GrenadeExplosionProj(Weapon weapon, Point pos, int xDir, Player player, int type, IDamagable directHit, int directHitXDir, ushort netProjId)
		: base(weapon, pos, xDir, 0f, 3f, player, (type == 1) ? "axl_grenade_explosion_hyper" : "axl_grenade_explosion2", 0, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		base.xDir = xDir;
		this.directHit = directHit;
		this.directHitXDir = directHitXDir;
		this.type = type;
		destroyOnHit = false;
		projId = 185;
		playSound("grenadeExplode");
		shouldShieldBlock = false;
		rands = new List<int>();
		for (int i = 0; i < 8; i++)
		{
			rands.Add(Helpers.randomRange(-22, 22));
		}
		if (type == 1)
		{
			damager.damage = 4f;
		}
		if (ownedByLocalPlayer)
		{
			rpcCreate(pos, base.owner, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (sprite.name == "axl_grenade_explosion_hyper")
		{
			xScale = 1.5f;
			yScale = 1.5f;
		}
		if (isAnimOver())
		{
			destroySelf();
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		float maxTime = ((type == 0) ? 0.15f : 0.2f);
		float len = ((type == 0) ? 10 : 15);
		if (time < maxTime)
		{
			for (int i = 0; i < 8; i++)
			{
				float angle = i * 45 + rands[i];
				float ox = len * time * 25f * Helpers.cosd(angle);
				float oy = len * time * 25f * Helpers.sind(angle);
				float ox2 = len * Helpers.cosd(angle);
				float oy2 = len * Helpers.sind(angle);
				DrawWrappers.DrawLine(pos.x + ox, pos.y + oy, pos.x + ox + ox2, pos.y + oy + oy2, Color.Yellow, 1f, zIndex);
			}
		}
	}

	public override DamagerMessage onDamage(IDamagable damagable, Player attacker)
	{
		if (damagable is Character character)
		{
			bool num = directHit == character;
			int directHitXDir = this.directHitXDir;
			bool isSelf = character == attacker.character;
			Point victimCenter = character.getCenterPos();
			Point bombCenter = pos;
			if (num)
			{
				bombCenter.x = victimCenter.x - (float)(directHitXDir * 5);
			}
			Point dirTo = bombCenter.directionTo(victimCenter);
			float distFactor = Helpers.clamp01(1f - bombCenter.distanceTo(victimCenter) / 60f);
			if (isSelf)
			{
				character.vel.y += dirTo.y * 10f * distFactor;
			}
			else
			{
				character.vel.y = dirTo.y * 10f * distFactor;
			}
			if (character == attacker.character)
			{
				character.xSwingVel += dirTo.x * 10f * distFactor;
				float damage = damager.damage;
				/*if (character.isWhiteAxl())
				{
					damage = 0f;
				}*/
				return new DamagerMessage
				{
					damage = damage,
					flinch = 0
				};
			}
			character.xPushVel = dirTo.x * 10f * distFactor;
		}
		return null;
	}
}
