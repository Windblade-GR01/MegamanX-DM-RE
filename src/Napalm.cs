namespace MMXOnline;

public class Napalm : Weapon
{
	public float vileAmmoUsage;

	public Napalm(NapalmType napalmType)
	{
		index = 117;
		weaponBarBaseIndex = 0;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 30;
		type = (int)napalmType;
		switch (napalmType)
		{
		case NapalmType.None:
			displayName = "None";
			description = new string[1] { "Do not equip a Napalm." };
			killFeedIndex = 126;
			break;
		case NapalmType.RumblingBang:
			displayName = "Rumbling Bang";
			vileAmmoUsage = 8f;
			rateOfFire = 2f;
			description = new string[2] { "This napalm sports a wide horizontal", "range but cannot attack upward." };
			vileWeight = 3;
			break;
		}
		if (napalmType == NapalmType.FireGrenade)
		{
			displayName = "Fire Grenade";
			vileAmmoUsage = 16f;
			rateOfFire = 4f;
			description = new string[2] { "This napalm travels along the", "ground, laying a path of fire." };
			killFeedIndex = 54;
			vileWeight = 3;
		}
		if (napalmType == NapalmType.SplashHit)
		{
			displayName = "Splash Hit";
			vileAmmoUsage = 16f;
			rateOfFire = 3f;
			description = new string[2] { "This napalm can attack foes above,", "but has a narrow horizontal range." };
			killFeedIndex = 79;
			vileWeight = 3;
		}
	}

	public override void vileShoot(Character character)
	{
		if (shootTime == 0f && character.tryUseVileAmmo(vileAmmoUsage))
		{
			character.changeState(new NapalmAttack(this), forceChange: true);
		}
	}

	public override void rideShoot(Character character, bool isHiding) {
		if (shootTime > 0) {
			return;
		}
		if (type == 0) {
			var proj = new NapalmGrenadeProj(
				this, character.pos, character.xDir,
				character.player, character.player.getNextActorNetId(), rpc: true
			);
		} else if (type == 1) {
			var proj = new MK2NapalmGrenadeProj(
				this, character.pos, character.xDir,
				character.player, character.player.getNextActorNetId(), null, rpc: true
			);
		} else if (type == 2) {
			var proj = new SplashHitGrenadeProj(
				this, character.pos, character.xDir,
				character.player, character.player.getNextActorNetId(), rpc: true
			);
		}
		character.setVileShootTime(this, 1.5f);
	}
}
