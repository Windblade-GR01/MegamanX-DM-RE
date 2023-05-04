using System.Collections.Generic;

namespace MMXOnline;

public class Buster : Weapon
{
	public List<BusterProj> lemonsOnField = new List<BusterProj>();
	public List<Projectile> hyperLemonsOnField = new List<Projectile>();
	float hyperBusterFireRate = 0.2f;

	public bool isUnpoBuster;

	public const float shootCooldown = 0.15f;

	public void setUnpoBuster()
	{
		isUnpoBuster = true;
		rateOfFire = 0.75f;
		weaponBarBaseIndex = 70;
		weaponBarIndex = 59;
		weaponSlotIndex = 121;
		killFeedIndex = 180;
	}

	public static bool isNormalBuster(Weapon weapon)
	{
		if (weapon is Buster buster)
		{
			return !buster.isUnpoBuster;
		}
		return false;
	}

	public static bool isWeaponUnpoBuster(Weapon weapon)
	{
		if (weapon is Buster buster)
		{
			return buster.isUnpoBuster;
		}
		return false;
	}

	public Buster()
	{
		index = 0;
		killFeedIndex = 0;
		weaponBarBaseIndex = 0;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 0;
		shootSounds = new List<string> { "", "", "", "" , "" };
		rateOfFire = 0.15f;
	}

	public override bool canShoot(int chargeLevel, Player player) {
		int minimumCharge = 0;
		if (player?.character != null && player.character.isHyperX) {
			minimumCharge = 1;
		} else {
			ammo = maxAmmo;
		}

		if (!base.canShoot(chargeLevel, player)) {
			return false;
		}
		if (chargeLevel > minimumCharge) {
			return true;
		}

		for (int i = lemonsOnField.Count - 1; i >= 0; i--) {
			if (lemonsOnField[i].destroyed) {
				lemonsOnField.RemoveAt(i);
			}
		}
		for (int i = hyperLemonsOnField.Count - 1; i >= 0; i--) {
			if (hyperLemonsOnField[i].destroyed) {
				hyperLemonsOnField.RemoveAt(i);
			}
		}
		if (minimumCharge >= 1) {
			return hyperLemonsOnField.Count < 3;
		}
		return lemonsOnField.Count < 3;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		string shootSound = "buster";
		if (chargeLevel >= 1f)
		{
			shootSound = "buster2";
		}
		if (chargeLevel >= 1f && player.hasArmArmor(2))
		{
			shootSound = "buster2X2";
		}
		if (chargeLevel >= 1f && player.hasArmArmor(3))
		{
			shootSound = "buster2X3";
		}
		if (chargeLevel >= 2f)
		{
			shootSound = "buster3";
		}
		if (chargeLevel >= 2f && player.hasArmArmor(3))
		{
			shootSound = "buster3X3";
		}
		if (chargeLevel >= 2f && player.hasArmArmor(2))
		{
			shootSound = "buster3X2";
		}
		if (chargeLevel >= 3f)
		{
			shootSound = "buster4";
		}
		if (chargeLevel >= 3f && player.hasArmArmor(2))
		{
			shootSound = "buster4X2";
		}
		if (chargeLevel >= 3f && player.hasArmArmor(3))
		{
			shootSound = "buster3X3";
		}
		bool hasUltArmor = player.character.hasUltimateArmorBS.getValue();
		Character character = player.character;
		if (character != null && character.isHyperX && chargeLevel > 0f)
		{
			new BusterUnpoProj(this, pos, xDir, player, netProjId);
			new Anim(pos, "buster_unpo_muzzle", xDir, null, destroyOnEnd: true);
			shootSound = "buster2";
		}
		else if (player.character.stockedCharge > 0 && !player.hasArmArmor((int)ArmorId.Xtreme)) {
			player.character.changeState(new X2ChargeShot(1), forceChange: true);
		}
		else if (chargeLevel == 0f)
		{
			lemonsOnField.Add(new BusterProj(this, pos, xDir, 0, player, netProjId));
		}
		else if (chargeLevel == 1f) {
			var tempProj = new Buster2Proj(this, pos, xDir, player, netProjId);
		}
		else if (chargeLevel == 2f)
		{
			if (player.hasArmArmor((int)ArmorId.Xtreme)) {
				new Buster3Proj(this, pos, xDir, 4, player, netProjId);
			}
			else if (player.hasArmArmor(2)) {
				new Buster3Proj(this, pos, xDir, 5, player, netProjId);
			} 
			else if (player.hasArmArmor(3)) {
				new Buster3Proj(this, pos, xDir, 6, player, netProjId);
			}
			else if (hasUltArmor) {
				new Buster3Proj(this, pos, xDir, 8, player, netProjId);
			}  
			else {
				new Buster3Proj(this, pos, xDir, 0, player, netProjId);
			}
		}
		else if (chargeLevel == 3 && player.hasArmArmor(ArmorId.Max)) {
			if (player.character.ownedByLocalPlayer) {
				new Anim(
					character.getShootPos(), "buster4_x3_muzzle",
					character.getShootXDir(), player.getNextActorNetId(),
					destroyOnEnd: true, sendRpc: true
				);
				new Buster3Proj(
					player.weapon, character.getShootPos(), character.getShootXDir(), 10,
					player, player.getNextActorNetId(), rpc: true
				);
			}
		}
		else if (chargeLevel >= 3f)
		{
			if (hasUltArmor)
			{
				if (player.hasArmArmor(2))
				{
					player.character.changeState(new X2ChargeShot(2), forceChange: true);
				}
				else
				{
				    //new Anim(pos.clone(), "buster4_muzzle_flash", xDir, null, destroyOnEnd: true);
					new Anim(pos.clone(), "buster_plasma_muzzle", xDir, null, destroyOnEnd: true);
					new BusterPlasmaProj(this, pos, xDir, player, netProjId);
				}
				shootSound = "plasmaShot";
			}
			else if (player.hasArmArmor(0)) {
				if (player.character.ownedByLocalPlayer) {
					new Anim(character.getShootPos(), "buster4_x3_muzzle", character.getShootXDir(), player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
					new Buster3Proj(
						this, character.getShootPos(),
						character.getShootXDir(), 10,
						player, player.getNextActorNetId(),
						rpc: true
					);
				}
			} else if (player.hasArmArmor(1)) {
				new Anim(pos.clone(), "buster4_muzzle_flash", xDir, null, destroyOnEnd: true);
				int xOff = xDir * -5;
				player.setNextActorNetId(netProjId);

				createBuster4Line(pos.x + (float)xOff, pos.y, xDir, player, 0f);
				Global.level.delayedActions.Add(new DelayedAction(delegate{
					createBuster4Line(pos.x + (float)xOff, pos.y, xDir, player, 10f / 60f);
				}, 2.8f/60f));
				Global.level.delayedActions.Add(new DelayedAction(delegate{
					createBuster4Line(pos.x + (float)xOff, pos.y, xDir, player, 5f / 60f, true);
				}, 5.8f/60f));
			}
			else if (player.hasArmArmor(2))
			{
				player.character.changeState(new X2ChargeShot(0), forceChange: true);
			}
			else if (player.hasArmArmor(3))
			{
				player.character.changeState(new X3ChargeShot(null), forceChange: true);
			}
			else if (player.hasArmArmor((int)ArmorId.Xtreme))
			{
				player.character.changeState(new XtremeChargeShot(0), forceChange: true);
			}
		}
		if (player != null && player.character?.ownedByLocalPlayer == true)
		{
			player.character.playSound(shootSound, forcePlay: false, sendRpc: true);
		}
	}
}
