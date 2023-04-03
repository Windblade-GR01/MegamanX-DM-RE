using System;

namespace MMXOnline;

public class SigmaShieldProj : Projectile
{
	private bool launched;

	public float angleDist;

	public float turnDir = -1f;

	private float ang;

	private bool returned;

	private Point additiveVelDir;

	private float turnSpeed = 600f;

	private float additiveVelMaxMag = 400f;

	public float maxSpeed = 300f;

	private float travelDistance;

	private float maxTravelDistance;

	private bool returnedToOrigin;

	public SigmaShieldProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "sigma3_proj_shield", 13, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 385;
		setIndestructableProperties();
		isDeflectShield = true;
		isShield = true;
		reflectableByFlameBurner = true;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (!launched || !ownedByLocalPlayer)
		{
			return;
		}
		if (!returnedToOrigin && returned && travelDistance > maxTravelDistance)
		{
			returnedToOrigin = true;
			stopMoving();
		}
		if (returnedToOrigin)
		{
			if (base.owner.character != null)
			{
				moveToPos(base.owner.character.getCenterPos(), maxSpeed);
			}
			else
			{
				destroySelf();
			}
			return;
		}
		float additiveVelMag = additiveVelMaxMag * (1f - angleDist / 180f);
		Point additiveVel = additiveVelDir.times(additiveVelMag);
		if (!returned)
		{
			float angInc2 = turnDir * Global.spf * turnSpeed;
			ang += angInc2;
			angleDist += MathF.Abs(angInc2);
			if (angleDist > 180f)
			{
				returned = true;
				ang = Helpers.to360(ang);
				maxTravelDistance = travelDistance;
				travelDistance = 0f;
			}
		}
		else
		{
			Point dTo = pos.directionTo(damager.owner.character.getCenterPos()).normalize();
			float destAngle = MathF.Atan2(dTo.y, dTo.x) * 180f / (float)Math.PI;
			float num = MathF.Abs(destAngle - ang);
			if (num > 180f)
			{
				if (destAngle < ang)
				{
					destAngle += 360f;
				}
				else
				{
					ang += 360f;
				}
			}
			int dirToDest = MathF.Sign(destAngle - ang);
			if (num > 10f)
			{
				float angInc = (float)dirToDest * Global.spf * turnSpeed;
				ang += angInc;
				angleDist += MathF.Abs(angInc);
			}
			else
			{
				ang = destAngle;
			}
		}
		vel.x = additiveVel.x + Helpers.cosd(ang) * maxSpeed;
		vel.y = additiveVel.y + Helpers.sind(ang) * maxSpeed;
		travelDistance += vel.magnitude * Global.spf;
	}

	public void launch(Player player)
	{
		if (ownedByLocalPlayer)
		{
			bool upHeld = player.input.isHeld("up", player) || player.isAI;
			if (upHeld && !player.input.isXDirHeld(xDir, player))
			{
				additiveVelDir = new Point(xDir, -3f).normalize();
				ang = ((xDir != 1) ? 180 : 0);
			}
			else if (upHeld)
			{
				additiveVelDir = new Point(xDir, -1f).normalize();
				ang = ((xDir == 1) ? 45 : 135);
			}
			else
			{
				additiveVelDir = new Point(xDir, 0f);
				ang = 90f;
			}
			turnDir = -xDir;
			time = 0f;
			launched = true;
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer && other.gameObject is Character chr && chr == base.owner.character && time > 0.25f)
		{
			destroySelf();
		}
	}
}
