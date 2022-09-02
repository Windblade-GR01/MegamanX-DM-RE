namespace MMXOnline;

public class LaunchOctopus : Maverick
{
	public LaunchOMissileWeapon missileWeapon = new LaunchOMissileWeapon();

	public LaunchODrainWeapon meleeWeapon;

	public LaunchOHomingTorpedoWeapon homingTorpedoWeapon = new LaunchOHomingTorpedoWeapon();

	public bool lastFrameWasUnderwater;

	public LaunchOctopus(Player player, Point pos, Point destPos, int xDir, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(player, pos, destPos, xDir, netId, ownedByLocalPlayer)
	{
		meleeWeapon = new LaunchODrainWeapon(player);
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 1f));
		stateCooldowns.Add(typeof(LaunchOHomingTorpedoState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 1.5f));
		stateCooldowns.Add(typeof(LaunchOWhirlpoolState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 2f));
		useHitboxes = true;
		awardWeaponId = WeaponIds.Torpedo;
		weakWeaponId = WeaponIds.RollingShield;
		weakMaverickWeaponId = WeaponIds.ArmoredArmadillo;
		netActorCreateId = NetActorCreateId.LaunchOctopus;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void update()
	{
		base.update();
		if (aiBehavior == MaverickAIBehavior.Control)
		{
			if (state is MIdle || state is MRun)
			{
				if (shootPressed())
				{
					changeState(new LaunchOShoot(grounded));
				}
				else if (specialPressed())
				{
					changeState(new LaunchOHomingTorpedoState());
				}
			}
			else if (state is MJump || state is MFall)
			{
				if (base.input.isPressed("shoot", player))
				{
					changeState(new LaunchOShoot(grounded));
				}
				else if (base.input.isPressed("dash", player) && getDistFromGround() > 75f)
				{
					changeState(new LaunchOWhirlpoolState());
				}
			}
			if ((state is MJump || state is MFall) && !grounded)
			{
				if (isUnderwater())
				{
					if (base.input.isHeld("jump", player) && vel.y > -106f)
					{
						vel.y = -106f;
					}
				}
				else if (lastFrameWasUnderwater && base.input.isHeld("jump", player) && base.input.isHeld("up", player))
				{
					vel.y = -425f;
				}
			}
		}
		lastFrameWasUnderwater = isUnderwater();
	}

	public override string getMaverickPrefix()
	{
		return "launcho";
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			new LaunchOShoot(grounded),
			new LaunchOHomingTorpedoState(),
			new LaunchOWhirlpoolState()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return new MaverickState[3]
		{
			new LaunchOShoot(grounded),
			new LaunchOWhirlpoolState(),
			new LaunchOHomingTorpedoState()
		}.GetRandomItem();
	}

	public override void onHitboxHit(Collider attackHitbox, CollideData collideData)
	{
		IDamagable damagable = collideData.gameObject as IDamagable;
		if (!sprite.name.Contains("launcho_spin") || damagable == null || !damagable.canBeDamaged(player.alliance, player.id, null) || !(damagable is Character chr) || chr.grabInvulnTime != 0f || chr.isCCImmuneHyperMode())
		{
			return;
		}
		if (!player.isDefenderFavored)
		{
			if (ownedByLocalPlayer)
			{
				changeState(new LaunchODrainState(chr));
				if (Global.isOffline)
				{
					chr.changeState(new WhirlpoolGrabbed(this), forceChange: true);
				}
				else
				{
					RPC.commandGrabPlayer.sendRpc(netId, chr.netId, CommandGrabScenario.WhirlpoolGrab, isDefenderFavored: false);
				}
			}
		}
		else if (chr.ownedByLocalPlayer && !(chr.charState is WhirlpoolGrabbed))
		{
			chr.changeState(new WhirlpoolGrabbed(this));
			if (chr.charState is WhirlpoolGrabbed)
			{
				RPC.commandGrabPlayer.sendRpc(netId, chr.netId, CommandGrabScenario.WhirlpoolGrab, isDefenderFavored: true);
			}
		}
	}
}
