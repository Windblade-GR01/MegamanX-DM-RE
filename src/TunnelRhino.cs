namespace MMXOnline;

public class TunnelRhino : Maverick
{
	public Weapon meleeWeapon;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.TunnelRGeneric, 153);
	}

	public static Weapon getMeleeWeapon(Player player)
	{
		return new Weapon(WeaponIds.TunnelRGeneric, 153);
	}

	public TunnelRhino(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(TunnelRShootState), new MaverickStateCooldown(isGlobal: true, startOnEnter: false, -1));
		stateCooldowns.Add(typeof(TunnelRShoot2State), new MaverickStateCooldown(isGlobal: true, startOnEnter: false, 0.75f));
		stateCooldowns.Add(typeof(TunnelRDashState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 1f));
		weapon = getWeapon();
		meleeWeapon = getMeleeWeapon(player);
		spriteFrameToSounds["tunnelr_run/3"] = "walkStomp";
		spriteFrameToSounds["tunnelr_run/7"] = "walkStomp";
		isHeavy = true;
		awardWeaponId = WeaponIds.TunnelFang;
		weakWeaponId = WeaponIds.AcidBurst;
		weakMaverickWeaponId = WeaponIds.ToxicSeahorse;
		netActorCreateId = NetActorCreateId.TunnelRhino;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		isTough = true;
	}

	public override void update()
	{
		base.update();

		if (aiBehavior == MaverickAIBehavior.Control && (state.canActGround || state.canActAir)) {
			if (base.input.isPressed("shoot", player) || base.input.isHeld("shoot", player)) {
				changeState(new TunnelRShootState(isSecond: false));
			} else if (base.input.isPressed("special1", player)) {
				changeState(new TunnelRShoot2State());
			} else if (base.input.isPressed("dash", player) && ctfFlag == null) {
				changeState(new TunnelRDashState());
			}
		}
	}

	public override float getRunSpeed() {
		if (ctfFlag != null) {
			return 96;
		}
		return base.getRunSpeed();
	}

	public override string getMaverickPrefix()
	{
		return "tunnelr";
	}

	public override MaverickState[] summonerStates() {
		var shootState = new TunnelRShootState(isSecond: false);
		return new MaverickState[] {
			shootState,
			shootState,
			new TunnelRShoot2State(),
			new TunnelRDashState()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			new TunnelRShootState(isSecond: false),
			new TunnelRShoot2State(),
			new TunnelRDashState()
		};
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint) {
		if (sprite.name.EndsWith("_dash") && grounded) {
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.TunnelRDash, player, 4f, 26, 0.5f, this);
		}
		return null;
	}

	public override void updateProjFromHitbox(Projectile proj) {

	}
}
