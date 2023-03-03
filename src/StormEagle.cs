namespace MMXOnline;

public class StormEagle : Maverick
{
	public StormEDiveWeapon diveWeapon;

	public StormEagle(Player player, Point pos, Point destPos, int xDir, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(player, pos, destPos, xDir, netId, ownedByLocalPlayer)
	{
		diveWeapon = new StormEDiveWeapon(player);
		stateCooldowns.Add(typeof(StormEAirShootState), new MaverickStateCooldown(isGlobal: true, startOnEnter: true, 2f));
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: true, startOnEnter: true, 2f));
		stateCooldowns.Add(typeof(StormEEggState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 1.5f));
		stateCooldowns.Add(typeof(StormEGustState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(StormEDiveState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 1f));
		canFly = true;
		weapon = new Weapon(WeaponIds.StormEGeneric, 99);
		awardWeaponId = WeaponIds.Tornado;
		weakWeaponId = WeaponIds.Sting;
		weakMaverickWeaponId = WeaponIds.StingChameleon;
		netActorCreateId = NetActorCreateId.StormEagle;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void update()
	{
		base.update();
		if (!isUnderwater())
		{
			spriteFrameToSounds["storme_fly/1"] = "stormeFlap";
			spriteFrameToSounds["storme_fly_fall/1"] = "stormeFlap";
		}
		else
		{
			spriteFrameToSounds.Clear();
		}
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		if (state is MIdle || state is MRun)
		{
			if (shootPressed())
			{
				changeState(getShootState());
			}
			if (specialPressed())
			{
				changeState(new StormEEggState(isGrounded: true));
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new StormEGustState());
			}
		}
		else if (state is MJump || state is MFall)
		{
			if (base.input.isPressed("dash", player))
			{
				changeState(new StormEDiveState());
			}
		}
		else if (state is MFly)
		{
			if (shootPressed())
			{
				changeState(new StormEAirShootState());
			}
			if (specialPressed())
			{
				changeState(new StormEEggState(isGrounded: false));
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new StormEDiveState());
			}
		}
	}

	public override string getMaverickPrefix()
	{
		return "storme";
	}

	public MaverickState getShootState()
	{
		return new MShoot(delegate(Point pos, int xDir)
		{
			playSound("tornado", forcePlay: false, sendRpc: true);
			new TornadoProj(new StormETornadoWeapon(), pos, xDir, isStormE: true, player, player.getNextActorNetId(), sendRpc: true);
		}, null);
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			getShootState(),
			new StormEEggState(isGrounded: true),
			new StormEGustState()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		if (grounded)
		{
			return new MaverickState[3]
			{
				getShootState(),
				new StormEEggState(isGrounded: true),
				new StormEGustState()
			}.GetRandomItem();
		}
		return new MaverickState[1]
		{
			new StormEEggState(isGrounded: false)
		}.GetRandomItem();
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("dive"))
		{
			return new GenericMeleeProj(diveWeapon, centerPoint, ProjIds.StormEDive, player);
		}
		return null;
	}
}
