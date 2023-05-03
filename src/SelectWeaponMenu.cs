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
					cursors[selCursorIndex].index = 24;
				}
				else if (cursors[selCursorIndex].index == 8)
				{
					cursors[selCursorIndex].index = 8;
				}
				else if (cursors[selCursorIndex].index == 16)
				{
					cursors[selCursorIndex].index = 16;
				}
				Global.playSound("menuX2");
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
					cursors[selCursorIndex].index = 0;
				}
				Global.playSound("menuX2");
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
		else
		{
			Helpers.menuLeftRightInc(ref cursors[selCursorIndex].index, 0, 1, wrap: false, playSound: true);
		}
		Helpers.menuUpDown(ref selCursorIndex, 0, 3);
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
			bool shouldSave = false;
			if (cursors[3].index != Options.main.xLoadout.melee)
			{
				Options.main.xLoadout.melee = cursors[3].index;
				if (Global.level?.mainPlayer != null)
				{
					Global.level.mainPlayer.loadout.xLoadout.melee = cursors[3].index;
					Global.level.mainPlayer.syncLoadout();
				}
				shouldSave = true;
			}
			if (!areWeaponArrSame(selectedWeaponIndices, Options.main.xLoadout.getXWeaponIndices()))
			{
				Options.main.xLoadout.weapon1 = selectedWeaponIndices[0];
				Options.main.xLoadout.weapon2 = selectedWeaponIndices[1];
				Options.main.xLoadout.weapon3 = selectedWeaponIndices[2];
				shouldSave = true;
				if (inGame)
				{
					if (Options.main.killOnLoadoutChange)
					{
						Global.level.mainPlayer.forceKill();
					}
					else if (!Global.level.mainPlayer.isDead)
					{
						Global.level.gameMode.setHUDErrorMessage(Global.level.mainPlayer, "Change will apply on next death", playSound: false);
					}
				}
			}
			if (shouldSave)
			{
				Options.main.saveToFile();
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
			DrawWrappers.DrawTextureHUD(Global.textures["loadoutbackground"], 0f, 0f);
		}
		else
		{
			DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
			//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
		}
		Helpers.drawTextStd(TCat.Title, "X LOADOUT", 149f, 12f, Alignment.Center, outline: true, 40u);
		Color outlineColor = (inGame ? Color.White : Helpers.LoadoutBorderColor);
		float botOffY = ((!inGame) ? (-1) : 0);
		int startY = 45;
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
			bool selected;
			if (i == 3)
			{
				Color? color = Color.White;
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, "Special ", 40f, yPos, Alignment.Left, outline: true, 36u, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				for (int k = 0; k < 2; k++)
				{
					switch (k)
					{
					case 0:
						Global.sprites["hud_weapon_icon"].drawToHUD(0, startX2 + k * wepW, startY + i * wepH);
						Helpers.drawWeaponSlotSymbol(startX2 + k * wepW - 8, startY + i * wepH - 8, "S");
						break;
					case 1:
						Global.sprites["hud_weapon_icon"].drawToHUD(102, startX2 + k * wepW, startY + i * wepH);
						break;
					}
					if (cursors[3].index == k)
					{
						DrawWrappers.DrawRectWH(startX2 + k * wepW - 7, startY + i * wepH - 7, 14f, 14f, filled: false, Helpers.DarkGreen, 1, 1000000L, isWorldPos: false);
					}
					else
					{
						DrawWrappers.DrawRectWH(startX2 + k * wepW - 7, startY + i * wepH - 7, 14f, 14f, filled: true, Helpers.FadedIconColor, 1, 1000000L, isWorldPos: false);
					}
				}
				break;
			}
			string textStr = "Slot " + (i + 1);
			selected = selCursorIndex == i;
			Helpers.drawTextStd(TCat.Option, textStr, 40f, yPos, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			if (Global.frameCount % 60 < 30)
			{
				float x = ((cursors[i].index < 9) ? rightArrowPos : (rightArrowPos - 18f));
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, ">", x, yPos, Alignment.Center, outline: true, 32u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, "<", leftArrowPos, yPos, Alignment.Center, outline: true, 32u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			}
			for (int j = 0; j < cursors[i].numWeapons(); j++)
			{
				int jIndex = j + cursors[i].startOffset();
				Global.sprites["hud_weapon_icon"].drawToHUD(jIndex, startX2 + j * wepW, startY + i * wepH);
				if (selectedWeaponIndices[i] == jIndex)
				{
					DrawWrappers.DrawRectWH(startX2 + j * wepW - 7, startY + i * wepH - 7, 14f, 14f, filled: false, Helpers.DarkGreen, 1, 1000000L, isWorldPos: false);
				}
				else
				{
					DrawWrappers.DrawRectWH(startX2 + j * wepW - 7, startY + i * wepH - 7, 14f, 14f, filled: true, Helpers.FadedIconColor, 1, 1000000L, isWorldPos: false);
				}
			}
		}
		int wsy = 162;
		DrawWrappers.DrawRect(25f, wsy - 42, 273f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0.5f, 1000000L, isWorldPos: false, outlineColor);
		DrawWrappers.DrawRect(25f, wsy - 42, 273f, wsy - 24, filled: true, new Color(0, 0, 0, 100), 0.5f, 1000000L, isWorldPos: false, outlineColor);
		if (selCursorIndex >= 3)
		{
			Helpers.drawTextStd(TCat.Title, "Special Key", Global.halfScreenW, 124f, Alignment.Center, outline: true, 32u);
			if (cursors[3].index == 0)
			{
				Helpers.drawTextStd(TCat.Option, "X Buster", Global.halfScreenW, 144f, Alignment.Center, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected: true);
				Helpers.drawTextStd("If no armor is equipped,", Global.halfScreenW, wsy, Alignment.Center, outline: true, 24u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("SPECIAL will fire the X Buster.", Global.halfScreenW, wsy + 14, Alignment.Center, outline: true, 24u, null, null, Text.Styles.Italic);
			}
			if (cursors[3].index == 1)
			{
				Helpers.drawTextStd(TCat.Option, "Beam Saber", Global.halfScreenW, 144f, Alignment.Center, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected: true);
				Helpers.drawTextStd("If no armor is equipped,", Global.halfScreenW, wsy, Alignment.Center, outline: true, 24u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("SPECIAL will swing a beam saber.", Global.halfScreenW, wsy + 14, Alignment.Center, outline: true, 24u, null, null, Text.Styles.Italic);
			}
		}
		else
		{
			int wi = selectedWeaponIndices[selCursorIndex];
			int strongAgainstIndex = Weapon.getAllXWeapons().FindIndex((Weapon w) => w.weaknessIndex == wi);
			int weakAgainstIndex = Weapon.getAllXWeapons()[wi].weaknessIndex;
			int[] strongAgainstMaverickIndices = getStrongAgainstMaverickFrameIndex(wi);
			int weakAgainstMaverickIndex = getWeakAgainstMaverickFrameIndex(wi);
			Helpers.drawTextStd(TCat.Title, "Slot " + (selCursorIndex + 1) + " weapon", Global.halfScreenW, 124f, Alignment.Center, outline: true, 32u);
			Helpers.drawTextStd(TCat.Option, weaponNames[selectedWeaponIndices[selCursorIndex]], Global.halfScreenW, 144f, Alignment.Center, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected: true);
			Helpers.drawTextStd("Strong against: ", 200f, wsy, Alignment.Right, outline: true, 32u, null, null, Text.Styles.Italic);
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
			Helpers.drawTextStd("Weak against: ", 200f, wsy + 15, Alignment.Right, outline: true, 32u, null, null, Text.Styles.Italic);
			if (weakAgainstIndex > 0)
			{
				Global.sprites["hud_weapon_icon"].drawToHUD(weakAgainstIndex, 210f, wsy + 20);
			}
			if (weakAgainstMaverickIndex > 0)
			{
				Global.sprites["hud_weapon_icon"].drawToHUD(weakAgainstMaverickIndex, 228f, wsy + 20);
			}
		}
		Helpers.drawTextStd(Helpers.menuControlText("Left/Right: Change Weapon"), 149f, 195f + botOffY, Alignment.Center, outline: true, 16u);
		Helpers.drawTextStd(Helpers.menuControlText("Up/Down: Change Slot"), 149f, 200f + botOffY, Alignment.Center, outline: true, 16u);
		Helpers.drawTextStd(Helpers.menuControlText("WeaponL/WeaponR: Quick cycle X1/X2/X3 weapons"), 149f, 205f + botOffY, Alignment.Center, outline: true, 16u);
		string helpText = Helpers.menuControlText("[Z]: Back, [X]: Confirm");
		if (!inGame)
		{
			helpText = Helpers.menuControlText("[Z]: Save and back");
		}
		Helpers.drawTextStd(helpText, 149f, 210f + botOffY, Alignment.Center, outline: true, 16u);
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
			14 => new OverdriveOstrichWeapon(null).weaponSlotIndex, 
			12 => new WireSpongeWeapon(null).weaponSlotIndex, 
			10 => new WheelGatorWeapon(null).weaponSlotIndex, 
			16 => new BubbleCrabWeapon(null).weaponSlotIndex, 
			11 => new FlameStagWeapon(null).weaponSlotIndex, 
			15 => new MorphMothWeapon(null).weaponSlotIndex, 
			9 => new MagnaCentipedeWeapon(null).weaponSlotIndex, 
			13 => new CrystalSnailWeapon(null).weaponSlotIndex, 
			17 => new BlizzardBuffaloWeapon(null).weaponSlotIndex, 
			18 => new GravityBeetleWeapon(null).weaponSlotIndex, 
			19 => new TunnelRhinoWeapon(null).weaponSlotIndex, 
			20 => new VoltCatfishWeapon(null).weaponSlotIndex, 
			21 => new CrushCrawfishWeapon(null).weaponSlotIndex, 
			22 => new NeonTigerWeapon(null).weaponSlotIndex, 
			23 => new BlastHornetWeapon(null).weaponSlotIndex, 
			24 => new ToxicSeahorseWeapon(null).weaponSlotIndex, 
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
			14 => new int[1] { new WheelGatorWeapon(null).weaponSlotIndex }, 
			12 => new int[1] { new BubbleCrabWeapon(null).weaponSlotIndex }, 
			10 => new int[1] { new FlameStagWeapon(null).weaponSlotIndex }, 
			16 => new int[2]
			{
				new MorphMothWeapon(null).weaponSlotIndex,
				new FakeZeroWeapon(null).weaponSlotIndex
			}, 
			11 => new int[1] { new MagnaCentipedeWeapon(null).weaponSlotIndex }, 
			15 => new int[1] { new CrystalSnailWeapon(null).weaponSlotIndex }, 
			9 => new int[1] { new OverdriveOstrichWeapon(null).weaponSlotIndex }, 
			13 => new int[1] { new WireSpongeWeapon(null).weaponSlotIndex }, 
			17 => new int[2]
			{
				new TunnelRhinoWeapon(null).weaponSlotIndex,
				new DrDopplerWeapon(null).weaponSlotIndex
			}, 
			18 => new int[1] { new BlizzardBuffaloWeapon(null).weaponSlotIndex }, 
			19 => new int[1] { new CrushCrawfishWeapon(null).weaponSlotIndex }, 
			20 => new int[1] { new NeonTigerWeapon(null).weaponSlotIndex }, 
			21 => new int[1] { new GravityBeetleWeapon(null).weaponSlotIndex }, 
			22 => new int[1] { new BlastHornetWeapon(null).weaponSlotIndex }, 
			23 => new int[1] { new ToxicSeahorseWeapon(null).weaponSlotIndex }, 
			24 => new int[1] { new VoltCatfishWeapon(null).weaponSlotIndex }, 
			_ => new int[1], 
		};
	}
}
