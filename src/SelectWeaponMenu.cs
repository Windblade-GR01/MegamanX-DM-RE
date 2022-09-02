using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class SelectWeaponMenu : IMainMenu
{
	public bool inGame;

	public List<XWeaponCursor> cursors;

	public int selCursorIndex;

	public List<Point> weaponPositions = new List<Point>();

	public string error = "";

	public int maxRows = 1;

	public int maxCols = 9;

	public static List<string> weaponNames = new List<string>
	{
		"X Buster", "Homing Torpedo", "Chameleon Sting", "Rolling Shield", "Fire Wave", "Storm Tornado", "Electric Spark", "Boomerang Cutter", "Shotgun Ice", "Crystal Hunter",
		"Bubble Splash", "Silk Shot", "Spin Wheel", "Sonic Slicer", "Strike Chain", "Magnet Mine", "Speed Burner", "Acid Burst", "Parasitic Bomb", "Triad Thunder",
		"Spinning Blade", "Ray Splasher", "Gravity Well", "Frost Shield", "Tornado Fang"
	};

	public List<int> selectedWeaponIndices;

	public IMainMenu prevMenu;

	public SelectWeaponMenu(IMainMenu prevMenu, bool inGame)
	{
		this.prevMenu = prevMenu;
		for (int i = 0; i < 9; i++)
		{
			weaponPositions.Add(new Point(80f, 42 + i * 18));
		}
		selectedWeaponIndices = Options.main.xLoadout.getXWeaponIndices();
		this.inGame = inGame;
		cursors = new List<XWeaponCursor>();
		foreach (int selectedWeaponIndex in selectedWeaponIndices)
		{
			cursors.Add(new XWeaponCursor(selectedWeaponIndex));
		}
		cursors.Add(new XWeaponCursor(Options.main.xLoadout.melee));
	}

	public bool duplicateWeapons()
	{
		if (selectedWeaponIndices[0] != selectedWeaponIndices[1] && selectedWeaponIndices[1] != selectedWeaponIndices[2])
		{
			return selectedWeaponIndices[0] == selectedWeaponIndices[2];
		}
		return true;
	}

	public bool areWeaponArrSame(List<int> wepArr1, List<int> wepArr2)
	{
		for (int i = 0; i < wepArr1.Count; i++)
		{
			if (wepArr1[i] != wepArr2[i])
			{
				return false;
			}
		}
		return true;
	}

	public void update()
	{
		if (!string.IsNullOrEmpty(error))
		{
			if (Global.input.isPressedMenu("menuselectprimary"))
			{
				error = null;
			}
			return;
		}
		if (selCursorIndex < 3)
		{
			if (Global.input.isPressedMenu("menuleft"))
			{
				cursors[selCursorIndex].index--;
				if (cursors[selCursorIndex].index == -1)
				{
					cursors[selCursorIndex].index = 0;
				}
				else if (cursors[selCursorIndex].index == 8)
				{
					cursors[selCursorIndex].index = 8;
				}
				else if (cursors[selCursorIndex].index == 16)
				{
					cursors[selCursorIndex].index = 16;
				}
			}
			else if (Global.input.isPressedMenu("menuright"))
			{
				cursors[selCursorIndex].index++;
				if (cursors[selCursorIndex].index == 9)
				{
					cursors[selCursorIndex].index = 9;
				}
				else if (cursors[selCursorIndex].index == 17)
				{
					cursors[selCursorIndex].index = 17;
				}
				else if (cursors[selCursorIndex].index == 25)
				{
					cursors[selCursorIndex].index = 24;
				}
			}
			if (Global.input.isPressedMenu("weaponleft"))
			{
				cursors[selCursorIndex].cycleLeft();
			}
			else if (Global.input.isPressedMenu("weaponright"))
			{
				cursors[selCursorIndex].cycleRight();
			}
		}
		else if (isMeleeEnabled())
		{
			if (Global.input.isPressedMenu("menuleft"))
			{
				cursors[selCursorIndex].index--;
				if (cursors[selCursorIndex].index < 0)
				{
					cursors[selCursorIndex].index = 0;
				}
			}
			else if (Global.input.isPressedMenu("menuright"))
			{
				cursors[selCursorIndex].index++;
				if (cursors[selCursorIndex].index > 1)
				{
					cursors[selCursorIndex].index = 1;
				}
			}
		}
		if (Global.input.isPressedMenu("menuup"))
		{
			selCursorIndex--;
			if (selCursorIndex < 0)
			{
				selCursorIndex = 3;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selCursorIndex++;
			if (selCursorIndex > 3)
			{
				selCursorIndex = 0;
			}
		}
		for (int i = 0; i < 3; i++)
		{
			selectedWeaponIndices[i] = cursors[i].index;
		}
		bool backPressed = Global.input.isPressedMenu("menuback");
		if (Global.input.isPressedMenu("menuselectprimary") || (backPressed && !inGame))
		{
			if (duplicateWeapons())
			{
				error = "Cannot select same weapon more than once!";
				return;
			}
			if (!areWeaponArrSame(selectedWeaponIndices, Options.main.xLoadout.getXWeaponIndices()) || cursors[3].index != Options.main.xLoadout.melee)
			{
				Options.main.xLoadout.weapon1 = selectedWeaponIndices[0];
				Options.main.xLoadout.weapon2 = selectedWeaponIndices[1];
				Options.main.xLoadout.weapon3 = selectedWeaponIndices[2];
				Options.main.xLoadout.melee = cursors[3].index;
				Options.main.saveToFile();
				if (inGame && Options.main.killOnLoadoutChange)
				{
					Global.level.mainPlayer.forceKill();
				}
			}
			if (inGame)
			{
				Menu.exit();
			}
			else
			{
				Menu.change(prevMenu);
			}
		}
		else if (backPressed)
		{
			Menu.change(prevMenu);
		}
	}

	public void render()
	{
		if (!inGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
		}
		else
		{
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(32, 32, 32, 224), 0f, 1000200L, isWorldPos: false);
		}
		Helpers.drawTextStd("X Loadout", 149f, 12f, Alignment.Center, outline: true, 54u);
		int startY = 50;
		int startX = 30;
		int startX2 = 120;
		int wepW = 18;
		int wepH = 20;
		float rightArrowPos = 278f;
		float leftArrowPos = startX2 - 15;
		Global.sprites["cursor"].drawToHUD(0, startX, startY + selCursorIndex * wepH);
		for (int i = 0; i < 4; i++)
		{
			float yPos = startY - 6 + i * wepH;
			if (i == 3)
			{
				Helpers.drawTextStd("Melee: ", 40f, yPos, Alignment.Left, outline: true, 36u, isMeleeEnabled() ? Color.White : Helpers.Gray);
				Helpers.drawTextStd(getMeleeWeaponName(), startX2 - 8, yPos, Alignment.Left, outline: true, 36u, isMeleeEnabled() ? Color.White : Helpers.Gray);
				break;
			}
			Helpers.drawTextStd("Slot " + (i + 1), 40f, yPos);
			if (Global.frameCount % 60 < 30)
			{
				if (cursors[i].index <= 8)
				{
					Helpers.drawTextStd(">", rightArrowPos, yPos, Alignment.Center, outline: true, 32u);
				}
				else if (cursors[i].index > 8 && cursors[i].index <= 16)
				{
					Helpers.drawTextStd(">", rightArrowPos - 18f, yPos, Alignment.Center, outline: true, 32u);
					Helpers.drawTextStd("<", leftArrowPos, yPos, Alignment.Center, outline: true, 32u);
				}
				else
				{
					Helpers.drawTextStd("<", leftArrowPos, yPos, Alignment.Center, outline: true, 32u);
				}
			}
			for (int j = 0; j < cursors[i].numWeapons(); j++)
			{
				int jIndex = j + cursors[i].startOffset();
				Global.sprites["hud_weapon_icon"].drawToHUD(jIndex, startX2 + j * wepW, startY + i * wepH);
				if (selectedWeaponIndices[i] == jIndex)
				{
					DrawWrappers.DrawRectWH(startX2 + j * wepW - 8, startY + i * wepH - 8, 16f, 16f, filled: false, Color.Green, 1, 1000000L, isWorldPos: false);
				}
			}
		}
		int wsy = 162;
		if (selCursorIndex < 3)
		{
			int wi = selectedWeaponIndices[selCursorIndex];
			int strongAgainstIndex = Weapon.getAllXWeapons().FindIndex((Weapon w) => w.weaknessIndex == wi);
			int weakAgainstIndex = Weapon.getAllXWeapons()[wi].weaknessIndex;
			int[] strongAgainstMaverickIndices = getStrongAgainstMaverickFrameIndex(wi);
			int weakAgainstMaverickIndex = getWeakAgainstMaverickFrameIndex(wi);
			Helpers.drawTextStd("Slot " + (selCursorIndex + 1) + " weapon:", Global.halfScreenW, 125f, Alignment.Center, outline: true, 30u);
			Helpers.drawTextStd(weaponNames[selectedWeaponIndices[selCursorIndex]], Global.halfScreenW, 140f, Alignment.Center);
			DrawWrappers.DrawRect(25f, wsy - 5, 268f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd("Strong against: ", 200f, wsy, Alignment.Right, outline: true, 30u, null, null, Text.Styles.Italic);
			if (strongAgainstIndex > 0)
			{
				Global.sprites["hud_weapon_icon"].drawToHUD(strongAgainstIndex, 210f, wsy + 5);
			}
			if (strongAgainstMaverickIndices.Length != 0 && strongAgainstMaverickIndices[0] > 0)
			{
				Global.sprites["hud_weapon_icon"].drawToHUD(strongAgainstMaverickIndices[0], 228f, wsy + 5);
			}
			if (strongAgainstMaverickIndices.Length > 1 && strongAgainstMaverickIndices[1] > 0)
			{
				Global.sprites["hud_weapon_icon"].drawToHUD(strongAgainstMaverickIndices[1], 246f, wsy + 5);
			}
			Helpers.drawTextStd("Weak against: ", 200f, wsy + 15, Alignment.Right, outline: true, 30u, null, null, Text.Styles.Italic);
			if (weakAgainstIndex > 0)
			{
				Global.sprites["hud_weapon_icon"].drawToHUD(weakAgainstIndex, 210f, wsy + 20);
			}
			if (weakAgainstMaverickIndex > 0)
			{
				Global.sprites["hud_weapon_icon"].drawToHUD(weakAgainstMaverickIndex, 228f, wsy + 20);
			}
		}
		else if (cursors[3].index == 1)
		{
			DrawWrappers.DrawRect(25f, wsy - 5, 268f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd("Swing this sword with the SPECIAL button.", 40f, wsy + 5, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
			Helpers.drawTextStd("If equipped, X won't be able to upgrade armors.", 40f, wsy + 15, Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
		}
		Helpers.drawTextStd(Helpers.controlText("[Left/Right: Change Weapon"), 149f, 195f, Alignment.Center, outline: true, 18u);
		Helpers.drawTextStd(Helpers.controlText("[Up/Down: Change Slot]"), 149f, 200f, Alignment.Center, outline: true, 18u);
		Helpers.drawTextStd(Helpers.controlText("[WeaponL/WeaponR: Quick cycle X1/X2/X3 weapons"), 149f, 205f, Alignment.Center, outline: true, 18u);
		string helpText = Helpers.controlText("[[Z]: Back, [X]: Confirm]");
		if (!inGame)
		{
			helpText = Helpers.controlText("[[Z]: Save and back]");
		}
		Helpers.drawTextStd(helpText, 149f, 210f, Alignment.Center, outline: true, 18u);
		if (!string.IsNullOrEmpty(error))
		{
			float top = 89.6f;
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0, 224), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd(error, 149f, top, Alignment.Center, outline: true, 24u);
			Helpers.drawTextStd(Helpers.controlText("Press [X] to continue"), 149f, 20f + top, Alignment.Center, outline: true, 24u);
		}
	}

	private int getWeakAgainstMaverickFrameIndex(int wi)
	{
		return wi switch
		{
			1 => new ArmoredArmadilloWeapon(null).weaponSlotIndex, 
			2 => new BoomerKuwangerWeapon(null).weaponSlotIndex, 
			3 => new SparkMandrillWeapon(null).weaponSlotIndex, 
			4 => new StormEagleWeapon(null).weaponSlotIndex, 
			5 => new StingChameleonWeapon(null).weaponSlotIndex, 
			6 => new ChillPenguinWeapon(null).weaponSlotIndex, 
			7 => new LaunchOctopusWeapon(null).weaponSlotIndex, 
			8 => new FlameMammothWeapon(null).weaponSlotIndex, 
			_ => 0, 
		};
	}

	private int[] getStrongAgainstMaverickFrameIndex(int wi)
	{
		return wi switch
		{
			1 => new int[1] { new BoomerKuwangerWeapon(null).weaponSlotIndex }, 
			2 => new int[1] { new StormEagleWeapon(null).weaponSlotIndex }, 
			3 => new int[1] { new LaunchOctopusWeapon(null).weaponSlotIndex }, 
			4 => new int[1] { new ChillPenguinWeapon(null).weaponSlotIndex }, 
			5 => new int[1] { new FlameMammothWeapon(null).weaponSlotIndex }, 
			6 => new int[1] { new ArmoredArmadilloWeapon(null).weaponSlotIndex }, 
			7 => new int[1] { new StingChameleonWeapon(null).weaponSlotIndex }, 
			8 => new int[2]
			{
				new SparkMandrillWeapon(null).weaponSlotIndex,
				new VelguarderWeapon(null).weaponSlotIndex
			}, 
			_ => new int[1], 
		};
	}

	private bool isMeleeEnabled()
	{
		if (Global.level?.mainPlayer != null)
		{
			return !Global.level.mainPlayer.hasAnyArmorPurchased();
		}
		return true;
	}

	public string getMeleeWeaponName()
	{
		if (cursors[3].index == 0)
		{
			return "None";
		}
		return "Beam Saber";
	}
}
