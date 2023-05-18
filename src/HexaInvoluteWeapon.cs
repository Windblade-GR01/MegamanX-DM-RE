namespace MMXOnline;

public class HexaInvoluteWeapon : Weapon {
	public HexaInvoluteWeapon() {
		index = 125;
		killFeedIndex = 179;
		displayName = "Hexa Involute";
		description = new string[] {
			"Vile V Overdrive Attack.\n" +
			"Expels streams of electricity\n" +
			"to attack enemies."
		};
		moduleId = (int)VileModuleIds.HexaInvolute;
	}

	public override void vileShoot(Character character) {
		if (character.isVileMK5) {
			character.changeState(new HexaInvoluteState(), forceChange: true);
		}
	}
}
