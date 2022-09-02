using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class SelectAxlWeaponMenu : IMainMenu
{
	public List<WeaponCursor> cursors;

	public int selCursorIndex;

	public List<Point> weaponPositions = new List<Point>();

	public string error = "";

	public int maxRows = 1;

	public int maxCols = 9;

	public bool inGame;

	public static List<string> weaponNames = new List<string> { "Axl Bullets", "Ray Gun", "Blast Launcher", "Black Arrow", "Spiral Magnum", "Bound Blaster", "Plasma Gun", "Ice Gattling", "Flame Burner" };

	public static List<AltFireData> altFireDatas = new List<AltFireData>
	{
		new AltFireData(0, "Copy Shot", "N/A"),
		new AltFireData(1, "Splash Laser (X7)", "Charge beam"),
		new AltFireData(2, "Explosion (X7)", "Detonate grenades"),
		new AltFireData(3, "Wind Cutter (X7)", "Triple arrow"),
		new AltFireData(4, "Sniper Missile (X7)", "Zoom scope"),
		new AltFireData(5, "Moving Wheel (X7)", "Sonar beacon"),
		new AltFireData(6, "Volt Tornado (X7)", "Plasma beam"),
		new AltFireData(7, "Gaea Shield (X7)", "Rev minigun"),
		new AltFireData(8, "Circle Blaze (X7)", "Air blast")
	};

	public bool altCustomizeDirty;

	public List<int> altCustomizeArray;

	public List<int> selectedWeaponIndices;

	public IMainMenu prevMenu;

	public static string getAltFireDesc(int index, int altFireNum)
	{
		if (altFireNum == 0)
		{
			return altFireDatas[index].alt1Name;
		}
		return altFireDatas[index].alt2Name;
	}

	public SelectAxlWeaponMenu(IMainMenu prevMenu, bool inGame)
	{
		this.prevMenu = prevMenu;
		this.inGame = inGame;
		for (int i = 0; i < 9; i++)
		{
			weaponPositions.Add(new Point(80f, 42 + i * 18));
		}
		selectedWeaponIndices = Options.main.axlLoadout.getAxlWeaponFIs();
		cursors = new List<WeaponCursor>();
		foreach (int selectedWeaponIndex in selectedWeaponIndices)
		{
			cursors.Add(new WeaponCursor(selectedWeaponIndex));
		}
		cursors.Add(new WeaponCursor(Options.main.axlLoadout.hyperMode));
		altCustomizeArray = new List<int>(Options.main.axlLoadout.altFireArray);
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
		if (selCursorIndex > 0 && selCursorIndex < 3)
		{
			if (Global.input.isPressedMenu("menuleft"))
			{
				cursors[selCursorIndex].index--;
				if (cursors[selCursorIndex].index == 0)
				{
					cursors[selCursorIndex].index = 8;
				}
			}
			else if (Global.input.isPressedMenu("menuright"))
			{
				cursors[selCursorIndex].index++;
				if (cursors[selCursorIndex].index == 9)
				{
					cursors[selCursorIndex].index = 1;
				}
			}
		}
		else if (selCursorIndex == 3)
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
		if (Global.input.isPressedMenu("menuselectsecondary"))
		{
			int wi = cursors[selCursorIndex].index;
			if (selCursorIndex > 0 && wi > 0)
			{
				altCustomizeArray[wi] = ((altCustomizeArray[wi] == 0) ? 1 : 0);
				altCustomizeDirty = true;
			}
		}
		for (int j = 0; j < 3; j++)
		{
			selectedWeaponIndices[j] = cursors[j].index;
		}
		bool backPressed = Global.input.isPressedMenu("menuback");
		if (Global.input.isPressedMenu("menuselectprimary") || (backPressed && !inGame))
		{
			if (duplicateWeapons())
			{
				error = "Cannot select same weapon more than once!";
				return;
			}
			if (!areWeaponArrSame(selectedWeaponIndices, Options.main.axlLoadout.getAxlWeaponFIs()) || altCustomizeDirty || Options.main.axlLoadout.hyperMode != cursors[3].index)
			{
				if (altCustomizeDirty)
				{
					Options.main.axlLoadout.setAltFireArray(altCustomizeArray);
				}
				Options.main.axlLoadout.weapon2 = selectedWeaponIndices[1];
				Options.main.axlLoadout.weapon3 = selectedWeaponIndices[2];
				selectedWeaponIndices = selectedWeaponIndices.Select((int i) => Weapon.fiToAxlWep(i).index).ToList();
				Options.main.axlLoadout.hyperMode = cursors[3].index;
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
		Helpers.drawTextStd("Axl Loadout", 149f, 12f, Alignment.Center, outline: true, 54u);
		int startY = 50;
		int startX = 30;
		int startX2 = 120;
		int wepW = 18;
		int wepH = 20;
		Global.sprites["cursor"].drawToHUD(0, startX, startY + selCursorIndex * wepH);
		for (int i = 0; i < 3; i++)
		{
			float yPos = startY - 6 + i * wepH;
			Helpers.drawTextStd("Slot " + (i + 1), 40f, yPos, Alignment.Left, outline: true, 36u, (i == 0) ? Helpers.Gray : Color.White);
			for (int j = 0; j < 9; j++)
			{
				Global.sprites["hud_weapon_icon"].drawToHUD(Weapon.fiToAxlWep(j).weaponSlotIndex, startX2 + j * wepW, startY + i * wepH);
				if ((j == 0 && i > 0) || (j > 0 && i == 0))
				{
					DrawWrappers.DrawRectWH(startX2 + j * wepW - 8, startY + i * wepH - 8, 16f, 16f, filled: true, new Color(0, 0, 0, 128), 0, 1000000L, isWorldPos: false);
				}
				if (selectedWeaponIndices[i] == j)
				{
					DrawWrappers.DrawRectWH(startX2 + j * wepW - 8, startY + i * wepH - 8, 16f, 16f, filled: false, Color.Green, 1, 1000000L, isWorldPos: false);
				}
				if (altCustomizeArray[j] == 1)
				{
					Helpers.drawWeaponSlotSymbol(startX2 + j * wepW - 8, startY + i * wepH - 8, "A");
				}
			}
		}
		Helpers.drawTextStd("Hyper:", 40f, startY - 6 + wepH * 3, Alignment.Left, outline: true, 36u, Color.White);
		Helpers.drawTextStd((cursors[3].index == 0) ? "White Axl" : "Stealth Mode", 112f, startY - 6 + wepH * 3, Alignment.Left, outline: true, 36u, Color.White);
		int wsy = 162;
		DrawWrappers.DrawRect(25f, wsy - 5, 268f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0f, 1000000L, isWorldPos: false);
		if (selCursorIndex < 3)
		{
			int friendlyWi = selectedWeaponIndices[selCursorIndex];
			Helpers.drawTextStd("Slot " + (selCursorIndex + 1) + " weapon:", Global.halfScreenW, 125f, Alignment.Center, outline: true, 30u);
			Helpers.drawTextStd(weaponNames[friendlyWi], Global.halfScreenW, 140f, Alignment.Center);
			string altFireDesc = ((altCustomizeArray[friendlyWi] == 0) ? altFireDatas[friendlyWi].alt1Name : altFireDatas[friendlyWi].alt2Name);
			Helpers.drawTextStd("Alt Fire: " + altFireDesc, Global.halfScreenW, 170f, Alignment.Center, outline: true, 24u, null, null, Text.Styles.Italic);
		}
		else if (cursors[3].index == 0)
		{
			Helpers.drawTextStd("This hyper form grants infinite hover", 40f, 165f, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Italic);
			Helpers.drawTextStd("and powered up weapons.", 40f, 175f, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Italic);
		}
		else
		{
			Helpers.drawTextStd("This hyper form turns Axl invisible and", 40f, 165f, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Italic);
			Helpers.drawTextStd("invincible while still allowing attacks.", 40f, 175f, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Italic);
		}
		Helpers.drawTextStd(Helpers.controlText("[Left/Right: Change Weapon"), 149f, 195f, Alignment.Center, outline: true, 18u);
		Helpers.drawTextStd(Helpers.controlText("[Up/Down: Change Slot]"), 149f, 200f, Alignment.Center, outline: true, 18u);
		Helpers.drawTextStd(Helpers.controlText("[C]: Customize alt fire]"), 149f, 205f, Alignment.Center, outline: true, 18u);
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
}
