using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MMXOnline;

public class FrozenCastle : Weapon {
	public FrozenCastle() {
		displayName = "Frozen Castle";
		description = new string[] {
			"By utilizing a thin layer of ice," + "\n" +
			"reduces damage by 6.25% per charge" + "\n" +
			"with a max of 4 charges."
		};
		moduleId = (int)VileModuleIds.FrozenCastle;
	}
}

public class InfernalCapacity : Weapon {
	static readonly float reduction = 0.2f;
	
	public InfernalCapacity() {
		displayName = "Infernal Capacity";
		description = new string[] {
			"Reduces cooldowns by [" + reduction + "s * damage]",
			"when Vile takes damage."
		};
		moduleId = (int)VileModuleIds.InfernalCapacity;
	}
}

// The beta name for this was Flame Haze.
public class PhoenixFlame : Weapon {
	public static readonly float ammoRefill = 12;

	public PhoenixFlame() {
		displayName = "Phoenix Flame";
		description = new string[] {
			"Resets cooldowns of all weapons and",
			"fills " + ammoRefill + " ammo when Vile kills an enemy."
		};
		moduleId = (int)VileModuleIds.PhoenixFlame;
	}
}

public class ThundergodRage : Weapon {
	public ThundergodRage() {
		displayName = "Thundergod Rage";
		description = new string[] {
			"Releases a sharpnel that mini-flinches",
			"enemies when Vile is flinched."
		};
		moduleId = (int)VileModuleIds.ThundergodRage;
	}
}

public class SpeedDevil : Weapon {
	public SpeedDevil() {
		displayName = "Speed Devil";
		description = new string[] {
			//"A layer of atmospheric pressure adds speed by reducing resistance",
			"Increases Vile speed by 60% on kills.",
			"Last 2.25 seconds after a kill."
		};
		moduleId = (int)VileModuleIds.SpeedDevil;
	}
}

public class ShiningSpark : Weapon {
	public ShiningSpark() {
		displayName = "Shining Spark";
		description = new string[] {
			"Allow Vile to build up speed over time.",
			"Speed boost stack 8% per second."
		};
		moduleId = (int)VileModuleIds.ShiningSpark;
	}
}

public class DemonImpulse : Weapon {
	public DemonImpulse() {
		displayName = "Demon Impulse";
		description = new string[] {
			"An upgrade to the dash module",
			"Duplicates dash max length."
		};
		moduleId = (int)VileModuleIds.DemonImpulse;
	}
}

public class GlacialBeast : Weapon {
	public GlacialBeast() {
		displayName = "Glacial Beast";
		description = new string[] {
			"Reduces friction on Vile, making him act",
			"like he was on ice while on the ground."
		};
		moduleId = (int)VileModuleIds.GlacialBeast;
	}
}

public class NightOwl : Weapon {
	public NightOwl() {
		displayName = "Night Owl";
		description = new string[] {
			"Grants Vile a radar to detect enemies.",
			"Also displays the allies positions."
		};
		moduleId = (int)VileModuleIds.NightOwl;
	}
}