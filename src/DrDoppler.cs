namespace MMXOnline;

public class DrDoppler : Maverick
{
	public Weapon meleeWeapon;

	public int ballType;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.DrDoppler, 159);
	}

	public DrDoppler(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(DrDopplerAbsorbState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(DrDopplerDashStartState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 1.5f));
		weapon = getWeapon();
		canClimbWall = true;
		canClimb = true;
		weakWeaponId = WeaponIds.AcidBurst;
		weakMaverickWeaponId = WeaponIds.ToxicSeahorse;
		netActorCreateId = NetActorCreateId.DrDoppler;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		usesAmmo = true;
		barIndexes = (66, 55);
		canHealAmmo = true;
		grayAmmoLevel = 8;
	}

	public override void update()
	{
		base.update();
		if (!(state is DrDopplerAbsorbState))
		{
			rechargeAmmo(1f);
		}
		else
		{
			drainAmmo(2f);
		}
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		if ((base.input.isPressed("up", player) || base.input.isPressed("down", player)) && !(state is StingCClimb) && grounded)
		{
			ballType++;
			if (ballType == 2)
			{
				ballType = 0;
			}
			if (ballType == 1)
			{
				Global.level.gameMode.setHUDErrorMessage(player, "Switched to Neurocomputer Vaccine.", playSound: false, resetCooldown: true);
				if (player.weapon is DrDopplerWeapon ddw2)
				{
					ddw2.ballType = 1;
				}
			}
			else
			{
				Global.level.gameMode.setHUDErrorMessage(player, "Switched to Neurocomputer Shock Gun.", playSound: false, resetCooldown: true);
				if (player.weapon is DrDopplerWeapon ddw)
				{
					ddw.ballType = 0;
				}
			}
		}
		if (state is MIdle || state is MRun || state is MJump || state is MFall)
		{
			if (base.input.isPressed("shoot", player))
			{
				changeState(getShootState(isAI: false));
			}
			else if (base.input.isPressed("special1", player) && ammo >= 8f)
			{
				deductAmmo(8);
				changeState(new DrDopplerAbsorbState());
			}
			else if (base.input.isPressed("dash", player) && ctfFlag == null)
			{
				changeState(new DrDopplerDashStartState());
			}
		}
	}

	public override string getMaverickPrefix()
	{
		return "drdoppler";
	}

	public override MaverickState[] summonerStates() {
		var shootState = getShootState(isAI: true);
		return new MaverickState[] {
			shootState,
			shootState,
			new DrDopplerAbsorbState(),
			new DrDopplerDashStartState()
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
			getShootState(isAI: true),
			new DrDopplerAbsorbState(),
			new DrDopplerDashStartState()
		};
	}

	public MaverickState getShootState(bool isAI)
	{
		MShoot mshoot = new MShoot(delegate(Point pos, int xDir)
		{
			new DrDopplerBallProj(weapon, pos, xDir, ballType, player, player.getNextActorNetId(), sendRpc: true);
		}, null);
		if (isAI)
		{
			mshoot.consecutiveData = new MaverickStateConsecutiveData(0, 3, 0f);
		}
		return mshoot;
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name == "drdoppler_dash")
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.DrDopplerDash, player, 4f, 26, 0.5f, this);
		}
		if (sprite.name == "drdoppler_dash_water")
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.DrDopplerDashWater, player, 2f, 0, 0.5f, this);
		}
		if (sprite.name == "drdoppler_absorb")
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.DrDopplerAbsorb, player, 0f, 0, 0.25f, this);
		}
		return null;
	}

	public void healDrDoppler(Player attacker, float damage)
	{
		if (ownedByLocalPlayer && health < maxHealth)
		{
			addHealth(damage, fillSubtank: true);
			playSound("heal", forcePlay: false, sendRpc: true);
			addDamageText(0f - damage);
			ammo -= damage;
			if (ammo < 0f)
			{
				ammo = 0f;
			}
			RPC.addDamageText.sendRpc(attacker.id, netId, 0f - damage);
		}
	}
}
