namespace MMXOnline;

public class GravityBeetle : Maverick
{
	public Weapon meleeWeapon;

	public GBeetleGravityWellProj well;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.GravityBeetle, 157);
	}

	public static Weapon getMeleeWeapon(Player player)
	{
		return new Weapon(WeaponIds.GravityBeetle, 157, new Damager(player, 4f, 26, 0.5f));
	}

	public GravityBeetle(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(GBeetleShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 1f));
		stateCooldowns.Add(typeof(GBeetleShoot1), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 0.75f));
		stateCooldowns.Add(typeof(GBeetleShoot2), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 0.75f));
		stateCooldowns.Add(typeof(GBeetleGravityWellState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 1f));
		stateCooldowns.Add(typeof(GBeetleDashState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 1.5f));
		weapon = getWeapon();
		meleeWeapon = getMeleeWeapon(player);
		isHeavy = true;
		awardWeaponId = WeaponIds.GravityWell;
		weakWeaponId = WeaponIds.RaySplasher;
		weakMaverickWeaponId = WeaponIds.NeonTGeneric;
		netActorCreateId = NetActorCreateId.GravityBeetle;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 46;
		isTough = true;
		canDoubleJump = true;
	}

	public override void update()
	{
		base.update();
		GBeetleGravityWellProj gBeetleGravityWellProj = well;
		if (gBeetleGravityWellProj != null && gBeetleGravityWellProj.destroyed)
		{
			well = null;
		}
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}

		bool isJumping = state is MJump || state is MFall;
		if (state is MIdle || state is MRun || isJumping)
		{
			if (base.input.isPressed("shoot", player))
			{
				if (base.input.isHeld("up", player)) {
					changeState(new GBeetleShoot2());
				} else {
					changeState(new GBeetleShoot1());
				}
			}
			else if (base.input.isPressed("special1", player) && well == null)
			{
				changeState(new GBeetleGravityWellState());
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new GBeetleDashState());
			}
		}
	}

	public override float getRunSpeed()
	{
		return 90;
	}

	public override string getMaverickPrefix()
	{
		return "gbeetle";
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override MaverickState[] summonerStates() {
		var shootState = new GBeetleShoot(isSecond: false);
		return new MaverickState[] {
			shootState,
			shootState,
			new GBeetleGravityWellState(),
			new GBeetleDashState()
		};
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			new GBeetleShoot(isSecond: false),
			new GBeetleGravityWellState(),
			new GBeetleDashState()
		};
	}

	public float getStompDamage()
	{
		float damagePercent = 0f;
		if (deltaPos.y > 150f * Global.spf)
		{
			damagePercent = 0.5f;
		}
		if (deltaPos.y > 225f * Global.spf)
		{
			damagePercent = 0.75f;
		}
		if (deltaPos.y > 300f * Global.spf)
		{
			damagePercent = 1f;
		}
		return damagePercent;
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("gbeetle_dash") && grounded)
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.GBeetleLift, player, 0f, 0, 0f, this);
		}
		if (sprite.name.Contains("fall"))
		{
			float damagePercent = getStompDamage();
			if (damagePercent > 0f)
			{
				return new GenericMeleeProj(
					weapon, centerPoint, ProjIds.GBeetleStomp,
					player, 4f * damagePercent, 26, 0.5f,
					owningActor: this
				);
			}
		}
		return null;
	}

	public override void updateProjFromHitbox(Projectile proj)
	{
		if (sprite.name.EndsWith("fall"))
		{
			float damagePercent = getStompDamage();
			if (damagePercent > 0f)
			{
				proj.damager.damage = 4f * damagePercent;
			}
		}
	}
}
