using System;
using SFML.Graphics;

namespace MMXOnline;

public class PreOptionsMenu : IMainMenu
{
	public Point selectArrowPos = new Point(0f, 0f);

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
		if (Global.input.isPressedMenu("menuup"))
		{
			selectArrowPos.y -= 1f;
			if (selectArrowPos.y < 0f)
			{
				selectArrowPos.y = 6f;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selectArrowPos.y += 1f;
			if (selectArrowPos.y > 6f)
			{
				selectArrowPos.y = 0f;
			}
		}
		else if (Global.input.isPressedMenu("menuselectprimary"))
		{
			int? charNum = null;
			bool isGraphics = selectArrowPos.y == 1f;
			if (selectArrowPos.y == 2f)
			{
				charNum = 0;
			}
			if (selectArrowPos.y == 3f)
			{
				charNum = 1;
			}
			if (selectArrowPos.y == 4f)
			{
				charNum = 2;
			}
			if (selectArrowPos.y == 5f)
			{
				charNum = 3;
			}
			if (selectArrowPos.y == 6f)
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
			Global.sprites["cursor"].drawToHUD(0, optionPos1.x - 10f, 73f + selectArrowPos.y * 15f);
		}
		else
		{
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(32, 32, 32, 224), 0f, 1000200L, isWorldPos: false);
			Global.sprites["cursor"].drawToHUD(0, optionPos1.x - 10f, 73f + selectArrowPos.y * 15f);
		}
		Helpers.drawTextStd("Select settings to configure", 149f, 20f, Alignment.Center, outline: true, 30u);
		Helpers.drawTextStd("General Settings", optionPos1.x, optionPos1.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd("Graphics Settings", optionPos2.x, optionPos2.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd("X Settings", optionPos3.x, optionPos3.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd("Zero Settings", optionPos4.x, optionPos4.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd("Vile Settings", optionPos5.x, optionPos5.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd("Axl Settings", optionPos6.x, optionPos6.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd("Sigma Settings", optionPos7.x, optionPos7.y, Alignment.Left, outline: true, 20u);
		Helpers.drawTextStd(Helpers.controlText("[[X]: Choose, [Z]: Back]"), Global.halfScreenW, 200f, Alignment.Center, outline: true, 24u);
	}
}
