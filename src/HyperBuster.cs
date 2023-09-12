using System.Collections.Generic;

namespace MMXOnline;

public class HyperBuster : Weapon
{
	public const float ammoUsage = 7;

	public const float weaponAmmoUsage = 7;

	public HyperBuster()
	{
		index = 28;
		killFeedIndex = 48;
		weaponBarBaseIndex = 32;
		weaponBarIndex = 31;
		weaponSlotIndex = 36;
		shootSounds = new List<string> { "buster3X3", "buster3X3", "buster3X3", "buster3X3" };
		rateOfFire = 1.5f;
		switchCooldown = 0.25f;
		ammo = 0f;
		maxAmmo = 14;
		allowSmallBar = false;
		ammoGainMultiplier = 2;
	}

	public override void update()
	{
		base.update();
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 0f;
		}
		return 7;
	}

	public float getChipFactoredAmmoUsage(Player player, int chargeLevel) {
		if (chargeLevel >= 3) {
			return 0f;
		}
		return 7;
	}

	public static float getRateofFireMod(Player player) {
		return 1f;
	}

	public float getRateOfFire(Player player)
	{
		return rateOfFire * getRateofFireMod(player);
	}

	public override bool canShoot(int chargeLevel, Player player)
	{
		if (chargeLevel >= 3 && player.weapons[player.hyperChargeSlot].ammo > 0 && shootTime == 0f) {
			return true;
		}
		if (ammo >= getChipFactoredAmmoUsage(player, chargeLevel) &&
			player.weapons[player.hyperChargeSlot].ammo >= 4f && shootTime == 0f
		) {
			return player.character?.ctfFlag == null;
		}
		return false;
	}

	public bool canShootIncludeCooldown(Player player, int chargeLevel)
	{
		if (ammo >= getChipFactoredAmmoUsage(player, chargeLevel) && player.weapons.InRange(player.hyperChargeSlot))
		{
			return player.weapons[player.hyperChargeSlot].ammo > 0f;
		}
		return false;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		//player.character.changeState(new X3ChargeShot(chargeLevel >= 3 ? null : this), forceChange: true);
		if (player.character?.ownedByLocalPlayer == true) {
			new Anim(
				player.character.getShootPos(), "buster4_x3_muzzle",
				player.character.getShootXDir(), player.getNextActorNetId(),
				destroyOnEnd: true, sendRpc: true
			);
			new Buster3Proj(
				this, player.character.getShootPos(),
				player.character.getShootXDir(), 4,
				player, player.getNextActorNetId(),
				rpc: true
			);
		}
	}
}
