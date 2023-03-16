namespace MMXOnline;

public class BoomerKuwanger : Maverick
{
	public BoomerKBoomerangWeapon boomerangWeapon = new BoomerKBoomerangWeapon();

	public BoomerKDeadLiftWeapon deadLiftWeapon;

	public bool bald;

	public float dashSoundCooldown;

	public float teleportCooldown;

	public BoomerKuwanger(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(BoomerKDeadLiftState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		deadLiftWeapon = new BoomerKDeadLiftWeapon(player);
		gravityModifier = 1.25f;
		weapon = new Weapon(WeaponIds.BoomerKGeneric, 97);
		awardWeaponId = WeaponIds.Boomerang;
		weakWeaponId = WeaponIds.Torpedo;
		weakMaverickWeaponId = WeaponIds.LaunchOctopus;
		netActorCreateId = NetActorCreateId.BoomerKuwanger;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref dashSoundCooldown);
		Helpers.decrementTime(ref teleportCooldown);
		if ((state is BoomerKTeleportState))
		{
			subTankCooldown = 0.5f;
		}
		if (!(state is BoomerKTeleportState))
		{
			rechargeAmmo(4f);
		}
		if (sprite.name == "boomerk_catch" && sprite.isAnimOver())
		{
			changeSpriteFromName(state.sprite, resetFrame: true);
		}
		if (aiBehavior == MaverickAIBehavior.Control)
		{
			bool isJumping = state is MFall || state is MJump;

			if (state is MIdle || state is MRun || state is BoomerKDashState || isJumping)
			{
				if (!(state is BoomerKDashState) && !isJumping)
				{
					if (base.input.isHeld("left", player))
					{
						xDir = -1;
						changeState(new BoomerKDashState("left"));
						return;
					}
					if (base.input.isHeld("right", player))
					{
						xDir = 1;
						changeState(new BoomerKDashState("right"));
						return;
					}
				}
				string dashControl;
				if (shootPressed() && !bald)
				{
					changeState(getShootState());
				}
				else if (specialPressed() && !bald && !isJumping)
				{
					changeState(new BoomerKDeadLiftState());
				}
				else if (player.dashPressed(out dashControl) && teleportCooldown == 0f && !bald && ammo >= 8f && !isJumping)
				{
					deductAmmo(8);
					changeState(new BoomerKTeleportState());
				}
			}
			if (state is BoomerKTeleportState teleportState && teleportState.onceTeleportInSound && specialPressed() && !bald)
			{
				changeState(new BoomerKDeadLiftState());
			}
		}
		else
		{
			if (bald || (!(state is MIdle) && !(state is MRun) && !(state is BoomerKDashState)))
			{
				return;
			}
			foreach (Player enemyPlayer in Global.level.players)
			{
				if (enemyPlayer.character != null && enemyPlayer != player)
				{
					Character chr = enemyPlayer.character;
					if (!chr.canBeDamaged(player.alliance, player.id, null))
					{
						break;
					}
					if (isFacing(chr) && getCenterPos().distanceTo(chr.getCenterPos()) < 10f)
					{
						changeState(new BoomerKDeadLiftState());
					}
				}
			}
		}
	}

	public override float getRunSpeed()
	{
		return 175f;
	}

	public override string getMaverickPrefix()
	{
		return "boomerk";
	}

	public MaverickState getShootState()
	{
		return new MShoot(delegate(Point pos, int xDir)
		{
			bald = true;
			playSound("boomerkBoomerang", forcePlay: false, sendRpc: true);
			float throwDirAngle = 25f;
			Point inputDir = base.input.getInputDir(player);
			if (inputDir.x != 0f && inputDir.y == 0f)
			{
				throwDirAngle = 0f;
			}
			else if (inputDir.x != 0f && inputDir.y != 0f)
			{
				throwDirAngle = 30 * MathF.Sign(inputDir.y);
			}
			else if (inputDir.x == 0f && inputDir.y != 0f)
			{
				throwDirAngle = 60 * MathF.Sign(inputDir.y);
			}
			new BoomerKBoomerangProj(boomerangWeapon, pos, xDir, this, throwDirAngle, player, player.getNextActorNetId(), sendRpc: true);
		}, null);
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			getShootState(),
			new BoomerKDeadLiftState(),
			new BoomerKTeleportState()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return new MaverickState[2]
		{
			getShootState(),
			new BoomerKTeleportState()
		}.GetRandomItem();
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("boomerk_deadlift"))
		{
			return new GenericMeleeProj(deadLiftWeapon, centerPoint, ProjIds.BoomerKDeadLift, player, 0f, 0, 0f, this);
		}
		return null;
	}

	public void setTeleportCooldown()
	{
		teleportCooldown = 0.15f;
	}
}
