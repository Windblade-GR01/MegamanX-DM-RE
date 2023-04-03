using System;
using System.Collections.Generic;

namespace MMXOnline;

public class VileCutterProj : Projectile
{
	public float angleDist;

	public float turnDir = 1f;

	public Pickup pickup;

	public float angle2;

	public float maxSpeed = 350f;

	public float returnTime = 0.15f;

	public float turnSpeed = 300f;

	public float maxAngleDist = 180f;

	public VileCutterType vileCutterType;

	public float soundCooldown;

	public VileCutterProj(VileCutter weapon, Point pos, int xDir, Player player, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 1f, player, weapon.projSprite, 0, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = weapon.fadeSprite;
		projId = (int)weapon.projId;
		destroyOnHit = false;
		reflectableByFlameBurner = true;
		vileCutterType = (VileCutterType)weapon.type;
		if (vileCutterType == VileCutterType.ParasiteSword)
		{
			destroyOnHit = false;
			maxAngleDist = 45f;
			returnTime = 0f;
			damager.damage = 2f;
			base.globalCollider = new Collider(new Rect(0f, 0f, 19f, 19f).getPoints(), isTrigger: true, this, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, Point.zero);
		}
		else if (vileCutterType == VileCutterType.MaroonedTomahawk)
		{
			destroyOnHit = false;
			maxAngleDist = 45f;
			returnTime = 0f;
			damager.damage = 1f;
			damager.hitCooldown = 0.33f;
		}
		base.vel.y = 50f;
		angle2 = 0f;
		if (xDir == -1)
		{
			angle2 = -180f;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}

		if (player?.character != null && player.isVile && player.isGrapplerVile()) {
			maxTime /= 2f;
			returnTime /= 2f;
			maxAngleDist /= 2;
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (!ownedByLocalPlayer || vileCutterType != VileCutterType.QuickHomesick)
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
		if (time > returnTime && character != null && character.player == damager.owner)
		{
			if (pickup != null)
			{
				pickup.changePos(character.getCenterPos());
			}
			destroySelf();
			character.player.vileAmmo = Helpers.clampMax(character.player.vileAmmo + 4f, character.player.vileMaxAmmo);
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

	public void maroon()
	{
		if (vileCutterType == VileCutterType.MaroonedTomahawk)
		{
			time = returnTime;
			angleDist = maxAngleDist;
		}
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
		soundCooldown -= Global.spf;
		if (soundCooldown <= 0f)
		{
			soundCooldown = 0.3f;
			playSound("cutter", forcePlay: false, sendRpc: true);
		}
		if (vileCutterType == VileCutterType.ParasiteSword && xScale < 2f)
		{
			xScale += Global.spf * 2f;
			yScale += Global.spf * 2f;
			float factor = 18f;
			changeGlobalCollider(new List<Point>
			{
				base.globalCollider._shape.points[0],
				base.globalCollider._shape.points[1].addxy(Global.spf * factor, 0f),
				base.globalCollider._shape.points[2].addxy(Global.spf * factor, Global.spf * factor),
				base.globalCollider._shape.points[3].addxy(0f, Global.spf * factor)
			});
		}
		if (time > returnTime)
		{
			if (angleDist < maxAngleDist)
			{
				float angInc = (float)(-xDir) * turnDir * Global.spf * turnSpeed;
				angle2 += angInc;
				angleDist += MathF.Abs(angInc);
				vel.x = Helpers.cosd(angle2) * maxSpeed;
				vel.y = Helpers.sind(angle2) * maxSpeed;
			}
			else if (vileCutterType == VileCutterType.MaroonedTomahawk)
			{
				maxTime = 3f;
				vel = Point.zero;
			}
			else if (vileCutterType == VileCutterType.ParasiteSword)
			{
				maxTime = 1f;
			}
			else if (damager.owner.character != null)
			{
				Point dTo = pos.directionTo(damager.owner.character.getCenterPos()).normalize();
				float destAngle = MathF.Atan2(dTo.y, dTo.x) * 180f / (float)Math.PI;
				destAngle = Helpers.to360(destAngle);
				angle2 = Helpers.lerpAngle(angle2, destAngle, Global.spf * 10f);
				vel.x = Helpers.cosd(angle2) * maxSpeed;
				vel.y = Helpers.sind(angle2) * maxSpeed;
			}
			else
			{
				destroySelf();
			}
		}
	}
}
