namespace MMXOnline;

public class CrystalSnail : Maverick
{
	public CrystalSnailShell shell;

	public CrystalHunterCharged chargedCrystalHunter;

	public float ammoTime;

	public bool noShell => shell != null;

	public bool internalShieldGuard = false;

	public bool isShieldGuard {
		set { internalShieldGuard = value; }
		get {
			if (noShell) { return false; }
			return internalShieldGuard;
		}
	}

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.CSnailGeneric, 148);
	}

	public CrystalSnail(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(CSnailShootState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 0.75f));
		spriteToCollider.Add("shell", getShellCollider());
		spriteToCollider.Add("shell_spin", getShellCollider());
		spriteToCollider.Add("shell_dash", getShellCollider());
		weapon = getWeapon();
		awardWeaponId = WeaponIds.CrystalHunter;
		weakWeaponId = WeaponIds.MagnetMine;
		weakMaverickWeaponId = WeaponIds.MagnetMine;
		netActorCreateId = NetActorCreateId.CrystalSnail;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 34;
		canDoubleJump = false;

		usesAmmo = true;
		barIndexes = (54, 43);
		maxAmmo = 12;
		ammo = 12;
		ammoHealMaxOverride = 16;
		canHealAmmo = true;
	}

	public override void update() {
		base.update();
		if (!ownedByLocalPlayer) {
			return;
		}
		if (chargedCrystalHunter != null) {
			if (chargedCrystalHunter.destroyed) {
				chargedCrystalHunter = null;
			} else {
				chargedCrystalHunter.incPos(deltaPos);
			}
		}
		Helpers.decrementTime(ref ammoTime);
		if (!isInShell() && (subTankCooldown <= 0 || noShell)) {
			if (ammoTime == 0f) {
				ammoTime = 1.5f;
				ammo += 1f;
				if (ammo >= maxAmmo) {
					ammo = maxAmmo;
				}
			}
		} else {
			ammoTime = 1.5f;
		}
		if (aiBehavior != MaverickAIBehavior.Control) {
			return;
		}

		if (state.canActAir || state.canActGround) {
			if (base.input.isPressed("shoot", player)) {
				changeState(new CSnailShootState());
			} else if (base.input.isPressed("dash", player) && ctfFlag == null) {
				if (noShell) {
					changeState(new CSnailDashState());
				} else {
					changeState(new CSnailShellState(isFirstTime: true));
				}
			}
		}
	}

	public bool isInShell()
	{
		if (!(state is CSnailShellState) && !(state is CSnailShellSpinDashState))
		{
			return state is CSnailShellSpinSlowState;
		}
		return true;
	}

	public override string getMaverickPrefix()
	{
		return "csnail";
	}

	public override float getRunSpeed() {
		if (ctfFlag != null) {
			return 96;
		}
		return noShell ? 120 : 84;
	}

	public override MaverickState[] summonerStates() {
		var shootState = new CSnailShootState();
		return new MaverickState[] {
			shootState,
			shootState,
			new CSnailShellState(true, 2),
			new CSnailShellState(true, 1),
		};
	}

	public override MaverickState[] aiAttackStates()
	{
		if (noShell) {
			return new MaverickState[] {
				new CSnailShootState(),
				new CSnailDashState() 
			};
		}
		return new MaverickState[] {
			new CSnailShootState(),
			new CSnailShellState(true, 2),
			new CSnailShellState(true, 1),
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public Collider getShellCollider() {
		return new Collider(
			new Rect(0f, 0f, width, height * 0.7f).getPoints(),
			isTrigger: false, this, isClimbable: false, isStatic: false,
			HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		Projectile proj = null;
		if (sprite.name.EndsWith("shell_dash"))
		{
			proj = new GenericMeleeProj(
				weapon, centerPoint, ProjIds.CSnailMelee,
				player, 3f, 13, 0.5f,
				owningActor: this
			);
		}
		return proj;
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer) {
			if (other.gameObject == shell && !(state is MHurt) && !(state is CSnailWeaknessState)) {
				enterShell();
			}
			Character character = other.gameObject as Character;
			if (state is CSnailDashState && character != null && character.isCrystalized && character.player.alliance != player.alliance) {
				Damager.applyDamage(
					player, 3f, 1f, 13,
					character, weakness: false,
					9, 20, player.character, 28
				);
			}
		}
	}

	public void removeShell()
	{
		if (!noShell)
		{
			shell = new CrystalSnailShell(getCenterPos(), xDir, this, player, player.getNextActorNetId(), sendRpc: true);
			shell.vel = new Point(-xDir * 150, -150f);
			shell.setzIndex(zIndex - 1);
			changeSpriteFromName(sprite.name.RemovePrefix(getMaverickPrefix() + "_"), resetFrame: false);
		}
	}

	public void enterShell() {
		if (noShell) {
			shell.destroySelf();
			shell = null;
			changeSpriteFromName(sprite.name.RemovePrefix(getMaverickPrefix() + "_noshell_"), resetFrame: false);
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		chargedCrystalHunter?.destroySelf();
		shell?.destroySelf();
	}
}
