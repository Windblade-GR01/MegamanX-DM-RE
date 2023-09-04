namespace MMXOnline;

public class FlameMammoth : Maverick
{
	public FlameMStompWeapon stompWeapon;

	public FlameMammoth(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.5f));
		stompWeapon = new FlameMStompWeapon(player);
		stateCooldowns.Add(typeof(FlameMOilState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.5f));
		isHeavy = true;
		awardWeaponId = WeaponIds.FireWave;
		weakWeaponId = WeaponIds.Tornado;
		weakMaverickWeaponId = WeaponIds.StormEagle;
		weapon = new Weapon(WeaponIds.FlameMGeneric, 100);
		netActorCreateId = NetActorCreateId.FlameMammoth;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 58;
		isTough = true;
		hasSuperStomp = true;
	}

	public override void update()
	{
		base.update();
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		bool isJumping = state is MFall || state is MJump;

		if (state is MIdle || state is MRun || isJumping)
		{
			if (shootPressed())
			{
				changeState(getShootState(isAI: false));
			}
			else if (specialPressed())
			{
				changeState(new FlameMOilState());
			}
		}
		if ((state is MJump || state is MFall) && base.input.isPressed("dash", player) && getDistFromGround() > 40f)
		{
			changeState(new FlameMJumpPressState());
		}
	}

	public override string getMaverickPrefix()
	{
		return "flamem";
	}

	public MaverickState getShootState(bool isAI)
	{
		MShoot shootState = new MShoot(delegate(Point pos, int xDir)
		{
			playSound("flamemShoot", forcePlay: false, sendRpc: true);
			new FlameMFireballProj(new FlameMFireballWeapon(), pos, xDir, input.isHeld("down", player), player, player.getNextActorNetId(), rpc: true);
		}, null);
		if (isAI)
		{
			shootState.consecutiveData = new MaverickStateConsecutiveData(0, 3, 0.5f);
		}
		return shootState;
	}

	
	public override MaverickState[] summonerStates() {
		var shootState = getShootState(isAI: true);
		return new MaverickState[] {
			shootState,
			shootState,
			new MJumpStart(),
			new FlameMOilState(),
		};
	}

	public override MaverickState[] aiAttackStates()
	{
		var shootState = getShootState(isAI: true);

		return new MaverickState[]
		{
			shootState,
			shootState,
			new FlameMOilState(),
			new MJumpStart()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint) {
		if (sprite.name.Contains("fall")) {
			float damage = getStompDamage() ;
			if (damage > 0f) {
				return new GenericMeleeProj(
					stompWeapon, centerPoint, ProjIds.FlameMStomp,
					player, damage, 26, 1.25f,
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

	public float getStompDamage() {
		float damagePercent = 0f;
		if (deltaPos.y > 0) {
			damagePercent = 1;
		}
		if (deltaPos.y > 150 * Global.spf) {
			damagePercent = 2;
		}
		if (deltaPos.y > 235 * Global.spf) {
			damagePercent = 3;
		}
		if (deltaPos.y > 300 * Global.spf) {
			damagePercent = 4;
		}
		return damagePercent;
	}
}
