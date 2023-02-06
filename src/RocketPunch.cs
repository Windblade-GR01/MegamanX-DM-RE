namespace MMXOnline;

public class RocketPunch : Weapon
{
	public float vileAmmoUsage;

	public string projSprite;

	public RocketPunch(RocketPunchType rocketPunchType)
	{
		index = 113;
		weaponBarBaseIndex = 0;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 31;
		weaponSlotIndex = 45;
		type = (int)rocketPunchType;
		switch (rocketPunchType)
		{
		case RocketPunchType.None:
			displayName = "None";
			description = new string[1] { "Do not equip a Rocket Punch." };
			killFeedIndex = 126;
			break;
		case RocketPunchType.GoGetterRight:
			rateOfFire = 1f;
			displayName = "Go-Getter Right";
			vileAmmoUsage = 8f;
			projSprite = "rocket_punch_proj";
			description = new string[2] { "A rocket punch sends your fist", "flying to teach enemies a lesson." };
			vileWeight = 3;
			break;
		case RocketPunchType.SpoiledBrat:
			rateOfFire = 0.2f;
			displayName = "Spoiled Brat";
			vileAmmoUsage = 8f;
			projSprite = "rocket_punch_sb_proj";
			description = new string[2] { "Though lacking in power, this", "rocket punch offers intense speed." };
			killFeedIndex = 77;
			vileWeight = 3;
			break;
		}
		if (rocketPunchType == RocketPunchType.InfinityGig)
		{
			rateOfFire = 1f;
			displayName = "Infinity Gig";
			vileAmmoUsage = 16f;
			projSprite = "rocket_punch_ig_proj";
			description = new string[2] { "Advanced homing technology can be", "difficult to get a handle on." };
			killFeedIndex = 78;
			vileWeight = 3;
		}
	}

	public override void vileShoot(WeaponIds weaponInput, Character character)
	{
		if ((!(character.charState is RocketPunchAttack) || type == 1) && shootTime == 0f && !(character.charState is Dash) && !(character.charState is AirDash) && character.tryUseVileAmmo(vileAmmoUsage))
		{
			character.setVileShootTime(this);
			if (character.charState is RocketPunchAttack rpa)
			{
				rpa.shoot();
			}
			else
			{
				character.changeState(new RocketPunchAttack(this), forceChange: true);
			}
		}
	}

	public override void rideShoot(Character character, bool isHiding) {
		if (shootTime > 0) {
			return;
		}
		character.playSound("rocketPunch", forcePlay: false, sendRpc: true);
		var proj = new RocketPunchProj(
			this, character.pos,
			character.xDir, character.player,
			character.player.getNextActorNetId(),
			rpc: true
		);
		character.setVileShootTime(this, 2);
	}
}
