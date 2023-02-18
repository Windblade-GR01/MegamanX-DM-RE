namespace MMXOnline;

public class VileCannon : Weapon
{
	public string projSprite;

	public string fadeSprite;

	public float vileAmmoUsage;

	public float gizmoFireRate = 0.1f;

	public VileCannon(VileCannonType vileCannonType)
	{
		index = 114;
		weaponBarBaseIndex = 56;
		weaponBarIndex = 56;
		killFeedIndex = 56;
		weaponSlotIndex = 43;
		type = (int)vileCannonType;
		switch (vileCannonType)
		{
		case VileCannonType.None:
			displayName = "None";
			description = new string[1] { "Do not equip a cannon." };
			killFeedIndex = 126;
			break;
		case VileCannonType.FrontRunner:
			rateOfFire = 0.75f;
			vileAmmoUsage = 8f;
			displayName = "Front Runner";
			projSprite = "vile_mk2_proj";
			fadeSprite = "vile_mk2_proj_fade";
			description = new string[2] { "This cannon not only offers power,", "but can be aimed up and down." };
			vileWeight = 2;
			break;
		case VileCannonType.FatBoy:
			rateOfFire = 1f;
			vileAmmoUsage = 18f;
			displayName = "Fat Boy";
			projSprite = "vile_mk2_fb_proj";
			fadeSprite = "vile_mk2_fb_proj_fade";
			killFeedIndex = 90;
			weaponSlotIndex = 61;
			description = new string[2] { "The most powerful cannon around,", "it consumes a lot of energy." };
			vileWeight = 3;
			break;
		}
		if (vileCannonType == VileCannonType.LongshotGizmo)
		{
			rateOfFire = 1f;
			vileAmmoUsage = 3f;
			displayName = "Longshot Gizmo";
			projSprite = "vile_mk2_lg_proj";
			fadeSprite = "vile_mk2_lg_proj_fade";
			killFeedIndex = 91;
			weaponSlotIndex = 62;
			description = new string[2] { "This cannon fires 5 shots at once,", "but leaves you open to attack." };
			vileWeight = 4;
		}
		vileShootStyle = 1;
	}

	public override void vileShoot(Character character)
	{
		if (character.charState is VileMK2GrabState) {
			return;
		}
		bool isLongshotGizmo = type == 2;
		if (isLongshotGizmo && character.gizmoCooldown > 0f)
		{
			return;
		}
		Player player = character.player;
		if (shootTime > 0f || character.charState is MissileAttack || character.charState is RocketPunchAttack)
		{
			return;
		}
		float overrideAmmoUsage = vileAmmoUsage;
		//((isLongshotGizmo && character.isVileMK2) ? vileAmmoUsage-1 : vileAmmoUsage);

		if (isLongshotGizmo && character.longshotGizmoCount > 0)
		{
			character.usedAmmoLastFrame = true;
			if (character.weaponHealAmount == 0f)
			{
				player.vileAmmo -= vileAmmoUsage;
				if (player.vileAmmo < 0f)
				{
					player.vileAmmo = 0f;
				}
			}
		}
		else if (!character.tryUseVileAmmo(overrideAmmoUsage))
		{
			return;
		}
		if (isLongshotGizmo)
		{
			character.isShootingLongshotGizmo = true;
		}
		if (character.charState is VileHover
			|| character.charState is Idle
			|| character.charState is Run
			|| character.charState is Dash
			|| character.charState is Jump
			|| character.charState is Fall
			|| character.charState is AirDash
			|| (character.charState is Crouch && isLongshotGizmo)
		) {
			character.setVileShootTime(this);
			character.changeState(new CannonAttack(this, isLongshotGizmo, character.grounded), forceChange: true);
		}
		else
		{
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
				character.changeSpriteFromName("ladder_shoot2", resetFrame: true);
				character.vileLadderShootCooldown = 0.35f;
			}
			character.setVileShootTime(this);
			CannonAttack.shootLogic(character, this);
		}
		if (isLongshotGizmo)
		{
			character.longshotGizmoCount++;
			if (character.longshotGizmoCount >= 5 || player.vileAmmo <= overrideAmmoUsage)
			{
				character.longshotGizmoCount = 0;
				character.isShootingLongshotGizmo = false;
			} else {
				shootTime = gizmoFireRate;
			}
			if (character.isShootingLongshotGizmo && character.charState is not CannonAttack) {
				character.isShootingLongshotGizmo = false;
				if (character.longshotGizmoCount > 0) {
					character.longshotGizmoCount = 0;
					shootTime = gizmoFireRate*2;
				}
			}
		}
	}

	public override void rideShoot(Character character, bool isHiding) {
		if (shootTime > 0) {
			return;
		}
		rideShootProj(character, isHiding);

		if (displayName == "Longshot Gizmo") {
			for (int i = 0; i < 2; i++) {
				Global.level.delayedActions.Add(new DelayedAction(
					delegate{ rideShootProj(character, isHiding); },
					gizmoFireRate * (float)(i + 1) + Global.spf
				));
			}
		}
		character.setVileShootTime(this, 1.3f);
	}

	public void rideShootProj(Character character, bool isHiding) {
		Point shootPos = character.pos.addxy(15 * character.xDir, -10f);
		Point? shootVel = new Point(0.75f, 0.01f);
		if (isHiding) {
			shootPos = character.pos;
			shootVel = new Point(0.75f, -0.1875f);
		}
		character.playSound("frontrunner", forcePlay: false, sendRpc: true);
		new VileCannonProj(
			this, shootPos, character.getShootXDir(), 0,
			character.player, character.player.getNextActorNetId(), shootVel, rpc: true
		);
	}
}
