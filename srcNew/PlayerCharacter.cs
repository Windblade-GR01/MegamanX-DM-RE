namespace MMXOnline;

public partial class Character : Actor, IDamagable {

	public bool isLastStand;

	// HP related
	public float shieldHealth = 0;
	public float subTankCooldown;
	public static float subTankCooldownMax = 2;

	// Xtreme Armor stuff
	public bool hasOverclock() {
		return false;
	}
	public bool hasOverclock(ArmorP armorP) {
		return hasOverclock((int)armorP);
	}
	public bool hasOverclock(int armorP) {
		return false;
	}
	public bool hasFullOverclock() {
		bool hasFullOverclock = true;
		for (int i = 0; i < 4; i++) {
			if (!hasOverclock(i)) {
				hasFullOverclock = false;
				break;
			}
		}
		return hasFullOverclock;
	}
	public bool isInXtremeDash;
	public float xtremeDashCooldown = 0;
	public static float xtremeDashMaxCooldown = 2;

	// Shoto Moves
	public static float maxKoryukenCooldownTime = 1;
	public static float maxGadoukenCooldownTime = 1;
}

public partial class Player {

	public bool isPilotVile() {
		return false;
	}
}