using System.Collections.Generic;

namespace MMXOnline;

public class WheelGator : Maverick
{
	public Weapon upBiteWeapon;

	public float damageEaten;

	public int eatCooldown = 0;

	public ShaderWrapper eatenShader;

	public int activeWheels = 0;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.WheelGGeneric, 142);
	}

	public static Weapon getUpBiteWeapon(Player player)
	{
		return new Weapon(WeaponIds.WheelGGeneric, 142, new Damager(player, 4f, 26, 0.25f));
	}

	public WheelGator(Player player, Point pos, Point destPos, int xDir, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(player, pos, destPos, xDir, netId, ownedByLocalPlayer)
	{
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
		maxAmmo = 12;
		ammo = 4;
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer || aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		if (grounded && state is not WheelGUpBiteState) {
			canUseAirRisingAttacks = true;
		}
		if (damageEaten > 0 && state is not WheelGEatState) {
			damageEaten -= Global.spf;
			ammo = MathF.Ceiling((damageEaten / 3f) * 12f);
			if (ammo > 12) { ammo = 12; }
			if (damageEaten < 0) {
				damageEaten = 0;
				ammo = 0;
			}
		}
		if (eatCooldown > 0) {
			eatCooldown--;
		}

		bool isJumping = state is MFall || state is MJump;

		if (state is MIdle || state is MRun || isJumping)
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
				if (ammo >= 12 && base.input.isHeld("down", player))
				{
					changeState(new WheelGEatState());
					damageEaten = 3;
				} else {
					changeState(new WheelGShootState());
				}
			}
			else if (base.input.isPressed("dash", player))
			{
				changeState(new WheelGSpinState());
			}
		}
		if (isUnderwater() && vel.y > 0f) {
			if (base.input.isPressed("jump", player)) {
				vel.y = -getJumpPower() * 0.35f * getYMod();
				if (state is MFall) {
					changeState(new MJump());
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

	public override float getRunSpeed()
	{
		return 85f;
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

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (sprite.name.Contains("drill_loop"))
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.WheelGSpin, player, 1f, 26, 0.1f, this);
		}
		if (sprite.name.Contains("eat_start") && sprite.frameIndex > 4)
		{
			/*
			if (hitbox.name == "eat")
			{
				return new GenericMeleeProj(weapon, centerPoint, ProjIds.WheelGEat, player, 0f, 0, 0.5f, this);
			}
			*/
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.WheelGBite, player, 4f, 26, 0.5f, this);
		}
		if (sprite.name.Contains("grab_start") && deltaPos.y <= 0f)
		{
			return new GenericMeleeProj(weapon, centerPoint, ProjIds.WheelGGrab, player, 0f, 0, 0.5f, this);
		}
		/*
		if (sprite.name.Contains("fall"))
		{
			float damagePercent = 0f;
			if (deltaPos.y > 100f * Global.spf)
			{
				damagePercent = 0.5f;
			}
			if (deltaPos.y > 200f * Global.spf)
			{
				damagePercent = 0.75f;
			}
			if (deltaPos.y > 300f * Global.spf)
			{
				damagePercent = 1f;
			}
			if (damagePercent > 0f)
			{
				return new GenericMeleeProj(weapon, centerPoint, ProjIds.WheelGStomp, player, 4f * damagePercent, 26, 1f);
			}
		}
		*/
		return null;
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[]
		{
			new WheelGSpitState(),
			new WheelGShootState(),
			new WheelGSpinState(),
			new WheelGBiteState()
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return new MaverickState[]
		{
			new WheelGSpitState(),
			new WheelGShootState(),
			new WheelGSpinState(),
			new WheelGBiteState()
		}.GetRandomItem();
	}
}
