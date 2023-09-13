using System;
using System.Collections.Generic;

namespace MMXOnline;

// Tag: Vile weapon.
public class VileFlamethrower : Weapon
{
	public float vileAmmoUsage;

	public string projSprite;

	public string projFadeSprite;

	public int projId;
	
	private string attackButton;

	public VileFlamethrower(VileFlamethrowerType vileFlamethrowerType, string attackButton = "none")
	{
		this.attackButton = attackButton;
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
			rateOfFire = 2f;
			displayName = "Wild Horse Kick";
			projSprite = "flamethrower_whk";
			projFadeSprite = "flamethrower_whk_fade";
			vileAmmoUsage = 8f;
			projId = 191;
			description = new string[2] { "Shoot jets of flame from your leg.", "Strong, but not energy efficient." };
			killFeedIndex = 117;
			vileWeight = 3;
			break;
		case VileFlamethrowerType.SeaDragonRage:
			rateOfFire = 3f;
			displayName = "Sea Dragon's Rage";
			projSprite = "flamethrower_sdr";
			projFadeSprite = "flamethrower_sdr_fade";
			vileAmmoUsage = 12f;
			projId = 192;
			description = new string[2] { "This powerful flamethrower can freeze", "enemies and even be used underwater." };
			killFeedIndex = 119;
			vileWeight = 3;
			break;
		case VileFlamethrowerType.DragonsWrath:
			rateOfFire = 2f;
			displayName = "Dragon's Wrath";
			projSprite = "flamethrower_dw";
			projFadeSprite = "flamethrower_dw_fade";
			vileAmmoUsage = 6f;
			description = new string[2] { "A long arching flamethrower,", "useful against faraway enemies." };
			killFeedIndex = 118;
			projId = 193;
			vileWeight = 2;
			break;
		}
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		return vileAmmoUsage;
	}

	public override void vileShoot(Character character)
	{
		if (shootTime == 0f && character.tryUseVileAmmo(vileAmmoUsage))
		{
			character.setVileShootTime(this);
			character.vileShootThisFrame = true;
			character.changeState(new FlamethrowerState(this, attackButton), forceChange: true);
		}
	}

	public override void rideShoot(Character character, bool isHiding) {
		if (shootTime > 0) {
			return;
		}
		Global.level.delayedActions.Add(new DelayedAction(
			delegate{ shootRideFlame(character); },
			Global.spf*4
		));
		Global.level.delayedActions.Add(new DelayedAction(
			delegate{ shootRideFlame(character);; },
			Global.spf*8
		));
		if (type != 2) {
			Global.level.delayedActions.Add(new DelayedAction(
				delegate{ shootRideFlame(character);; },
				Global.spf*12
			));
			Global.level.delayedActions.Add(new DelayedAction(
				delegate{ shootRideFlame(character);; },
				Global.spf*16
			));
		}
		if (type == 1) {
			Global.level.delayedActions.Add(new DelayedAction(
				delegate{ shootRideFlame(character);; },
				Global.spf*20
			));
		}

		shootRideFlame(character);
		character.playSound("flamethrower");
		shootTime = 1;
	}

	public void shootRideFlame(Character character) {
		var proj = new FlamethrowerProj(
			this, character.pos,
			character.xDir, false, character.player,
			character.player.getNextActorNetId(), sendRpc: true
		);
		if (projId != (int)ProjIds.DragonsWrath) {
			proj.vel.y = -200;
			proj.vel.x *= 2.5f;
			proj.maxTimeMul = 2.25f;
			if (projId == (int)ProjIds.SeaDragonRage) {
				proj.maxTimeMul = 3.125f;
			}
			proj.useGravity = true;
		}
	}
}
