namespace MMXOnline;

public class VileCore : Weapon {
	public VileCore(int type) {
		index = 500;
		this.type = type;
		killFeedIndex = 0;
		vileWeight = 0;
		displayWeight = false;

		if (type == 0) {
			displayName = "Gunner";
			description = new string[] {
				"Has access to a wide arsenal,",
				"and can summon ride armors using scrap."
			};
			killFeedIndex = 0;
		} else if (type == 1) {
			displayName = "Pilot";
			description = new string[] {
				"Spawns with a ride armor but in exchange,",
				"the rides and vile has less HP.",
			};
		} else if (type == 2) {
			displayName = "Grappler";
			description = new string[] {
				"Has powerfull grab modes and lifesteal,",
				"but has less HP.",
			};
		}
	}
}

public class VileRideCore : Weapon {
	public VileRideCore(int type) {
		index = 501;
		this.type = type;
		killFeedIndex = 0;
		vileWeight = 0;
		displayWeight = false;

		if (type == 0) {
			displayName = "EG-01 Black Bear";
			description = new string[] {
				"A combat armor made by Vile. Has balanced stats.",
				"Can use the jump jets to hover."
			};
			killFeedIndex = 0;
		} else if (type == 1) {
			displayName = "DRA-00 Kangaroo";
			description = new string[] {
				"An armor designed for mining. Good at close range.",
				"It has powerful spinning claws on its fists"
			};
		} else if (type == 2) {
			displayName = "DRA-00 Hawk";
			description = new string[] {
				"An armor designed for aerial combat, equipped with a vernier",
				"jet on the back and missile launchers on the arms."
			};
		} else if (type == 3) {
			displayName = "DRA-00 Frog";
			description = new string[] {
				"An amphibious armor that functions underwater, made for",
				"subsea exploration. Has good jump ability."
			};	
		} else if (type == 4) {
			displayName = "GRZL Goliath";
			description = new string[] {
				"Co-created with Blast Hornet. This combat ride armor",
				"has an impressive amount of power and resistance."
			};
		} else if (type == 5) {
			displayName = "EG-08 Devil's Bear";
			description = new string[] {
				"Based on the engineering armor Golem, this ride armor is",
				"vitually indestructible. But generates too much heat to pilot."
			};
		} else if (type == 6) {
			displayName = "EG-02 Rabbit";
			description = new string[] {
				"A modified mining Ride Armor model once used for rock drilling",
				"has superior speed and damage, but lacks resistance."
			};
		}
	}
}

public class VileBody : Weapon {
	public VileBody(int type) {
		index = 502;
		this.type = type;
		killFeedIndex = 0;
		vileWeight = 0;
		displayWeight = false;

		if (type == 0) {
			displayName = "MK1";
			description = new string[] {
				"Vile original body.",
				"All-rounded and with good speed."
			};
		} else if (type == 1) {
			displayName = "MK2";
			description = new string[] {
				"Vile body rebuild by Dr. Doppler.",
				"Has good defense but is slower because of it."
			};
		} else if (type == 2) {
			displayName = "MKV";
			description = new string[] {
				"Vile body used in Jakob's incident. Can fly and use",
				"remote rides, but has mediocre defenses."
			};
		}
	}
}