using System;
using SFML.Graphics;

namespace MMXOnline;

public class PreOptionsMenu : IMainMenu
{
	public int selectY;

	public Point optionPos1;

	public Point optionPos2;

	public Point optionPos3;

	public Point optionPos4;

	public Point optionPos5;

	public Point optionPos6;

	public Point optionPos7;

	public const int lineH = 15;

	public IMainMenu prevMenu;

	public string message;

	public Action yesAction;

	public bool inGame;

	public bool isAxl;

	public float startX = 100f;

	public PreOptionsMenu(IMainMenu prevMenu, bool inGame)
	{
		this.prevMenu = prevMenu;
		this.inGame = inGame;
		optionPos1 = new Point(40f, 70f);
		optionPos2 = new Point(40f, 85f);
		optionPos3 = new Point(40f, 100f);
		optionPos4 = new Point(40f, 115f);
		optionPos5 = new Point(40f, 130f);
		optionPos6 = new Point(40f, 145f);
		optionPos7 = new Point(40f, 160f);
	}

	public void update()
	{
		Helpers.menuUpDown(ref selectY, 0, 6);
		if (Global.input.isPressedMenu("menuselectprimary"))
		{
			int? charNum = null;
			bool isGraphics = selectY == 1;
			if (selectY == 2)
			{
				charNum = 0;
			}
			if (selectY == 3)
			{
				charNum = 1;
			}
			if (selectY == 4)
			{
				charNum = 2;
			}
			if (selectY == 5)
			{
				charNum = 3;
			}
			if (selectY == 6)
			{
				charNum = 4;
			}
			Menu.change(new OptionsMenu(this, inGame, charNum, isGraphics));
		}
		else if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
	}

	public void render()
	{
		if (!inGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
			Global.sprites["cursor"].drawToHUD(0, startX - 10f, 73 + selectY * 15);
		}
		else
		{
			DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
			//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
			Global.sprites["cursor"].drawToHUD(0, startX - 10f, 73 + selectY * 15);
		}
		Helpers.drawTextStd(TCat.Title, "SELECT SETTINGS TO CONFIGURE", 149f, 20f, Alignment.Center, outline: true, 32u);
		float x = startX;
		float y = optionPos1.y;
		bool selected = selectY == 0;
		Helpers.drawTextStd(TCat.Option, "GENERAL SETTINGS", x, y, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float x2 = startX;
		float y2 = optionPos2.y;
		selected = selectY == 1;
		Helpers.drawTextStd(TCat.Option, "GRAPHICS SETTINGS", x2, y2, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float x3 = startX;
		float y3 = optionPos3.y;
		selected = selectY == 2;
		Helpers.drawTextStd(TCat.Option, "X SETTINGS", x3, y3, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float x4 = startX;
		float y4 = optionPos4.y;
		selected = selectY == 3;
		Helpers.drawTextStd(TCat.Option, "ZERO SETTINGS", x4, y4, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float x5 = startX;
		float y5 = optionPos5.y;
		selected = selectY == 4;
		Helpers.drawTextStd(TCat.Option, "VILE SETTINGS", x5, y5, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float x6 = startX;
		float y6 = optionPos6.y;
		selected = selectY == 5;
		Helpers.drawTextStd(TCat.Option, "AXL SETTINGS", x6, y6, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float x7 = startX;
		float y7 = optionPos7.y;
		selected = selectY == 6;
		Helpers.drawTextStd(TCat.Option, "SIGMA SETTINGS", x7, y7, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		Helpers.drawTextStd(TCat.BotHelp, "[X]: Choose, [Z]: Back", Global.halfScreenW, 200f, Alignment.Center, outline: true, 24u);
	}
}
