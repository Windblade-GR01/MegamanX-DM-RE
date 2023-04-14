using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class MorphMoth : Maverick
{
	public float cocoonAmmo;

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.MorphMGeneric, 146);
	}

	public MorphMoth(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer, bool isHatch,
		int commandModeArg,
		bool sendRpc = false
	) : base(
		player, pos, destPos,
		xDir, netId, ownedByLocalPlayer, commandModeArg,
		isHatch ? new MorphMHatchState() : null
	) {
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
		if (!isUnderwater())
		{
			spriteFrameToSounds["morphm_fly/0"] = "morphmFlap";
			spriteFrameToSounds["morphm_fly/4"] = "morphmFlap";
			spriteFrameToSounds["morphm_fly/8"] = "morphmFlap";
			spriteFrameToSounds["morphm_fly_fall/0"] = "morphmFlap";
			spriteFrameToSounds["morphm_fly_fall/4"] = "morphmFlap";
			spriteFrameToSounds["morphm_fly_fall/8"] = "morphmFlap";
		}
		else
		{
			spriteFrameToSounds.Clear();
		}
		if (!ownedByLocalPlayer || aiBehavior != MaverickAIBehavior.Control)
		{
			return;
		}
		if (state is MIdle || state is MRun)
		{
			if (base.input.isPressed("shoot", player))
			{
				changeState(new MorphMShoot());
				return;
			}
		}
		else if (state is MFly || state is MJump || state is MFall)
		{
			if (base.input.isPressed("dash", player))
			{
				changeState(new MorphMSweepState());
				return;
			}
			else if (base.input.isPressed("shoot", player))
			{
				changeState(new MorphMShootAir());
				return;
			}
		}
		if (state is MIdle || state is MRun || state is MJump || state is MFall || state is MFly) {
			if (input.isPressed("special1", player) &&
				player.weapons.FirstOrDefault((Weapon w) => w is MorphMothWeapon) is MorphMothWeapon mmw
			) {
				bool num = player.currentMaverick == this;
				mmw.isMoth = false;
				Point spawnPos = getCenterPos().addxy(0f, 0f);
				mmw.summon(player, spawnPos, spawnPos, xDir, isMothHatch: true);
				mmw.maverick.invulnTime = 0.2f;
				mmw.maverick.health = health;
				(mmw.maverick as MorphMothCocoon).flyingAmmo = ammo;
				mmw.maverick.ammo = cocoonAmmo;
				if (num) {
					player.character?.becomeMaverick(mmw.maverick);
				}
				playSound("morphmHatch", forcePlay: false, sendRpc: true);
				destroySelf();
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
