using System;
using System.Collections.Generic;

namespace MMXOnline;

public class ChillPIceProj : Projectile
{
	public int type;

	public Character hitChar;

	private bool hit;

	public ChillPIceProj(Weapon weapon, Point pos, int xDir, Player player, int type, ushort netProjId, Character hitChar = null, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 2f, player, "chillp_proj_ice", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 241;
		maxTime = 0.75f;
		reflectableByFlameBurner = true;
		this.hitChar = hitChar;
		this.type = type;
		base.collider.wallOnly = true;
		isShield = true;
		if (type == 1)
		{
			useGravity = true;
			vel.x *= 0.75f;
			vel.y = -50f;
			maxTime = 1f;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		onHit();
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (type == 1 && other.hitData.normal.HasValue)
		{
			Point normal = other.hitData.normal.Value;
			if (normal.y != 0f && normal.x == 0f)
			{
				vel.y *= -0.5f;
				return;
			}
		}
		onHit();
		destroySelf();
	}

	public void onHit()
	{
		if (!ownedByLocalPlayer || hit)
		{
			return;
		}
		hit = true;
		Func<float> yVel = () => Helpers.randomRange(-150, -50);
		foreach (Anim item in new List<Anim>
		{
			new Anim(pos.addxy(-5f, 0f), "chillp_anim_ice_piece", 1, base.owner.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
			{
				vel = new Point(-50f, yVel())
			},
			new Anim(pos.addxy(-5f, 0f), "chillp_anim_ice_piece", 1, base.owner.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
			{
				vel = new Point(-100f, yVel())
			},
			new Anim(pos.addxy(5f, 0f), "chillp_anim_ice_piece", 1, base.owner.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
			{
				vel = new Point(50f, yVel())
			},
			new Anim(pos.addxy(5f, 0f), "chillp_anim_ice_piece", 1, base.owner.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
			{
				vel = new Point(100f, yVel())
			}
		})
		{
			item.frameSpeed = 0f;
			item.useGravity = true;
			item.ttl = 1f;
		}
		playSound("freezebreak2", forcePlay: false, sendRpc: true);
	}
}
