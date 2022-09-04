namespace MMXOnline;

public class Velguarder : Maverick
{
	public VelGMeleeWeapon meleeWeapon;

	public Velguarder(Player player, Point pos, Point destPos, int xDir, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(player, pos, destPos, xDir, netId, ownedByLocalPlayer)
	{
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		meleeWeapon = new VelGMeleeWeapon(player);
		canClimbWall = true;
		useHitboxes = true;
		awardWeaponId = WeaponIds.Buster;
		weakWeaponId = WeaponIds.ShotgunIce;
		weakMaverickWeaponId = WeaponIds.ChillPenguin;
		netActorCreateId = NetActorCreateId.Velguarder;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void update()
	{
		base.update();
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
			else if (specialPressed())
			{
				changeState(getShootState2());
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new VelGPounceStartState());
			}
		}
		else if (!(state is MJump))
		{
			_ = state is MFall;
		}
	}

	public override string getMaverickPrefix()
	{
		return "velg";
	}

	public override float getRunSpeed()
	{
		return 135f;
	}

	public MaverickState getShootState()
	{
		return new VelGShootFireState();
	}

	public MaverickState getShootState2()
	{
		return new VelGShootIceState();
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			new VelGShootFireState(),
			new VelGShootIceState(),
			new VelGPounceStartState()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return new MaverickState[3]
		{
			new VelGShootFireState(),
			new VelGShootIceState(),
			new VelGPounceStartState()
		}.GetRandomItem();
	}

	public override void onHitboxHit(Collider attackHitbox, CollideData collideData)
	{
		IDamagable damagable = collideData.gameObject as IDamagable;
		if (sprite.name.Contains("pounce") && damagable != null && damagable.canBeDamaged(player.alliance, player.id, null))
		{
			meleeWeapon.applyDamage(damagable, weakness: false, this, 254);
		}
	}
}
