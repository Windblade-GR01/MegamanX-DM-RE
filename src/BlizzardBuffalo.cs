namespace MMXOnline;

public class BlizzardBuffalo : Maverick
{
	public Weapon meleeWeapon;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.BBuffaloGeneric, 151);
	}

	public static Weapon getMeleeWeapon(Player player)
	{
		return new Weapon(WeaponIds.BBuffaloGeneric, 151, new Damager(player, 4f, 26, 1f));
	}

	public BlizzardBuffalo(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(BBuffaloDashState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 1.25f));
		stateCooldowns.Add(typeof(BBuffaloShootBeamState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 2f));
		isHeavy = true;
		spriteFrameToSounds["bbuffalo_run/2"] = "walkStomp";
		spriteFrameToSounds["bbuffalo_run/6"] = "walkStomp";
		weapon = getWeapon();
		meleeWeapon = getMeleeWeapon(player);
		awardWeaponId = WeaponIds.FrostShield;
		weakWeaponId = WeaponIds.ParasiticBomb;
		weakMaverickWeaponId = WeaponIds.BlastHornet;
		netActorCreateId = NetActorCreateId.BlizzardBuffalo;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		isTough = true;
		canDoubleJump = true;
		hasSuperStomp = true;
	}

	public override void update()
	{
		base.update();
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		if (state is MIdle || state is MRun || state is MFall || state is MJump)
		{
			if (base.input.isPressed("shoot", player))
			{
				changeState(getShootState(isAI: false));
			}
			else if (base.input.isPressed("special1", player))
			{
				changeState(new BBuffaloShootBeamState());
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new BBuffaloDashState());
			}
		}
	}

	public override float getRunSpeed()
	{
		return 84; // 75;
	}

	public override string getMaverickPrefix()
	{
		return "bbuffalo";
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override MaverickState[] summonerStates() {
		var shootState = getShootState(isAI: true);
		return new MaverickState[] {
			shootState,
			shootState,
			new BBuffaloShootBeamState(),
			new BBuffaloDashState()
		};
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			getShootState(isAI: true),
			new BBuffaloShootBeamState(),
			new BBuffaloDashState()
		};
	}

	public MaverickState getShootState(bool isAI)
	{
		MShoot mshoot = new MShoot(delegate(Point pos, int xDir)
		{
			playSound("bbuffaloShoot", forcePlay: false, sendRpc: true);
			Point point = new Point(xDir, -1f);
			Point inputDir = base.input.getInputDir(player);
			if (inputDir.y == -1f)
			{
				point.y = -2f;
			}
			if (inputDir.y == 1f)
			{
				point.y = 0f;
			}
			if (inputDir.x == (float)xDir)
			{
				point.x = xDir * 2;
			}
			float speedModifier = Helpers.clamp((float)(((state as MShoot)?.shootFramesHeld ?? 0) + 3) / 10f, 0.5f, 1.5f);
			new BBuffaloIceProj(weapon, pos, xDir, point.normalize(), speedModifier, player, player.getNextActorNetId(), sendRpc: true);
		}, null);
		if (isAI)
		{
			mshoot.consecutiveData = new MaverickStateConsecutiveData(0, 2, 0.75f);
		}
		return mshoot;
	}

	public float getStompDamage() {
		float damagePercent = 0f;
		if (deltaPos.y > 0) {
			damagePercent = 1;
		}
		if (deltaPos.y > 150f * Global.spf) {
			damagePercent = 2;
		}
		if (deltaPos.y > 235f * Global.spf) {
			damagePercent = 3;
		}
		if (deltaPos.y > 300f * Global.spf) {
			damagePercent = 4;
		}
		return damagePercent;
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.EndsWith("_dash") && grounded)
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.BBuffaloDrag, player, 0f, 0, 0.5f, this);
		}
		if (sprite.name.Contains("fall"))
		{
			float damagePercent = getStompDamage();
			if (damagePercent > 0f)
			{
				return new GenericMeleeProj(
					weapon, centerPoint, ProjIds.BBuffaloStomp, player,
					damagePercent, 26, 1.25f,
					owningActor: this
				);
			}
		}
		return null;
	}

	public override void updateProjFromHitbox(Projectile proj) {
		if (sprite.name.EndsWith("fall")) {
			float damagePercent = getStompDamage();
			if (damagePercent > 0f) {
				proj.damager.damage = damagePercent;
			}
		}
	}
}
