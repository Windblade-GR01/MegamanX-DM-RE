using System;

namespace MMXOnline;

public class BoomerangProj : Projectile
{
	public float angleDist;

	public float turnDir = 1f;

	public Pickup pickup;

	public float maxSpeed = 250f;

	public BoomerangProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 250f, 2f, player, "boomerang", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 22;
		customAngleRendering = true;
		reflectableByFlameBurner = true;
		base.angle = 0f;
		if (xDir == -1)
		{
			base.angle = -180f;
		}
		if (!player.character.grounded)
		{
			turnDir = -1f;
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
		Character character = other.gameObject as Character;
		if (!((double)time > 0.22) || character == null || character.player != damager.owner)
		{
			return;
		}
		if (pickup != null)
		{
			pickup.changePos(character.getCenterPos());
		}
		destroySelf();
		if (character.player.weapon is Boomerang)
		{
			if (character.player.armArmorNum == 3)
			{
				character.player.weapon.ammo += 0.5f;
			}
			else
			{
				character.player.weapon.ammo += 1f;
			}
		}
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

	public override void renderFromAngle(float x, float y)
	{
		sprite.draw(base.frameIndex, pos.x + x, pos.y + y, 1, 1, getRenderEffectSet(), 1f, 1f, 1f, zIndex, null, 0f, this);
	}

	public override void update()
	{
		base.update();
		if (!destroyed && pickup != null)
		{
			pickup.collider.isTrigger = true;
			pickup.useGravity = false;
			pickup.changePos(pos);
		}
		if ((double)time > 0.22)
		{
			if (angleDist < 180f)
			{
				float angInc = (float)(-xDir) * turnDir * Global.spf * 300f;
				base.angle += angInc;
				angleDist += MathF.Abs(angInc);
				vel.x = Helpers.cosd(base.angle.Value) * maxSpeed;
				vel.y = Helpers.sind(base.angle.Value) * maxSpeed;
			}
			else if (damager.owner.character != null)
			{
				Point dTo = pos.directionTo(damager.owner.character.getCenterPos()).normalize();
				float destAngle = MathF.Atan2(dTo.y, dTo.x) * 180f / (float)Math.PI;
				destAngle = Helpers.to360(destAngle);
				base.angle = Helpers.lerpAngle(base.angle.Value, destAngle, Global.spf * 10f);
				vel.x = Helpers.cosd(base.angle.Value) * maxSpeed;
				vel.y = Helpers.sind(base.angle.Value) * maxSpeed;
			}
			else
			{
				destroySelf();
			}
		}
	}
}
