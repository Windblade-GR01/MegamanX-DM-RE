namespace MMXOnline;

public class LaunchOctopus : Maverick
{
	public LaunchOMissileWeapon missileWeapon = new LaunchOMissileWeapon();

	public LaunchODrainWeapon meleeWeapon;

	public LaunchOHomingTorpedoWeapon homingTorpedoWeapon = new LaunchOHomingTorpedoWeapon();

	public bool lastFrameWasUnderwater;

	private float timeBeforeRecharge;

	public LaunchOctopus(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		meleeWeapon = new LaunchODrainWeapon(player);
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 1f));
		stateCooldowns.Add(typeof(LaunchOShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.325f));
		stateCooldowns.Add(typeof(LaunchOHomingTorpedoState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 1.5f));
		stateCooldowns.Add(typeof(LaunchOWhirlpoolState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 2f));
		weapon = new Weapon(WeaponIds.LaunchOGeneric, 96);
		awardWeaponId = WeaponIds.Torpedo;
		weakWeaponId = WeaponIds.RollingShield;
		weakMaverickWeaponId = WeaponIds.ArmoredArmadillo;
		netActorCreateId = NetActorCreateId.LaunchOctopus;
		netOwner = player;
		canDoubleJump = true;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 48;
	}

	public override void update()
	{
		base.update();
		if (!(state is LaunchOShoot))
		{
			Helpers.decrementTime(ref timeBeforeRecharge);
			if (timeBeforeRecharge == 0f)
			{
				rechargeAmmo(4.5f);
			}
		}
		else
		{
			timeBeforeRecharge = 1f;
		}
		if (aiBehavior == MaverickAIBehavior.Control)
		{
			if (state is MIdle || state is MRun)
			{
				if (shootPressed())
				{
					if (ammo > 0f)
					{
						changeState(new LaunchOShoot(grounded));
					}
				}
				else if (specialPressed())
				{
					changeState(new LaunchOHomingTorpedoState());
				}
			}
			else if (state is MJump || state is MFall)
			{
				if (base.input.isPressed("shoot", player))
				{
					if (ammo > 0f)
					{
						changeState(new LaunchOShoot(grounded));
					}
				}
				else if (base.input.isPressed("dash", player) && getDistFromGround() > 50f)
				{
					changeState(new LaunchOWhirlpoolState());
				}
			}
			if ((state is MJump || state is MFall) && !grounded)
			{
				if (isUnderwater())
				{
					if (base.input.isHeld("jump", player) && vel.y > -106f)
					{
						vel.y = -106f;
					}
				}
				else if (lastFrameWasUnderwater && base.input.isHeld("jump", player) && base.input.isHeld("up", player))
				{
					vel.y = -425f;
				}
			}
		}
		lastFrameWasUnderwater = isUnderwater();
	}

	public override string getMaverickPrefix()
	{
		return "launcho";
	}
	
	public override MaverickState[] summonerStates() {
		var shootState = new LaunchOShoot(true);
		return new MaverickState[] {
			shootState,
			shootState,
			new LaunchOHomingTorpedoState(),
			new LaunchOWhirlpoolState()
		};
	}

	public override MaverickState[] aiAttackStates() {
		float enemyDist = 300;
		if (target != null) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (enemyDist <= 40) {
			return new MaverickState[] {
				new LaunchOShoot(grounded),
				new LaunchOHomingTorpedoState(),
				new LaunchOWhirlpoolState()
			};
		}
		return new MaverickState[] {
			new LaunchOShoot(grounded),
			new LaunchOHomingTorpedoState()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("launcho_spin"))
		{
			return new GenericMeleeProj(meleeWeapon, centerPoint, ProjIds.LaunchODrain, player, 0f, 0, 0f, this);
		}
		return null;
	}
}
