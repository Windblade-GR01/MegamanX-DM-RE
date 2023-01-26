using System;

namespace MMXOnline;

public class BoomerKBoomerangProj : Projectile
{
	public float angleDist;

	public float turnDir = 1f;

	public Pickup pickup;

	public float maxSpeed = 400f;

	private float returnTime = 0.15f;

	public BoomerKuwanger maverick;

	public BoomerKBoomerangProj(Weapon weapon, Point pos, int xDir, BoomerKuwanger maverick, float throwDirAngle, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 250f, 3f, player, "boomerk_proj_horn", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 256;
		base.angle = throwDirAngle;
		this.maverick = maverick;
		if (xDir == -1)
		{
			base.angle = -180f - base.angle;
		}
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (!ownedByLocalPlayer || destroyed)
		{
			return;
		}
		if (other.gameObject is Pickup && pickup == null)
		{
			pickup = other.gameObject as Pickup;
			if (!pickup.ownedByLocalPlayer)
			{
				pickup.takeOwnership();
				RPC.clearOwnership.sendRpc(pickup.netId);
			}
		}
		BoomerKuwanger bk = other.gameObject as BoomerKuwanger;
		if (time > returnTime && bk != null && bk.player == damager.owner)
		{
			if (pickup != null)
			{
				pickup.changePos(bk.pos);
			}
			bk.bald = false;
			bk.changeSpriteFromName("catch", resetFrame: true);
			destroySelf();
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (!destroyed && pickup != null)
		{
			pickup.collider.isTrigger = true;
			pickup.useGravity = false;
			pickup.changePos(pos);
		}
		if (time > returnTime)
		{
			if (angleDist < 180f)
			{
				float angInc = (float)(-xDir) * turnDir * Global.spf * maxSpeed;
				base.angle += angInc;
				angleDist += MathF.Abs(angInc);
				vel.x = Helpers.cosd(base.angle.Value) * maxSpeed;
				vel.y = Helpers.sind(base.angle.Value) * maxSpeed;
			}
			else if (maverick != null && !maverick.destroyed)
			{
				Point dTo = pos.directionTo(maverick.getCenterPos()).normalize();
				float destAngle = MathF.Atan2(dTo.y, dTo.x) * 180f / (float)Math.PI;
				destAngle = Helpers.to360(destAngle);
				base.angle = Helpers.lerpAngle(base.angle.Value, destAngle, Global.spf * 10f);
			}
			else
			{
				destroySelf();
			}
		}
		vel.x = Helpers.cosd(base.angle.Value) * maxSpeed;
		vel.y = Helpers.sind(base.angle.Value) * maxSpeed;
	}

	public override void onDestroy()
	{
		base.onDestroy();
		if (pickup != null)
		{
			pickup.useGravity = true;
			pickup.collider.isTrigger = false;
		}
	}
}
