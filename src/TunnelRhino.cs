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
		spriteFrameToSounds["tunnelr_run/11"] = "walkStomp";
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
		bool isJumping = state is MJump || state is MFall;

		if (aiBehavior == MaverickAIBehavior.Control && (state is MIdle || state is MRun || isJumping))
		{
			if (base.input.isPressed("shoot", player) || base.input.isHeld("shoot", player))
			{
				changeState(new TunnelRShootState(isSecond: false));
			}
			else if (base.input.isPressed("special1", player))
			{
				changeState(new TunnelRShoot2State());
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new TunnelRDashState());
			}
		}
	}

	public override float getRunSpeed()
	{
		return 84; // 75f;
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
		if (sprite.name.EndsWith("_dash") && grounded)
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.TunnelRDash, player, 4f, 26, 0.5f, this);
		}
		if (sprite.name.Contains("fall"))
		{
			float damagePercent = getStompDamage();
			if (damagePercent > 0f)
			{
				return new GenericMeleeProj(
					weapon, centerPoint, ProjIds.TunnelRStomp,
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
