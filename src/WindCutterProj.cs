using System;

namespace MMXOnline;

public class WindCutterProj : Projectile
{
	private Actor target;

	public float angleDist;

	public float turnDir = 1f;

	public bool targetHit;

	public WindCutterProj(Weapon weapon, Point pos, Player player, Point bulletDir, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 450f, 2f, player, "windcutter_proj", 0, 0, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 1f;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		projId = 212;
		updateAngle();
		destroyOnHit = true;
		int startXDir = MathF.Sign(bulletDir.x);
		if (bulletDir.y > 0.2f)
		{
			turnDir = startXDir;
		}
		else
		{
			turnDir = -startXDir;
		}
		if (angle == 180 || angle == 0) {
			
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public void updateAngle()
	{
		base.angle = vel.angle;
	}

	public override void update()
	{
		if (!ownedByLocalPlayer) {
			base.update();
			return;
		}
		if (!targetHit && owner.character != null && owner.character.isWhiteAxl())
		{
			target = Global.level.getClosestTarget(pos, damager.owner.alliance, checkWalls: true);
			if (!Global.level.gameObjects.Contains(target))
			{
				target = null;
			}
		}
		else
		{
			target = null;
		}
		if (target != null)
		{
			Point dTo = pos.directionTo(target.getCenterPos()).normalize();
			float destAngle = MathF.Atan2(dTo.y, dTo.x) * 180f / (float)Math.PI;
			destAngle = Helpers.to360(destAngle);
			float distFactor = pos.distanceTo(target.getCenterPos()) / 100f;
			if (MathF.Abs(base.angle.Value - destAngle) > 5f)
			{
				base.angle = Helpers.moveAngle(base.angle.Value, destAngle, Global.spf * 400f * distFactor);
			}
			vel.x = Helpers.cosd(base.angle.Value) * speed;
			vel.y = Helpers.sind(base.angle.Value) * speed;
		}
		else
		{
			returnToSelf();
			updateAngle();
		}
		base.update();
	}

	public void returnToSelf()
	{
		if (!(time > 0.1f))
		{
			return;
		}
		if (angleDist < 180f)
		{
			float angInc = turnDir * Global.spf * 500f;
			base.angle += angInc;
			angleDist += MathF.Abs(angInc);
			vel.x = Helpers.cosd(base.angle.Value) * speed;
			vel.y = Helpers.sind(base.angle.Value) * speed;
		}
		else if (base.owner.character != null)
		{
			Point destPos = base.owner.character.getAxlBulletPos();
			Point dTo = pos.directionTo(destPos).normalize();
			float destAngle = MathF.Atan2(dTo.y, dTo.x) * 180f / (float)Math.PI;
			destAngle = Helpers.to360(destAngle);
			base.angle = Helpers.lerpAngle(base.angle.Value, destAngle, Global.spf * 10f);
			vel.x = Helpers.cosd(base.angle.Value) * speed;
			vel.y = Helpers.sind(base.angle.Value) * speed;
			if (pos.distanceTo(destPos) < 15f)
			{
				onReturn();
			}
		}
		else
		{
			destroySelf();
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer)
		{
			if (target != null && other.gameObject == target && !targetHit)
			{
				targetHit = true;
				maxTime = 1f;
			}
			Character character = other.gameObject as Character;
			if (time > 0.22f && character != null && character.player == base.owner)
			{
				onReturn();
			}
		}
	}

	public void onReturn() {
		if (!destroyed) {
			destroySelf();
			if (owner.character != null &&
				owner.weapon != null &&
				owner.weapon is not AxlBullet &&
				owner.weapon is not DoubleBullet &&
				owner.weapon.ammo < owner.weapon.maxAmmo
			) {
				owner.weapon.ammo += 2f;
			} else if (weapon != null) {
				weapon.ammo += 2f;
			}
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
	}
}
