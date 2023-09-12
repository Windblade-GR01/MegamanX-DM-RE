using System.Collections.Generic;

namespace MMXOnline;

public class StormEagle : Maverick
{
	public StormEDiveWeapon diveWeapon;

	public StormEagle(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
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
		height = 50;
		usesAmmo = true;
		barIndexes = (44, 38);
		maxAmmo = 16;
		ammo = maxAmmo;
	}

	public override void update() {
		base.update();
		if (!isUnderwater()) {
			spriteFrameToSounds["storme_fly/1"] = "stormeFlap";
			spriteFrameToSounds["storme_fly_fall/1"] = "stormeFlap";
		} else {
			spriteFrameToSounds.Clear();
		}
		if (aiBehavior != MaverickAIBehavior.Control) {
			return;
		}
		if (state.canActGround) {
			if (shootPressed()) {
				changeState(getShootState());
			}
			if (specialPressed()) {
				changeState(new StormEEggState(isGrounded: true));
			} else if (base.input.isPressed("dash", player)) {
				changeState(new StormEGustState());
			}
		} else if (state.canActAir) {
			if (shootPressed()) {
				changeState(new StormEAirShootState());
			}
			if (specialPressed()) {
				changeState(new StormEEggState(isGrounded: false));
			} else if (base.input.isPressed("dash", player) && ctfFlag == null) {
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

	public override MaverickState[] summonerStates() {
		var shootState = getShootState();
		return new MaverickState[] {
			shootState,
			shootState,
			new StormEGustState(),
			new StormEEggState(isGrounded: true)
		};
	}

	public override MaverickState[] aiAttackStates() {
		List<MaverickState> aiStates = new();
		float enemyDist = 300;
		if (target != null) {
			enemyDist = target.pos.distanceTo(pos);
		}
		aiStates.Add(getShootState());

		if (grounded) {
			aiStates.Add(new StormEEggState(isGrounded: true));
			if (enemyDist <= 90) { aiStates.Add(new StormEGustState()); }
		} else {
			aiStates.Add(new StormEEggState(isGrounded: false));
		}

		return aiStates.ToArray();
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("dive"))
		{
			return new GenericMeleeProj(
				diveWeapon, centerPoint, ProjIds.StormEDive,
				player, owningActor: this
			);
		}
		return null;
	}
}
