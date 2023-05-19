using System;
using System.Collections.Generic;

namespace MMXOnline;

public class StingChameleon : Maverick
{
	public StingCStingWeapon stingWeapon = new StingCStingWeapon();

	public StingCTongueWeapon tongueWeapon;

	public StingCSpikeWeapon specialWeapon = new StingCSpikeWeapon();

	public bool uncloakSoundPlayed;

	public float invisibleCooldown;

	public const float maxInvisibleCooldown = 2f;

	public bool isInvisible;

	public float cloakTransitionTime;

	public float uncloakTransitionTime;

	public StingChameleon(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		tongueWeapon = new StingCTongueWeapon(player);
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(StingCTongueState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 1f));
		stateCooldowns.Add(typeof(StingCClimbTongueState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 1f));
		stateCooldowns.Add(typeof(StingCHangState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 2f));
		stateCooldowns.Add(typeof(StingCClingShootState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.5f));
		weapon = new Weapon(WeaponIds.StingCGeneric, 98);
		canClimb = true;
		// TODO: Unused.
		//invisibleShader = Helpers.cloneShaderSafe("invisible");
		awardWeaponId = WeaponIds.Sting;
		weakWeaponId = WeaponIds.Boomerang;
		weakMaverickWeaponId = WeaponIds.BoomerKuwanger;
		netActorCreateId = NetActorCreateId.StingChameleon;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 32;
		canDoubleJump = true;
	}

	public bool isCloakTransition()
	{
		if (!(cloakTransitionTime > 0f))
		{
			return uncloakTransitionTime > 0f;
		}
		return true;
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref invisibleCooldown);
		if (isCloakTransition())
		{
		subTankCooldown = subTankCooldownMax;
		}
		if (!isCloakTransition())
		{
			if (isInvisible)
			{
				subTankCooldown = subTankCooldownMax;
				drainAmmo(4f);
				if (ammo <= 0f)
				{
					uncloakTransitionTime = 1f;
					playSound("stingcCloak", forcePlay: false, sendRpc: true);
				}
			}
			else
			{
				rechargeAmmo(1f);
			}
		}
		if (uncloakTransitionTime > 0f)
		{
			Helpers.decrementTime(ref uncloakTransitionTime);
			alpha = Helpers.clamp01(1f - uncloakTransitionTime);
			if (uncloakTransitionTime == 0f)
			{
				isInvisible = false;
			}
		}
		else if (cloakTransitionTime > 0f)
		{
			Helpers.decrementTime(ref cloakTransitionTime);
			alpha = Helpers.clamp01(cloakTransitionTime);
		}
		if (aiBehavior != MaverickAIBehavior.Control || isCloakTransition())
		{
			return;
		}
		bool isJumping = state is MFall || state is MJump;

		if (state is MIdle || state is MRun || isJumping)
		{
			if (shootPressed() && !isInvisible)
			{
				Point inputDir = base.input.getInputDir(player);
				int type = 0;
				if (inputDir.y == -1f && inputDir.x == 0f)
				{
					type = 2;
				}
				if (inputDir.y == -1f && inputDir.x != 0f)
				{
					type = 1;
				}
				changeState(new StingCTongueState(type));
			}
			else if (specialPressed() && !isInvisible)
			{
				changeState(getShootState(isAI: false));
			}
			else if (base.input.isPressed("dash", player) && !isJumping)
			{
				cloakOrUncloak();
			}
		}
		if (state is MJump || state is MFall)
		{
			if (base.input.isPressed("dash", player) && !isInvisible)
			{
				CollideData hit = Global.level.raycast(pos, pos.addxy(0f, -105f), new List<Type> { typeof(Wall) });
				if (vel.y < 100f && hit?.gameObject is Wall wall && !wall.topWall)
				{
					changeState(new StingCHangState(hit.getHitPointSafe().y));
				}
			}
		}
		else if (state is StingCClimb)
		{
			if (base.input.isPressed("shoot", player) && !isInvisible)
			{
				Point inputDir2 = base.input.getInputDir(player);
				changeState(new StingCClimbTongueState(inputDir2));
			}
			else if (base.input.isPressed("special1", player) && !isInvisible)
			{
				changeState(new StingCClingShootState());
			}
			else if (base.input.isPressed("dash", player))
			{
				cloakOrUncloak();
			}
		}
	}

	public void decloak()
	{
		isInvisible = false;
		cloakTransitionTime = 0f;
		uncloakTransitionTime = 0f;
		alpha = 1f;
	}

	public void cloakOrUncloak()
	{
		if (isCloakTransition())
		{
			return;
		}
		if (!isInvisible)
		{
			if (ammo >= 8f)
			{
				deductAmmo(8);
				isInvisible = true;
				cloakTransitionTime = 1f;
				playSound("stingcCloak", forcePlay: false, sendRpc: true);
			}
		}
		else
		{
			uncloakTransitionTime = 1f;
			playSound("stingcCloak", forcePlay: false, sendRpc: true);
		}
	}

	public override string getMaverickPrefix()
	{
		return "stingc";
	}

	public MaverickState getShootState(bool isAI)
	{
		MShoot shootState = new MShoot(delegate(Point pos, int xDir)
		{
			playSound("stingcSting", forcePlay: false, sendRpc: true);
			new StingCStingProj(new StingCStingWeapon(), pos, xDir, 3, player, player.getNextActorNetId(), rpc: true);
			new StingCStingProj(new StingCStingWeapon(), pos, xDir, 4, player, player.getNextActorNetId(), rpc: true);
			new StingCStingProj(new StingCStingWeapon(), pos, xDir, 5, player, player.getNextActorNetId(), rpc: true);
		}, null);
		if (isAI)
		{
			shootState.consecutiveData = new MaverickStateConsecutiveData(0, 2, 0.5f);
		}
		return shootState;
	}

	public override MaverickState[] summonerStates() {
		return new MaverickState[] {
			new StingCTongueState(0),
			new StingCTongueState(1),
			new StingCTongueState(2),
			getShootState(isAI: false)
		};
	}

	public override MaverickState[] aiAttackStates() {
		List<MaverickState> aiStates = new();
		float enemyDist = 300;
		if (target != null) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (enemyDist <= 120) {
			return new MaverickState[] {
				new StingCTongueState(0),
				getShootState(isAI: false)
			};
		}
		return new MaverickState[] { getShootState(isAI: false) };
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("tongue"))
		{
			return new GenericMeleeProj(
				tongueWeapon, centerPoint, ProjIds.StingCTongue,
				player, owningActor: this
			);
		}
		return null;
	}
}
