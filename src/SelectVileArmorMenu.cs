using SFML.Graphics;

namespace MMXOnline;

public class SelectVileArmorMenu : IMainMenu
{
	public int selectArrowPosY;

	public IMainMenu prevMenu;

	public Point optionPos1 = new Point(25f, 50f);

	public Point optionPos2 = new Point(25f, 90f);

	public Point optionPos3 = new Point(25f, 120f);

	public Point optionPos4 = new Point(25f, 180f);

	public SelectVileArmorMenu(IMainMenu prevMenu)
	{
		this.prevMenu = prevMenu;
	}

	private int frozenCastlePrice() {
		if (Global.level.isHyperDM()) {
			return 2;
		}
		return 3;
	}
	
	private int speedDevilPrice() {
		if (Global.level.isHyperDM()) {
			return 2;
		}
		return 3;
	}

	public void update()
	{
		Player mainPlayer = Global.level.mainPlayer;
		if (Global.input.isPressedMenu("menuleft"))
		{
			UpgradeMenu.onUpgradeMenu = true;
			Menu.change(new UpgradeMenu(prevMenu));
			return;
		}
		Helpers.menuUpDown(ref selectArrowPosY, 0, 1);
		if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (selectArrowPosY == 0)
			{
				if (!mainPlayer.frozenCastlePurchased)
				{
					if (mainPlayer.scrap >= 3)
					{
						mainPlayer.frozenCastlePurchased = true;
						Global.playSound("ching");
						mainPlayer.scrap -= 3;
					}
				}
				else if (!mainPlayer.frozenCastle && mainPlayer.getVileWeight() <= 26)
				{
					mainPlayer.frozenCastle = true;
					Global.playSound("ching");
				}
			}
			else
			{
				if (selectArrowPosY != 1)
				{
					return;
				}
				if (!mainPlayer.speedDevilPurchased)
				{
					if (mainPlayer.scrap >= 3)
					{
						mainPlayer.speedDevilPurchased = true;
						Global.playSound("ching");
						mainPlayer.scrap -= 3;
					}
				}
				else if (!mainPlayer.speedDevil && mainPlayer.getVileWeight() <= 26)
				{
					mainPlayer.speedDevil = true;
					Global.playSound("ching");
				}
			}
		}
		else if (Global.input.isPressedMenu("menuselectsecondary"))
		{
			if (selectArrowPosY == 0)
			{
				if (mainPlayer.frozenCastle)
				{
					mainPlayer.frozenCastle = false;
				}
			}
			else if (selectArrowPosY == 1 && mainPlayer.speedDevil)
			{
				mainPlayer.speedDevil = false;
			}
		}
		else if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
	}

	public void render()
	{
		Player mainPlayer = Global.level.mainPlayer;
		_ = Global.level.gameMode;
		DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
		//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
		Global.sprites["menu_viledefault"].drawToHUD(0, 230f, 115f);
		if (Global.frameCount % 60 < 30)
		{
			Helpers.drawTextStd(TCat.Option, "<", 14f, Global.halfScreenH, Alignment.Center, outline: true, 32u);
			Helpers.drawTextStd(TCat.Option, "  Items", 14f, Global.halfScreenH + 15, Alignment.Center, outline: true, 20u);
		} 
		if (mainPlayer.speedDevil)
		{
			Global.sprites["menu_vilespeeddevil"].drawToHUD(0, 230f, 115f);
		}
		if (mainPlayer.frozenCastle)
		{
			Global.sprites["menu_vilefrozencastle"].drawToHUD(0, 230f, 115f);
		}
		Global.sprites["cursor"].drawToHUD(0, optionPos1.x - 8f, optionPos1.y + 4f + (float)(selectArrowPosY * 40));
		Helpers.drawTextStd(TCat.Title, "Vile Armor", 149f, 8f, Alignment.Center, outline: true, 48u);
		Helpers.drawTextStd("Scrap: " + mainPlayer.scrap, 149f, 25f, Alignment.Center, outline: true, 24u);
		Helpers.drawTextStd("Weight: ", 112f, 35f, Alignment.Left, outline: true, 24u);
		Helpers.drawTextStd(mainPlayer.getVileWeight() + "/" + 32, 157f, 35f, Alignment.Left, outline: true, 24u);
		float x = optionPos1.x;
		float y = optionPos1.y;
		Color? color = (mainPlayer.frozenCastle ? Helpers.Gray : Color.White);
		bool selected = selectArrowPosY == 0;
		Helpers.drawTextStd(TCat.Option, "Frozen Castle", x, y, Alignment.Left, outline: true, 24u, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		if (!mainPlayer.frozenCastlePurchased)
		{
			Helpers.drawTextStd($" ({3} scrap)", optionPos1.x + 80f, optionPos1.y, Alignment.Left, outline: true, 24u, (mainPlayer.scrap < 3) ? Color.Red : Color.Green);
		}
		else
		{
			Helpers.drawTextStd($" ({6} weight)", optionPos1.x + 80f, optionPos1.y, Alignment.Left, outline: true, 24u, mainPlayer.frozenCastle ? Helpers.Gray : ((mainPlayer.getVileWeight() > 26) ? Color.Red : Color.White));
		}
		Helpers.drawTextStd("By utilizing a thin layer of ice,", optionPos1.x + 5f, optionPos1.y + 11f, Alignment.Left, outline: true, 18u, mainPlayer.frozenCastle ? Helpers.Gray : Color.White);
		Helpers.drawTextStd("this armor reduces damage by 1/8.", optionPos1.x + 5f, optionPos1.y + 18f, Alignment.Left, outline: true, 18u, mainPlayer.frozenCastle ? Helpers.Gray : Color.White);
		float x2 = optionPos2.x;
		float y2 = optionPos2.y;
		Color? color2 = (mainPlayer.speedDevil ? Helpers.Gray : Color.White);
		selected = selectArrowPosY == 1;
		Helpers.drawTextStd(TCat.Option, "Speed Devil", x2, y2, Alignment.Left, outline: true, 24u, color2, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		if (!mainPlayer.speedDevilPurchased)
		{
			Helpers.drawTextStd($" ({3} scrap)", optionPos2.x + 80f, optionPos2.y, Alignment.Left, outline: true, 24u, (mainPlayer.scrap < 3) ? Color.Red : Color.Green);
		}
		else
		{
			Helpers.drawTextStd($" ({6} weight)", optionPos2.x + 80f, optionPos2.y, Alignment.Left, outline: true, 24u, mainPlayer.speedDevil ? Helpers.Gray : ((mainPlayer.getVileWeight() > 26) ? Color.Red : Color.White));
		}
		Helpers.drawTextStd("A layer of atmospheric pressure", optionPos2.x + 5f, optionPos2.y + 11f, Alignment.Left, outline: true, 18u, mainPlayer.speedDevil ? Helpers.Gray : Color.White);
		Helpers.drawTextStd("increases movement speed by 10%.", optionPos2.x + 5f, optionPos2.y + 18f, Alignment.Left, outline: true, 18u, mainPlayer.speedDevil ? Helpers.Gray : Color.White);
		Helpers.drawTextStd(TCat.BotHelp, "Left/Right: Change Armor", Global.halfScreenW, 208f, Alignment.Center, outline: true, 16u);
		Helpers.drawTextStd(TCat.BotHelp, "[X]: Upgrade, [C]: Unupgrade, [Z]: Back", Global.halfScreenW, 214f, Alignment.Center, outline: true, 16u);
	}
}
