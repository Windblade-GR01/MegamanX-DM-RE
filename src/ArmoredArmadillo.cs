namespace MMXOnline;

public class ArmoredArmadillo : Maverick
{
	public ArmoredAProjWeapon projWeapon = new ArmoredAProjWeapon();

	public ArmoredAChargeReleaseWeapon chargeReleaseWeapon = new ArmoredAChargeReleaseWeapon();

	public ArmoredARollWeapon rollWeapon;

	public const float rollTransJumpPower = 250f;

	public bool noArmor;

	public float aiGuardTime;
	public float aiGuardCooldown;
	public static float maxAiGuardCooldown = 0.5f;
	public float aiRollCooldown;
	public static float maxAiRollCooldown = 1.25f;

	public ArmoredArmadillo(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		rollWeapon = new ArmoredARollWeapon(player);
		//stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.6f));
		spriteToCollider.Add("roll", getRollCollider());
		spriteToCollider.Add("na_roll", getRollCollider());
		weapon = new Weapon(WeaponIds.ArmoredAGeneric, 95);
		awardWeaponId = WeaponIds.RollingShield;
		weakWeaponId = WeaponIds.ElectricSpark;
		weakMaverickWeaponId = WeaponIds.SparkMandrill;
		netActorCreateId = NetActorCreateId.ArmoredArmadillo;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		usesAmmo = true;
		barIndexes = (56, 45);
		canHealAmmo = true;
		grayAmmoLevel = 8;
	}

	public override void setHealth(float lastHealth)
	{
		base.setHealth(lastHealth);
	}

	public void removeArmor(bool playAnim)
	{
		if (ownedByLocalPlayer && !noArmor)
		{
			noArmor = true;
			changeSpriteFromName(state.sprite, resetFrame: true);
			if (playAnim)
			{
				Anim.createGibEffect("armoreda_armorpiece", getCenterPos(), player, GibPattern.Radial, 100f, 200f, 0f, 25f, sendRpc: true);
				playSound("explosion", forcePlay: false, sendRpc: true);
			}
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		Helpers.decrementTime(ref aiGuardTime);
		Helpers.decrementTime(ref aiRollCooldown);
		Helpers.decrementTime(ref aiGuardCooldown);

		if (Global.level.gameMode is not Race && state is ArmoredARollState) {
			drainAmmo(10f);
		} else if (state is ArmoredAGuardState) {
			drainAmmo(2f);
		} else if (
			state is not ArmoredARollEnterState &&
			state is not ArmoredARollExitState
		) {
			rechargeAmmo(10f);
		}
		if (aiBehavior == MaverickAIBehavior.Control)
		{
			if (state is not ArmoredAGuardState &&
				!state.canActAir &&
				!state.canActGround
			) {
				return;
			}
			if (shootPressed())
			{
				changeState(getShootState(isAI: false));
			} else if (
				player.weapon is MaverickWeapon mw &&
				(input.isPressed("special1", player) || input.isHeld("special1", player)) &&
				state is not ArmoredAGuardState
			) {
				if (ammo > 0f)
				{
					changeState(new ArmoredAGuardState());
				}
			}
			else if (base.input.isPressed("dash", player) && ammo >= 8f && ctfFlag == null)
			{
				deductAmmo(6);
				changeState(new ArmoredARollEnterState());
			}
		}
		else
		{
			if (collider == null) {
				return;
			}
			Rect rect = collider.shape.getRect();
			if (xDir == -1) {
				rect.x1 -= rect.w() * 3f;
			} else {
				rect.x2 += rect.w() * 3f;
			}
			foreach (CollideData item in Global.level.checkCollisionsShape(rect.getShape(), null)) {
				if (item.gameObject is Projectile proj &&
					proj.owner.alliance != player.alliance &&
					MathF.Sign(proj.deltaPos.x) != xDir
				) {
					aiGuardTime = 0.5f;
					break;
				}
			}
			if (state is not MIdle && state is not MRun && state is not MShoot) {
				return;
			}
			if (commandMode == (int)MaverickModeId.Summoner) {
				return;
			}
			if (aiGuardTime >= 0.24f) {
				changeState(new ArmoredAGuardState());
			}
		}
	}

	public override string getMaverickPrefix()
	{
		return "armoreda";
	}

	public bool hasNoArmor()
	{
		return sprite.name.Contains("armoreda_na_");
	}

	public Collider getRollCollider()
	{
		return new Collider(new Rect(0f, 0f, 32f, 26f).getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public override MaverickState[] summonerStates() {
		var shootState = getShootState(isAI: true);

		return new MaverickState[] {
			shootState,
			shootState,
			new ArmoredARollEnterState(),
			new ArmoredAGuardState()
		};
	}

	public override MaverickState[] aiAttackStates()
	{
		if (aiGuardTime > 0 && (aiGuardCooldown == 0 || aiRollCooldown != 0)) {
			if (Helpers.randomRange(0, 1) == 1 && aiRollCooldown == 0) {
				return new MaverickState[] {
					new ArmoredAGuardState(),
					new ArmoredARollEnterState()
				};
			}
			return new MaverickState[] {
				new ArmoredAGuardState()
			};
		}
		else {
			if (Helpers.randomRange(0, 1) == 1 && aiRollCooldown == 0) {
				return new MaverickState[] {
					getShootState(isAI: false),
					new ArmoredARollEnterState()
				};
			}
			return new MaverickState[] {
				getShootState(isAI: true),
			};
		}
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	private MaverickState getShootState(bool isAI)
	{
		MShoot shootState = new MShoot(delegate(Point pos, int xDir)
		{
			playSound("energyBall", forcePlay: false, sendRpc: true);
			new ArmoredAProj(projWeapon, pos, xDir, player, player.getNextActorNetId(), null, null, rpc: true);
		}, null);
		if (isAI)
		{
			shootState.consecutiveData = new MaverickStateConsecutiveData(0, 2, 0.01f);
		}
		return shootState;
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("roll"))
		{
			return new GenericMeleeProj(
				rollWeapon, centerPoint, ProjIds.ArmoredARoll, player,
				hasNoArmor() ? 2 : 3,
				owningActor: this
			);
		}
		return null;
	}
}
