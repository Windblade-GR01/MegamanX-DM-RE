namespace MMXOnline;

public class BoomerKuwanger : Maverick
{
	public BoomerKBoomerangWeapon boomerangWeapon = new BoomerKBoomerangWeapon();

	public BoomerKDeadLiftWeapon deadLiftWeapon;

	public bool bald;

	public float teleportCooldown;

	public float maxTeleportCooldown;

	public float dashSoundCooldown;

	public BoomerKuwanger(Player player, Point pos, Point destPos, int xDir, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(player, pos, destPos, xDir, netId, ownedByLocalPlayer)
	{
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		deadLiftWeapon = new BoomerKDeadLiftWeapon(player);
		useHitboxes = true;
		gravityModifier = 1.25f;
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
		if (teleportCooldown > 0f)
		{
			Helpers.decrementTime(ref teleportCooldown);
		}
		else if (!(state is BoomerKTeleportState))
		{
			Helpers.decrementTime(ref maxTeleportCooldown);
			if (maxTeleportCooldown < 0.15f)
			{
				maxTeleportCooldown = 0.15f;
			}
		}
		if (sprite.name == "boomerk_catch" && sprite.isAnimOver())
		{
			changeSpriteFromName(state.sprite, resetFrame: true);
		}
		if (aiBehavior == MaverickAIBehavior.Control)
		{
			if (state is MIdle || state is MRun || state is BoomerKDashState)
			{
				if (!(state is BoomerKDashState))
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
				else if (specialPressed() && !bald)
				{
					changeState(new BoomerKDeadLiftState());
				}
				else if (player.dashPressed(out dashControl) && !bald && teleportCooldown <= 0f)
				{
					changeState(new BoomerKTeleportState());
				}
			}
			else if (!(state is MJump))
			{
				_ = state is MFall;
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

	public override void onHitboxHit(Collider attackHitbox, CollideData collideData)
	{
		IDamagable damagable = collideData.gameObject as IDamagable;
		if (!(sprite.name == "boomerk_deadlift") || damagable == null || !damagable.canBeDamaged(player.alliance, player.id, null) || !(damagable is Character chr) || chr.grabInvulnTime != 0f || chr.charState is DeadLiftGrabbed || chr.isCCImmuneHyperMode())
		{
			return;
		}
		if (!player.isDefenderFavored)
		{
			if (ownedByLocalPlayer && state is BoomerKDeadLiftState deadliftState)
			{
				deadliftState.grabbedChar = chr;
				if (Global.isOffline)
				{
					chr.changeState(new DeadLiftGrabbed(this), forceChange: true);
				}
				else
				{
					RPC.commandGrabPlayer.sendRpc(netId, chr.netId, CommandGrabScenario.DeadLiftGrab, isDefenderFavored: false);
				}
			}
		}
		else if (chr.ownedByLocalPlayer && !(chr.charState is DeadLiftGrabbed))
		{
			chr.changeState(new DeadLiftGrabbed(this));
			if (chr.charState is DeadLiftGrabbed)
			{
				RPC.commandGrabPlayer.sendRpc(netId, chr.netId, CommandGrabScenario.DeadLiftGrab, isDefenderFavored: true);
			}
		}
	}

	public void setTeleportCooldown()
	{
		teleportCooldown = maxTeleportCooldown;
		maxTeleportCooldown += 0.15f;
	}
}
