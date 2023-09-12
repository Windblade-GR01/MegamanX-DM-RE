using System.Collections.Generic;

namespace MMXOnline;

public class FakeZero : Maverick
{
	private float dashDist;

	private float baseSpeed = 100f;

	private float accSpeed;

	private int lastDirX;

	public Anim exhaust;

	public const float topSpeed = 200f;

	public float jumpXMomentum = 1f;

	public int shootNum = 0;

	public static Weapon getWeapon() {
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
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		canDoubleJump = true;
		maxAmmo = 24;
		canHealAmmo = true;
		usesAmmo = true;
		barIndexes = (60, 49);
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

	/*
	public override float getAirSpeed() {
		if (state is not FakeZeroMeleeState) {
			return jumpXMomentum;
		}
		return 1;
	}
	*/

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
		
		
		if (state is not MHurt && (
			state is MRun ||
			state is FakeZeroMeleeState ||
			!grounded && deltaPos.x != 0
		)) {
			dashDist += accSpeed * Global.spf;
			accSpeed += Global.spf * 200f;
			if (accSpeed > 100f) {
				accSpeed = 100f;
			}
		} else if (
			grounded &&
			state is not MLand &&
			state is not MJump &&
			state is not MFall &&
			state is not MJumpStart
		) {
			accSpeed = 0f;
		}
		//if (state is MJumpStart) { jumpXMomentum = 1f + 1f * (accSpeed / 100f); }
		
		if (!grounded) { 
			if (deltaPos.x != 0 && jumpXMomentum < 2) {
				jumpXMomentum += Global.spf * 200f;
				if (jumpXMomentum > 2) {
					jumpXMomentum = 2;
				}
			}
		} else if (state is not MJumpStart) {
			jumpXMomentum = 1;
		}
		if (aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}

		bool isJumping = state.canActAir;
		bool isWalking = input.isHeld("right", player) || input.isHeld("left", player);
		if (isJumping) {
			isWalking = input.isHeld("down", player);
		}

		if (state.canActGround) {
			if (input.isHeld("dash", player) && isWalking) {
				changeState(new FakeZeroMeleeState());
			}
			else if (input.isHeld("shoot", player)) {
				changeState(new FakeZeroShoot1State());
			}
			else if (input.isPressed("special1", player) && ammo >= shoot2Ammo) {
				changeState(new FakeZeroShoot2State());
			}
			else if (input.isPressed("dash", player) && ammo >= groundPunchAmmo) {
				changeState(new FakeZeroGroundPunchState());
			}
			else if (input.isHeld("down", player)) {
				changeState(new FakeZeroGuardState());
			}
		}
		else if (state is MJump || state is MFall || state is MWallKick) {
			if (input.isHeld("shoot", player) && isWalking) {
				changeState(new FakeZeroMeleeState());
			}
			else if (input.isHeld("shoot", player) && ammo >= shoot1Ammo) {
				changeState(new FakeZeroShootAirState());
			}
			else if (input.isPressed("special1", player) && ammo >= shoot2Ammo) {
				if (shootNum != 2) {
					changeState(new FakeZeroShootAir2State());
				} else {
					changeState(new FakeZeroShoot2State());
				}
			}
		}
	}

	public override float getRunSpeed() {
		if (ctfFlag != null) {
			return 96;
		}
		return 198;
	}

	public override string getMaverickPrefix()
	{
		return "fakezero";
	}

	public static int shoot1Ammo = 1;
	public static int shoot2Ammo = 8;
	public static int groundPunchAmmo = 6;


	public override MaverickState[] aiAttackStates() {
		List<MaverickState> aiStates = new();
		float enemyDist = 300;
		if (target != null) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (ammo < 16) {
			aiStates.Add(new FakeZeroShoot1State());
		}
		if (ammo >= FakeZero.shoot2Ammo) {
			aiStates.Add(new FakeZeroShoot2State());
		}
		if (ammo >= FakeZero.groundPunchAmmo && enemyDist <= 60) {
			aiStates.Add(new FakeZeroGroundPunchState());
		}
		if (state is MRun) {
			aiStates.Add(new FakeZeroMeleeState());
		}
		return aiStates.ToArray();
	}

	public override MaverickState[] summonerStates() {
		return new MaverickState[] {
			new FakeZeroShoot1State(1),
			new FakeZeroShoot1State(2),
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
