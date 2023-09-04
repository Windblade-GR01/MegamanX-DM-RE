using System;

namespace MMXOnline;

public class MagnaCShurikenProj : Projectile
{
	public Actor target;
	public float angleDist;

	public float turnDir = -1f;

	public Pickup pickup;

	public float maxSpeed = 250f;

	private bool homing = true;


	public MagnaCShurikenProj(Weapon weapon, Point pos, int xDir, Point velDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "magnac_shuriken", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 321;
		maxTime = 1f;
		vel = velDir.times(maxSpeed);
		base.angle = velDir.angle;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && time > 0.15f)
		{
			float angInc = (float)(-xDir) * turnDir * Global.spf * 200f;
			base.angle += angInc;
			angleDist += MathF.Abs(angInc);
			vel.x = Helpers.cosd(base.angle.Value) * maxSpeed;
			vel.y = Helpers.sind(base.angle.Value) * maxSpeed;
		}
		if (ownedByLocalPlayer && homing)
		{
			if (!Global.level.gameObjects.Contains(target))
			{
				target = null;
			}
			if (target != null && time < 3f)
			{
				Point dTo = pos.directionTo(target.getCenterPos()).normalize();
				float destAngle = MathF.Atan2(dTo.y, dTo.x) * 180f / (float)Math.PI;
				destAngle = Helpers.to360(destAngle);
				base.angle = Helpers.lerpAngle(base.angle.Value, destAngle, Global.spf * 3f);
			}
			if ((double)time >= 0.15)
			{
				target = Global.level.getClosestTarget(pos, damager.owner.alliance, checkWalls: true, 223.5f);
			}
			else
			{
				_ = (double)time;
				_ = 0.15;
			}
			vel.x = Helpers.cosd(base.angle.Value) * maxSpeed;
			vel.y = Helpers.sind(base.angle.Value) * maxSpeed;
		}
	}
}
