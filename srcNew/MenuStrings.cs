using System;

namespace MMXOnline;

public static class XMenuStr {
	public static string[,][] armorText = getArmorStrings();
	public static string[][] chipText = getChipStrings();
	public static string[][] overclockText = getOverclockText();

	private static string[,][] getArmorStrings() {
		string[,][] armorText = new string[15,4][];
		
		armorText[1,0] = new string[] { "Grants a 2dmg headbutt attack on jump." , "(Does double damage when dashing up)"};
		armorText[1,1] = new string[] {
			"Reduces flinch received by 25%.",
			"And reduces damage received by 12.5%."
		};
		armorText[1,2] = new string[] { "Charge shots 37.5% faster." };
		armorText[1,3] = new string[] { "Ground dash 15% faster.", "(Does not increase jump-dash speed)" };

		armorText[2,0] = new string[] { "Scan and tag enemies with SPECIAL." };
		armorText[2,1] = new string[] { "Grants the Giga Crush attack.", "Reduces damage received by 12.5%." };
		armorText[2,2] = new string[] { "Store an extra charge shot." };
		armorText[2,3] = new string[] { "Air dash 15% faster.", "(Dashes that start mid-air)"};

		armorText[3,0] = new string[] { "Gain a radar to detect enemies." };
		armorText[3,1] = new string[] { "Gain a barrier on taking damage.", "The barrier gives 25% def."};
		armorText[3,2] = new string[] { "Gives the Cross Shot buster.", "Reduces ammo usage by 25%." };
		armorText[3,3] = new string[] { "Gain a midair upward dash." };

		armorText[4,0] = new string[] { "Killing enemies refills ammo." };
		armorText[4,1] = new string[] { "Grants the Nova Strike.", "Reduces damage received by 12.5%."};
		armorText[4,2] = new string[] { "Gives the Stock Shot Buster.", "Press Special for Plasma Shot." };
		armorText[4,3] = new string[] { "Gain a Hover ability." };

		armorText[14,0] = new string[] {
			"Grants a 1 dmg headbutt attack on jump.",
			"Grants the enemy tracer. That when hit,",
			"enemies take more damage for 2 attacks."
		};
		armorText[14,1] = new string[] {
			"Grants the Mega Crush attack.",
			"Reduces flinch received by 15%.",
			"Reduces damage received by 12.5%."
		};
		armorText[14,2] = new string[] { "Store a extra level 2 buster.", "Charge shots 18,75% faster."};
		armorText[14,3] = new string[] { "Ground dash 8% faster.", "Air dash 8% faster." };

		return armorText;
	}

	private static string[][] getChipStrings() {
		string[][] chipText = new string[4][];
		chipText[0] = new string[] { "Slowly regenerate health." };
		chipText[1] = new string[] { "Duplicates barrier duration.", "Increases barrier defense to 30%."};
		chipText[2] = new string[] { "Grants the Hyper Charge." };
		chipText[3] = new string[] { "Dash twice in the air." };

		return chipText;
	}

	private static string[][] getOverclockText() {
		string[][] text = new string[4][];
		text[0] = new string[] { "Duplicates headbutt damage.", "Increases scan stacks to 3." };
		text[1] = new string[] { "Makes Mega Crush", "stun enemies." };
		text[2] = new string[] { "Grants a triple shot.", "Increases bullet speed." };
		text[3] = new string[] { "Grants the Hyper Dash,", "usable by dashing crouched." };

		return text;
	}
}