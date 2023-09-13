using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class Buster : Weapon
{
	public List<BusterProj> lemonsOnField = new List<BusterProj>();
	public List<Projectile> hyperLemonsOnField = new List<Projectile>();
	float hyperBusterFireRate = 0.2f;

	public bool isUnpoBuster;

	public const float shootCooldown = 0.15f;

	public Buster() {
		index = 0;
		killFeedIndex = 0;
		weaponBarBaseIndex = 0;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 0;
		shootSounds = new List<string> { "", "", "", "", "" };
		rateOfFire = 0.15f;
		forceDefaultXShot = true;
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 0;
	}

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

	public override bool canShoot(int chargeLevel, Player player) {
		int minimumCharge = 0;
		if (player?.character != null && !player.isRaidBoss && player.character.isHyperX) {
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
		return lemonsOnField.Count < 2;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId)
	{
		if (player.isRaidBoss && chargeLevel < 1) {
			chargeLevel = 1;
		}
		string shootSound = "buster";
		shootSound = chargeLevel switch {
			0 => "buster",
			1 => "buster2",
			2 => "buster3",
			_ => "buster4"
		};
		if (player.isRaidBoss) {
			
		} else if (player.hasArmArmor(ArmorId.Giga)) {
			shootSound = chargeLevel switch {
				1 => "buster2X2",
				3 => "buster3X2",
				4 when (
					player.character.stockedCharge > 0
				) => "buster4X2",
				4 => "buster4X2",
				_ => shootSound
			};
		} else if (player.hasArmArmor(ArmorId.Max)) {
			shootSound = chargeLevel switch {
				1 => "buster2X3",
				3 => "buster3X3",
				4 => "buster3X3",
				_ => shootSound
			};
		} else if (player.hasArmArmor(ArmorId.Xtreme)) {
			shootSound = chargeLevel switch {
				1 => "buster2X2",
				3 => "buster3X2",
				4 => "buster4X2",
				_ => shootSound
			};
		} else if (player.hasArmArmor((int)ArmorId.Force) && player.hasAltArmor(ArmorP.Arm)) {
			shootSound = chargeLevel switch {
				0 => shootSound,
				_ => "stockBuster"
			};
		}

		bool hasUltArmor = player.character.hasUltimateArmorBS.getValue();
		Character character = player.character;
		if (character != null && !player.isRaidBoss && character.isHyperX && chargeLevel > 0f)
		{
			new BusterUnpoProj(this, pos, xDir, player, netProjId);
			new Anim(pos, "buster_unpo_muzzle", xDir, null, destroyOnEnd: true);
			shootSound = "buster2";
		}
		else if (player.character.stockedCharge > 0 && chargeLevel >= 4) {
			shootTime = 0;
			player.character.changeState(new X2ChargeShot(1), forceChange: true);
		}
		// Stock buster fire code.
		else if (!player.isRaidBoss &&
			player.hasArmArmor((int)ArmorId.Force) &&
			player.hasAltArmor(ArmorP.Arm)
		) {
			if (chargeLevel < 1) {
				if (player.character.stockBusterCount >= 1) {
					new BusterStockProj(this, pos, xDir, player, netProjId);
				} else {
					lemonsOnField.Add(new BusterProj(this, pos, xDir, 0, player, netProjId));
				}
			} else {
				new Buster2Proj(this, pos, xDir, player, netProjId);
			}
		}
		else if (chargeLevel == 0f && player.character.stockBusterCount <= 0) {
			lemonsOnField.Add(new BusterProj(this, pos, xDir, 0, player, netProjId));
		}
		else if (chargeLevel == 1f) {
			new Buster2Proj(this, pos, xDir, player, netProjId);
		}
		else if (chargeLevel == 2f) {
			if (player.hasArmArmor((int)ArmorId.Xtreme)) {
				new Buster3Proj(this, pos, xDir, 5, player, netProjId);
			}
			else if (player.hasArmArmor((int)ArmorId.Force) && !player.hasAltArmor(ArmorP.Arm)) {
				new Buster3Proj(this, pos.addxy(character.xDir + 4, 0), xDir, 8, player, netProjId);
				new Anim(pos.addxy(character.xDir + 2, 0), "buster4_x3_muzzle", xDir, null, destroyOnEnd: true);
			}
			else {
				new Buster3Proj(this, pos, xDir, 0, player, netProjId);
			}
		}
		else if (!player.isRaidBoss && chargeLevel == 3 && player.hasArmArmor(ArmorId.Max)) {
			if (player.character.ownedByLocalPlayer) {
				new Anim(
					character.getShootPos(), "buster4_x3_muzzle",
					character.getShootXDir(), player.getNextActorNetId(),
					destroyOnEnd: true, sendRpc: true
				);
				new Buster3Proj(
					player.weapon, character.getShootPos(), character.getShootXDir(), 4,
					player, player.getNextActorNetId(), rpc: true
				);
				if (player.ownedByLocalPlayer && player.isRaidBoss) {
					new BusterX3Proj2(player.weapon, character.getShootPos(), character.getShootXDir(), 0, player, player.getNextActorNetId(), rpc: true);
					new BusterX3Proj2(player.weapon, character.getShootPos(), character.getShootXDir(), 1, player, player.getNextActorNetId(), rpc: true);
					new BusterX3Proj2(player.weapon, character.getShootPos(), character.getShootXDir(), 2, player, player.getNextActorNetId(), rpc: true);
					new BusterX3Proj2(player.weapon, character.getShootPos(), character.getShootXDir(), 3, player, player.getNextActorNetId(), rpc: true);
				}
			}
		}
		else if (chargeLevel >= 3f)
		{
			if (hasUltArmor) {
				//new Anim(pos.clone(), "buster4_muzzle_flash", xDir, null, destroyOnEnd: true);
				new Anim(pos.clone(), "buster_plasma_muzzle", xDir, null, destroyOnEnd: true);
				new BusterPlasmaProj(this, pos, xDir, player, netProjId);

				shootSound = "plasmaShot";

				if (chargeLevel >= 4 && player.ownedByLocalPlayer && player.isRaidBoss) {
					new BusterX3Proj2(player.weapon, character.getShootPos(), character.getShootXDir(), 0, player, player.getNextActorNetId(), rpc: true);
					new BusterX3Proj2(player.weapon, character.getShootPos(), character.getShootXDir(), 1, player, player.getNextActorNetId(), rpc: true);
					new BusterX3Proj2(player.weapon, character.getShootPos(), character.getShootXDir(), 2, player, player.getNextActorNetId(), rpc: true);
					new BusterX3Proj2(player.weapon, character.getShootPos(), character.getShootXDir(), 3, player, player.getNextActorNetId(), rpc: true);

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
			}
			else if (player.hasArmArmor(0)) {
				if (player.character.ownedByLocalPlayer) {
					new Anim(character.getShootPos(), "buster4_x3_muzzle",
						character.getShootXDir(), player.getNextActorNetId(),
						destroyOnEnd: true, sendRpc: true
					);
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
			else if (player.hasArmArmor(2)) {
				if (player.character.charState is not WallSlide) {
					shootTime = 0;
				}
				player.character.changeState(new X2ChargeShot(0), forceChange: true);
			}
			else if (player.hasArmArmor(3)) {
				player.character.changeState(new X3ChargeShot(), forceChange: true);
			}
			else if (player.hasArmArmor((int)ArmorId.Xtreme)) {
				if (player.character.charState is not WallSlide) {
					shootTime = 0;
				}
				player.character.changeState(new XtremeChargeShot(0), forceChange: true);
			}
			else if (player.hasArmArmor((int)ArmorId.Force) && !player.hasAltArmor(ArmorP.Arm))
			{
				new BusterForcePlasmaProj(this, pos, xDir, player, netProjId);
				new Anim(pos.clone(), "buster_plasma_muzzle", xDir, null, destroyOnEnd: true);
				shootSound = "plasmaShot";
			}
		}
		if (player != null && player.character?.ownedByLocalPlayer == true) {
			player.character.playSound(shootSound, forcePlay: false, sendRpc: true);
		}
	}
}
