using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class TriadThunder : Weapon {
	public bool triadLock = false;

	public TriadThunder() {
		//shootSounds = new List<string> { "triadThunder", "triadThunder", "triadThunder", "" };
		rateOfFire = 1.9f;
		switchCooldown = 0.25f;
		index = 19;
		weaponBarBaseIndex = 19;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 19;
		killFeedIndex = 42;
		weaknessIndex = 24;
		maxAmmo = 16;
		ammo = maxAmmo;
		allowSmallBar = false;
		forceDefaultXShot = true;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 2) {
			return 2;
		}
		return 1;
	}

	public override void update() {
		base.update();
		if (shootTime <= 0.75f) {
			triadLock = false;
		}
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (player.character == null) {
			return;
		}
		if (chargeLevel < 2) {
			player.setNextActorNetId(netProjId);
			new XTriadMK2(this, 0, pos, xDir, player, player.getNextActorNetId(allowNonMainPlayer: true));
			new XTriadMK2(this, 1, pos, xDir, player, player.getNextActorNetId(allowNonMainPlayer: true));
			new XTriadMK2(this, 2, pos, xDir, player, player.getNextActorNetId(allowNonMainPlayer: true));
			player.character.playSound("voltcTriadThunder");
		}
		else if (player.character.ownedByLocalPlayer) {
			if (chargeLevel >= 3 && player.input.isHeld("down", player)) {
				addAmmo(-2f, player);
				player.character.changeState(new TriadThunderChargedState(player.character.grounded), forceChange: true);
			} else {
				int type;
				if (player.character.reverseTriad) {
					type = 0;
					player.character.reverseTriad = false;
				} else {
					type = 1;
					player.character.reverseTriad = true;
				}
				shootMeleeTriad(player, type, netProjId, (int)chargeLevel);
				RPC.shootTriad.sendRpc(player.id, type, netProjId, (byte)chargeLevel);
			}
		}
	}

	public void shootMeleeTriad(Player player, int type, ushort netProjId, int chargeLv) {
		if (type == 0) {
			type = -1;
		}
		if (player.character == null) {
			return;
		}
		player.setNextActorNetId(netProjId);
		Point pos = player.character.pos;
		int xDir = player.character.xDir;

		TriadThunderProj triadThunderProj = new TriadThunderProj(
			this, pos, xDir, type,
			player, player.getNextActorNetId(true)
		);
		triadThunderProj.balls = new List<TriadThunderBall> {
			new TriadThunderBall(this, pos, xDir, player, player.getNextActorNetId(true)),
			new TriadThunderBall(this, pos, xDir, player, player.getNextActorNetId(true)),
			new TriadThunderBall(this, pos, xDir, player, player.getNextActorNetId(true)),
		};
		if (chargeLv >= 3 && player.hasPlasma()) {
			triadThunderProj.releasePlasma = true;
		}

		player.character.playSound("triadThunder");
		triadLock = true;
	}
}
