using SFML.Graphics;

namespace MMXOnline;

public class UpgradeArmorMenu : IMainMenu
{
	public int selectArrowPosY;

	public IMainMenu prevMenu;

	public Point[] defOptionPos = {
		new Point(25f, 40f),
		new Point(25f, 80f),
		new Point(25f, 120f),
		new Point(25f, 160f)
	};

	public static int xGame = 1;

	public Level level => Global.level;

	public Player mainPlayer => Global.level.mainPlayer;

	public UpgradeArmorMenu(IMainMenu prevMenu)
	{
		this.prevMenu = prevMenu;
	}

	private int extraPrice(ArmorP piece) {
		return 0;
	}

	private int overclockPrice() {
		if (mainPlayer.character != null) {
			if (mainPlayer.character.hasAnyOverclock()) {
				return 1;
			} else {
				return 2;
			}
		}
		return 0;
	}

	public void tryPurchaseOverclock(ArmorP armor) {
		if (mainPlayer.character != null) {
			if (mainPlayer.canOverclock(armor)) {
				mainPlayer.character.enableOverclock((int)armor);
				mainPlayer.scrap -= mainPlayer.overclockPrice();
			}
		}
	}

	private int chipPrice() {
		int chipCount = 0;
		for (int i = 0; i < 4; i++) {
			if (mainPlayer.hasChip(i)) chipCount++;
		}
		if (chipCount >= 3) return 2;
		return 1;
	}

	private int armorPrice() {
		int price = 3;
		if (Global.level.isHyperDM())
			price = 0;
		return price + extraPrice(ArmorP.Body);
	}

	private int helmetPrice() {
		int price = 1;
		if (Global.level.isHyperDM())
			price = 0;
		return price + extraPrice(ArmorP.Helm);
	}

	private int bootsPrice() {
		int price = 2;
		if (Global.level.isHyperDM())
			price = 0;
		return price + extraPrice(ArmorP.Boots);
	}

	private int armsPrice() {
				int price = 4;
		if (Global.level.isHyperDM())
			price = 0;
		return price + extraPrice(ArmorP.Arm);
	}

	public void update()
	{
		/*
		if (Global.input.isPressedMenu("special1"))
		{
			if (mainPlayer.canUpgradeUltimateX())
			{
				mainPlayer.scrap -= 10;
				mainPlayer.setUltimateArmor(addOrRemove: true);
				Global.playSound("ching");
			}
			else if (mainPlayer.canUpgradeGoldenX())
			{
				mainPlayer.scrap -= 5;
				mainPlayer.setGoldenArmor(addOrRemove: true);
				Global.playSound("ching");
			}
		}
		*/
		Helpers.menuUpDown(ref selectArrowPosY, 0, 3);
		if (Global.input.isPressedMenu("menuleft"))
		{
			xGame--;
			if (xGame >= 4 && xGame < 14) xGame = 3;
			if (xGame < 1)
			{
				xGame = 1;
				UpgradeMenu.onUpgradeMenu = true;
				Menu.change(new UpgradeMenu(prevMenu));
				return;
			}
		}
		else if (Global.input.isPressedMenu("menuright"))
		{
			xGame++;
			if (xGame == 4) xGame = 14;
			if (xGame > 14)
			{
				xGame = 14;
				UpgradeMenu.onUpgradeMenu = true;
				Menu.change(new UpgradeMenu(prevMenu));
				return;
			}
		}
		if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
		else
		{
			if (mainPlayer.hasGoldenArmor() || (mainPlayer.hasUltimateArmor() && !Global.level.isHyperMatch()))
			{
				return;
			}
			if (Global.input.isPressedMenu("menuselectprimary"))
			{
				if (selectArrowPosY == 0)
				{
					if (mainPlayer.helmetArmorNum != xGame)
					{
						if (!mainPlayer.isHeadArmorPurchased(xGame))
						{
							if (mainPlayer.scrap >= helmetPrice())
							{
								purchaseHelmetArmor(mainPlayer, xGame);
								Global.playSound("ching");
								if (mainPlayer.helmetArmorNum == 0)
								{
									upgradeHelmetArmor(mainPlayer, xGame);
								}
							}
						}
						else
						{
							upgradeHelmetArmor(mainPlayer, 0);
							upgradeHelmetArmor(mainPlayer, xGame);
							Global.playSound("ching");
						}
					}
					else if (mainPlayer.character != null) {
						if  (mainPlayer.hasAllX3Armor() && !mainPlayer.hasChip(2)) {
							mainPlayer.setChipNum(2, remove: false);
							Global.playSound("ching");
						} else if (xGame == 14 && !mainPlayer.character.hasOverclock(ArmorP.Helm)) {
							tryPurchaseOverclock(ArmorP.Helm);
						}
					}
				}
				if (selectArrowPosY == 1)
				{
					if (mainPlayer.bodyArmorNum != xGame)
					{
						if (!mainPlayer.isBodyArmorPurchased(xGame))
						{
							if (mainPlayer.scrap >= armorPrice())
							{
								purchaseBodyArmor(mainPlayer, xGame);
								Global.playSound("ching");
								if (mainPlayer.bodyArmorNum == 0)
								{
									upgradeBodyArmor(mainPlayer, xGame);
								}
							}
						}
						else
						{
							upgradeBodyArmor(mainPlayer, 0);
							upgradeBodyArmor(mainPlayer, xGame);
							Global.playSound("ching");
						}
					}
					else if (mainPlayer.character != null) {
						if (mainPlayer.hasAllX3Armor() && !mainPlayer.hasChip(1)) {
							mainPlayer.setChipNum(1, remove: false);
							Global.playSound("ching");
						} else if (xGame == 14 && !mainPlayer.character.hasOverclock(ArmorP.Body)) {
							tryPurchaseOverclock(ArmorP.Body);
						}
					}
				}
				if (selectArrowPosY == 2)
				{
					if (mainPlayer.armArmorNum != xGame)
					{
						if (!mainPlayer.isArmArmorPurchased(xGame))
						{
							if (mainPlayer.scrap >= armsPrice())
							{
								purchaseArmArmor(mainPlayer, xGame);
								Global.playSound("ching");
								if (mainPlayer.armArmorNum == 0)
								{
									upgradeArmArmor(mainPlayer, xGame);
								}
							}
						}
						else
						{
							upgradeArmArmor(mainPlayer, 0);
							upgradeArmArmor(mainPlayer, xGame);
							Global.playSound("ching");
						}
					}
					else if (mainPlayer.character != null) {
						if (mainPlayer.hasAllX3Armor() && !mainPlayer.hasChip(3)) {
							mainPlayer.setChipNum(3, remove: false);
							Global.playSound("ching");
						}  else if (xGame == 14 && !mainPlayer.character.hasOverclock(ArmorP.Arm)) {
							tryPurchaseOverclock(ArmorP.Arm);
						}
					}
				}
				if (selectArrowPosY != 3)
				{
					return;
				}
				if (mainPlayer.bootsArmorNum != xGame)
				{
					if (!mainPlayer.isBootsArmorPurchased(xGame))
					{
						if (mainPlayer.scrap >= bootsPrice())
						{
							purchaseBootsArmor(mainPlayer, xGame);
							Global.playSound("ching");
							if (mainPlayer.bootsArmorNum == 0)
							{
								upgradeBootsArmor(mainPlayer, xGame);
							}
						}
					}
					else
					{
						upgradeBootsArmor(mainPlayer, 0);
						upgradeBootsArmor(mainPlayer, xGame);
						Global.playSound("ching");
					}
				}
				else if (mainPlayer.character != null) {
					if (mainPlayer.hasAllX3Armor() && !mainPlayer.hasChip(0)) {
						mainPlayer.setChipNum(0, remove: false);
						Global.playSound("ching");
					} else if (xGame == 14 && !mainPlayer.character.hasOverclock(ArmorP.Boots)) {
						tryPurchaseOverclock(ArmorP.Boots);
					}
				}
			}
			else
			{
				if (!Global.input.isPressedMenu("menuselectsecondary"))
				{
					return;
				}
				if (selectArrowPosY == 0 && mainPlayer.helmetArmorNum == xGame)
				{
					if (mainPlayer.hasAllX3Armor() && mainPlayer.hasChip(2))
					{
						mainPlayer.setChipNum(2, remove: true);
					}
					else
					{
						upgradeHelmetArmor(mainPlayer, 0);
					}
				}
				if (selectArrowPosY == 1 && mainPlayer.bodyArmorNum == xGame)
				{
					if (mainPlayer.hasAllX3Armor() && mainPlayer.hasChip(1))
					{
						mainPlayer.setChipNum(1, remove: true);
					}
					else
					{
						upgradeBodyArmor(mainPlayer, 0);
					}
				}
				if (selectArrowPosY == 2 && mainPlayer.armArmorNum == xGame)
				{
					if (mainPlayer.hasAllX3Armor() && mainPlayer.hasChip(3))
					{
						mainPlayer.setChipNum(2, remove: true);
					}
					else
					{
						upgradeArmArmor(mainPlayer, 0);
					}
				}
				if (selectArrowPosY == 3 && mainPlayer.bootsArmorNum == xGame)
				{
					if (mainPlayer.hasAllX3Armor() && mainPlayer.hasChip(0))
					{
						mainPlayer.setChipNum(0, remove: true);
					}
					else
					{
						upgradeBootsArmor(mainPlayer, 0);
					}
				}
			}
		}
	}

	public static void upgradeHelmetArmor(Player player, int type)
	{
		player.helmetArmorNum = type;
	}

	public void purchaseHelmetArmor(Player player, int type)
	{
		if (!player.isHeadArmorPurchased(type))
		{
			player.scrap -= helmetPrice();
			player.setHeadArmorPurchased(type);
		}
	}

	public static void upgradeBodyArmor(Player player, int type)
	{
		player.bodyArmorNum = type;
		if (type == 2)
		{
			player.addGigaCrush();
		}
		if (type == (int)ArmorID.Xtreme)
		{
			player.addMegaCrush();
		}
		if (type == 0)
		{
			player.removeGigaCrush();
			player.removeMegaCrush();
		}
	}

	public void purchaseBodyArmor(Player player, int type)
	{
		if (!player.isBodyArmorPurchased(type))
		{
			player.scrap -= armorPrice();
			player.setBodyArmorPurchased(type);
		}
	}

	public static void upgradeArmArmor(Player player, int type)
	{
		player.armArmorNum = type;
		if (type == 3)
		{
			player.addHyperCharge();
		}
		if (type == 0)
		{
			player.removeHyperCharge();
		}
	}

	public void purchaseArmArmor(Player player, int type)
	{
		if (type != 0 && !player.isArmArmorPurchased(type))
		{
			player.scrap -= armsPrice();
			player.setArmArmorPurchased(type);
		}
	}

	public static void upgradeBootsArmor(Player player, int type)
	{
		player.bootsArmorNum = type;
	}

	public void purchaseBootsArmor(Player player, int type)
	{
		if (type != 0 && !player.isBootsArmorPurchased(type))
		{
			player.scrap -= bootsPrice();
			player.setBootsArmorPurchased(type);
		}
	}

	public void render()
	{
		_ = level.gameMode;
		DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
		//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
		string titleText = "Upgrade Armor(MMX" + xGame + ")";
		if (xGame == 1) {
			titleText = "Upgrade Ligth Armor";
		} else if (xGame == 2) {
			titleText = "Upgrade Giga Armor";
		} else if (xGame == 3) {
			titleText = "Upgrade Max Armor";
		} else if (xGame == 14) {
			titleText = "Upgrade Xtreme Armor";
		}
		Helpers.drawTextStd(TCat.Title, titleText, 149f, 8f, Alignment.Center, outline: true, 48u);
		Helpers.drawTextStd("Scrap: " + mainPlayer.scrap, 149f, 25f, Alignment.Center, outline: true, 24u);
		
		if (Global.frameCount % 60 < 30) {
			string leftText = " ";
			string rigthText = " ";

			if (xGame == 1) {
				leftText = "Items";
				rigthText = "X2";
			} else if (xGame == 2) {
				leftText = "X1";
				rigthText = "X3";
			} else if (xGame == 3) {
				leftText = "X2";
				rigthText = "XTR";
			} else if (xGame == 14) {
				leftText = "X3";
				rigthText = "Items";
			}

			Helpers.drawTextStd(TCat.Option, ">", 284f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
			Helpers.drawTextStd(TCat.Option, rigthText, 284f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
			Helpers.drawTextStd(TCat.Option, "<", 14f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
			Helpers.drawTextStd(TCat.Option, leftText, 14f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
		}

		// Draw arrow cursor.
		Point optionPos = default(Point);
		if (selectArrowPosY >= 0 && selectArrowPosY <= 3) {
			optionPos = defOptionPos[selectArrowPosY];
		}
		float yOff = ((xGame == 3 && mainPlayer.hasAllX3Armor()) ? 9 : (-1));
		Global.sprites["cursor"].drawToHUD(0, optionPos.x - 8f, optionPos.y + 4f + yOff);

		Color?[] statusColour = { null, null, null, null };
		if (!mainPlayer.isHeadArmorPurchased(xGame)) {
			statusColour[0] = Color.Red;
			if (mainPlayer.scrap >= helmetPrice()) statusColour[0] = Color.Green;
		}
		if (!mainPlayer.isBodyArmorPurchased(xGame)) {
			statusColour[1] = Color.Red;
			if (mainPlayer.scrap >= armorPrice()) statusColour[1] = Color.Green;
		}
		if (!mainPlayer.isArmArmorPurchased(xGame)) {
			statusColour[2] = Color.Red;
			if (mainPlayer.scrap >= armsPrice()) statusColour[2] = Color.Green;
		}
		if (!mainPlayer.isBootsArmorPurchased(xGame)) {
			statusColour[3] = Color.Red;
			if (mainPlayer.scrap >= bootsPrice()) statusColour[3] = Color.Green;
		}

		drawArmorHeaderText("Head Parts", 0, 10, mainPlayer.hasHelmetArmor(xGame), selectArrowPosY==0, statusColour[0]);
		drawArmorHeaderText("Body Parts", 1, 8, mainPlayer.hasBodyArmor(xGame), selectArrowPosY==1, statusColour[1]);
		drawArmorHeaderText("Arm Parts", 2, 6, mainPlayer.hasArmArmor(xGame), selectArrowPosY==2, statusColour[2]);
		drawArmorHeaderText("Foot Parts", 3, 8, mainPlayer.hasBootsArmor(xGame), selectArrowPosY==3, statusColour[3]);

		Global.sprites["menu_xdefault"].drawToHUD(0, 220f, 120f);
		if (mainPlayer.hasUltimateArmor())
		{
			Global.sprites["menu_xultimate"].drawToHUD(0, 220f, 120f);
		}
		else if (mainPlayer.hasGoldenArmor())
		{
			Global.sprites["menu_xgolden"].drawToHUD(0, 220f, 120f);
		}
		else {
			string helmetNum = "";
			string bodyNum = "";
			string armNum = "";
			string bootsNum = "";

			if (mainPlayer.helmetArmorNum > 1)
				helmetNum = mainPlayer.helmetArmorNum.ToString();
			if (mainPlayer.bodyArmorNum > 1)
				bodyNum = mainPlayer.bodyArmorNum.ToString();
			if (mainPlayer.armArmorNum > 1)
				armNum = mainPlayer.armArmorNum.ToString();
			if (mainPlayer.bootsArmorNum > 1)
				bootsNum = mainPlayer.bootsArmorNum.ToString();
			// Draw armor pieces
			if (mainPlayer.helmetArmorNum > 0)
				Global.sprites["menu_xhelmet" + helmetNum].drawToHUD(0, 220f, 120f);
			if (mainPlayer.bodyArmorNum > 0)
				Global.sprites["menu_xbody" + bodyNum].drawToHUD(0, 220f, 120f);
			if (mainPlayer.armArmorNum > 0)
				Global.sprites["menu_xarm" + armNum].drawToHUD(0, 220f, 120f);
			if (mainPlayer.bootsArmorNum > 0)
				Global.sprites["menu_xboots" + bootsNum].drawToHUD(0, 220f, 120f);
		}

		
		drawArmorDescription(XMenuStr.armorText[xGame,0], 0, ArmorP.Helm);
		drawArmorDescription(XMenuStr.armorText[xGame,1], 1, ArmorP.Body);
		drawArmorDescription(XMenuStr.armorText[xGame,2], 2, ArmorP.Arm);
		drawArmorDescription(XMenuStr.armorText[xGame,3], 3, ArmorP.Boots);

		if (mainPlayer.hasChip(2)) {
				Global.sprites["menu_chip"].drawToHUD(0, 216f, defOptionPos[0].y);
		}
		if (mainPlayer.hasChip(3)) {
				Global.sprites["menu_chip"].drawToHUD(0, 216f, defOptionPos[1].y);
		}
		if (mainPlayer.hasChip(1)) {
				Global.sprites["menu_chip"].drawToHUD(0, 182f, defOptionPos[2].y);
		}
		if (mainPlayer.hasChip(0)) {
				Global.sprites["menu_chip"].drawToHUD(0, 192f, defOptionPos[3].y);
		}

		/*
		string specialText = "";
		if (mainPlayer.canUpgradeUltimateX() && mainPlayer.isX && !mainPlayer.isDisguisedAxl)
		{
			specialText = "[D]: Ultimate Armor (10 scrap)";
		}
		else if (mainPlayer.canUpgradeGoldenX() && mainPlayer.isX && !mainPlayer.isDisguisedAxl)
		{
			specialText = "[D]: Gold Armor (5 scrap)";
		}
		if (!string.IsNullOrEmpty(specialText))
		{
			float yPos = Global.halfScreenH + 25;
			DrawWrappers.DrawRect(5f, yPos, 293f, yPos + 30f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
			Helpers.drawTextStd(TCat.Option, Helpers.controlText(specialText).ToUpperInvariant(), Global.halfScreenW, yPos + 11f, Alignment.Center, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected: true);
		}
		*/
		Helpers.drawTextStd(Helpers.menuControlText("Left/Right: Change Armor Set"), Global.halfScreenW, 208f, Alignment.Center, outline: true, 16u);
		Helpers.drawTextStd(Helpers.menuControlText("[X]: Upgrade, [C]: Unupgrade, [Z]: Back"), Global.halfScreenW, 214f, Alignment.Center, outline: true, 16u);
	}

	private void drawArmorHeaderText(string text, int option, int lineLength, bool equipped, bool selected, Color? headColor = null) {
		Color color = Color.White;
		if (equipped) {
			color = new Color(128, 128, 128);
		}
		string lineMessage = " ";
		for (int i = 0; i < lineLength; i++) {
			lineMessage += "-";
		}

		Helpers.drawTextStd(TCat.Option, text,
			defOptionPos[option].x, defOptionPos[option].y,
			Alignment.Left, outline: true,
			24u, color,
			null, Text.Styles.Regular, null,
			1f, 2f, VAlignment.Top,
			selected
		);

		string StatusMsg = option switch {
			0 => getHeadArmorMessage(),
			1 => getBodyArmorMessage(),
			2 => getArmArmorMessage(),
			3 => getBootsArmorMessage(),
			_ => "(Error)"
		};
		Helpers.drawTextStd(StatusMsg,
			defOptionPos[option].x + 57f, defOptionPos[option].y,
			Alignment.Left, outline: true,
			24u, headColor ?? color
		);
		Helpers.drawTextStd(lineMessage,
			defOptionPos[option].x + 114f, defOptionPos[option].y,
			Alignment.Left, outline: true,
			24u, color
		);
	}

	private void drawArmorDescription(string[] textList, int option, ArmorP armor) {
		// Get current armor status.
		bool equipped = Player.getArmorNum(mainPlayer.armorFlag, (int)armor) == xGame;
		float offset = 11;
		// For level 2 upgrades.
		if(xGame == 14 && equipped && mainPlayer.character != null) {
			equipped = drawOverclockDescription(option, armor);
			textList = XMenuStr.overclockText[option];
			offset += 8; 
		} else if (xGame == 3 && mainPlayer.hasAllX3Armor()) {
			equipped = drawChipDescription(option, armor);
			textList = XMenuStr.chipText[option];
			offset += 8;
		}

		// For the normal text.
		Color color = Color.White;
		if (equipped) {
			color = new Color(128, 128, 128);
		}
		foreach (string text in textList) {
			Helpers.drawTextStd(text,
				defOptionPos[option].x + 5f, defOptionPos[option].y + offset,
				Alignment.Left, outline: true,
				18u, color
			);
			offset += 8;
		}
	}

	private bool drawChipDescription(int option, ArmorP armor) {
		Color color = Color.White;
		bool hasChip = Player.getArmorNum(mainPlayer.armorFlag, (int)armor, true) == 15;
		if (hasChip) color = new Color(128, 128, 128);
		
		string priceTag = "";
		if (mainPlayer.character != null) {
			if (hasChip) priceTag = " (Overclocked)";
			else priceTag = " (" + overclockPrice() + " scrap)";
		}
		Helpers.drawTextStd(TCat.Option, "ENHANCEMENT CHIP" + priceTag,
			defOptionPos[option].x + 5f, defOptionPos[option].y + 11f,
			Alignment.Left, outline: true,
			18u, color,
			null, Text.Styles.Regular, null,
			1f, 2f, VAlignment.Top,
			selectArrowPosY == option
		);
		return hasChip;
	}

	private bool drawOverclockDescription(int option, ArmorP armor) {
		float offset = 11f;
		Color color = Color.White;
		bool hasOverclock = mainPlayer.character.hasOverclock(armor);
		if (hasOverclock) color = new Color(128, 128, 128);

		string priceTag = "";
		if (mainPlayer.character != null) {
			if (hasOverclock) priceTag = " (Overclocked)";
			else if (mainPlayer.character.overclockTime[(int)armor] > 0)
				priceTag = " (Cooldown: " + mainPlayer.character.overclockTime[(int)armor].ToString("00.0") + "s)";
			else priceTag = " (" + overclockPrice() + " scrap)";
		}
		Helpers.drawTextStd(TCat.Option, "Overclock" + priceTag,
			defOptionPos[option].x + 5f, defOptionPos[option].y + offset,
			Alignment.Left, outline: true,
			18u, color,
			null, Text.Styles.Regular, null,
			1f, 2f, VAlignment.Top,
			selectArrowPosY == option
		);
		return hasOverclock;
	}

	public string getHeadArmorMessage()
	{
		if (mainPlayer.isHeadArmorPurchased(xGame))
		{
			if (mainPlayer.helmetArmorNum != xGame)
			{
				return " (Bought)";
			}
			return " (Active)";
		}
		return $" ({helmetPrice()} scrap)";
	}

	public string getBodyArmorMessage()
	{
		if (mainPlayer.isBodyArmorPurchased(xGame))
		{
			if (mainPlayer.bodyArmorNum != xGame)
			{
				return " (Bought)";
			}
			return " (Active)";
		}
		return $" ({armorPrice()} scrap)";
	}

	public string getArmArmorMessage()
	{
		if (mainPlayer.isArmArmorPurchased(xGame))
		{
			if (mainPlayer.armArmorNum != xGame)
			{
				return " (Bought)";
			}
			return " (Active)";
		}
		return $" ({armsPrice()} scrap)";
	}

	public string getBootsArmorMessage()
	{
		if (mainPlayer.isBootsArmorPurchased(xGame))
		{
			if (mainPlayer.bootsArmorNum != xGame)
			{
				return " (Bought)";
			}
			return " (Active)";
		}
		return $" ({bootsPrice()} scrap)";
	}
}
