namespace MMXOnline;

public class HexaInvoluteWeapon : Weapon {
	public HexaInvoluteWeapon() {
		index = 123;
		killFeedIndex = 179;
		displayName = "Hexa Involute";
		description = new string[] {
			"Vile V Overdrive Attack.",
			"Expels streams of electricity to attack enemies."
		};
		moduleId = (int)VileModuleIds.HexaInvolute;
	}

	public override void vileShoot(Character character) {
		if (character.isVileMK5) {
			character.changeState(new HexaInvoluteState(), forceChange: true);
		}
	}
}
