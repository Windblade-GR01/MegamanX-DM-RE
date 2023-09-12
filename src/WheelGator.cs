using System.Collections.Generic;

namespace MMXOnline;

public class WheelGator : Maverick
{
	public Weapon upBiteWeapon;

	public float damageEaten;

	public int eatCooldown = 0;

	public ShaderWrapper eatenShader;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.WheelGGeneric, 142);
	}

	public static Weapon getUpBiteWeapon(Player player)
	{
		return new Weapon(WeaponIds.WheelGGeneric, 142, new Damager(player, 4f, 26, 0.25f));
	}

	public WheelGator(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos, xDir,
		netId, ownedByLocalPlayer, commandModeArg
	) {
		stateCooldowns.Add(typeof(WheelGShootState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 1.25f));
		stateCooldowns.Add(typeof(WheelGSpinState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 2f));
		weapon = getWeapon();
		upBiteWeapon = getUpBiteWeapon(player);
		isHeavy = true;
		awardWeaponId = WeaponIds.SpinWheel;
		weakWeaponId = WeaponIds.StrikeChain;
		weakMaverickWeaponId = WeaponIds.WireSponge;
		eatenShader = player.gatorEatenShader; //Helpers.cloneShaderSafe("wheelgEaten");
		eatenShader?.SetUniform("paletteTexture", Global.textures["paletteWheelGator"]);
		netActorCreateId = NetActorCreateId.WheelGator;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		isTough = true;

		usesAmmo = true;
		barIndexes = (3, 17);
		maxAmmo = 12;
		ammoHealMaxOverride = 16;
		ammo = 4;
		canHealAmmo = true;
	}

	public override void update()
	{
		base.update();

		if (grounded && state is not WheelGUpBiteState) {
			canUseAirRisingAttacks = true;
		}
		if (damageEaten > 0 && state is not WheelGEatState) {
			damageEaten -= Global.spf;
			ammo = 0;
			ammoRechargeTime = 0;
		}
		if (eatCooldown > 0) {
			eatCooldown--;
		}

		if (!ownedByLocalPlayer || aiBehavior != MaverickAIBehavior.Control) {
			return;
		}
		if (state.canActAir || state.canActGround)
		{
			if (base.input.isPressed("shoot", player))
			{
				if (base.input.isHeld("up", player) && canUseAirRisingAttacks)
				{
					changeState(new WheelGUpBiteState());
				}
				else if (ammo > 0f && damageEaten <= 0 && base.input.isHeld("down", player))
				{
					changeState(new WheelGSpitState());
				}
				else
				{
					changeState(new WheelGBiteState());
				}
			}
			else if (base.input.isPressed("special1", player))
			{
				if (ammo >= 12 && base.input.isHeld("down", player) && ctfFlag == null)
				{
					changeState(new WheelGEatState());
					damageEaten = 3;
				} else {
					changeState(new WheelGShootState());
				}
			}
			else if (base.input.isPressed("dash", player) && ctfFlag == null)
			{
				changeState(new WheelGSpinState());
			}
		}
		if (isUnderwater() && vel.y > 0f && ctfFlag == null) {
			if (base.input.isPressed("jump", player)) {
				vel.y = -getJumpPower() * 0.35f * getYMod();
				if (state is MFall) {
					changeState(new MJump());
					playSound("jump", sendRpc: true);
				}
			}
		}
	}

	public void feedWheelGator(float damage)
	{
		damageEaten = damage;
		changeState(new WheelGEatState());
	}

	public override string getMaverickPrefix()
	{
		return "wheelg";
	}

	public override float getRunSpeed() {
		if (ctfFlag != null) {
			return 96;
		}
		return 96; // 85
	}

	public override List<ShaderWrapper> getShaders()
	{
		if (eatenShader == null || Global.isOnFrameCycle(4))
		{
			return new List<ShaderWrapper>();
		}
		if (damageEaten > 0f)
		{
			return new List<ShaderWrapper> { eatenShader };
		}
		return new List<ShaderWrapper>();
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint) {
		if (sprite.name.Contains("drill_loop")) {
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.WheelGSpin, player, 1f, 26, 0.1f, this);
		}
		if (sprite.name.Contains("eat_start") && sprite.frameIndex > 4) {
			/*
			if (hitbox.name == "eat") {
				return new GenericMeleeProj(weapon, centerPoint, ProjIds.WheelGEat, player, 0f, 0, 0.5f, this);
			}
			*/
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.WheelGBite, player, 4f, 26, 0.5f, this);
		}
		if (sprite.name.Contains("grab_start") && deltaPos.y <= 0f) {
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.WheelGGrab, player, 0f, 0, 0.5f, this);
		}
		return null;
	}

	public override MaverickState[] summonerStates() {
		return new MaverickState[] {
			new WheelGBiteState(),
			new WheelGSpitState(),
			new WheelGShootState(),
			new WheelGSpinState()
		};
	}

	public override MaverickState[] aiAttackStates() {
		List<MaverickState> aiStates = new();
		float enemyDist = 300;
			if (target != null) {
			enemyDist = MathF.Abs(target.pos.x - pos.x);
		}
		if (ammo > 0 && enemyDist >= 45) {
			aiStates.Add(new WheelGSpitState());
		}
		if (ammo >= 12 && enemyDist <= 70) {
			changeState(new WheelGEatState());
			damageEaten = 3;
		}
		if (enemyDist <= 50) {
			aiStates.Add(new WheelGBiteState());
		}
		aiStates.Add(new WheelGShootState());
		aiStates.Add(new WheelGSpinState());

		return aiStates.ToArray();
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}
}
