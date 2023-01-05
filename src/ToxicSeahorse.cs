namespace MMXOnline;

public class ToxicSeahorse : Maverick
{
	public float teleportCooldown;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.TSeahorseGeneric, 152);
	}

	public ToxicSeahorse(Player player, Point pos, Point destPos, int xDir, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(player, pos, destPos, xDir, netId, ownedByLocalPlayer)
	{
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: true, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(TSeahorseShoot2State), new MaverickStateCooldown(isGlobal: true, startOnEnter: true, 2f));
		stateCooldowns.Add(typeof(TSeahorseTeleportState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		weapon = getWeapon();
		awardWeaponId = WeaponIds.AcidBurst;
		weakWeaponId = WeaponIds.FrostShield;
		weakMaverickWeaponId = WeaponIds.BlizzardBuffalo;
		spriteToCollider["teleport"] = getDashCollider(1f, 0.25f);
		netActorCreateId = NetActorCreateId.ToxicSeahorse;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref teleportCooldown);
		if (!(state is TSeahorseTeleportState))
		{
			rechargeAmmo(4f);
		}
		else
		{
			drainAmmo(2f);
		}

		bool isJumping = state is MJump || state is MFall;
		if (aiBehavior == MaverickAIBehavior.Control && (state is MIdle || state is MRun || isJumping))
		{
			if (base.input.isPressed("shoot", player))
			{
				changeState(getShootState(isAI: false));
			}
			else if (base.input.isPressed("special1", player))
			{
				changeState(new TSeahorseShoot2State());
			}
			else if (base.input.isPressed("dash", player) && teleportCooldown == 0f && ammo >= 8f && !isJumping)
			{
				deductAmmo(8);
				changeState(new TSeahorseTeleportState());
			}
		}
	}

	public override string getMaverickPrefix()
	{
		return "tseahorse";
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			getShootState(isAI: false),
			new TSeahorseShoot2State(),
			new TSeahorseTeleportState()
		};
	}

	public MaverickState getShootState(bool isAI)
	{
		return new MShoot(delegate(Point pos, int xDir)
		{
			new TSeahorseAcidProj(weapon, pos, xDir, player, player.getNextActorNetId(), sendRpc: true);
		}, null);
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("teleport2"))
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.TSeahorseEmerge, player, 4f, 26, 0.5f);
		}
		if (sprite.name.Contains("teleport"))
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.TSeahorsePuddle, player, 0f, 0, 1f, this);
		}
		return null;
	}
}
