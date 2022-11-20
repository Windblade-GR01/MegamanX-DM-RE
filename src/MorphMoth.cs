using System.Collections.Generic;

namespace MMXOnline;

public class MorphMoth : Maverick
{
	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.MorphMGeneric, 146);
	}

	public MorphMoth(Player player, Point pos, Point destPos, int xDir, ushort? netId, bool ownedByLocalPlayer, bool isHatch, bool sendRpc = false)
		: base(player, pos, destPos, xDir, netId, ownedByLocalPlayer, isHatch ? new MorphMHatchState() : null)
	{
		stateCooldowns.Add(typeof(MorphMShoot), new MaverickStateCooldown(isGlobal: true, startOnEnter: false, 0.5f));
		stateCooldowns.Add(typeof(MorphMShootAir), new MaverickStateCooldown(isGlobal: true, startOnEnter: false, 0.5f));
		weapon = getWeapon();
		spriteToCollider.Add("sweep", getDashCollider());
		canFly = true;
		isFlying = true;
		awardWeaponId = WeaponIds.SilkShot;
		weakWeaponId = WeaponIds.SpeedBurner;
		weakMaverickWeaponId = WeaponIds.FlameStag;
		netActorCreateId = NetActorCreateId.MorphMoth;
		netOwner = player;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer || aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		if (state is MIdle || state is MRun)
		{
			if (base.input.isPressed("shoot", player))
			{
				changeState(new MorphMShoot());
			}
		}
		else if (state is MJump || state is MFall)
		{
			if (base.input.isPressed("dash", player))
			{
				changeState(new MorphMSweepState());
			}
			else if (base.input.isPressed("shoot", player))
			{
				changeState(new MorphMShootAir());
			}
		}
	}

	public override string getMaverickPrefix()
	{
		return "morphm";
	}

	public override MaverickState[] aiAttackStates()
	{
		List<MaverickState> attacks = new List<MaverickState> { grounded ? ((MaverickState)new MorphMShoot()) : ((MaverickState)new MorphMShootAir()) };
		if (!grounded)
		{
			attacks.Add(new MorphMSweepState());
		}
		return attacks.ToArray();
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}
}
