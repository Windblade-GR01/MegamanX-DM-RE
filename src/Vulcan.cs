namespace MMXOnline;

public class Vulcan : Weapon
{
	public float vileAmmoUsage;

	public string muzzleSprite;

	public string projSprite;

	public float lingerTime = 0.1f;

	public Vulcan(VulcanType vulcanType)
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
			rateOfFire = 0.1f;
			displayName = "Cherry Blast";
			vileAmmoUsage = 0.25f;
			muzzleSprite = "vulcan_muzzle";
			projSprite = "vulcan_proj";
			description = new string[2] { "With a range of approximately 6 metres,", "this vulcan is easy to use." };
			vileWeight = 2;
			break;
		case VulcanType.DistanceNeedler:
			rateOfFire = 0.25f;
			displayName = "Distance Needler";
			vileAmmoUsage = 6f;
			muzzleSprite = "vulcan_dn_muzzle";
			projSprite = "vulcan_dn_proj";
			killFeedIndex = 88;
			weaponSlotIndex = 59;
			description = new string[2] { "This vulcan has range of 8 metres and good speed,", "but cannot fire rapidly." };
			vileWeight = 2;
			break;
		case VulcanType.BuckshotDance:
			rateOfFire = 0.1f;
			lingerTime = 0.15f;
			displayName = "Buckshot Dance";
			vileAmmoUsage = 0.4f;
			muzzleSprite = "vulcan_bd_muzzle";
			projSprite = "vulcan_bd_proj";
			killFeedIndex = 89;
			weaponSlotIndex = 60;
			description = new string[2] { "The scattering power of this vulcan", "results in less than perfect aiming." };
			vileWeight = 4;
			break;
		}
		vileShootStyle = 1;
	}

	public override void vileShoot(Character character)
	{
		
		if ((type == 1 && shootTime > 0f)
			|| string.IsNullOrEmpty(character.charState.shootSprite)
			|| character.vulcanShootThisFrame
		) {
			return;
		}
		Player player = character.player;
		if (!character.tryUseVileAmmo(vileAmmoUsage))
		{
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
		character.changeSpriteFromName(character.charState.shootSprite, resetFrame: false);
		character.vulcanShootThisFrame = true;
		shootVulcan(character);
	}

	public void shootVulcan(Character character)
	{
		Player player = character.player;
		if (shootTime <= 0f)
		{
			character.vulcanLingerTime = 0f;
			new VulcanMuzzleAnim(this, character.getShootPos(), character.getShootXDir(), character, player.getNextActorNetId(), sendRpc: true);
			new VulcanProj(this, character.getShootPos(), character.getShootXDir(), player, player.getNextActorNetId(), rpc: true);
			if (type == 2 && Global.isOnFrame(3))
			{
				new VulcanProj(this, character.getShootPos(), character.getShootXDir(), player, player.getNextActorNetId(), rpc: true);
			}
			character.playSound("vulcan", forcePlay: false, sendRpc: true);
			character.vileLadderShootCooldown = rateOfFire;
			shootTime = rateOfFire;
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
		for (int i = 0; i < 2; i++) {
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
