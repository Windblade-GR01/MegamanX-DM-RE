namespace MMXOnline;

public class FakeZero : Maverick
{
	private float dashDist;

	private float baseSpeed = 50f;

	private float accSpeed;

	private int lastDirX;

	public Anim exhaust;

	public const float topSpeed = 200f;

	public float jumpXMomentum = 1f;

	public int shootNum = 0;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.FakeZeroGeneric, 150);
	}

	public FakeZero(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(FakeZeroShoot1State), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.5f));
		stateCooldowns.Add(typeof(FakeZeroGroundPunchState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 0.5f));
		stateCooldowns.Add(typeof(FakeZeroShootAirState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.5f));
		stateCooldowns.Add(typeof(FakeZeroShootAir2State), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.5f));
		stateCooldowns.Add(typeof(FakeZeroShoot2State), new  MaverickStateCooldown(isGlobal: false, startOnEnter: false, 0.25f));
		weapon = getWeapon();
		weakWeaponId = WeaponIds.SpeedBurner;
		weakMaverickWeaponId = WeaponIds.FlameStag;
		canClimbWall = true;
		canClimb = true;
		exhaust = new Anim(pos, "fakezero_exhaust", xDir, null, destroyOnEnd: false, sendRpc: false, ownedByLocalPlayer);
		netActorCreateId = NetActorCreateId.FakeZero;
		netOwner = player;
		maxAmmo = 24;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void preUpdate()
	{
		base.preUpdate();
		if (sprite.name.Contains("run"))
		{
			exhaust.zIndex = zIndex - 100;
			exhaust.visible = true;
			exhaust.xDir = xDir;
			exhaust.changePos(getFirstPOIOrDefault());
		}
		else
		{
			exhaust.visible = false;
		}
	}

	public override float getAirSpeed()
	{
		return jumpXMomentum;
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (state is FakeZeroShoot1State shootState && shootState.busterType == 2 ||
			state is FakeZeroShoot2State ||
			state is FakeZeroShootAirState ||
			state is FakeZeroShootAir2State ||
			state is FakeZeroGroundPunchState
		) {
			rechargeAmmo(2);
		} else {
			rechargeAmmo(4);
		}
		if (lastDirX != xDir)
		{
			accSpeed = 0f;
			dashDist = 0f;
		}
		lastDirX = xDir;
		if (state is MRun || state is FakeZeroMeleeState)
		{
			dashDist += accSpeed * Global.spf;
			accSpeed += Global.spf * 500f;
			if (accSpeed > 200f)
			{
				accSpeed = 200f;
			}
		}
		else if (state is MJumpStart)
		{
			jumpXMomentum = 1f + 0.5f * (accSpeed / 200f);
		}
		else
		{
			accSpeed = 0f;
		}
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}

		bool isJumping = state is MFall || state is MJump;
		bool isWalking = player.input.isHeld("right", player) || player.input.isHeld("left", player);
		if (isJumping) {
			isWalking = base.input.isHeld("down", player);
		}


		if (state is MIdle || state is MRun)
		{
			if (base.input.isHeld("shoot", player) && isWalking)
			{
				changeState(new FakeZeroMeleeState());
			}
			else if (base.input.isPressed("shoot", player))
			{
				changeState(new FakeZeroShoot1State());
			}
			else if (base.input.isPressed("special1", player) && ammo >= 8f)
			{
				changeState(new FakeZeroShoot2State());
			}
			else if (base.input.isPressed("dash", player) && ammo >= 4f)
			{
				changeState(new FakeZeroGroundPunchState());
			}
			else if (base.input.isHeld("down", player))
			{
				changeState(new FakeZeroGuardState());
			}
		}
		else if (state is MJump || state is MFall || state is MWallKick)
		{
			if (base.input.isHeld("shoot", player) && isWalking) {
				changeState(new FakeZeroMeleeState());
			}
			else if (base.input.isHeld("shoot", player) && ammo >= 4f)
			{
				changeState(new FakeZeroShootAirState());
			}
			else if (base.input.isPressed("special1", player) && ammo >= 8f)
			{
				if (shootNum != 2) {
					changeState(new FakeZeroShootAir2State());
				} else {
					changeState(new FakeZeroShoot2State());
				}
			}
		}
	}

	public override float getRunSpeed()
	{
		if (state is MRun || state is FakeZeroMeleeState)
		{
			return baseSpeed + accSpeed;
		}
		return 100f;
	}

	public override string getMaverickPrefix()
	{
		return "fakezero";
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[3]
		{
			getShootState(isAI: true),
			new FakeZeroShoot2State(),
			new FakeZeroGroundPunchState()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public MaverickState getShootState(bool isAI)
	{
		MShoot mshoot = new MShoot(delegate(Point pos, int xDir)
		{
			playSound("buster2X2", forcePlay: false, sendRpc: true);
			deductAmmo(4);
			new FakeZeroBusterProj(weapon, pos, xDir, player, player.getNextActorNetId(), rpc: true);
		}, null);
		return mshoot;
	}

	public override void onDestroy()
	{
		base.onDestroy();
		exhaust?.destroySelf();
	}
}
