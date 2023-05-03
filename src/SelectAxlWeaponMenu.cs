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
		new AltFireData(1, "A. Splash Laser", "B. Charge Beam"),
		new AltFireData(2, "A. Explosion", "B. Detonate"),
		new AltFireData(3, "A. Wind Cutter", "B. Triple Arrow"),
		new AltFireData(4, "A. Sniper Missile", "B. Zoom Scope"),
		new AltFireData(5, "A. Moving Wheel", "B. Sonar Beacon"),
		new AltFireData(6, "A. Volt Tornado", "B. Plasma Beam"),
		new AltFireData(7, "A. Gaea Shield", "B. Rev Minigun"),
		new AltFireData(8, "A. Circle Blaze", "B. Air Blast")
	};

	public List<Weapon> craftableWeapons;

	public static List<List<string>> craftingRecipes = new List<List<string>>
	{
		null,
		new List<string> { "S3", "03", "02S1", "01S2" },
		new List<string> { "S3", "13", "12S1", "11S2" },
		new List<string> { "S3", "23", "22S1", "21S2" },
		new List<string> { "S3", "33", "32S1", "31S2" },
		new List<string> { "S3", "43", "42S1", "41S2" },
		new List<string> { "S:", "0111213141" }
	};

	public static List<int> craftingRecipeSelections = new List<int> { 0, 0, 0, 0, 0, 0, 0 };

	public bool altCustomizeDirty;

	public List<int> altCustomizeArray;

	public List<int> selectedWeaponIndices;

	public IMainMenu prevMenu;

	public Player mainPlayer => Global.level?.mainPlayer;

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
		if (Global.level?.mainPlayer == null)
		{
			craftableWeapons = new List<Weapon>
			{
				new AxlBullet()
			};
		}
		else
		{
			craftableWeapons = new List<Weapon>
			{
				new AxlBullet(),
				new AxlBullet(AxlBulletWeaponType.MetteurCrash),
				new AxlBullet(AxlBulletWeaponType.BeastKiller),
				new AxlBullet(AxlBulletWeaponType.MachineBullets),
				new DoubleBullet(),
				new AxlBullet(AxlBulletWeaponType.RevolverBarrel),
				new AxlBullet(AxlBulletWeaponType.AncientGun)
			};
			selectedWeaponIndices[0] = mainPlayer.axlBulletType;
		}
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
		return selectedWeaponIndices[1] == selectedWeaponIndices[2];
	}

	public bool areWeaponArrSame(List<int> wepArr1, List<int> wepArr2)
	{
		for (int i = 1; i < wepArr1.Count; i++)
		{
			if (wepArr1[i] != wepArr2[i])
			{
				return false;
			}
		}
		return true;
	}

	public void recipeManager(string recipe, bool buyIfCanAfford, out bool canAfford, out int missingScrap, out int[] missingCores)
	{
		canAfford = true;
		missingScrap = 0;
		int missingXCores = 0;
		int missingZeroCores = 0;
		int missingVileCores = 0;
		int missingAxlCores = 0;
		int missingSigmaCores = 0;
		int scrapRequired = 0;
		int xCoresRequired = 0;
		int zeroCoresRequired = 0;
		int vileCoresRequired = 0;
		int axlCoresRequired = 0;
		int sigmaCoresRequired = 0;
		for (int n = 0; n < recipe.Length - 1; n += 2)
		{
			if (recipe[n] == 'S')
			{
				scrapRequired = recipe[n + 1] - 48;
			}
			if (recipe[n] == '0')
			{
				xCoresRequired = recipe[n + 1] - 48;
			}
			if (recipe[n] == '1')
			{
				zeroCoresRequired = recipe[n + 1] - 48;
			}
			if (recipe[n] == '2')
			{
				vileCoresRequired = recipe[n + 1] - 48;
			}
			if (recipe[n] == '3')
			{
				axlCoresRequired = recipe[n + 1] - 48;
			}
			if (recipe[n] == '4')
			{
				sigmaCoresRequired = recipe[n + 1] - 48;
			}
		}
		if (mainPlayer.scrap < scrapRequired)
		{
			canAfford = false;
			missingScrap = scrapRequired - mainPlayer.scrap;
		}
		int xDnaCount = mainPlayer.weapons.Count((Weapon w) => w is DNACore dNACore15 && dNACore15.charNum == 0);
		if (xDnaCount < xCoresRequired)
		{
			canAfford = false;
			missingXCores = xCoresRequired - xDnaCount;
		}
		int zeroDnaCount = mainPlayer.weapons.Count((Weapon w) => w is DNACore dNACore14 && dNACore14.charNum == 1);
		if (zeroDnaCount < zeroCoresRequired)
		{
			canAfford = false;
			missingZeroCores = xCoresRequired - zeroDnaCount;
		}
		int vileDnaCount = mainPlayer.weapons.Count((Weapon w) => w is DNACore dNACore13 && dNACore13.charNum == 2);
		if (vileDnaCount < vileCoresRequired)
		{
			canAfford = false;
			missingVileCores = xCoresRequired - vileDnaCount;
		}
		int axlDnaCount = mainPlayer.weapons.Count((Weapon w) => w is DNACore dNACore12 && dNACore12.charNum == 3);
		if (axlDnaCount < axlCoresRequired)
		{
			canAfford = false;
			missingAxlCores = axlCoresRequired - axlDnaCount;
		}
		int sigmaDnaCount = mainPlayer.weapons.Count((Weapon w) => w is DNACore dNACore11 && dNACore11.charNum == 4);
		if (sigmaDnaCount < sigmaCoresRequired)
		{
			canAfford = false;
			missingSigmaCores = sigmaCoresRequired - sigmaDnaCount;
		}
		if (buyIfCanAfford & canAfford)
		{
			mainPlayer.scrap -= scrapRequired;
			for (int m = 0; m < xCoresRequired; m++)
			{
				mainPlayer.weapons.RemoveAt(mainPlayer.weapons.FindIndex((Weapon w) => w is DNACore dNACore10 && dNACore10.charNum == 0));
				int removeIndex = mainPlayer.savedDNACoreWeapons.FindIndex((Weapon w) => w is DNACore dNACore9 && dNACore9.charNum == 0);
				if (removeIndex >= 0)
				{
					mainPlayer.savedDNACoreWeapons.RemoveAt(removeIndex);
				}
			}
			for (int l = 0; l < zeroCoresRequired; l++)
			{
				mainPlayer.weapons.RemoveAt(mainPlayer.weapons.FindIndex((Weapon w) => w is DNACore dNACore8 && dNACore8.charNum == 1));
				int removeIndex2 = mainPlayer.savedDNACoreWeapons.FindIndex((Weapon w) => w is DNACore dNACore7 && dNACore7.charNum == 1);
				if (removeIndex2 >= 0)
				{
					mainPlayer.savedDNACoreWeapons.RemoveAt(removeIndex2);
				}
			}
			for (int k = 0; k < vileCoresRequired; k++)
			{
				mainPlayer.weapons.RemoveAt(mainPlayer.weapons.FindIndex((Weapon w) => w is DNACore dNACore6 && dNACore6.charNum == 2));
				int removeIndex3 = mainPlayer.savedDNACoreWeapons.FindIndex((Weapon w) => w is DNACore dNACore5 && dNACore5.charNum == 2);
				if (removeIndex3 >= 0)
				{
					mainPlayer.savedDNACoreWeapons.RemoveAt(removeIndex3);
				}
			}
			for (int j = 0; j < axlCoresRequired; j++)
			{
				mainPlayer.weapons.RemoveAt(mainPlayer.weapons.FindIndex((Weapon w) => w is DNACore dNACore4 && dNACore4.charNum == 3));
				int removeIndex4 = mainPlayer.savedDNACoreWeapons.FindIndex((Weapon w) => w is DNACore dNACore3 && dNACore3.charNum == 3);
				if (removeIndex4 >= 0)
				{
					mainPlayer.savedDNACoreWeapons.RemoveAt(removeIndex4);
				}
			}
			for (int i = 0; i < sigmaCoresRequired; i++)
			{
				mainPlayer.weapons.RemoveAt(mainPlayer.weapons.FindIndex((Weapon w) => w is DNACore dNACore2 && dNACore2.charNum == 4));
				int removeIndex5 = mainPlayer.savedDNACoreWeapons.FindIndex((Weapon w) => w is DNACore dNACore && dNACore.charNum == 4);
				if (removeIndex5 >= 0)
				{
					mainPlayer.savedDNACoreWeapons.RemoveAt(removeIndex5);
				}
			}
		}
		missingCores = new int[5] { missingXCores, missingZeroCores, missingVileCores, missingAxlCores, missingSigmaCores };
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
		if (selCursorIndex == 0)
		{
			Helpers.menuLeftRightInc(ref cursors[selCursorIndex].index, 0, craftableWeapons.Count - 1, wrap: true, playSound: true);
			int index = selectedWeaponIndices[0];
			if (index > 0)
			{
				int missingScrap;
				if (Global.input.isPressedMenu("weaponleft"))
				{
					List<int> list = craftingRecipeSelections;
					missingScrap = index;
					list[missingScrap]--;
					if (craftingRecipeSelections[index] < 0)
					{
						craftingRecipeSelections[index] = 0;
					}
				}
				else if (Global.input.isPressedMenu("weaponright"))
				{
					missingScrap = craftingRecipeSelections[index]++;
					if (craftingRecipeSelections[index] >= craftingRecipes[index].Count)
					{
						craftingRecipeSelections[index] = craftingRecipes[index].Count - 1;
					}
				}
				if (Global.input.isPressedMenu("menuselectsecondary"))
				{
					int crsIndex = craftingRecipeSelections[index];
					string recipe = craftingRecipes[index][crsIndex];
					recipeManager(recipe, buyIfCanAfford: true, out var canAfford, out missingScrap, out var _);
					if (canAfford)
					{
						Global.level.mainPlayer.axlBulletTypeBought[index] = true;
						mainPlayer.axlBulletAmmo[index] += mainPlayer.axlBulletDefaultAmmo[index];
						Global.playSound("ching");
					}
					else
					{
						Global.playSound("error");
					}
				}
			}
		}
		else if (selCursorIndex > 0 && selCursorIndex < 3)
		{
			Helpers.menuLeftRightInc(ref cursors[selCursorIndex].index, 1, 8, wrap: true, playSound: true);
			if (Global.input.isPressedMenu("menuselectsecondary"))
			{
				int wi3 = cursors[selCursorIndex].index;
				if (selCursorIndex > 0 && wi3 > 0)
				{
					altCustomizeArray[wi3] = ((altCustomizeArray[wi3] == 0) ? 1 : 0);
					altCustomizeDirty = true;
				}
			}
			if (Global.input.isPressedMenu("weaponleft"))
			{
				int wi2 = cursors[selCursorIndex].index;
				if (selCursorIndex > 0 && wi2 > 0 && altCustomizeArray[wi2] == 1)
				{
					altCustomizeArray[wi2] = 0;
					altCustomizeDirty = true;
				}
			}
			else if (Global.input.isPressedMenu("weaponright"))
			{
				int wi = cursors[selCursorIndex].index;
				if (selCursorIndex > 0 && wi > 0 && altCustomizeArray[wi] == 0)
				{
					altCustomizeArray[wi] = 1;
					altCustomizeDirty = true;
				}
			}
		}
		else if (selCursorIndex == 3)
		{
			Helpers.menuLeftRightInc(ref cursors[selCursorIndex].index, 0, 1, wrap: false, playSound: true);
		}
		Helpers.menuUpDown(ref selCursorIndex, 0, 3);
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
			if (mainPlayer != null && !mainPlayer.axlBulletTypeBought[selectedWeaponIndices[0]])
			{
				error = "Must craft this upgrade first.";
				return;
			}
			if (mainPlayer != null)
			{
				/*if (!(mainPlayer.character?.charState is HyperAxlStart))
				{
					Character character = mainPlayer.character;
					if (character == null || !character.isWhiteAxl())
					{
						goto IL_047c;
					}
				}
				if (selectedWeaponIndices[0] > 0)
				{
					error = "Cannot use craftable guns as White Axl.";
					return;
				}*/
			}
			goto IL_047c;
		}
		if (backPressed)
		{
			Menu.change(prevMenu);
		}
		return;
		IL_047c:
		if (mainPlayer != null && mainPlayer.axlBulletType != selectedWeaponIndices[0])
		{
			mainPlayer.axlBulletType = selectedWeaponIndices[0];
			if (mainPlayer.character != null)
			{
				mainPlayer.character.ammoUsages.Clear();
			}
			_ = mainPlayer.weapons[0].ammo;
			mainPlayer.weapons[0] = mainPlayer.getAxlBulletWeapon(selectedWeaponIndices[0]);
			List<Weapon> oldWeapons = mainPlayer.oldWeapons;
			if (oldWeapons != null && oldWeapons.Count > 0)
			{
				mainPlayer.oldWeapons[0] = mainPlayer.getAxlBulletWeapon(selectedWeaponIndices[0]);
			}
			//mainPlayer.weapons[0].ammo = mainPlayer.axlBulletTypeLastAmmo[mainPlayer.weapons[0].type];
		}
		if (!areWeaponArrSame(selectedWeaponIndices, Options.main.axlLoadout.getAxlWeaponFIs()) || altCustomizeDirty || Options.main.axlLoadout.hyperMode != cursors[3].index)
		{
			if (altCustomizeDirty)
			{
				Options.main.axlLoadout.setAltFireArray(altCustomizeArray);
			}
			if (mainPlayer != null)
			{
				mainPlayer.axlBulletType = selectedWeaponIndices[0];
				if (mainPlayer.character != null)
				{
					mainPlayer.character.ammoUsages.Clear();
				}
			}
			Options.main.axlLoadout.weapon2 = selectedWeaponIndices[1];
			Options.main.axlLoadout.weapon3 = selectedWeaponIndices[2];
			selectedWeaponIndices = selectedWeaponIndices.Select((int i) => Weapon.fiToAxlWep(i).index).ToList();
			Options.main.axlLoadout.hyperMode = cursors[3].index;
			Options.main.saveToFile();
			if (inGame)
			{
				if (Options.main.killOnLoadoutChange)
				{
					mainPlayer.forceKill();
				}
				else if (!mainPlayer.isDead)
				{
					Global.level.gameMode.setHUDErrorMessage(mainPlayer, "Change will apply on next death", playSound: false);
				}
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
		Helpers.drawTextStd(TCat.Title, "AXL LOADOUT", 149f, 12f, Alignment.Center, outline: true, 48u);
		Color outlineColor = (inGame ? Color.White : Helpers.LoadoutBorderColor);
		float botOffY = ((!inGame) ? (-1) : 0);
		int startY = 45;
		int startX = 30;
		int startX2 = 120;
		int wepW = 18;
		int wepH = 20;
		Global.sprites["cursor"].drawToHUD(0, startX, startY + selCursorIndex * wepH);
		bool selected;
		for (int i = 0; i < 3; i++)
		{
			float yPos = startY - 6 + i * wepH;
			if (i == 0)
			{
				Color? color = Color.White;
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, "PRIMARY", 40f, yPos, Alignment.Left, outline: true, 36u, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			}
			else
			{
				string textStr = "Slot " + i;
				Color? color2 = Color.White;
				selected = selCursorIndex == i;
				Helpers.drawTextStd(TCat.Option, textStr, 40f, yPos, Alignment.Left, outline: true, 36u, color2, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			}
			if (i == 0)
			{
				for (int k = 0; k < craftableWeapons.Count; k++)
				{
					Global.sprites["hud_weapon_icon"].drawToHUD(craftableWeapons[k].weaponSlotIndex, startX2 + k * wepW, startY + i * wepH);
					if (Global.level?.mainPlayer != null && !mainPlayer.axlBulletTypeBought[k])
					{
						Global.sprites["hud_weapon_locked"].drawToHUD(0, startX2 + k * wepW, startY + i * wepH);
					}
					if (selectedWeaponIndices[i] == k)
					{
						DrawWrappers.DrawRectWH(startX2 + k * wepW - 7, startY + i * wepH - 7, 14f, 14f, filled: false, Helpers.DarkGreen, 1, 1000000L, isWorldPos: false);
					}
					else
					{
						DrawWrappers.DrawRectWH(startX2 + k * wepW - 7, startY + i * wepH - 7, 14f, 14f, filled: true, Helpers.FadedIconColor, 1, 1000000L, isWorldPos: false);
					}
				}
				continue;
			}
			for (int j = 0; j < 8; j++)
			{
				Global.sprites["hud_weapon_icon"].drawToHUD(Weapon.fiToAxlWep(j + 1).weaponSlotIndex, startX2 + j * wepW, startY + i * wepH);
				if (selectedWeaponIndices[i] == j + 1)
				{
					DrawWrappers.DrawRectWH(startX2 + j * wepW - 7, startY + i * wepH - 7, 14f, 14f, filled: false, Helpers.DarkGreen, 1, 1000000L, isWorldPos: false);
				}
				else
				{
					DrawWrappers.DrawRectWH(startX2 + j * wepW - 7, startY + i * wepH - 7, 14f, 14f, filled: true, Helpers.FadedIconColor, 1, 1000000L, isWorldPos: false);
				}
				if (altCustomizeArray[j + 1] == 1 && selectedWeaponIndices[i] == j + 1)
				{
					Helpers.drawWeaponSlotSymbol(startX2 + j * wepW - 8, startY + i * wepH - 8, "B");
				}
			}
		}
		float y = startY - 6 + wepH * 3;
		Color? color3 = Color.White;
		selected = selCursorIndex == 3;
		Helpers.drawTextStd(TCat.Option, "Hyper", 40f, y, Alignment.Left, outline: true, 36u, color3, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		for (int l = 0; l < 2; l++)
		{
			Global.sprites["hud_weapon_icon"].drawToHUD(103 + l, startX2 + l * wepW, startY + wepH * 3);
			if (cursors[3].index == l)
			{
				DrawWrappers.DrawRectWH(startX2 + l * wepW - 7, startY - 7 + wepH * 3, 14f, 14f, filled: false, Helpers.DarkGreen, 1, 1000000L, isWorldPos: false);
			}
			else
			{
				DrawWrappers.DrawRectWH(startX2 + l * wepW - 7, startY - 7 + wepH * 3, 14f, 14f, filled: true, Helpers.FadedIconColor, 1, 1000000L, isWorldPos: false);
			}
		}
		int wsy = 162;
		DrawWrappers.DrawRect(25f, wsy - 42, 273f, wsy + 30, filled: true, new Color(0, 0, 0, 100), 0.5f, 1000000L, isWorldPos: false, outlineColor);
		DrawWrappers.DrawRect(25f, wsy - 42, 273f, wsy - 24, filled: true, new Color(0, 0, 0, 100), 0.5f, 1000000L, isWorldPos: false, outlineColor);
		float row1Y = 162f;
		float row2Y = 175f;
		string description = "";
		if (selCursorIndex == 0)
		{
			Weapon weapon = craftableWeapons[selectedWeaponIndices[0]];
			Helpers.drawTextStd(TCat.Title, "MAIN WEAPON", Global.halfScreenW, 125f, Alignment.Center, outline: true, 32u);
			if (selectedWeaponIndices[0] == 0)
			{
				Helpers.drawTextStd(TCat.Option, weapon.displayName, Global.halfScreenW, 144f, Alignment.Center, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected: true);
				description = "Basic pistol with infinite ammo.\n" +
					"Is as simple as it's reliable.";
				Helpers.drawTextStd(description, Global.halfScreenW, row1Y + 3f, Alignment.Center, outline: true, 24u, null, null, Text.Styles.Italic);
			}
			else
			{
				if (selectedWeaponIndices[0] == 1)
				{
					description = "Lacks on single target damage.\nBut pierces enemies, walls and defenses.";
				}
				if (selectedWeaponIndices[0] == 2)
				{
					description = "Burst damage at melee range.\n2x damage vs Mavericks and Ride Armors.";
				}
				if (selectedWeaponIndices[0] == 3)
				{
					description = "This weapon can headshot.\nBut use more ammo.";
				}
				if (selectedWeaponIndices[0] == 4)
				{
					description = "2x fire rate, but 3x ammo usage.\nRuns out ammo pretty fast.";
				}
				if (selectedWeaponIndices[0] == 5)
				{
					description = "Shoot bullets at high fire rate\nbut very inacurate.";
				}
				if (selectedWeaponIndices[0] == 6)
				{
					description = "A misterious ancient gun, but flinch you.\nCurse an ENEMY by shooting curse bullet.";
				}
				if (mainPlayer.axlBulletTypeBought[selectedWeaponIndices[0]])
				{
					float ammo = mainPlayer.axlBulletAmmo[selectedWeaponIndices[0]];
					description = "Remaining Ammo: " + MathF.Ceiling(ammo);
				}
				Helpers.drawTextStd(TCat.Option, weapon.displayName, Global.halfScreenW, 140f, Alignment.Center, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected: true);
				Helpers.drawTextStd(description, Global.halfScreenW, row1Y - 9f, Alignment.Center, outline: true, 24u, null, null, Text.Styles.Italic);
			}
			if (selectedWeaponIndices[0] > 0)
			{
				string label = "";//"[C]: Craft Weapon";
				if (mainPlayer.axlBulletTypeBought[selectedWeaponIndices[0]])
				{
					label = "[C]: Craft More Ammo";
				}
				Helpers.drawTextStd(Helpers.controlText(label), Global.halfScreenW, 163f, Alignment.Center, outline: true, 24u, null, null, Text.Styles.Italic);
				drawCraftingRecipes(selectedWeaponIndices[0], 172f);
			}
		}
		else if (selCursorIndex < 3)
		{
			int friendlyWi = selectedWeaponIndices[selCursorIndex];
			Helpers.drawTextStd(TCat.Title, "SLOT " + selCursorIndex + " WEAPON", Global.halfScreenW, 125f, Alignment.Center, outline: true, 32u);
			Helpers.drawTextStd(TCat.Option, weaponNames[friendlyWi], Global.halfScreenW, 144f, Alignment.Center, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected: true);
			float alt1X = 89.4f;
			float alt2X = 208.59999f;
			Helpers.drawTextStd("Customize Alt Fire:", Global.halfScreenW, row1Y - 2f, Alignment.Center, outline: true, 24u, null, null, Text.Styles.Italic);
			string alt1Name = altFireDatas[friendlyWi].alt1Name;
			float y2 = row2Y + 3f;
			selected = altCustomizeArray[friendlyWi] == 0;
			Helpers.drawTextStd(TCat.Option, alt1Name, alt1X, y2, Alignment.Center, outline: true, 24u, null, null, Text.Styles.Italic, null, 1f, 2f, VAlignment.Top, selected);
			string alt2Name = altFireDatas[friendlyWi].alt2Name;
			float y3 = row2Y + 3f;
			selected = altCustomizeArray[friendlyWi] == 1;
			Helpers.drawTextStd(TCat.Option, alt2Name, alt2X, y3, Alignment.Center, outline: true, 24u, null, null, Text.Styles.Italic, null, 1f, 2f, VAlignment.Top, selected);
			DrawWrappers.DrawLine(Global.halfScreenW, row2Y - 4f, Global.halfScreenW, row2Y + 17f, outlineColor, 0.5f, 1000000L, isWorldPos: false);
			DrawWrappers.DrawLine(25f, row2Y - 4f, 273f, row2Y - 4f, outlineColor, 0.5f, 1000000L, isWorldPos: false);
			int padding = 2;
			if (altCustomizeArray[friendlyWi] == 0)
			{
				DrawWrappers.DrawRect(25 + padding, row2Y - 4f + (float)padding, Global.halfScreenW - padding, row2Y + 17f - (float)padding, filled: false, Color.Green, 1f, 1000000L, isWorldPos: false);
			}
			else
			{
				DrawWrappers.DrawRect(Global.halfScreenW + padding, row2Y - 4f + (float)padding, 273L - (long)padding, row2Y + 17f - (float)padding, filled: false, Color.Green, 1f, 1000000L, isWorldPos: false);
			}
		}
		else
		{
			Helpers.drawTextStd(TCat.Title, "HYPER MODE", Global.halfScreenW, 125f, Alignment.Center, outline: true, 30u);
			Helpers.drawTextStd(TCat.Option, (cursors[3].index == 0) ? "White Axl" : "Stealth Mode", Global.halfScreenW, 144f, Alignment.Center, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected: true);
			if (cursors[3].index == 0)
			{
				Helpers.drawTextStd("This hyper form grants infinite hover", Global.halfScreenW, 165f, Alignment.Center, outline: true, 20u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("and powered up weapons.", Global.halfScreenW, 175f, Alignment.Center, outline: true, 20u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("Mediocre Hypermode.", Global.halfScreenW, 185f, Alignment.Center, outline: true, 20u, null, null, Text.Styles.Italic);
			}
			else
			{
				Helpers.drawTextStd("This hyper form turns Axl invisible and", Global.halfScreenW, 165f, Alignment.Center, outline: true, 20u, null, null, Text.Styles.Italic);
				Helpers.drawTextStd("invincible while still allowing attacks.", Global.halfScreenW, 175f, Alignment.Center, outline: true, 20u, null, null, Text.Styles.Italic);
			}
		}
		if (selCursorIndex == 0)
		{
			if (mainPlayer != null && selectedWeaponIndices[0] > 0 && !mainPlayer.axlBulletTypeBought[selectedWeaponIndices[0]])
			{
				Helpers.drawTextStd(TCat.BotHelp, "WeaponL/R: Change Recipe", 149f, 195f + botOffY, Alignment.Center, outline: true, 18u);
			}
			Helpers.drawTextStd(TCat.BotHelp, "Left/Right: Change Weapon", 149f, 200f + botOffY, Alignment.Center, outline: true, 18u);
			Helpers.drawTextStd(TCat.BotHelp, "Up/Down: Change Slot", 149f, 205f + botOffY, Alignment.Center, outline: true, 18u);
		}
		else
		{
			if (selCursorIndex == 1 || selCursorIndex == 2)
			{
				Helpers.drawTextStd(TCat.BotHelp, "WeaponL/R: Change alt fire", 149f, 195f + botOffY, Alignment.Center, outline: true, 18u);
			}
			Helpers.drawTextStd(TCat.BotHelp, "Left/Right: Change Weapon", 149f, 200f + botOffY, Alignment.Center, outline: true, 18u);
			Helpers.drawTextStd(TCat.BotHelp, "Up/Down: Change Slot", 149f, 205f + botOffY, Alignment.Center, outline: true, 18u);
		}
		string helpText = "[Z]: Back, [X]: Confirm";
		if (!inGame)
		{
			helpText = "[Z]: Save and back";
		}
		Helpers.drawTextStd(TCat.BotHelp, helpText, 149f, 210f + botOffY, Alignment.Center, outline: true, 18u);
		if (!string.IsNullOrEmpty(error))
		{
			float top = 89.6f;
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0, 224), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd(error, 149f, top, Alignment.Center, outline: true, 24u);
			Helpers.drawTextStd(TCat.BotHelp, Helpers.controlText("Press [X] to continue"), 149f, 20f + top, Alignment.Center, outline: true, 24u);
		}
	}

	private void drawCraftingRecipes(int index, float y)
	{
		List<string> recipes = craftingRecipes[index];
		float startX = 40f;
		Color outlineColor = (inGame ? Color.White : Helpers.LoadoutBorderColor);
		List<Rect> rects = new List<Rect>();
		float w = 248 / recipes.Count;
		for (int j = 0; j < recipes.Count; j++)
		{
			float secondX = ((j == recipes.Count - 1) ? 25f : 24.5f);
			Rect rect = new Rect(25f + (float)j * w, y, secondX + (float)(j + 1) * w, y + 20f);
			rects.Add(rect);
			DrawWrappers.DrawRect(rect.x1, rect.y1, rect.x2, rect.y2, filled: false, outlineColor, 0.5f, 1000000L, isWorldPos: false, outlineColor);
		}
		for (int i = 0; i < recipes.Count; i++)
		{
			string recipe = recipes[i];
			float rx = rects[i].x1 + (float)((recipe.Length == 2) ? 20 : 8);
			if (recipes.Count == 2)
			{
				rx = rects[i].x1 + (float)((recipe.Length != 2) ? 1 : 53);
			}
			float ry = rects[i].y1 + 4f;
			recipeManager(recipe, buyIfCanAfford: false, out var canAfford, out var _, out var _);
			for (int k = 0; k < recipe.Length - 1; k += 2)
			{
				char curChar = recipe[k];
				int count = recipe[k + 1] - 48;
				switch (curChar)
				{
				case 'S':
					Global.sprites["hud_scrap"].drawToHUD(0, rx, ry, (!canAfford) ? 0.5f : 1f);
					break;
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				{
					int charToInt = curChar - 48;
					Global.sprites["char_icon"].drawToHUD(charToInt, rx + 6f, 1f + ry, (!canAfford) ? 0.5f : 1f);
					break;
				}
				}
				string textStr = "x" + count;
				float x = rx + 12f;
				float y2 = 3f + ry;
				float alpha = ((!canAfford) ? 0.5f : 1f);
				Helpers.drawTextStd(textStr, x, y2, Alignment.Left, outline: true, 21u, null, null, Text.Styles.Regular, null, alpha);
				rx += 25f;
			}
			if (craftingRecipeSelections[index] == i)
			{
				DrawWrappers.DrawRect(rects[i].x1 + 2f, rects[i].y1 + 2f, rects[i].x2 - 2f, rects[i].y2 - 2f, filled: false, Color.Green, 1f, 1000000L, isWorldPos: false);
			}
			startX += 56f;
		}
	}
}
