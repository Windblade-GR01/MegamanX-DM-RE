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
		: base(weapon, pos, xDir, 250f, 4f, player, "boomerk_proj_horn", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 209;
		base.angle = throwDirAngle;
		this.maverick = maverick;
		if (xDir == -1)
		{
			base.angle = -180f - base.angle;
		}
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		pixelPerfectRotation = true;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (!ownedByLocalPlayer)
		{
			return;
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
				Point dTo = pos.directionTo(maverick.colliderCenterPos).normalize();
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
}
