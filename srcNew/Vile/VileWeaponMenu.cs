using System;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class NewVileWeaponMenu : IMainMenu {
	public bool inGame;
	public IMainMenu prevMenu;

	(Texture texture, int height, int size) weaponMenuSprite;
	(Texture texture, int height, int size) menuIconSprite;
	public Weapon[] vileWeapons;
	public Weapon[] vileBodiesData;
	public Weapon[] vileCoresData;
	public Weapon[] vileRidesData;

	public GirdMenuManager girdMenu;
	public int targetWeapon;
	public int targetArray;
	public int currentWeigth = -1;
	public int maxWeigth = -1;

	public int coreSelected = 0;
	public int bodySelected = 0;
	public int rideSelected = 0;

	(int x, int y) lastSubMenuPos = (0, 0);
	int lastSubMenuId = 7;

	// ------------------------------------------
	// Initialize stuff
	public NewVileWeaponMenu(IMainMenu prevMenu, bool inGame) {
		this.prevMenu = prevMenu;
		this.inGame = inGame;
		weaponMenuSprite = (Global.textures["loadout_vile_weapons"], 3, 12);
		menuIconSprite = (Global.textures["loadout_vile_common"], 3, 12);

		weaponArray[0][0] = (short?)(Options.main.vileLoadout.weaponsDashUp - 1);
		weaponArray[0][2] = (short?)(Options.main.vileLoadout.weaponsDashNormal - 1);
		weaponArray[0][3] = (short?)(Options.main.vileLoadout.weaponsDashFoward - 1);
		weaponArray[0][4] = (short?)(Options.main.vileLoadout.weaponsDashDown - 1);

		weaponArray[1][0] = (short?)(Options.main.vileLoadout.weaponsShootUp - 1);
		weaponArray[1][2] = (short?)(Options.main.vileLoadout.weaponsShootNormal - 1);
		weaponArray[1][3] = (short?)(Options.main.vileLoadout.weaponsShootFoward - 1);
		weaponArray[1][4] = (short?)(Options.main.vileLoadout.weaponsShootDown - 1);

		weaponArray[2][0] = (short?)(Options.main.vileLoadout.weaponsSpecialUp - 1);
		weaponArray[2][2] = (short?)(Options.main.vileLoadout.weaponsSpecialNormal - 1);
		weaponArray[2][3] = (short?)(Options.main.vileLoadout.weaponsSpecialFoward - 1);
		weaponArray[2][4] = (short?)(Options.main.vileLoadout.weaponsSpecialDown - 1);

		rideWeaponArray[0] = (short?)(Options.main.vileLoadout.rideWeapon1 - 1);
		rideWeaponArray[1] = (short?)(Options.main.vileLoadout.rideWeapon2 - 1);

		coreSelected = Options.main.vileLoadout.core;
		bodySelected = Options.main.vileLoadout.body;
		rideSelected = Options.main.vileLoadout.ride;

		if (coreSelected < 0 || coreSelected > 2) {
			coreSelected = 0;
		}
		bodySelected = Helpers.clamp(bodySelected, 0, 2);
		rideSelected = Helpers.clamp(rideSelected, 0, 5);

		girdMenu = new();

		// Weapon data.
		vileWeapons = new Weapon[25];
		for (int i = 0; i < 25; i++) {
			vileWeapons[i] = VileLoadoutEx.getWeaponById(i + 1);
		}
		vileBodiesData = new Weapon[] {
			new VileBody(0),
			new VileBody(1),
			new VileBody(2),
		};
		vileCoresData = new Weapon[] {
			new VileCore(0),
			new VileCore(1),
			new VileCore(2),
		};
		vileRidesData = new Weapon[] {
			new VileRideCore(0),
			new VileRideCore(1),
			new VileRideCore(2),
			new VileRideCore(3),
			new VileRideCore(4),
			new VileRideCore(5),
			new VileRideCore(6),
		};
	}

	// ------------------------------------------
	// Logic non-draw code
	public void update() {
		girdMenu.updateDPad();

		if (girdMenu.currentMenu == 0) {
			girdMenu.menuUpdate(
				weaponArray[0], 2, new (int, int)?[] { (6, 2), (1, 0) },
				selectWpArrayMenu, eraseWpArrayMenu
			);
		} else if (girdMenu.currentMenu == 1) {
			girdMenu.menuUpdate(
				weaponArray[1], 2, new (int, int)?[] { (0, 2), (2, 0) },
				selectWpArrayMenu, eraseWpArrayMenu
			);
		} else if (girdMenu.currentMenu == 2) {
			girdMenu.menuUpdate(
				weaponArray[2], 2, new (int, int)?[] { (1, 2), (3, 0) },
				selectWpArrayMenu, eraseWpArrayMenu
			);
		} else if (girdMenu.currentMenu == 3) {
			girdMenu.menuUpdate(
				rideWeaponArray, 1, new (int, int)?[] { (2, 2), (4, 0) },
				selectRideArrayMenu, eraseRideArrayMenu
			);
		} else if (girdMenu.currentMenu == 4) {
			girdMenu.menuUpdate(bodyArray, 1, new (int, int)?[] { (3, 1), (5, 0) }, selectBodyMenu);
		} else if (girdMenu.currentMenu == 5) {
			girdMenu.menuUpdate(formArray, 1, new (int, int)?[] { (4, 1), (6, 0) }, selectCoreMenu);
		} else if (girdMenu.currentMenu == 6) {
			girdMenu.menuUpdate(rideArray, 2, new (int, int)?[] { (5, 1), (0, 0) }, selectRideMenu);
		} else if (girdMenu.currentMenu == 7) {
			girdMenu.menuUpdate(
				weaponMenuArray, 11, new (int, int)?[] { (8, 2), (8, 0) },
				selectNWpMenu, backWpArrayMenu, vertical: 3, allowNull2: true
			);
		} else if (girdMenu.currentMenu == 8) {
			girdMenu.menuUpdate(
				exWeaponArray, 2, new (int, int)?[] { (7, 11), (7, 0) },
				selectExWpSubMenu, backWpArrayMenu, allowNull2: true
			);
		}

		if (maxWeigth < 0) {
			maxWeigth = Player.getMaxWeight(coreSelected, bodySelected);
		}
		if (currentWeigth < 0) {
			currentWeigth = 0;
			foreach (var weaponSubArray in weaponArray) {
				for (int i = 0; i < weaponSubArray.Length; i++) {
					if (weaponSubArray[i] >= 0) {
						currentWeigth += vileWeapons[(int)weaponSubArray[i]].vileWeight;
					}
				}
			}
		}

		// Exit/save stuff.
		if (Global.input.isPressedMenu("menuback")) {
			Menu.change(prevMenu);
			return;
		}
		else if (Global.input.isPressedMenu("menuselectprimary")) {
			if (maxWeigth > 0 && currentWeigth > 0
				&& currentWeigth <= maxWeigth
			) {
				saveConfig();
				Menu.change(prevMenu);
			}
		}
	}

	public void render() {
		if (!inGame) {
			DrawWrappers.DrawTextureHUD(Global.textures["loadoutbackground"], 0f, 0f);
		} else {
			DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
		}

		DrawWrappers.DrawTextureHUD(Global.textures["loadout_vile_text"], 0f, 0f);
		Helpers.drawTextStd(TCat.Title, "Vile Loadout", 150, 9, Alignment.Center, outline: true, 32u);
		Helpers.drawTextStd(
			"Wt:" + currentWeigth + "/"+ maxWeigth,
			220, 9, Alignment.Left, outline: true, 32u,
			currentWeigth > maxWeigth ? Color.Red : Color.White
		);

		int wsy = 160;
		DrawWrappers.DrawRect(
			22, wsy,
			276, wsy + 36,
			filled: true, new Color(0, 0, 0, 100),
			1, 1000000L, isWorldPos: false,
			Helpers.LoadoutBorderColor
		);

		updateGirdMenus();

		float botOffY = ((!inGame) ? (-2) : 0);
		Helpers.drawTextStd(
			TCat.BotHelp, "Arrow Keys: Move", 149f, 200f + botOffY,
			Alignment.Center, outline: true, 18u
		);
		Helpers.drawTextStd(
			TCat.BotHelp, "[JUMP]: Select, [ATTACK]: Erase",
			149f, 205f + botOffY,
			Alignment.Center, outline: true, 18u
		);
		Helpers.drawTextStd(TCat.BotHelp, "[Z]: Back, [X]: Save",
			149f, 210f + botOffY,
			Alignment.Center, outline: true, 18u
		);
		drawWeaponDescription();
	}

	public void drawWeaponDescription() {
		// Data variables.
		short?[] currentArray = null;
		Weapon[] weaponData = vileWeapons;
		bool displayWeight = true;
		int pos = -1;
		// Configure data based on menu.
		if (girdMenu.currentMenu <= 2) {
			currentArray = weaponArray[girdMenu.currentMenu];
			pos = (girdMenu.cursorPos.x + girdMenu.cursorPos.y * 2);
		}
		else if (girdMenu.currentMenu == 3) {
			currentArray = rideWeaponArray;
			pos = girdMenu.cursorPos.y;
		}
		else if (girdMenu.currentMenu == 4) {
			currentArray = new short?[] {0, 1, 2};
			weaponData = vileBodiesData;
			displayWeight = false;
			pos = (girdMenu.cursorPos.y);
		}
		else  if (girdMenu.currentMenu == 5) {
			currentArray = new short?[] {0, 1, 2};
			weaponData = vileCoresData;
			displayWeight = false;
			pos = (girdMenu.cursorPos.y);
		}
		else  if (girdMenu.currentMenu == 6) {
			currentArray = new short?[] {0, 1, 2, 3};
			weaponData = vileRidesData;
			displayWeight = false;
			pos = (girdMenu.cursorPos.x + girdMenu.cursorPos.y * 2);
		}
		else if (girdMenu.currentMenu == 7) {
			currentArray = weaponMenuArray;
			pos = (girdMenu.cursorPos.y + girdMenu.cursorPos.x * 3);
		}
		else if (girdMenu.currentMenu == 8) {
			currentArray = exWeaponArray;
			pos = (girdMenu.cursorPos.x + girdMenu.cursorPos.y * 2);
		}

		// Check if data is valid.
		if (currentArray == null || pos < 0 || pos >= currentArray.Length ||
			currentArray[pos] == null || currentArray[pos] == -1 ||
			currentArray[pos] >= weaponData.Length
		) {
			return;
		}
		int dataPos = (int)currentArray[pos];

		Helpers.drawTextStd(
			TCat.Option, weaponData[dataPos].displayName, 28, 160 + 6,
			Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic
		);

		if (weaponData[dataPos].description != null && weaponData[dataPos].description.Length > 0) {
			Helpers.drawTextStd(
				weaponData[dataPos].description[0], 29, 160 + 14,
				Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic
			);
		}
		if (weaponData[dataPos].description.Length > 1) {
			Helpers.drawTextStd(
				weaponData[dataPos].description[1], 29, 160 + 22,
				Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic
			);
		}
		if (!displayWeight) {
			return;
		}
		Helpers.drawTextStd(
			TCat.Title, "Wgt:" + weaponData[dataPos].vileWeight.ToString(), 251, 160 + 6,
			Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic
		);
	}

	// ------------------------------------------
	// Menu gird update
	public void updateGirdMenus() {
		girdMenu.renderGirdMenu(
			new Point(27, 31), weaponArray[0], 2,
			weaponMenuSprite, menuId: 0,
			menuDefaultSpr: weaponArrayCellBg
		);
		girdMenu.renderGirdMenu(
			new Point(68, 31), weaponArray[1], 2,
			weaponMenuSprite, menuId: 1,
			menuDefaultSpr: weaponArrayCellBg
		);
		girdMenu.renderGirdMenu(
			new Point(108, 31), weaponArray[2], 2,
			weaponMenuSprite, menuId: 2,
			menuDefaultSpr: weaponArrayCellBg
		);
		girdMenu.renderGirdMenu(
			new Point(154, 31), rideWeaponArray, 1,
			weaponMenuSprite, menuId: 3,
			menuDefaultSpr: rideArrayCellBg
		);

		girdMenu.renderGirdMenu(
			new Point(182, 31), bodyArray, 1, menuIconSprite,
			highlighPos: (0, bodySelected), menuId: 4);
		girdMenu.renderGirdMenu(new Point(210, 31), formArray, 1, menuIconSprite,
			highlighPos: (0, coreSelected), menuId: 5
		);
		girdMenu.renderGirdMenu(
			new Point(238, 31), rideArray, 2, menuIconSprite,
			(rideSelected % 2, rideSelected / 2), menuId: 6
		);

		girdMenu.renderGirdMenu(
			new Point(27, 98), weaponMenuArray, 3, weaponMenuSprite,
			verticalDraw: true, menuId: 7, menuCellBg: weaponMenuArrayBg
		);
		girdMenu.renderGirdMenu(
			new Point(238, 98), exWeaponArray, 2,
			weaponMenuSprite, menuId: 8
		);
	}

	// ------------------------------------------
	// Menu select functions
	public void selectNWpMenu(int pos) {
		selectWpSubMenu(pos, weaponMenuArray);
	}

	public void selectExWpSubMenu(int pos) {
		selectWpSubMenu(pos, exWeaponArray);
	}

	public void selectRideWpSubMenu(int pos) {
		selectWpSubMenu(pos, rideArray);
	}

	public void selectWpSubMenu(int pos, short?[] data) {
		if (data[pos] == null) {
			return;
		}
		/*
		if (coreSelected == 1 && (
			data[pos] == (int)VileWeaponIds.CherryBlast - 1 ||
			data[pos] == (int)VileWeaponIds.BuckshotDance - 1 ||
			data[pos] == (int)VileWeaponIds.DistanceNeedler - 1
		)) {
			return;
		}
		*/

		if (targetArray != 3 && data[pos] != weaponArray[targetArray][targetWeapon]) {
			if (rideWeaponArray[0] == weaponArray[targetArray][targetWeapon]) {
				rideWeaponArray[0] = -1;
			}
			if (rideWeaponArray[1] == weaponArray[targetArray][targetWeapon]) {
				rideWeaponArray[1] = -1;
			}
		}
		bool allowChange = false;
		foreach (var weaponSubArray in weaponArray) {
			for (int i = 0; i < weaponSubArray.Length; i++) {
				if (weaponSubArray[i] == data[pos]) {
					if (targetArray != 3) {
						weaponSubArray[i] = -1;
					} else {
						allowChange = true;
					}
				}
			}
		}
		if (targetArray != 3) {
			weaponArray[targetArray][targetWeapon] = data[pos];
		} else if (allowChange) {
			rideWeaponArray[targetWeapon] = data[pos];
			if (targetWeapon == 0 && rideWeaponArray[1] == data[pos]) {
				rideWeaponArray[1] = -1;
			} else if (targetWeapon == 1 && rideWeaponArray[0] == data[pos]) {
				rideWeaponArray[0] = -1;
			}
		} else {
			return;
		}

		lastSubMenuId = girdMenu.currentMenu;
		lastSubMenuPos = girdMenu.cursorPos;
		girdMenu.currentMenu = girdMenu.prevMenu;
		girdMenu.cursorPos = girdMenu.prevPos;

		Global.playSound("menu2");
		currentWeigth = -1;

		if (targetArray == 3) {
			for (int i = 0; i < weaponMenuArrayBg.Length; i++) {
				weaponMenuArrayBg[i] = null;
			}
		}
	}

	public void selectWpArrayMenu(int pos) {
		targetWeapon = girdMenu.cursorPos switch {
			(0, 0) => 0,
			(0, 1) => 2,
			(1, 1) => 3,
			(0, 2) => 4,
			_ => -1,
		};
		if (targetWeapon == -1) { return; }

		targetArray = girdMenu.currentMenu;
		girdMenu.prevMenu = girdMenu.currentMenu;
		girdMenu.prevPos = girdMenu.cursorPos;
		girdMenu.currentMenu = lastSubMenuId;
		girdMenu.cursorPos = lastSubMenuPos;

		Global.playSound("menu2");
		//colorWpMenuPilot();
	}

	public void eraseWpArrayMenu(int pos) {
		targetWeapon = girdMenu.cursorPos switch {
			(0, 0) => 0,
			(0, 1) => 2,
			(1, 1) => 3,
			(0, 2) => 4,
			_ => -1,
		};
		if (targetWeapon == -1) { return; }

		if (rideWeaponArray[0] == weaponArray[girdMenu.currentMenu][targetWeapon]) {
			rideWeaponArray[0] = -1;
		}
		if (rideWeaponArray[1] == weaponArray[girdMenu.currentMenu][targetWeapon]) {
			rideWeaponArray[1] = -1;
		}
		weaponArray[girdMenu.currentMenu][targetWeapon] = -1;
		Global.playSound("menu2");
		currentWeigth = -1;
	}

	public void backWpArrayMenu(int pos) {
		lastSubMenuId = girdMenu.currentMenu;
		lastSubMenuPos = girdMenu.cursorPos;
		girdMenu.currentMenu = girdMenu.prevMenu;
		girdMenu.cursorPos = girdMenu.prevPos;

		Global.playSound("menu2");

		if (targetArray == 3) {// || coreSelected == 1) {
			for (int i = 0; i < weaponMenuArrayBg.Length; i++) {
				weaponMenuArrayBg[i] = null;
			}
		}
	}

	// ------------------------------------------
	// Ride weapons.
	public void selectRideArrayMenu(int pos) {
		targetWeapon = girdMenu.cursorPos.y;
		targetArray = girdMenu.currentMenu;
		girdMenu.prevMenu = girdMenu.currentMenu;
		girdMenu.prevPos = girdMenu.cursorPos;
		girdMenu.currentMenu = lastSubMenuId;
		girdMenu.cursorPos = lastSubMenuPos;

		Global.playSound("menu2");
		colorWpMenu();
	}

	public void eraseRideArrayMenu(int pos) {
		targetWeapon = girdMenu.cursorPos.y;
		rideWeaponArray[targetWeapon] = -1;
		Global.playSound("menu2");
	}

	public bool rideWeaponCheck(int pos, short?[] data) {
		if (data[pos] != null) {
			foreach (var weaponSubArray in weaponArray) {
				for (int i = 0; i < weaponSubArray.Length; i++) {
					if (weaponSubArray[i] == data[pos]) {
						return true;
					}
				}
			}
		}
		return false;
	}

	public void colorWpMenu() {
		for (int i = 0; i < weaponMenuArray.Length; i++) {
			weaponMenuArrayBg[i] = 2;
			foreach (var weaponSubArray in weaponArray) {
				foreach (short? weaponId in weaponSubArray) {
					if (weaponId == weaponMenuArray[i]) {
						weaponMenuArrayBg[i] = null;
					}
				}
			}
		}
	}

	public void colorWpMenuPilot() {
		if (coreSelected != 1) {
			return;
		}
		for (int i = 0; i < weaponMenuArray.Length; i++) {
			if (weaponMenuArray[i] != null && pilotWeaponCheck((int)weaponMenuArray[i])) {
				weaponMenuArrayBg[i] = 2;
			} else {
				weaponMenuArrayBg[i] = null;
			}
		}
	}


	// ------------------------------------------
	// Other stuff
	public void selectCoreMenu(int pos) {
		if (coreSelected != pos) {
			coreSelected = pos;
			maxWeigth = -1;
			Global.playSound("menu2");
			if (coreSelected == 2) {
				bodySelected = 1;
			}
			//clearIllegalWeapons();
		}
	}

	public void selectBodyMenu(int pos) {
		if (bodySelected != pos && coreSelected != 2) {
			bodySelected = pos;
			maxWeigth = -1;
			Global.playSound("menu2");
		}
	}
	public void selectRideMenu(int pos) {
		rideSelected = pos;
		Global.playSound("menu2");
	}

	public void clearIllegalWeapons() {
		if (coreSelected != 1) {
			return;
		}
		foreach (short?[] wpsArray in weaponArray) {
			for (int i = 0; i < wpsArray.Length; i++) {
				if (wpsArray[i] != null && pilotWeaponCheck((int)wpsArray[i])) {
					wpsArray[i] = -1;
				}
			}
		}
		for (int i = 0; i < rideWeaponArray.Length; i++) {
			if (rideWeaponArray[i] != null && pilotWeaponCheck((int)rideWeaponArray[i])) {
				rideWeaponArray[i] = -1;
			}
		}
	}

	public bool pilotWeaponCheck(int weapon) {
		if (weapon == (int)VileWeaponIds.CherryBlast - 1 ||
			weapon == (int)VileWeaponIds.BuckshotDance - 1 ||
			weapon == (int)VileWeaponIds.DistanceNeedler - 1
		) {
			return true;
		}
		return false;
	}

	// ------------------------------------------
	// Config save
	public void saveConfig() {
		Options.main.vileLoadout.weaponsDashUp = (byte)(weaponArray[0][0] + 1);
		Options.main.vileLoadout.weaponsDashNormal = (byte)(weaponArray[0][2] + 1);
		Options.main.vileLoadout.weaponsDashFoward = (byte)(weaponArray[0][3] + 1);
		Options.main.vileLoadout.weaponsDashDown = (byte)(weaponArray[0][4] + 1);

		Options.main.vileLoadout.weaponsShootUp = (byte)(weaponArray[1][0] + 1);
		Options.main.vileLoadout.weaponsShootNormal = (byte)(weaponArray[1][2] + 1);
		Options.main.vileLoadout.weaponsShootFoward = (byte)(weaponArray[1][3] + 1);
		Options.main.vileLoadout.weaponsShootDown = (byte)(weaponArray[1][4] + 1);

		Options.main.vileLoadout.weaponsSpecialUp = (byte)(weaponArray[2][0] + 1);
		Options.main.vileLoadout.weaponsSpecialNormal = (byte)(weaponArray[2][2] + 1);
		Options.main.vileLoadout.weaponsSpecialFoward = (byte)(weaponArray[2][3] + 1);
		Options.main.vileLoadout.weaponsSpecialDown = (byte)(weaponArray[2][4] + 1);

		Options.main.vileLoadout.rideWeapon1 = (byte)(rideWeaponArray[0] + 1);
		Options.main.vileLoadout.rideWeapon2 = (byte)(rideWeaponArray[1] + 1);

		Options.main.vileLoadout.core = (byte)coreSelected;
		Options.main.vileLoadout.body = (byte)bodySelected;
		Options.main.vileLoadout.ride = (byte)rideSelected;

		Options.main.saveToFile();
	}

	// ------------------------------------------
	// Menu arrays
	public short?[][] weaponArray = new short?[][]{
		new short?[] {
			-1, null,
			-1, -1,
			-1, null
		},
		new short?[] {
			-1, null,
			-1, -1,
			-1, null
		},
		new short?[]{
			-1, null,
			-1, -1,
			-1, null
		},
	};

	public short?[] weaponArrayCellBg = new short?[]{
		4, null,
		0, 7,
		5, null
	};

	public short?[] rideArrayCellBg = new short?[]{
		0,
		5,
	};

	public short?[] rideWeaponArray = new short?[] {
		-1, -1, null
	};

	public short?[] bodyArray = new short?[]{
		12, 13, 14
	};

	public short?[] formArray = new short?[]{
		15, 16, 17
	};

	public short?[] rideArray = new short?[]{
		18, 19,
		20, 21,
		null, null
	};

	public short?[] weaponMenuArray = new short?[]{
		3, 4, 5, 0, 1, 2, 6, 7,
		8, 9, 10, 11, 12, 13, 14, 15,
		16, 17, 18, 19, 20, 21, 22, 23,
		null, null, null,
		null, null, null,
		null, null, null
	};

	public short?[] weaponMenuArrayBg = new short?[]{
		null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null
	};

	public short?[] exWeaponArray = new short?[]{
		24, null,
		null, null,
		null, null
	};
}