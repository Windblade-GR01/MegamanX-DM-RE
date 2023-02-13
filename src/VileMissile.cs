namespace MMXOnline;

public class VileMissile : Weapon
{
	public string projSprite;

	public float vileAmmo;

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
			description = new string[1] { "Do not equip a Missile." };
			vileAmmo = 8f;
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
			vileWeight = 3;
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

	public override void vileShoot(WeaponIds weaponInput, Character character)
	{
		Player player = character.player;
		if (shootTime > 0f || !player.cannonWeapon.isCooldownPercentDone(0.5f))
		{
			return;
		}
		if (character.charState is Idle || character.charState is Run || character.charState is Crouch)
		{
			if (character.tryUseVileAmmo(vileAmmo))
			{
				if (!character.isVileMK2)
				{
					character.setVileShootTime(this);
					character.changeState(new MissileAttack(), forceChange: true);
				}
				else if (!character.charState.isGrabbing)
				{
					character.setVileShootTime(this);
					MissileAttack.mk2ShootLogic(character, player.vileMissileWeapon.type == 0);
				}
			}
		}
		else
		{
			if (!(character.charState is InRideArmor))
			{
				return;
			}
			if (!character.isVileMK2)
			{
				character.setVileShootTime(this);
				if (player.vileMissileWeapon.type == 2 || player.vileMissileWeapon.type == 1)
				{
					character.playSound("vileMissile", forcePlay: false, sendRpc: true);
					new VileMissileProj(player.vileMissileWeapon, character.getFirstPOIOrDefault(), character.getShootXDir(), 0, character.player, character.player.getNextActorNetId(), new Point(character.xDir, 0f), rpc: true);
				}
				else
				{
					new StunShotProj(this, character.pos.addxy(15 * character.xDir, -10f), character.getShootXDir(), 0, player, player.getNextActorNetId(), character.getVileShootVel(aimable: true), rpc: true);
				}
			}
			else
			{
				character.setVileShootTime(this);
				if (player.vileMissileWeapon.type == 2 || player.vileMissileWeapon.type == 1)
				{
					character.playSound("mk2rocket", forcePlay: false, sendRpc: true);
					new VileMissileProj(player.vileMissileWeapon, character.getFirstPOIOrDefault(), character.getShootXDir(), 0, character.player, character.player.getNextActorNetId(), new Point(character.xDir, 0f), rpc: true);
				}
				else
				{
					MissileAttack.mk2ShootLogic(character, isStunShot: true);
				}
			}
		}
	}
}
