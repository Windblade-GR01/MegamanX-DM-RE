using SFML.Graphics;

namespace MMXOnline;

public class UpgradeArmorMenu : IMainMenu
{
	public int selectArrowPosY;

	public IMainMenu prevMenu;

	public Point optionPos1 = new Point(25f, 40f);

	public Point optionPos2 = new Point(25f, 80f);

	public Point optionPos3 = new Point(25f, 120f);

	public Point optionPos4 = new Point(25f, 160f);

	public static int xGame = 1;

	public Level level => Global.level;

	public Player mainPlayer => Global.level.mainPlayer;

	public UpgradeArmorMenu(IMainMenu prevMenu)
	{
		this.prevMenu = prevMenu;
	}

	private static int armorPrice() {
		if (Global.level.isHyperDM())
			return 0;
		return 3;
	}

	private static int helmetPrice() {
		if (Global.level.isHyperDM())
			return 0;
		return 1;
	}

	private static int bootsPrice() {
		if (Global.level.isHyperDM())
			return 0;
		return 2;
	}

	private static int armsPrice() {
		if (Global.level.isHyperDM())
			return 0;
		return 4;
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
					else if (mainPlayer.hasAllX3Armor() && !mainPlayer.hasChip(2))
					{
						mainPlayer.setChipNum(2, remove: false);
						Global.playSound("ching");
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
					else if (mainPlayer.hasAllX3Armor() && !mainPlayer.hasChip(1))
					{
						mainPlayer.setChipNum(1, remove: false);
						Global.playSound("ching");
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
					else if (mainPlayer.hasAllX3Armor() && !mainPlayer.hasChip(3))
					{
						mainPlayer.setChipNum(3, remove: false);
						Global.playSound("ching");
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
				else if (mainPlayer.hasAllX3Armor() && !mainPlayer.hasChip(0))
				{
					mainPlayer.setChipNum(0, remove: false);
					Global.playSound("ching");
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

	public static void purchaseHelmetArmor(Player player, int type)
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

	public static void purchaseBodyArmor(Player player, int type)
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

	public static void purchaseArmArmor(Player player, int type)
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

	public static void purchaseBootsArmor(Player player, int type)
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
		DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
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
		if (Global.frameCount % 60 < 30)
		{
			if (xGame == 1)
			{
				Helpers.drawTextStd(TCat.Option, ">", 279f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
				Helpers.drawTextStd(TCat.Option, "X2", 279f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
				Helpers.drawTextStd(TCat.Option, "<", 12f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
				Helpers.drawTextStd(TCat.Option, "Items", 12f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
			}
			else if (xGame == 2)
			{
				Helpers.drawTextStd(TCat.Option, ">", 279f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
				Helpers.drawTextStd(TCat.Option, "X3", 279f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
				Helpers.drawTextStd(TCat.Option, "<", 12f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
				Helpers.drawTextStd(TCat.Option, "X1", 12f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
			}
			else if (xGame == 3)
			{
				Helpers.drawTextStd(TCat.Option, "<", 12f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
				Helpers.drawTextStd(TCat.Option, "X2", 12f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
				Helpers.drawTextStd(TCat.Option, ">", 279f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
				Helpers.drawTextStd(TCat.Option, "XTR", 279f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
			}
			else if (xGame == 14)
			{
				Helpers.drawTextStd(TCat.Option, "<", 12f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
				Helpers.drawTextStd(TCat.Option, "X3", 12f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
				Helpers.drawTextStd(TCat.Option, ">", 279f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
				Helpers.drawTextStd(TCat.Option, "Items", 279f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
			}
		}
		Global.sprites["menu_xdefault"].drawToHUD(0, 220f, 120f);
		if (mainPlayer.hasUltimateArmor())
		{
			Global.sprites["menu_xultimate"].drawToHUD(0, 220f, 120f);
		}
		else if (mainPlayer.hasGoldenArmor())
		{
			Global.sprites["menu_xgolden"].drawToHUD(0, 220f, 120f);
		}
		else
		{
			if (mainPlayer.helmetArmorNum == 1)
			{
				Global.sprites["menu_xhelmet"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.bodyArmorNum == 1)
			{
				Global.sprites["menu_xbody"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.armArmorNum == 1)
			{
				Global.sprites["menu_xarm"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.bootsArmorNum == 1)
			{
				Global.sprites["menu_xboots"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.helmetArmorNum == 2)
			{
				Global.sprites["menu_xhelmet2"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.bodyArmorNum == 2)
			{
				Global.sprites["menu_xbody2"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.armArmorNum == 2)
			{
				Global.sprites["menu_xarm2"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.bootsArmorNum == 2)
			{
				Global.sprites["menu_xboots2"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.helmetArmorNum == 3)
			{
				Global.sprites["menu_xhelmet3"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.bodyArmorNum == 3)
			{
				Global.sprites["menu_xbody3"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.armArmorNum == 3)
			{
				Global.sprites["menu_xarm3"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.bootsArmorNum == 3)
			{
				Global.sprites["menu_xboots3"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.helmetArmorNum == 14)
			{
				Global.sprites["menu_xhelmet14"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.bodyArmorNum == 14)
			{
				Global.sprites["menu_xbody14"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.armArmorNum == 14)
			{
				Global.sprites["menu_xarm14"].drawToHUD(0, 220f, 120f);
			}
			if (mainPlayer.bootsArmorNum == 14)
			{
				Global.sprites["menu_xboots14"].drawToHUD(0, 220f, 120f);
			}
		}
		Point optionPos = default(Point);
		if (selectArrowPosY == 0)
		{
			optionPos = optionPos1;
		}
		if (selectArrowPosY == 1)
		{
			optionPos = optionPos2;
		}
		if (selectArrowPosY == 2)
		{
			optionPos = optionPos3;
		}
		if (selectArrowPosY == 3)
		{
			optionPos = optionPos4;
		}
		float yOff = ((xGame == 3 && mainPlayer.hasAllX3Armor()) ? 9 : (-1));
		Global.sprites["cursor"].drawToHUD(0, optionPos1.x - 8f, optionPos.y + 4f + yOff);
		Color grayColor = new Color(128, 128, 128);
		bool showChips = mainPlayer.hasAllX3Armor() && xGame == 3;
		Color headPartColor = ((mainPlayer.helmetArmorNum == xGame) ? grayColor : Color.White);
		Color headMessageColor = ((mainPlayer.helmetArmorNum == xGame) ? grayColor : ((!mainPlayer.isHeadArmorPurchased(xGame) && mainPlayer.scrap < helmetPrice()) ? Color.Red : ((!mainPlayer.isHeadArmorPurchased(xGame)) ? Color.Green : Color.White)));
		float x = optionPos1.x;
		float y = optionPos1.y;
		Color? color = headPartColor;
		bool selected = selectArrowPosY == 0 && !showChips;
		Helpers.drawTextStd(TCat.Option, "Head Parts", x, y, Alignment.Left, outline: true, 24u, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		Helpers.drawTextStd(getHeadArmorMessage(), optionPos1.x + 57f, optionPos1.y, Alignment.Left, outline: true, 24u, headMessageColor);
		Helpers.drawTextStd(" -----------", optionPos1.x + 114f, optionPos1.y, Alignment.Left, outline: true, 24u, headPartColor);
		if (xGame == 1)
		{
			Helpers.drawTextStd("Grants a headbutt attack on jump.", optionPos1.x + 5f, optionPos1.y + 11f, Alignment.Left, outline: true, 18u, headPartColor);
		}
		if (xGame == 2)
		{
			Helpers.drawTextStd("Scan and tag enemies with SPECIAL.", optionPos1.x + 5f, optionPos1.y + 11f, Alignment.Left, outline: true, 18u, headPartColor);
		}
		if (xGame == 3)
		{
			if (mainPlayer.hasAllX3Armor())
			{
				float x2 = optionPos1.x + 5f;
				float y2 = optionPos1.y + 11f;
				Color? color2 = (mainPlayer.hasChip(2) ? grayColor : Color.White);
				selected = selectArrowPosY == 0;
				Helpers.drawTextStd(TCat.Option, "ENHANCEMENT CHIP", x2, y2, Alignment.Left, outline: true, 18u, color2, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				Helpers.drawTextStd("Slowly regenerate health.", optionPos1.x + 5f, optionPos1.y + 19f, Alignment.Left, outline: true, 18u, mainPlayer.hasChip(2) ? grayColor : Color.White);
			}
			else
			{
				Helpers.drawTextStd("Gain a radar to detect enemies.", optionPos1.x + 5f, optionPos1.y + 11f, Alignment.Left, outline: true, 18u, (mainPlayer.helmetArmorNum == xGame) ? grayColor : Color.White);
			}
		}
		Color bodyPartColor = ((mainPlayer.bodyArmorNum == xGame) ? grayColor : Color.White);
		Color bodyMessageColor = ((mainPlayer.bodyArmorNum == xGame) ? grayColor : ((!mainPlayer.isBodyArmorPurchased(xGame) && mainPlayer.scrap < armorPrice()) ? Color.Red : ((!mainPlayer.isBodyArmorPurchased(xGame)) ? Color.Green : Color.White)));
		float x3 = optionPos2.x;
		float y3 = optionPos2.y;
		Color? color3 = bodyPartColor;
		selected = selectArrowPosY == 1 && !showChips;
		Helpers.drawTextStd(TCat.Option, "Body Parts", x3, y3, Alignment.Left, outline: true, 24u, color3, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		Helpers.drawTextStd(getBodyArmorMessage(), optionPos2.x + 57f, optionPos2.y, Alignment.Left, outline: true, 24u, bodyMessageColor);
		Helpers.drawTextStd(" -----------", optionPos2.x + 114f, optionPos2.y, Alignment.Left, outline: true, 24u, bodyPartColor);
		if (xGame == 1)
		{
			Helpers.drawTextStd($"Reduces damage and flinch received.", optionPos2.x + 5f, optionPos2.y + 11f, Alignment.Left, outline: true, 18u, bodyPartColor);
		}
		if (xGame == 2)
		{
			Helpers.drawTextStd("Grants the Giga Crush attack", optionPos2.x + 5f, optionPos2.y + 11f, Alignment.Left, outline: true, 18u, bodyPartColor);
			Helpers.drawTextStd("and reduces damage received.", optionPos2.x + 5f, optionPos2.y + 19f, Alignment.Left, outline: true, 18u, bodyPartColor);
		}
		if (xGame == 3)
		{
			if (mainPlayer.hasAllX3Armor())
			{
				float x4 = optionPos2.x + 5f;
				float y4 = optionPos2.y + 11f;
				Color? color4 = (mainPlayer.hasChip(1) ? grayColor : Color.White);
				selected = selectArrowPosY == 1;
				Helpers.drawTextStd(TCat.Option, "ENHANCEMENT CHIP", x4, y4, Alignment.Left, outline: true, 18u, color4, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				Helpers.drawTextStd("Improves barrier defense.", optionPos2.x + 5f, optionPos2.y + 19f, Alignment.Left, outline: true, 18u, mainPlayer.hasChip(1) ? grayColor : Color.White);
			}
			else
			{
				Helpers.drawTextStd("Gain a barrier on taking damage.", optionPos2.x + 5f, optionPos2.y + 11f, Alignment.Left, outline: true, 18u, (mainPlayer.bodyArmorNum == xGame) ? grayColor : Color.White);
			}
		}
		Color armPartColor = ((mainPlayer.armArmorNum == xGame) ? grayColor : Color.White);
		Color armMessageColor = ((mainPlayer.armArmorNum == xGame) ? grayColor : ((!mainPlayer.isArmArmorPurchased(xGame) && mainPlayer.scrap < armsPrice()) ? Color.Red : ((!mainPlayer.isArmArmorPurchased(xGame)) ? Color.Green : Color.White)));
		float x5 = optionPos3.x;
		float y5 = optionPos3.y;
		Color? color5 = armPartColor;
		selected = selectArrowPosY == 2 && !showChips;
		Helpers.drawTextStd(TCat.Option, "Arm Parts", x5, y5, Alignment.Left, outline: true, 24u, color5, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		Helpers.drawTextStd(getArmArmorMessage(), optionPos3.x + 57f, optionPos3.y, Alignment.Left, outline: true, 24u, armMessageColor);
		Helpers.drawTextStd(" -------", optionPos3.x + 114f, optionPos3.y, Alignment.Left, outline: true, 24u, armPartColor);
		if (xGame == 1)
		{
			Helpers.drawTextStd("Charge shots 50% faster.", optionPos3.x + 5f, optionPos3.y + 11f, Alignment.Left, outline: true, 18u, armPartColor);
		}
		if (xGame == 2)
		{
			Helpers.drawTextStd("Store an extra charge shot.", optionPos3.x + 5f, optionPos3.y + 11f, Alignment.Left, outline: true, 18u, armPartColor);
		}
		if (xGame == 3)
		{
			if (mainPlayer.hasAllX3Armor())
			{
				float x6 = optionPos3.x + 5f;
				float y6 = optionPos3.y + 11f;
				Color? color6 = (mainPlayer.hasChip(3) ? grayColor : Color.White);
				selected = selectArrowPosY == 2;
				Helpers.drawTextStd(TCat.Option, "ENHANCEMENT CHIP", x6, y6, Alignment.Left, outline: true, 18u, color6, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				Helpers.drawTextStd("Reduce ammo usage by half.", optionPos3.x + 5f, optionPos3.y + 19f, Alignment.Left, outline: true, 18u, mainPlayer.hasChip(3) ? grayColor : Color.White);
			}
			else
			{
				Helpers.drawTextStd("Grants the Hyper Charge", optionPos3.x + 5f, optionPos3.y + 11f, Alignment.Left, outline: true, 18u, (mainPlayer.armArmorNum == xGame) ? grayColor : Color.White);
				Helpers.drawTextStd("and Cross Shot abilities.", optionPos3.x + 5f, optionPos3.y + 19f, Alignment.Left, outline: true, 18u, (mainPlayer.armArmorNum == xGame) ? grayColor : Color.White);
			}
		}
		Color bootsPartColor = ((mainPlayer.bootsArmorNum == xGame) ? grayColor : Color.White);
		Color bootsMessageColor = ((mainPlayer.bootsArmorNum == xGame) ? grayColor : ((!mainPlayer.isBootsArmorPurchased(xGame) && mainPlayer.scrap < bootsPrice()) ? Color.Red : ((!mainPlayer.isBootsArmorPurchased(xGame)) ? Color.Green : Color.White)));
		float x7 = optionPos4.x;
		float y7 = optionPos4.y;
		Color? color7 = bootsPartColor;
		selected = selectArrowPosY == 3 && !showChips;
		Helpers.drawTextStd(TCat.Option, "Foot Parts", x7, y7, Alignment.Left, outline: true, 24u, color7, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		Helpers.drawTextStd(getBootsArmorMessage(), optionPos4.x + 57f, optionPos4.y, Alignment.Left, outline: true, 24u, bootsMessageColor);
		Helpers.drawTextStd(" --------", optionPos4.x + 114f, optionPos4.y, Alignment.Left, outline: true, 24u, bootsPartColor);
		if (xGame == 1)
		{
			Helpers.drawTextStd("Ground dash 15% faster.", optionPos4.x + 5f, optionPos4.y + 11f, Alignment.Left, outline: true, 18u, bootsPartColor);
		}
		if (xGame == 2)
		{
			Helpers.drawTextStd("Air dash 15% faster.", optionPos4.x + 5f, optionPos4.y + 11f, Alignment.Left, outline: true, 18u, bootsPartColor);
		}
		if (xGame == 3)
		{
			if (mainPlayer.hasAllX3Armor())
			{
				float x8 = optionPos4.x + 5f;
				float y8 = optionPos4.y + 11f;
				Color? color8 = (mainPlayer.hasChip(0) ? grayColor : Color.White);
				selected = selectArrowPosY == 3;
				Helpers.drawTextStd(TCat.Option, "ENHANCEMENT CHIP", x8, y8, Alignment.Left, outline: true, 18u, color8, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				Helpers.drawTextStd("Dash twice in the air.", optionPos4.x + 5f, optionPos4.y + 19f, Alignment.Left, outline: true, 18u, mainPlayer.hasChip(0) ? grayColor : Color.White);
			}
			else
			{
				Helpers.drawTextStd("Gain a midair upward dash.", optionPos4.x + 5f, optionPos4.y + 11f, Alignment.Left, outline: true, 18u, (mainPlayer.bootsArmorNum == xGame) ? grayColor : Color.White);
			}
		}
		if (mainPlayer.hasChip(2))
		{
			Global.sprites["menu_chip"].drawToHUD(0, 216f, optionPos1.y);
		}
		if (mainPlayer.hasChip(1))
		{
			Global.sprites["menu_chip"].drawToHUD(0, 216f, optionPos2.y);
		}
		if (mainPlayer.hasChip(3))
		{
			Global.sprites["menu_chip"].drawToHUD(0, 182f, optionPos3.y);
		}
		if (mainPlayer.hasChip(0))
		{
			Global.sprites["menu_chip"].drawToHUD(0, 192f, optionPos4.y);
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
