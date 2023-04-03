using System;

namespace MMXOnline;

public class TorpedoProj : Projectile, IDamagable
{
	public Actor target;

	public float smokeTime;

	public float maxSpeed = 150f;

	private int type;

	private bool homing = true;

	public TorpedoProj(Weapon weapon, Point pos, int xDir, Player player, int type, ushort netProjId, float? angle = null, bool rpc = false)
		: base(weapon, pos, xDir, 150f, 2f, player, type switch
		{
			1 => "torpedo_charge", 
			0 => "torpedo", 
			_ => "frog_torpedo", 
		}, 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		switch (type)
		{
		case 0:
			projId = 8;
			break;
		case 1:
			projId = 9;
			break;
		case 2:
			projId = 10;
			break;
		case 3:
			projId = 253;
			changeSprite("launcho_proj_ht", resetFrame: true);
			break;
		}
		//maxTime = 2f;	
		if (!isUnderwater())
			{
				maxTime = 2f;
				speed = 150;
			}
			else
			{
				maxTime = 1.5f;
				maxSpeed = 300;
				speed = 300;
				damager.flinch = 1;
			}
		fadeOnAutoDestroy = true;
		reflectableByFlameBurner = true;
		customAngleRendering = true;
		switch (type)
		{
		case 1:
		case 3:
		if (!isUnderwater())
			{
			damager.damage = ((type == 1) ? 1 : 2);
			damager.flinch = 13;
			maxTime = 1.5f;
			}
			else
			{
			damager.damage = ((type == 1) ? 1 : 2);
			damager.flinch = 26;
			maxTime = 1f;
			maxSpeed = 300;
			speed = 300;
			}
			reflectableByFlameBurner = true;
			/*damager.damage = ((type == 1) ? 1 : 2);
			damager.flinch = 13;
			maxTime = 1.5f;*/
			break;
		case 2:
			vel.x = 1f;
			break;
		}
		this.type = type;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		base.angle = ((base.xDir == -1) ? 180 : 0);
		if (angle.HasValue)
		{
			base.angle = angle + (float)((base.xDir == -1) ? 180 : 0);
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public void checkLandFrogTorpedo()
	{
		if (type == 2)
		{
			if (!isUnderwater())
			{
				useGravity = true;
				maxTime = 1f;
				homing = false;
				reflectableByFlameBurner = false;
			}
			else
			{
				useGravity = true;
				homing = true;
				reflectableByFlameBurner = true;
			}
		}
	}

	public void reflect(float reflectAngle)
	{
		base.angle = reflectAngle;
		target = null;
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		checkLandFrogTorpedo();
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
		smokeTime += Global.spf;
		if ((double)smokeTime > 0.2)
		{
			smokeTime = 0f;
			if (homing)
			{
				new Anim(pos, "torpedo_smoke", 1, null, destroyOnEnd: true);
			}
		}
	}

	public override void renderFromAngle(float x, float y)
	{
		float? angle = base.angle;
		int xDir = 1;
		int yDir = 1;
		int frameIndex = 0;
		float normAngle = 0f;
		if (angle < 90f)
		{
			xDir = 1;
			yDir = -1;
			normAngle = angle.Value;
		}
		if (angle >= 90f && angle < 180f)
		{
			xDir = -1;
			yDir = -1;
			normAngle = 180f - angle.Value;
		}
		else if (angle >= 180f && angle < 270f)
		{
			xDir = -1;
			yDir = 1;
			normAngle = angle.Value - 180f;
		}
		else if (angle >= 270f && angle < 360f)
		{
			xDir = 1;
			yDir = 1;
			normAngle = 360f - angle.Value;
		}
		if (normAngle < 18f)
		{
			frameIndex = 0;
		}
		else if (normAngle >= 18f && normAngle < 36f)
		{
			frameIndex = 1;
		}
		else if (normAngle >= 36f && normAngle < 54f)
		{
			frameIndex = 2;
		}
		else if (normAngle >= 54f && normAngle < 72f)
		{
			frameIndex = 3;
		}
		else if (normAngle >= 72f && normAngle < 90f)
		{
			frameIndex = 4;
		}
		sprite.draw(frameIndex, pos.x + x, pos.y + y, xDir, yDir, getRenderEffectSet(), 1f, 1f, 1f, zIndex, null, 0f, this);
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		if (damage > 0f)
		{
			destroySelf();
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return damager.owner.alliance != damagerAlliance;
	}

	public bool isInvincible(Player attacker, int? projId)
	{
		return false;
	}

	public bool canBeHealed(int healerAlliance)
	{
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
	}
}
