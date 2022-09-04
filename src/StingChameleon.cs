using System;
using System.Collections.Generic;

namespace MMXOnline;

public class StingChameleon : Maverick
{
	public StingCStingWeapon stingWeapon = new StingCStingWeapon();

	public StingCTongueWeapon tongueWeapon;

	public StingCSpikeWeapon specialWeapon = new StingCSpikeWeapon();

	public const float maxInvisibleTime = 8f;

	public int cloakUses;

	public bool uncloakSoundPlayed;

	public float invisibleCooldown;

	public const float maxInvisibleCooldown = 2f;

	public StingChameleon(Player player, Point pos, Point destPos, int xDir, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
		: base(player, pos, destPos, xDir, netId, ownedByLocalPlayer)
	{
		tongueWeapon = new StingCTongueWeapon(player);
		stateCooldowns.Add(typeof(MShoot), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 0.75f));
		stateCooldowns.Add(typeof(StingCTongueState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 1f));
		stateCooldowns.Add(typeof(StingCClimbTongueState), new MaverickStateCooldown(isGlobal: false, startOnEnter: true, 1f));
		stateCooldowns.Add(typeof(StingCHangState), new MaverickStateCooldown(isGlobal: false, startOnEnter: false, 2f));
		canClimb = true;
		useHitboxes = true;
		invisibleShader = Helpers.cloneShaderSafe("invisible");
		awardWeaponId = WeaponIds.Sting;
		weakWeaponId = WeaponIds.Boomerang;
		weakMaverickWeaponId = WeaponIds.BoomerKuwanger;
		netActorCreateId = NetActorCreateId.StingChameleon;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
	}

	public bool isInvisible()
	{
		return invisibleTime > 0f;
	}

	public bool isCloakTransition()
	{
		if (!(invisibleTime > 0f) || !(invisibleTime < 1f))
		{
			if (invisibleTime > 8f)
			{
				return invisibleTime < 9f;
			}
			return false;
		}
		return true;
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref invisibleCooldown);
		if (invisibleTime > 0f)
		{
			alpha = Helpers.clamp01(1f - invisibleTime);
			invisibleTime += Global.spf;
			if (invisibleTime > 8f)
			{
				if (!uncloakSoundPlayed)
				{
					uncloakSoundPlayed = true;
					playSound("stingcCloak", forcePlay: false, sendRpc: true);
				}
				alpha = Helpers.clamp01(invisibleTime - 8f);
			}
			if (invisibleTime > 9f)
			{
				uncloakSoundPlayed = false;
				invisibleCooldown = 2f;
				decloak();
			}
		}
		else
		{
			alpha = 1f;
		}
		if (aiBehavior != MaverickAIBehavior.Control || isCloakTransition())
		{
			return;
		}
		if (state is MIdle || state is MRun)
		{
			if (shootPressed() && !isInvisible())
			{
				Point inputDir = base.input.getInputDir(player);
				int type = 0;
				if (inputDir.y == -1f && inputDir.x == 0f)
				{
					type = 2;
				}
				if (inputDir.y == -1f && inputDir.x != 0f)
				{
					type = 1;
				}
				changeState(new StingCTongueState(type));
			}
			else if (specialPressed() && !isInvisible())
			{
				changeState(getShootState(isAI: false));
			}
			else if (base.input.isPressed("dash", player) && cloakUses < 4 && invisibleCooldown == 0f)
			{
				if (invisibleTime == 0f)
				{
					invisibleTime = Global.spf;
					playSound("stingcCloak", forcePlay: false, sendRpc: true);
				}
				else
				{
					invisibleTime = 8f;
				}
			}
		}
		else if (state is MJump || state is MFall)
		{
			if (base.input.isHeld("special1", player) && !isInvisible())
			{
				CollideData hit = Global.level.raycast(pos, pos.addxy(0f, -105f), new List<Type> { typeof(Wall) });
				if (vel.y < 100f && hit != null)
				{
					changeState(new StingCHangState(hit.getHitPointSafe().y));
				}
			}
		}
		else
		{
			if (!(state is StingCClimb))
			{
				return;
			}
			if (base.input.isPressed("shoot", player) && !isInvisible())
			{
				Point inputDir2 = base.input.getInputDir(player);
				changeState(new StingCClimbTongueState(inputDir2));
			}
			else if (base.input.isPressed("special1", player) && !isInvisible())
			{
				changeState(new StingCClingShootState());
			}
			else if (base.input.isPressed("dash", player))
			{
				if (invisibleTime == 0f)
				{
					invisibleTime = Global.spf;
					playSound("stingcCloak", forcePlay: false, sendRpc: true);
				}
				else
				{
					invisibleTime = 8f;
				}
			}
		}
	}

	public void decloak()
	{
		invisibleTime = 0f;
		cloakUses++;
	}

	public override string getMaverickPrefix()
	{
		return "stingc";
	}

	public MaverickState getShootState(bool isAI)
	{
		MShoot shootState = new MShoot(delegate(Point pos, int xDir)
		{
			playSound("stingcSting", forcePlay: false, sendRpc: true);
			new StingCStingProj(new StingCStingWeapon(), pos, xDir, 3, player, player.getNextActorNetId(), rpc: true);
			new StingCStingProj(new StingCStingWeapon(), pos, xDir, 4, player, player.getNextActorNetId(), rpc: true);
			new StingCStingProj(new StingCStingWeapon(), pos, xDir, 5, player, player.getNextActorNetId(), rpc: true);
		}, null);
		if (isAI)
		{
			shootState.consecutiveData = new MaverickStateConsecutiveData(0, 2, 0.5f);
		}
		return shootState;
	}

	public override MaverickState[] aiAttackStates()
	{
		return new MaverickState[2]
		{
			new StingCTongueState(0),
			getShootState(isAI: true)
		};
	}

	public override MaverickState getRandomAttackState()
	{
		return new MaverickState[2]
		{
			getShootState(isAI: true),
			new StingCTongueState(0)
		}.GetRandomItem();
	}

	public override void onHitboxHit(Collider attackHitbox, CollideData collideData)
	{
		IDamagable damagable = collideData.gameObject as IDamagable;
		if (sprite.name.Contains("tongue") && damagable != null && damagable.canBeDamaged(player.alliance, player.id, null))
		{
			tongueWeapon.applyDamage(damagable, weakness: false, this, 239);
		}
	}
}
