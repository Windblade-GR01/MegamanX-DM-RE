namespace MMXOnline;

public class Vulcan : Weapon
{
	public float vileAmmoUsage;

	public string muzzleSprite;

	public string projSprite;

	public float lingerTime = 0.1f;

	public float lockTime = 0.4f;

	public string shootButton;

	public Vulcan(VulcanType vulcanType, string shootButton = "none")
	{
		index = 112;
		weaponBarBaseIndex = 26;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 62;
		weaponSlotIndex = 44;
		type = (int)vulcanType;
		switch (vulcanType)
		{
		case VulcanType.None:
			displayName = "None";
			description = new string[1] { "Do not equip a Vulcan." };
			killFeedIndex = 126;
			break;
		case VulcanType.CherryBlast:
			rateOfFire = 0.1125f;
			lockTime = 0.36f;
			lingerTime = 0.1125f;
			displayName = "Cherry Blast";
			vileAmmoUsage = 1.675f;
			muzzleSprite = "vulcan_muzzle";
			projSprite = "vulcan_proj";
			description = new string[2] { "With a range of approximately 6 metres,", "this vulcan is easy to use." };
			vileWeight = 4;
			break;
		case VulcanType.DistanceNeedler:
			rateOfFire = 0.25f;
			lockTime = 0.25f;
			lingerTime = 0f;
			displayName = "Distance Needler";
			vileAmmoUsage = 4f;
			muzzleSprite = "vulcan_dn_muzzle";
			projSprite = "vulcan_dn_proj";
			killFeedIndex = 88;
			weaponSlotIndex = 59;
			description = new string[2] { "This vulcan has range of 8 metres and good speed,", "but cannot fire rapidly or while moving." };
			vileWeight = 2;
			break;
		case VulcanType.BuckshotDance:
			rateOfFire = 0.125f;
			lockTime = 0.4f;
			lingerTime = 0f;
			displayName = "Buckshot Dance";
			vileAmmoUsage = 2.45f;
			muzzleSprite = "vulcan_bd_muzzle";
			projSprite = "vulcan_bd_proj";
			killFeedIndex = 89;
			weaponSlotIndex = 60;
			description = new string[2] { "The scattering power of this vulcan", "results in less than perfect aiming." };
			vileWeight = 3;
			break;
		}
		vileShootStyle = 1;
		this.shootButton = shootButton;
	}

	public override void vileShoot(Character character)
	{
		if (type == 0 && string.IsNullOrEmpty(character.charState.shootSprite) || character.vulcanShootThisFrame) {
			return;
		}
		Player player = character.player;
		if (type != 0) {
			if (player.vileAmmo >= vileAmmoUsage && shootTime <= 0) {
				character.vileShootThisFrame = true;
				character.changeState(new VulcanShootState(this, shootButton, lockTime), true);
			}
			return;
		}
		if (player.vileAmmo <= vileAmmoUsage - 0.1f) {
			return;
		}
		if (character.charState is LadderClimb)
		{
			if (player.input.isHeld("left", player))
			{
				character.xDir = -1;
			}
			if (player.input.isHeld("right", player))
			{
				character.xDir = 1;
			}
		}
		if (shootTime > 0f || !character.tryUseVileAmmo(vileAmmoUsage)) {
			return;
		}
		character.changeSpriteFromName(character.charState.shootSprite, resetFrame: false);
		character.vulcanShootThisFrame = true;
		shootVulcan(character);
	}

	public void shootVulcan(Character character)
	{
		Player player = character.player;
		if (shootTime <= 0f)
		{
			character.vulcanLingerTime = lingerTime;
			new VulcanMuzzleAnim(this, character.getShootPos(), character.getShootXDir(), character, player.getNextActorNetId(), sendRpc: true);
			new VulcanProj(this, character.getShootPos(), character.getShootXDir(), player, player.getNextActorNetId(), rpc: true);
			if (type == 2 && Global.isOnFrame(3))
			{
				new VulcanProj(this, character.getShootPos(), character.getShootXDir(), player, player.getNextActorNetId(), rpc: true);
			}
			character.playSound("vulcan", forcePlay: false, sendRpc: true);
			character.vileLadderShootCooldown = rateOfFire;
			shootTime = rateOfFire;
			character.vileShootThisFrame = true;
		}
	}

	public override void rideShoot(Character character, bool isHiding) {
		if (shootTime > 0) {
			return;
		}
		shootRideVulcan(character, isHiding);
		character.setVileShootTime(this, 2f);

		if (displayName == "Distance Needler") {
			return;
		}
		for (int i = 0; i < 5; i++) {
			Global.level.delayedActions.Add(new DelayedAction(
				delegate{ shootRideVulcan(character, isHiding); },
				rateOfFire * (float)(i + 1) + Global.spf
			));
		}
		character.setVileShootTime(this, 12f);
	}

	public void shootRideVulcan(Character character, bool isHiding) {
		Point shootPos = character.pos.addxy(8 * character.xDir, -4);
		character.playSound("vulcan", forcePlay: false, sendRpc: true);
		new VulcanProj(
			this, shootPos, character.getShootXDir(), character.player,
			character.player.getNextActorNetId(), rpc: true
		);
	}
}

public class VulcanShootState : CharState {
	public Vulcan weapon;

	public string shootButton;

	public bool grounded;

	public float minimunTime;

	public VulcanShootState(Vulcan weapon, string shootButton, float minimunTime) : base("shoot") {
		this.weapon = weapon;
		this.shootButton = shootButton;
		this.minimunTime = minimunTime;
		isVileAttack = true;
	}

	public override void update() {
		base.update();
		airMove();
		airChecks();
		wallClimbCheck();

		if ((stateTime > minimunTime && !player.input.isHeld(shootButton, player)) ||
			player.vileAmmo <= weapon.vileAmmoUsage - 0.1f
		) {
			weapon.shootTime = 0.6f;
			if (character.grounded && player.input.isHeld("down", player)) {
				character.changeToCrouchOrFall();
				return;
			}
			character.changeToIdleOrFall();
			return;
		}
		if (!grounded && character.grounded) {
			grounded = true;
			sprite = "shoot";
			character.changeSpriteFromName(sprite, resetFrame: true);
			character.playSound("land", forcePlay: false, sendRpc: true);
		}
		if (character.grounded) {
			if (player.input.isHeld("down", player)) {
				if (sprite != "crouch_shoot") {
					sprite = "crouch_shoot";
					character.changeSpriteFromName(sprite, resetFrame: true);
				}
			} else if (sprite != "shoot") {
				sprite = "shoot";
				character.changeSpriteFromName(sprite, resetFrame: true);
			}
		}
		if (weapon.shootTime <= 0) {
			character.tryUseVileAmmo(weapon.vileAmmoUsage);
			weapon.shootVulcan(character);
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		grounded = character.grounded;

		if (grounded) {
			sprite = "shoot";
			if (player.input.isHeld("down", player)) {
				sprite = "crouch_shoot";
			}
		} else {
			sprite = "fall_shoot";
		}
		character.changeSpriteFromName(sprite, resetFrame: true);
	}
}