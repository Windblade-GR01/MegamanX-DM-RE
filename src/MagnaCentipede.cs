using System.Collections.Generic;

namespace MMXOnline;

public class MagnaCentipede : Maverick
{
	public const float constHeight = 50f;

	public MagnaCMagnetMineParent magnetMineParent;

	public bool noTail;

	public float teleportCooldown;

	private bool shootHeldLastFrame;

	private float shootHeldTime;
	internal int aiAproachCooldown;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.MagnaCGeneric, 147);
	}

	public MagnaCentipede(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(MagnaCShootState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(MagnaCMagnetPullState), new MaverickStateCooldown(isGlobal: true, startOnEnter: false, 2f));
		stateCooldowns.Add(typeof(MagnaCDrainState), new MaverickStateCooldown(isGlobal: true, startOnEnter: false, 2f));
		weapon = getWeapon();
		awardWeaponId = WeaponIds.MagnetMine;
		weakWeaponId = WeaponIds.SilkShot;
		weakMaverickWeaponId = WeaponIds.MorphMoth;
		netActorCreateId = NetActorCreateId.MagnaCentipede;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 40;
		canDoubleJump = true;
		usesAmmo = true;
		barIndexes = (59, 48);
		grayAmmoLevel = 8;
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		Helpers.decrementTime(ref teleportCooldown);
		if (!(state is MagnaCMagnetMineState))
		{
			magnetMineParent?.comeBack();
		}
		if (!(state is MagnaCTeleportState))// && !reversedGravity)
		{
			rechargeAmmo(4f);
		}
		/*
		if (reversedGravity)
		{
			drainAmmo(1f);
			if (ammo <= 0f)
			{
				changeState(new MagnaCCeilingStartState());
				return;
			}
		}
		*/
		if (pos.y < 0f && reversedGravity && !(state is MagnaCCeilingStartState))
		{
			changeState(new MagnaCCeilingStartState());
			return;
		}
		if (aiBehavior == MaverickAIBehavior.Control)
		{
			if (state.canActGround)
			{
				if (shootHeldTime > 0.2f && magnetMineParent == null && !noTail)
				{
					shootHeldTime = 0f;
					changeState(new MagnaCMagnetMineState());
				}
				else if (shootHeldLastFrame && !base.input.isHeld("shoot", player))
				{
					changeState(new MagnaCShootState());
				}
				else if (base.input.isPressed("special1", player) && !noTail)
				{
					changeState(new MagnaCMagnetPullState());
				}
				else if (base.input.isPressed("dash", player) && ammo >= 8f && teleportCooldown == 0f && ctfFlag == null)
				{
					deductAmmo(8);
					changeState(new MagnaCTeleportState());
				}
			}
			if (state.canActAir) {
				if (base.input.isPressed("shoot", player)) {
					changeState(new MagnaCShootState());
				} else if (base.input.isPressed("dash", player) && ammo >= 8f && teleportCooldown == 0f) {
					deductAmmo(8);
					changeState(new MagnaCTeleportState());
				}
			}

			if (state.canActAir && base.input.isPressed("special1", player))
			{
				if (reversedGravity)
				{
					changeState(new MagnaCCeilingStartState());
					return;
				}
				for (int i = 1; i <= 4; i++)
				{
					CollideData collideData = Global.level.checkCollisionActor(this, 0f, (float)(-30 * i) * getYMod(), null, autoVel: true);
					if (collideData != null && collideData.gameObject is Wall wall && !wall.isMoving && !wall.topWall && collideData.isCeilingHit())
					{
						changeState(new MagnaCCeilingStartState());
						return;
					}
				}
			}
		}
		if (state.canActGround)
		{
			shootHeldLastFrame = base.input.isHeld("shoot", player);
			if (shootHeldLastFrame)
			{
				shootHeldTime += Global.spf;
			}
			else
			{
				shootHeldTime = 0f;
			}
		}
		else
		{
			shootHeldLastFrame = false;
			shootHeldTime = 0f;
		}
	}

	public override float getRunSpeed() {
		if (ctfFlag != null) {
			return 96;
		}
		return 198;
	}

	public override float getDashSpeed()
	{
		return 1f;
	}

	public override string getMaverickPrefix()
	{
		return "magnac";
	}

	public override MaverickState[] summonerStates() {
		var shootState = new MagnaCShootState();
		return new MaverickState[] {
			shootState,
			shootState,
			new MagnaCMagnetMineState(),
			new MagnaCMagnetPullState()
		};
	}

	public override MaverickState[] aiAttackStates() {
		List<MaverickState> aiStates = new();
		float enemyDist = 300;
		if (target != null) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		bool canGrabTarget = (
			health <= maxHealth - 2 && (
				target is Character chara && chara.canBeGrabbed(player.id, (int)ProjIds.MagnaCTail) ||
				target is Maverick mvrk && mvrk.canBeGrabbed(player.id, (int)ProjIds.MagnaCTail)
		));
		aiStates.Add(new MagnaCShootState());

		if (enemyDist <= 40 && canGrabTarget) {
			aiStates.Add(new MagnaCMagnetPullState());
		} else if (Helpers.randomRange(0, 3) == 3) {
			aiStates.Add(new MagnaCMagnetMineState());
		}
		if ((enemyDist >= 30 && canGrabTarget || enemyDist <= 120 && !canGrabTarget) && Helpers.randomRange(0, 3) == 3) {
			aiStates.Add(new MagnaCTeleportState());
		}
		return aiStates.ToArray();
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override void onDestroy()
	{
		base.onDestroy();
		magnetMineParent?.destroySelf();
	}

	public void removeTail()
	{
		noTail = true;
		changeSpriteFromName(state.sprite, resetFrame: false);
		Anim.createGibEffect("magnac_tail_gibs", getFirstPOIOrDefault(), player, GibPattern.SemiCircle, 100f, 200f, 0f, 25f, sendRpc: true);
	}

	public void setNoTail(bool val)
	{
		noTail = val;
		changeSpriteFromName(state.sprite, resetFrame: false);
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		Projectile proj = null;
		if (sprite.name.EndsWith("_drain") && ((reversedGravity && hitbox.name == "flipped") || (!reversedGravity && hitbox.name != "flipped")))
		{
			GenericMeleeProj meleeProj = new GenericMeleeProj(weapon, getFirstPOIOrDefault(), ProjIds.MagnaCTail, player, 0f, 0, 0f, this);
			meleeProj.globalCollider = new Collider(new Rect(0f, 0f, 10f, 10f).getPoints(), isTrigger: true, meleeProj, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, Point.zero);
			return meleeProj;
		}
		return proj;
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (other.gameObject is Wall wall && wall.topWall && reversedGravity)
		{
			changeState(new MagnaCCeilingStartState());
		}
	}

	public void setTeleportCooldown()
	{
		teleportCooldown = 0.15f;
	}
}
