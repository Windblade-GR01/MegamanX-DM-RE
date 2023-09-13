using System;
using System.Collections.Generic;

namespace MMXOnline;

// Tag: Vile weapon.
public class VileBall : Weapon
{
	public float vileAmmoUsage;

	public string attackButton = "none";

	public VileBall(VileBallType vileBallType, string attackButton = "none")
	{
		this.attackButton = attackButton;
		rateOfFire = 1f;
		index = 115;
		weaponBarBaseIndex = 27;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 15;
		type = (int)vileBallType;
		switch (vileBallType)
		{
		case VileBallType.NoneNapalm:
			displayName = "None(NAPALM)";
			description = new string[2] { "Do not equip a Ball.", "NAPALM will be used instead." };
			killFeedIndex = 126;
			break;
		case VileBallType.NoneFlamethrower:
			displayName = "None(FLAMETHROWER)";
			description = new string[2] { "Do not equip a Ball.", "FLAMETHROWER will be used instead." };
			killFeedIndex = 126;
			break;
		case VileBallType.AirBombs:
			displayName = "Explosive Round";
			vileAmmoUsage = 6;
			description = new string[2] { "These bombs split into two", "upon contact with the ground." };
			vileWeight = 2;
			break;
		case VileBallType.StunBalls:
			displayName = "Spread Shot";
			vileAmmoUsage = 3;
			description = new string[2] { "Unleash a fan of energy balls", "that stun enemies in their tracks." };
			killFeedIndex = 55;
			vileWeight = 2;
			break;
		case VileBallType.PeaceOutRoller:
			rateOfFire = 1.75f;
			displayName = "Peace Out Roller";
			vileAmmoUsage = 10;
			rateOfFire = 1.25f;
			description = new string[2] { "This electric ball splits into two upon", "upon contact with the ground." };
			killFeedIndex = 80;
			vileWeight = 3;
			break;
		}
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		return vileAmmoUsage;
	}

	public override void vileShoot(Character character)
	{
		if (shootTime > 0f || !character.tryUseVileAmmo(vileAmmoUsage)) {
			return;
		}
		character.setVileShootTime(this);
		character.vileShootThisFrame = true;
		character.changeState(new AirBombAttack(this, attackButton), forceChange: true);
	}

	public override void rideShoot(Character character, bool isHiding) {
		if (shootTime > 0) {
			return;
		}
		if (type == 0) {
			Global.level.delayedActions.Add(new DelayedAction(
				delegate{ rideAirBomb(character); },
				Global.spf*20
			));
			rideAirBomb(character);
		}
		else if (type == 1) {
			
			Point shootPos = character.pos.addxy(15 * character.xDir, -10f);
			if (isHiding) {
				shootPos = character.pos;
			}
			new StunShotProj(
				new VileElectricBomb(), shootPos, character.xDir, 1, character.player,
				character.player.getNextActorNetId(), new Point(150 * character.xDir, 0f),
				rpc: true
			);
			Global.level.delayedActions.Add(new DelayedAction(
				delegate{ 
					new StunShotProj(
						new VileElectricBomb(), shootPos, character.xDir, 1, character.player,
						character.player.getNextActorNetId(), new Point(142 * character.xDir, -37.5f),
						rpc: true
					);
				}, 0.1f
			));
			Global.level.delayedActions.Add(new DelayedAction(
				delegate{ 
					new StunShotProj(
						new VileElectricBomb(), shootPos, character.xDir, 1, character.player,
						character.player.getNextActorNetId(), new Point(134 * character.xDir, -75f),
						rpc: true
					);
				}, 0.2f
			));
		} else if (type == 2) {
			var proj = new PeaceOutRollerProj(
				this, character.pos, character.xDir,
				character.player, 0, character.player.getNextActorNetId(), null, rpc: true
			);
			proj.vel.y = -200;
			proj.maxTime = 1.6f;
		}
		character.setVileShootTime(this, 1.8f);
	}

	public void rideAirBomb(Character character) {
		var proj = new VileBombProj(
			this, character.pos, character.xDir,
			character.player, 0, character.player.getNextActorNetId(), null, rpc: true
		);
		proj.vel.y = -200;
		proj.maxTime = 1f;
		character.setVileShootTime(this, 1.8f);
	}
}
