using System;
using SFML.Graphics;

namespace MMXOnline;

public class BoundBlasterAltProj : Projectile
{
	public int state;

	public Actor stuckActor;

	public bool isActorStuck;

	private const float circleRadius = 14f;

	private float circleTime;

	public BoundBlasterAltProj(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 2f, player, "boundblaster_alt_proj", 0, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		reflectable = true;
		reflectableByFlameBurner = true;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 2f;
		if (ownedByLocalPlayer)
		{
			Character character = player.character;
			if (character != null && character.isWhiteAxl())
			{
				maxTime *= 3f;
			}
		}
		//maxTime = float.MaxValue;
		projId = 218;
		if (ownedByLocalPlayer)
		{
			Global.level.boundBlasterAltProjs.Add(this);
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		circleTime += Global.spf * 10f;
		if (circleTime > 1f)
		{
			circleTime = 0f;
		}
		if (ownedByLocalPlayer)
		{
			if ((base.owner.character == null || base.owner.character.destroyed) && maxTime > 20f)
			{
				maxTime = 20f;
			}
			if (stuckActor != null && stuckActor.destroyed)
			{
				stuckActor = null;
				destroySelf();
			}
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
		if (stuckActor != null)
		{
			incPos(stuckActor.deltaPos);
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		Global.level.boundBlasterAltProjs.Remove(this);
	}

	public override void onHitWall(CollideData other)
	{
		stick(null);
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		stick(damagable as Actor);
	}

	public void stick(Actor stuckActor)
	{
		if (ownedByLocalPlayer && state == 0)
		{
			damager.damage = 0f;
			state = 1;
			vel = default(Point);
			this.stuckActor = stuckActor;
			isActorStuck = stuckActor != null;
			if (isActorStuck)
			{
				RPC.boundBlasterStick.sendRpc(netId, stuckActor?.netId, pos);
			}
			maxTime = Math.Max(20f, maxTime);
		}
	}

	public override void render(float x, float y)
	{
		if (!isActorStuck)
		{
			base.render(x, y);
		}
		Color col1 = new Color(74, 78, 221);
		if (Global.level.gameMode.isTeamMode && damager.owner.alliance == 1)
		{
			col1 = new Color(221, 78, 74);
		}
		DrawWrappers.DrawCircle(pos.x, pos.y, circleTime * 14f, filled: false, col1, 1f, zIndex, isWorldPos: true, col1);
	}
}
