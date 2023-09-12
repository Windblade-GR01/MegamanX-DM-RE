using System;
using System.Collections.Generic;

namespace MMXOnline;

public class Mechaniloid : Actor, IDamagable
{
	private int state;

	private Actor target;

	private float health = 8f;

	private float maxHealth = 8f;

	private const float sightRange = 130f;

	private float attackRange;

	private string baseSprite;

	public MechaniloidType type;

	private MechaniloidWeapon weapon;

	private float speed;

	private float maxTime = 16f;

	private float time;

	public float leftPatrolX;

	public float rightPatrolX;

	private float attackCooldown;

	private bool shot;

	private bool isJumping;

	private float jumpCooldown;

	public static string getSpriteFromType(MechaniloidType type)
	{
		return type switch
		{
			MechaniloidType.Tank => "sigma2_tank", 
			MechaniloidType.Hopper => "sigma2_hopper", 
			_ => "sigma2_fish", 
		};
	}

	public Mechaniloid(Point pos, Player player, int xDir, MechaniloidWeapon weapon, MechaniloidType type, ushort netId, bool ownedByLocalPlayer, bool rpc = false)
		: base(getSpriteFromType(type), pos, netId, ownedByLocalPlayer, dontAddToLevel: false)
	{
		base.xDir = xDir;
		baseSprite = sprite.name;
		this.type = type;
		this.weapon = weapon;
		useFrameProjs = true;
		if (type == MechaniloidType.Tank)
		{
			speed = 100f;
			maxHealth = 6f;
			attackRange = 125f;
			useGravity = true;
			netActorCreateId = NetActorCreateId.MechaniloidTank;
		}
		if (type == MechaniloidType.Fish)
		{
			speed = 75f;
			useGravity = false;
			netActorCreateId = NetActorCreateId.MechaniloidFish;
		}
		if (type == MechaniloidType.Hopper)
		{
			speed = 100f;
			attackRange = 30f;
			useGravity = true;
			maxHealth = 4f;
			netActorCreateId = NetActorCreateId.MechaniloidHopper;
		}
		if (player == Global.level.mainPlayer)
		{
			addRenderEffect(RenderEffectType.GreenShadow);
		}
		else if (Global.level.gameMode.isTeamMode)
		{
			if (player.alliance == 0)
			{
				addRenderEffect(RenderEffectType.BlueShadow);
			}
			else
			{
				addRenderEffect(RenderEffectType.RedShadow);
			}
		}
		health = maxHealth;
		leftPatrolX = pos.x - 150f;
		rightPatrolX = pos.x + 150f;
		netOwner = player;
		if (rpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void update()
	{
		base.update();
		updateProjectileCooldown();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		Helpers.decrementTime(ref attackCooldown);
		Helpers.decrementTime(ref jumpCooldown);
		int leeway = 500;
		time += Global.spf;
		if (time > maxTime || pos.x > (float)(Global.level.width + leeway) || pos.x < (float)(-leeway) || pos.y > (float)(Global.level.height + leeway) || pos.y < (float)(-leeway))
		{
			destroySelf();
			return;
		}
		if (type == MechaniloidType.Hopper && isJumping && grounded)
		{
			isJumping = false;
			jumpCooldown = 1f;
			changeSprite("sigma2_hopper", resetFrame: true);
		}
		if (state == 0)
		{
			if (type == MechaniloidType.Tank || type == MechaniloidType.Fish)
			{
				patrol();
			}
			if (type == MechaniloidType.Tank || type == MechaniloidType.Hopper)
			{
				Actor closestTarget = Global.level.getClosestTarget(pos, netOwner.alliance, checkWalls: true, 130f);
				if (closestTarget != null)
				{
					target = closestTarget;
					state = 2;
				}
			}
		}
		else if (state == 1)
		{
			if (base.frameIndex == 0)
			{
				move(new Point((float)xDir * speed * (sprite.animTime / 0.16f), 0f));
			}
			if (sprite.isAnimOver())
			{
				changeSprite(baseSprite, resetFrame: true);
				state = 0;
				xDir *= -1;
			}
		}
		else if (state == 2)
		{
			target = Global.level.getClosestTarget(pos, netOwner.alliance, checkWalls: true);
			if (target == null || pos.distanceTo(target.getCenterPos()) >= 130f)
			{
				state = 0;
				target = null;
				return;
			}
			turnToPos(target.pos);
			if (type == MechaniloidType.Tank)
			{
				moveToXPos(target.pos, speed);
			}
			else if (type == MechaniloidType.Hopper)
			{
				jump();
			}
			if (targetInAttackRange())
			{
				state = 3;
			}
		}
		else
		{
			if (state != 3)
			{
				return;
			}
			if (!targetInAttackRange())
			{
				state = 2;
				if (type == MechaniloidType.Hopper)
				{
					changeSprite("sigma2_hopper", resetFrame: true);
				}
			}
			else if (type == MechaniloidType.Tank)
			{
				tankAttack();
			}
			else if (type == MechaniloidType.Hopper)
			{
				hopperAttack();
			}
		}
	}

	public void patrol()
	{
		Point move = new Point((float)xDir * speed, 0f);
		CollideData hitGround = Global.level.checkCollisionActor(this, xDir * 30, 20f);
		CollideData hitWall = Global.level.checkCollisionActor(this, move.x * Global.spf * 2f, -5f);
		bool blocked = (grounded && hitGround == null) || (hitWall?.isSideWallHit() ?? false);
		base.move(move);
		if (xDir == 1)
		{
			if (pos.x > rightPatrolX || blocked)
			{
				if (blocked)
				{
					leftPatrolX = pos.x - 300f;
					rightPatrolX = pos.x;
				}
				changeSprite(baseSprite + "_turn", resetFrame: true);
				state = 1;
			}
		}
		else if (xDir == -1 && (pos.x < leftPatrolX || blocked))
		{
			if (blocked)
			{
				leftPatrolX = pos.x;
				rightPatrolX = pos.x + 300f;
			}
			changeSprite(baseSprite + "_turn", resetFrame: true);
			state = 1;
		}
	}

	public void tankAttack()
	{
		if (sprite.name != "sigma2_tank_shoot")
		{
			if (attackCooldown == 0f)
			{
				changeSprite("sigma2_tank_shoot", resetFrame: true);
			}
			return;
		}
		if (base.frameIndex == 0 && !shot)
		{
			shot = true;
			playSound("viralSigmaTankShoot", forcePlay: false, sendRpc: true);
			Point poi = getFirstPOIOrDefault();
			new TankMechaniloidProj(weapon, poi, xDir, netOwner, netOwner.getNextActorNetId(), rpc: true);
		}
		if (sprite.isAnimOver())
		{
			shot = false;
			attackCooldown = 0.5f;
			changeSprite("sigma2_tank", resetFrame: true);
		}
	}

	public void hopperAttack()
	{
		if (sprite.name != "sigma2_hopper_attack")
		{
			changeSprite("sigma2_hopper_attack", resetFrame: true);
		}
	}

	public void jump()
	{
		if (!isJumping && jumpCooldown == 0f)
		{
			isJumping = true;
			changeSprite("sigma2_hopper_hop", resetFrame: true);
			vel.y = -250f;
			grounded = false;
		}
		else if (isJumping)
		{
			moveToXPos(target.pos, speed);
		}
	}

	public override Dictionary<int, Func<Projectile>> getGlobalProjs()
	{
		Dictionary<int, Func<Projectile>> retProjs = new Dictionary<int, Func<Projectile>>();
		if (base.collider == null || weapon == null)
		{
			return retProjs;
		}
		retProjs[(int)weapon.projId] = delegate
		{
			Point point = base.collider.shape.getRect().center();
			return new GenericMeleeProj(
				weapon, point, weapon.projId, netOwner,
				owningActor: this
			)
			{
				globalCollider = base.collider.clone(),
				netcodeOverride = NetcodeModel.FavorDefender
			};
		};
		return retProjs;
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		Projectile proj = null;
		if (sprite.name == "sigma2_hopper_attack")
		{
			proj = new GenericMeleeProj(
				weapon, centerPoint, ProjIds.Sigma2HopperDrill,
				netOwner, 1f, 26, 0.15f,
				owningActor: this
			);
			proj.netcodeOverride = NetcodeModel.FavorDefender;
		}
		return proj;
	}

	public bool targetInAttackRange()
	{
		target = Global.level.getClosestTarget(pos, netOwner.alliance, checkWalls: true);
		if (target == null)
		{
			return false;
		}
		if (MathF.Abs(pos.x - target.pos.x) < attackRange)
		{
			return MathF.Abs(pos.y - target.pos.y) < 30f;
		}
		return false;
	}

	public void applyDamage(Player owner, int? weaponIndex, float damage, int? projId)
	{
		health -= damage;
		if (health <= 0f)
		{
			health = 0f;
			if (ownedByLocalPlayer)
			{
				destroySelf();
			}
		}
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		return netOwner.alliance != damagerAlliance;
	}

	public bool isInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		return false;
	}

	public bool canBeHealed(int healerAlliance)
	{
		if (netOwner.alliance == healerAlliance)
		{
			return health < maxHealth;
		}
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
		health += healAmount;
		if (drawHealText && healer != netOwner && ownedByLocalPlayer)
		{
			addDamageTextHelper(netOwner, 0f - healAmount, 16f, sendRpc: true);
		}
		if (health > maxHealth)
		{
			health = maxHealth;
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		playSound("explosion");
		new Anim(getCenterPos(), "explosion", 1, null, destroyOnEnd: true);
		if (ownedByLocalPlayer)
		{
			netOwner.mechaniloids.Remove(this);
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer && other.gameObject is KillZone killZone)
		{
			killZone.applyDamage(this);
		}
	}
}
