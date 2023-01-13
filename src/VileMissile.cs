namespace MMXOnline;

public class VileMissile : Weapon
{
	public string projSprite;

	public float vileAmmo;

	public bool isRandomMisile;

	public VileMissile(VileMissileType vileMissileType)
	{
		index = 110;
		weaponBarBaseIndex = 26;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 42;
		killFeedIndex = 17;
		type = (int)vileMissileType;
		switch (vileMissileType)
		{
		case VileMissileType.None:
			displayName = "None";
			rateOfFire = 0.75f;
			projSprite = "missile_hc_proj";
			description = new string[1] { "Do not equip a Missile." };
			killFeedIndex = 126;
			break;
		case VileMissileType.StunShot:
			rateOfFire = 0.75f;
			displayName = "Stun Shot";
			vileAmmo = 8f;
			description = new string[2] { "Stops enemies in their tracks,", "but deals no damage." };
			vileWeight = 3;
			break;
		case VileMissileType.HumerusCrush:
			rateOfFire = 0.75f;
			displayName = "Humerus Crush";
			projSprite = "missile_hc_proj";
			vileAmmo = 8f;
			description = new string[2] { "This missile shoots straight", "and deals decent damage." };
			killFeedIndex = 74;
			vileWeight = 2;
			break;
		case VileMissileType.PopcornDemon:
			rateOfFire = 0.75f;
			displayName = "Popcorn Demon";
			projSprite = "missile_pd_proj";
			vileAmmo = 12f;
			description = new string[2] { "This missile splits into 3", "and can cause great damage." };
			killFeedIndex = 76;
			vileWeight = 3;
			break;
		}
	}

	public override void vileShoot(Character character)
	{
		Player player = character.player;
		if (shootTime > 0f)
		{
			return;
		}
		if (character.charState is Idle || character.charState is Run || character.charState is Crouch)
		{
			if (type < 0 || isRandomMisile) {
				return;
			}
			if (character.tryUseVileAmmo(vileAmmo))
			{
				if (!character.isVileMK2)
				{
					character.setVileShootTime(this);
					character.changeState(new MissileAttack(this), forceChange: true);
				}
				else if (!character.charState.isGrabbing)
				{
					character.setVileShootTime(this);
					MissileAttack.mk2ShootLogic(character, this);
				}
			}
		}
		else if (character.charState is InRideArmor)
		{
			if (type < 0) {
				isRandomMisile = true;
				return;
			}
			if (isRandomMisile) {
				type = Helpers.randomRange(1,2);
				if (type == 1) {
					projSprite = "missile_pd_proj";
				} else {
					projSprite = "missile_hc_proj";
				}
			}
			if (!character.isVileMK2)
			{
				character.setVileShootTime(this, 2);
				if (type == 0) {
					new StunShotProj(
						this, character.pos.addxy(15 * character.xDir, -10f), character.getShootXDir(),
						0, player, player.getNextActorNetId(), character.getVileShootVel(aimable: false), rpc: true
					);
				} else {
					new VileMissileProj(
						this, character.pos.addxy(15 * character.xDir, -10f), character.getShootXDir(),
						0, player, player.getNextActorNetId(), character.getVileShootVel(aimable: false), rpc: true
					);
				}
			}
			else
			{
				character.setVileShootTime(this, 2);
				MissileAttack.mk2ShootLogic(character, this);
			}
		}
	}
}
