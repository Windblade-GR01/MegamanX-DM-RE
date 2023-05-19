using System.Collections.Generic;
using System.Linq;

namespace MMXOnline;

public class MorphMoth : Maverick
{
	public float cocoonAmmo;
	
	public MaverickWeapon parentWeapon; 

	public static Weapon getWeapon()
	{
		return new Weapon(WeaponIds.MorphMGeneric, 146);
	}

	public MorphMoth(
		Player player, Point pos, Point destPos, int xDir,
		ushort? netId, bool ownedByLocalPlayer, bool isHatch,
		int commandModeArg, MaverickWeapon parentWeapon,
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
		this.parentWeapon = parentWeapon;
		if (sendRpc)
		{
			createActorRpc(player.id);
		}
		height = 44;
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
			if (input.isPressed("special1", player)) {
				changeForm();
			}
		}
	}

	public void changeForm() {
		if (!ownedByLocalPlayer) {
			return;
		}
		bool isUsingMaverick = (player.currentMaverick == this);
		var mothWeapon = parentWeapon as MorphMothWeapon;
		mothWeapon.isMoth = false;
		Point spawnPos = getCenterPos().addxy(0f, 0f);
		mothWeapon.summon(player, spawnPos, spawnPos, xDir, isMothHatch: true);
		mothWeapon.maverick.invulnTime = 0.2f;
		mothWeapon.maverick.health = health;
		(mothWeapon.maverick as MorphMothCocoon).flyingAmmo = ammo;
		mothWeapon.maverick.ammo = cocoonAmmo;
		if (isUsingMaverick) {
			player.character?.becomeMaverick(mothWeapon.maverick);
		}
		playSound("morphmHatch", forcePlay: false, sendRpc: true);
		destroySelf();
	}

	public override string getMaverickPrefix()
	{
		return "morphm";
	}

	public override MaverickState[] summonerStates() {
		var shootState = new MorphMShoot();
		return new MaverickState[] {
			shootState,
			shootState,
			shootState,
			shootState
		};
	}

	public override MaverickState[] aiAttackStates()
	{
		List<MaverickState> aiAttacks = new();
		if (grounded) {
			aiAttacks.Add(new MorphMShoot());
		} else {
			aiAttacks.Add(new MorphMShootAir());
			aiAttacks.Add(new MorphMSweepState());
		}
		return aiAttacks.ToArray();
	}

	public override MaverickState getRandomAttackState()
	{
		return aiAttackStates().GetRandomItem();
	}
}