namespace MMXOnline;

public class Velguarder : Maverick
{
	public VelGMeleeWeapon meleeWeapon;

	public Velguarder(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(VelGShootIceState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 0.2f));

		meleeWeapon = new VelGMeleeWeapon(player);
		canClimbWall = true;
		awardWeaponId = WeaponIds.Buster;
		weakWeaponId = WeaponIds.ShotgunIce;
		weakMaverickWeaponId = WeaponIds.ChillPenguin;
		weapon = new Weapon(WeaponIds.VelGGeneric, 101);
		netActorCreateId = NetActorCreateId.Velguarder;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		canDoubleJump = true;
	}

	public override void update()
	{
		base.update();
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}

		if (state.canActGround || state.canActAir)
		{
			if (shootPressed())
			{
				changeState(getShootState());
			}
			else if (specialPressed())
			{
				changeState(getShootState2());
			}
			else if (base.input.isPressed("dash", player) && !state.canActAir && ctfFlag == null)
			{
				changeState(new VelGPounceStartState());
			}
		}
		/*
		else if (!(state is MJump))
		{
			_ = state is MFall;
		}
		*/
	}

	public override string getMaverickPrefix()
	{
		return "velg";
	}

	public override float getRunSpeed() {
		if (ctfFlag != null) {
			return 96;
		}
		return 150;
	}

	public MaverickState getShootState()
	{
		return new VelGShootFireState();
	}

	public MaverickState getShootState2()
	{
		return new VelGShootIceState();
	}

	public override MaverickState[] summonerStates() {
		var shootState = new VelGShootFireState();
		return new MaverickState[] {
			shootState,
			shootState,
			new VelGShootIceState(),
			new VelGPounceStartState()
		};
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

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("pounce"))
		{
			return new GenericMeleeProj(
				meleeWeapon, centerPoint, ProjIds.VelGMelee,
				player, owningActor: this
			);
		}
		return null;
	}
}
