using SFML.Graphics;

namespace MMXOnline;

public class VileModuleMenu : IMainMenu {
	public int selectArrowPosY;

	public IMainMenu prevMenu;

	public GirdMenuManager girdMenu;
	public int targetSlot;
	public Weapon[] vileModules = new Weapon[30];
	(Texture texture, int height, int size) moduleMenuSprite;
	public short[] currentGird;
	(int x, int y) lastSubMenuPos = (0, 0);
	int lastSubMenuId = 1;

	// Creation code.
	public VileModuleMenu(IMainMenu prevMenu) {
		this.prevMenu = prevMenu;
		girdMenu = new GirdMenuManager();
		// Initialize sprites.
		moduleMenuSprite = (Global.textures["loadout_vile_modules"], 3, 12);

		for (int i = 0; i < (int)VileModuleIds.MaxValue - 1; i++) {
			vileModules[i] = VileLoadoutEx.getModuleById(i + 1, true);
		}
		moduleMain[0] = (short?)(Global.level.mainPlayer.vileModulesIds[0] - 1);
		moduleMain[1] = (short?)(Global.level.mainPlayer.vileModulesIds[1] - 1);
		moduleMain[2] = (short?)(Global.level.mainPlayer.vileModulesIds[2] - 1);

		updateBg();
		Global.playSound("menu");
	}

	public void update() {
		girdMenu.updateDPad();

		if (girdMenu.currentMenu == 0) {
			girdMenu.menuUpdate(
				moduleMain, 3, new (int, int)?[] { (10, 0), (0, 2) },
				selectMain, eraseMain
			);
		} else if (girdMenu.currentMenu == 1) {
			girdMenu.menuUpdate(
				armorModuleSub, 2, new (int, int)?[] { (3, 2), (2, 0) },
				selectSub1, backSub, allowNull2: true
			);
		} else if (girdMenu.currentMenu == 2) {
			girdMenu.menuUpdate(
				weaponModuleSub, 2, new (int, int)?[] { (1, 2), (3, 0) },
				selectSub2, backSub, allowNull2: true
			);
		} else if (girdMenu.currentMenu == 3) {
			girdMenu.menuUpdate(
				etcModuleSub, 2, new (int, int)?[] { (2, 2), (1, 0) },
				selectSub3, backSub, allowNull2: true
			);
		}

		if (Global.input.isPressedMenu("menuback")) {
			saveStuff();
			Menu.change(prevMenu);
		} else if (girdMenu.currentMenu == 10) {
			saveStuff();
			Menu.change(new UpgradeMenu(prevMenu));
		}
	}

	// Draw stuff.
	public void render() {
		// BG Sprites.
		Player mainPlayer = Global.level.mainPlayer;
		DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
		DrawWrappers.DrawTextureHUD(Global.textures["loadout_vile_textmodule"], 0f, 0f);

		// Description box background.
		int wsy = 160;
		DrawWrappers.DrawRect(
			22, wsy,
			210, wsy + 36,
			filled: true, new Color(0, 0, 0, 100),
			1, 1000000L, isWorldPos: false,
			Helpers.LoadoutBorderColor
		);
		drawWeaponDescription();

		// Vile big sprite.
		Global.sprites["menu_viledefault"].drawToHUD(0, 230f, 115f);
		if (Global.frameCount % 60 < 30) {
			Helpers.drawTextStd(TCat.Option, "<", 14, Global.halfScreenH, Alignment.Center, outline: true, 32);
			Helpers.drawTextStd(TCat.Option, "Itm", 14, Global.halfScreenH + 15, Alignment.Center, outline: true, 18);
		}
		if (mainPlayer.speedDevil) {
			Global.sprites["menu_vilespeeddevil"].drawToHUD(0, 230f, 115f);
		}
		if (mainPlayer.frozenCastle) {
			Global.sprites["menu_vilefrozencastle"].drawToHUD(0, 230f, 115f);
		}
		Helpers.drawTextStd(TCat.Title, "Vile Modules", 149, 8, Alignment.Center, outline: true, 32);
		Helpers.drawTextStd("Scrap: " + mainPlayer.scrap, 149, 19, Alignment.Center, outline: true, 32);

		// Draw the rest.
		renderGird();

		Helpers.drawTextStd(
			TCat.BotHelp, "Arrow Keys: Move",
			128, 200, Alignment.Center, outline: true, 18
		);
		Helpers.drawTextStd(
			TCat.BotHelp, "[JUMP]: Select, [ATTACK]: Erase",
			132, 205, Alignment.Center, outline: true, 18
		);
		Helpers.drawTextStd(TCat.BotHelp, "[Z]: Back, [X]: Save",
			149f, 210f, Alignment.Center, outline: true, 18
		);
	}

	// Render each of the girds.
	public void renderGird() {
		girdMenu.renderGirdMenu(
			new Point(35, 45), moduleMain, 3,
			moduleMenuSprite, menuId: 0,
			menuDefaultSpr: moduleMainDefault
		);

		girdMenu.renderGirdMenu(
			new Point(35, 76), armorModuleSub, 2,
			moduleMenuSprite, menuId: 1, menuCellBg: loadoutBg[0]
		);

		girdMenu.renderGirdMenu(
			new Point(80, 76), weaponModuleSub, 2,
			moduleMenuSprite, menuId: 2, menuCellBg: loadoutBg[1]
		);

		girdMenu.renderGirdMenu(
			new Point(125, 76), etcModuleSub, 2,
			moduleMenuSprite, menuId: 3, menuCellBg: loadoutBg[2]
		);

		Helpers.drawTextStd(
			TCat.Option, lastSubMenuPos.ToString(), 10, 10,
			Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic
		);
	}

	public void drawWeaponDescription() {
		short?[] currentArray = null;
		int pos = (girdMenu.cursorPos.x + girdMenu.cursorPos.y * 2); ;
		if (girdMenu.currentMenu == 0) {
			currentArray = moduleMain;
		} else if (girdMenu.currentMenu == 1) {
			currentArray = armorModuleSub;
		} else if (girdMenu.currentMenu == 2) {
			currentArray = weaponModuleSub;
		}
		if (girdMenu.currentMenu == 4) {
			currentArray = etcModuleSub;
		}

		if (currentArray == null || pos < 0 || pos >= currentArray.Length ||
			currentArray[pos] == null || currentArray[pos] == -1 ||
			currentArray[pos] < 0 ||
			currentArray[pos] >= vileModules.Length ||
			vileModules[(int)currentArray[pos]] == null
		) {
			return;
		}
		Weapon weaponData = vileModules[(int)currentArray[pos]];

		if (weaponData.displayName != null && weaponData.description.Length > 0) {
			Helpers.drawTextStd(
				TCat.Option, weaponData.displayName, 28, 160 + 6,
				Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic
			);
		}
		if (weaponData.description != null && weaponData.description.Length > 0) {
			Helpers.drawTextStd(
				weaponData.description[0], 29, 160 + 14,
				Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic
			);
		}
		if (weaponData.description.Length > 1) {
			Helpers.drawTextStd(
				weaponData.description[1], 29, 160 + 22,
				Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic
			);
		}
	}

	// ------------------------------------------
	// Save Stuff
	public void saveStuff() {
		Global.level.mainPlayer.vileModules[0] = VileLoadoutEx.getModuleById((int)moduleMain[0] + 1);
		Global.level.mainPlayer.loadout.vileLoadout.ex1 = (byte)(moduleMain[0] + 1);
		Global.level.mainPlayer.vileModulesIds[0] = (int)(moduleMain[0] + 1);

		Global.level.mainPlayer.vileModules[1] = VileLoadoutEx.getModuleById((int)moduleMain[1] + 1);
		Global.level.mainPlayer.loadout.vileLoadout.ex2 = (byte)(moduleMain[1] + 1);
		Global.level.mainPlayer.vileModulesIds[1] = (int)(moduleMain[1] + 1);

		Global.level.mainPlayer.vileModules[2] = VileLoadoutEx.getModuleById((int)moduleMain[2] + 1);
		Global.level.mainPlayer.loadout.vileLoadout.ex3 = (byte)(moduleMain[2] + 1);
		Global.level.mainPlayer.vileModulesIds[2] = (int)(moduleMain[2] + 1);
	}


	// ------------------------------------------
	// Select code.
	public void selectMain(int pos) {
		targetSlot = pos;
		girdMenu.currentMenu = lastSubMenuId;
		girdMenu.cursorPos = lastSubMenuPos;
		Global.playSound("menu2");
	}
	public void eraseMain(int pos) {
		moduleMain[pos] = -1;
		Global.playSound("menu2");
		saveStuff();
	}
	public void backSub(int pos) {
		lastSubMenuId = girdMenu.currentMenu;
		lastSubMenuPos = girdMenu.cursorPos;
		girdMenu.currentMenu = 0;
		girdMenu.cursorPos = (targetSlot, 0);
		Global.playSound("menu2");
	}
	public void selectSub1(int pos) {
		moduleSubSelect(armorModuleSub, pos);
	}
	public void selectSub2(int pos) {
		moduleSubSelect(weaponModuleSub, pos);
	}
	public void selectSub3(int pos) {
		moduleSubSelect(etcModuleSub, pos);
	}
	public void moduleSubSelect(short?[] data, int pos) {
		if (data[pos] == null || data[pos] < 0) {
			return;
		}
		if (!Global.level.mainPlayer.vileModulesPucrashed[(int)data[pos] + 1]) {
			if (Global.level.mainPlayer.scrap < 3) {
				return;
			}
			Global.level.mainPlayer.vileModulesPucrashed[(int)data[pos] + 1] = true;
			Global.level.mainPlayer.scrap -= 3;
			updateBg();
		}
		for (int i = 0; i < moduleMain.Length; i++) {
			if (moduleMain[i] == data[pos]) {
				moduleMain[i] = -1;
			}
		}
		moduleMain[targetSlot] = data[pos];
		lastSubMenuId = girdMenu.currentMenu;
		lastSubMenuPos = girdMenu.cursorPos;
		girdMenu.currentMenu = 0;
		girdMenu.cursorPos = (targetSlot, 0);
		Global.playSound("menu2");
		saveStuff();
	}

	public void updateBg() {
		short?[][] weaponArrays = {
			armorModuleSub,
			weaponModuleSub,
			etcModuleSub
		};
		for (int j = 0; j < 3; j++) {
			for (int i = 0; i < loadoutBg[0].Length; i++) {
				if (weaponArrays[j][i] != null &&
					weaponArrays[j][i] >= 0 &&
					Global.level.mainPlayer.vileModulesPucrashed[(int)weaponArrays[j][i] + 1] == true
				) {
					loadoutBg[j][i] = null;
				} else {
					loadoutBg[j][i] = 2;
				}
			}
		}
	}

	// ------------------------------------------
	// Menu arrays
	public short?[] moduleMain = new short?[]{
		-1, -1, -1
	};

	public short?[] moduleMainDefault = new short?[]{
		0, 0, 0
	};

	public short?[] armorModuleSub = new short?[]{
		12, 13,
		null, null,
		null, null,
		null, null,
	};

	public short?[] weaponModuleSub = new short?[]{
		0, 1,
		2, 3,
		null, null,
		null, null,
	};

	public short?[] etcModuleSub = new short?[]{
		null, null,
		null, null,
		null, null,
		null, null,
	};

	public short?[][] loadoutBg = new short?[][]{
		new short?[] {
			null, null,
			null, null,
			null, null,
			null, null
		},
		new short?[] {
			null, null,
			null, null,
			null, null,
			null, null
		},
		new short?[] {
			null, null,
			null, null,
			null, null,
			null, null
		},
	};
}
