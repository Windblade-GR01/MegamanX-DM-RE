using System;
using System.Collections.Generic;

namespace MMXOnline;

public class VileFlamethrower : Weapon
{
	public float vileAmmoUsage;

	public string projSprite;

	public string projFadeSprite;

	public int projId;

	public VileFlamethrower(VileFlamethrowerType vileFlamethrowerType)
	{
		rateOfFire = 1f;
		index = 123;
		type = (int)vileFlamethrowerType;
		switch (vileFlamethrowerType)
		{
		case VileFlamethrowerType.NoneNapalm:
			displayName = "None(NAPALM)";
			description = new string[2] { "Do not equip a Flamethrower.", "NAPALM will be used instead." };
			killFeedIndex = 126;
			break;
		case VileFlamethrowerType.NoneBall:
			displayName = "None(BALL)";
			description = new string[2] { "Do not equip a Flamethrower.", "BALL will be used instead." };
			killFeedIndex = 126;
			break;
		case VileFlamethrowerType.WildHorseKick:
			displayName = "Wild Horse Kick";
			projSprite = "flamethrower_whk";
			projFadeSprite = "flamethrower_whk_fade";
			vileAmmoUsage = 8f;
			projId = 191;
			description = new string[2] { "Shoot jets of flame from your leg.", "Strong, but not energy efficient." };
			killFeedIndex = 117;
			vileWeight = 2;
			break;
		case VileFlamethrowerType.SeaDragonRage:
			displayName = "Sea Dragon's Rage";
			projSprite = "flamethrower_sdr";
			projFadeSprite = "flamethrower_sdr_fade";
			vileAmmoUsage = 5f;
			projId = 192;
			description = new string[2] { "This powerful flamethrower can freeze", "enemies and even be used underwater." };
			killFeedIndex = 119;
			vileWeight = 4;
			break;
		case VileFlamethrowerType.DragonsWrath:
			displayName = "Dragon's Wrath";
			projSprite = "flamethrower_dw";
			projFadeSprite = "flamethrower_dw_fade";
			vileAmmoUsage = 24f;
			description = new string[2] { "A long arching flamethrower,", "useful against faraway enemies." };
			killFeedIndex = 118;
			projId = 193;
			vileWeight = 3;
			break;
		}
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		return vileAmmoUsage;
	}

	public override void vileShoot(WeaponIds weaponInput, Character character)
	{
		if (type == -1 || type == 3 || shootTime != 0f)
		{
			return;
		}
		switch (weaponInput)
		{
		case WeaponIds.VileFlamethrower:
			if (Global.level.raycast(character.pos, character.pos.addxy(0f, 25f), new List<Type> { typeof(Wall) }) == null && character.player.vileAmmo > 0f)
			{
				character.setVileShootTime(this);
				character.changeState(new FlamethrowerState(), forceChange: true);
			}
			break;
		case WeaponIds.VileBomb:
			if (Global.level.raycast(character.pos, character.pos.addxy(0f, 25f), new List<Type> { typeof(Wall) }) == null && character.player.vileAmmo > 0f)
			{
				character.setVileShootTime(this);
				character.changeState(new FlamethrowerState(), forceChange: true);
			}
			break;
		case WeaponIds.Napalm:
			if (character.player.vileAmmo > 0f)
			{
				character.changeState(new NapalmAttack(NapalmAttackType.Flamethrower), forceChange: true);
			}
			break;
		}
	}
}
