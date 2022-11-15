using SFML.Graphics;

namespace MMXOnline;

public enum MMXFont
{
	Menu,
	Select,
	Blue,
	Red,
	Title,
	Gray,
	White,
	Outline
}

public static class fontColor {
	public static Color[] col = {
		new Color(80, 128, 176), // Menu - 0
		new Color(240, 136, 8), // Select - 1
		new Color(80, 128, 176), // Blue - 2
		new Color(248, 80, 84), // Red - 3
		new Color(247, 158, 81), // Title - 4
		new Color(97, 85, 119), // Gray - 5
		new Color(60, 60, 60), // White - 6
		new Color(124, 176, 28), // Green - 7
	};
}