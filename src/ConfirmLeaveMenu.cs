using System;
using SFML.Graphics;

namespace MMXOnline;

public class ConfirmLeaveMenu : IMainMenu
{
	public int selectY;

	public Point optionPos1 = new Point(80f, 70f);

	public Point optionPos2 = new Point(80f, 90f);

	public Point optionPos5 = new Point(50f, 170f);

	public IMainMenu prevMenu;

	public string message;

	public Action yesAction;

	public uint fontSize;
	
	public bool inGame;

	public bool inGame;

	public ConfirmLeaveMenu(
		IMainMenu prevMenu, string message, Action yesAction,
		bool inGame, uint fontSize = 30u
	) {
		this.prevMenu = prevMenu;
		this.message = message;
		this.yesAction = yesAction;
		this.fontSize = fontSize;
		this.inGame = inGame;
	}

	public void update()
	{
		Helpers.menuUpDown(ref selectY, 0, 1);
		if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (selectY == 0)
			{
				Menu.change(prevMenu);
			}
			else if (selectY == 1)
			{
				yesAction();
			}
		}
		else if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
	}

	public void render()
	{
		if (!inGame) {
			DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
		} else {
			DrawWrappers.DrawRect(
				5f, 5f, 293f, 219f,
				filled: true, Helpers.MenuBgColor,
				0f, 1000200L, isWorldPos: false
			);
		}
		if (message.Contains("\n"))
		{
			string[] array = message.Split('\n');
			int i = 0;
			string[] array2 = array;
			foreach (string line in array2)
			{
				Helpers.drawTextStd(TCat.Title, line, 149f, 20 + i * 10, Alignment.Center, outline: true, 30u);
				i++;
			}
		}
		else
		{
			Helpers.drawTextStd(TCat.Title, message, 149f, 20f, Alignment.Center, outline: true, fontSize);
		}
		Global.sprites["cursor"].drawToHUD(0, 70f, 76 + selectY * 20);
		float x = optionPos1.x;
		float y = optionPos1.y;
		bool selected = selectY == 0;
		Helpers.drawTextStd(TCat.Option, "No", x, y, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float x2 = optionPos2.x;
		float y2 = optionPos2.y;
		selected = selectY == 1;
		Helpers.drawTextStd(TCat.Option, "Yes", x2, y2, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		Helpers.drawTextStd(TCat.BotHelp, "[X]: Choose, [Z]: Back", Global.halfScreenW, optionPos5.y + 20f, Alignment.Center, outline: true, 24u);
	}
}
