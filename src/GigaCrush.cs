using System.Collections.Generic;

namespace MMXOnline;

public class GigaCrush : Weapon {
	public GigaCrush() {
		shootSounds = new List<string> { "", "", "", "" };
		rateOfFire = 1f;
		ammo = 0f;
		index = 25;
		weaponBarBaseIndex = 25;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 25;
		killFeedIndex = 13;
		maxAmmo = 28;
	}

	public override float getAmmoUsage(int chargeLevel) {
		return 28;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		setAttackState(player);
	}

	public void setAttackState(Player player) {
		if (!player.character.ownedByLocalPlayer) {
			return;
		}
		ammo = 0;
		player.character.changeState(new GigaCrushCharState(), forceChange: true);
		new GigaCrushEffect(player.character, true);
		player.character.playSound("GigaCrushX2", sendRpc: true);
	}

	public override bool canShoot(int chargeLevel, Player player) {
		if (player.character?.ctfFlag == null) {
			return ammo >= 28;
		}
		return false;
	}
}
