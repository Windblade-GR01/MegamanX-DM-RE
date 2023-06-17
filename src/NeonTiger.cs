using System.Collections.Generic;

namespace MMXOnline;

public class NeonTiger : Maverick
{
	public const float pounceSpeed = 275f;

	public const float wallPounceSpeed = 325f;

	public int shootNum;

	public bool isDashing;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.NeonTGeneric, 156);
	}

	public NeonTiger(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(NeonTClawState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.33f));
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.33f));
		weapon = getWeapon();
		canClimbWall = true;
		awardWeaponId = WeaponIds.RaySplasher;
		weakWeaponId = WeaponIds.SpinningBlade;
		weakMaverickWeaponId = WeaponIds.CrushCrawfish;
		netActorCreateId = NetActorCreateId.NeonTiger;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 40;
		canDoubleJump = true;
	}

	public override void update()
	{
		base.update();
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		if (grounded &&
			state is not NeonTPounceState && (state is not MJumpStart || !isDashing) ||
			state is MWallSlide || state is MWallKick
		) {
			canUseAirRisingAttacks = true;
		}
		if (state is MIdle || state is MRun)
		{
			if (base.input.isHeld("special1", player))
			{
				changeState(getShootState(isAI: false));
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new NeonTDashState());
			}
			else if (base.input.isHeld("shoot", player))
			{
				changeState(new NeonTClawState(isSecond: false));
			}
		}
		else if (state is MJump || state is MFall || state is MWallKick || state is NeonTPounceState)
		{
			if (base.input.isPressed("shoot", player))
			{
				changeState(new NeonTAirClawState());
			}
			if (base.input.isHeld("special1", player))
			{
				changeState(getShootState(isAI: false));
			}
			else if (canUseAirRisingAttacks && input.isPressed("dash", player))
			{
				changeState(new NeonTAirDashState());
			}
		}
		else if (state is MWallSlide wallSlide)
		{
			if (base.input.isHeld("shoot", player))
			{
				changeState(new NeonTWallClawState(wallSlide.cloneLeaveOff()));
			}
			else if (base.input.isHeld("special1", player))
			{
				changeState(new NeonTWallShootState(wallSlide.cloneLeaveOff()));
			}
		}
	}

	public override string getMaverickPrefix()
	{
		return "neont";
	}

	public override float getRunSpeed()
	{
		return 200f;
	}

	public override float getDashSpeed()
	{
		return 1f;
	}

	public override MaverickState[] summonerStates() {
		var shootState = new NeonTClawState(false);
		return new MaverickState[] {
			shootState,
			shootState,
			getShootState(isAI: false),
			new NeonTDashState(),
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override MaverickState[] aiAttackStates() {
		List<MaverickState> aiStates = new();
		float enemyDist = 300;
		if (target != null) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (enemyDist <= 60) {
			aiStates.Add(new NeonTClawState(isSecond: false));
			aiStates.Add(getShootState(isAI: false));
		} else {
			aiStates.Add(new NeonTDashState());
		}
		
		return aiStates.ToArray();
	}

	public MaverickState getShootState(bool isAI)
	{
		MShoot mshoot = new MShoot(delegate(Point pos, int xDir)
		{
			new NeonTRaySplasherProj(weapon, pos, xDir, shootNum, isHanging: false, player, player.getNextActorNetId(), sendRpc: true);
			shootNum++;
		}, null);
		if (isAI)
		{
			mshoot.consecutiveData = new MaverickStateConsecutiveData(0, 4, 0f);
		}
		return mshoot;
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name == "neont_slash")
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.NeonTClaw, player, 2, 0, 0.25f, this);
		}
		if (sprite.name == "neont_slash2")
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.NeonTClaw2, player, 2, 4, 0.25f, this);
		}
		if (sprite.name == "neont_jump_slash")
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.NeonTClawAir, player, 2, 0, 0.25f, this);
		}
		if (sprite.name == "neont_dash_slash")
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.NeonTClawDash, player, 2, 4, 0.25f, this);
		}
		if (sprite.name == "neont_wall_slash")
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.NeonTClawWall, player, 3, 4, 0.25f, this);
		}
		return null;
	}
}
