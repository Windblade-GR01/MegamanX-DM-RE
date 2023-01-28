using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MMXOnline;

public class FrozenCastle : Weapon {
	public FrozenCastle() {
		displayName = "Frozen Castle";
		description = new string[] {
			"By utilizing a thin layer of ice,",
			"this armor reduces damage by 12.5%."
		};
		moduleId = (int)VileModuleIds.FrozenCastle;
	}
}

public class SpeedDevil : Weapon {
	public SpeedDevil() {
		displayName = "Speed Devil";
		description = new string[] {
			"With a layer of atmospheric pressure,",
			"increases movement speed by 10%."
		};
		moduleId = (int)VileModuleIds.SpeedDevil;
	}
}