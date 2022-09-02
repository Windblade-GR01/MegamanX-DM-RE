using System;
using SFML.Graphics;

namespace MMXOnline;

public class ConfirmLeaveMenu : IMainMenu
{
	public Point selectArrowPos = new Point(0f, 0f);

	public Point optionPos1 = new Point(80f, 70f);

	public Point optionPos2 = new Point(80f, 90f);

	public Point optionPos5 = new Point(50f, 170f);

	public IMainMenu prevMenu;

	public string message;

	public Action yesAction;

	public uint fontSize;

	public ConfirmLeaveMenu(IMainMenu prevMenu, string message, Action yesAction, uint fontSize = 30u)
	{
		this.prevMenu = prevMenu;
		this.message = message;
		this.yesAction = yesAction;
		this.fontSize = fontSize;
	}

	public void update()
	{
		if (Global.input.isPressedMenu("menuup"))
		{
			selectArrowPos.y -= 1f;
			if (selectArrowPos.y < 0f)
			{
				selectArrowPos.y = 0f;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selectArrowPos.y += 1f;
			if (selectArrowPos.y > 1f)
			{
				selectArrowPos.y = 1f;
			}
		}
		else if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (selectArrowPos.y == 0f)
			{
				Menu.change(prevMenu);
			}
			else if (selectArrowPos.y == 1f)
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
		DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(32, 32, 32, 224), 0f, 1000200L, isWorldPos: false);
		if (message.Contains("\n"))
		{
			string[] array = message.Split('\n');
			int i = 0;
			string[] array2 = array;
			for (int j = 0; j < array2.Length; j++)
			{
				Helpers.drawTextStd(array2[j], 149f, 20 + i * 10, Alignment.Center, outline: true, 30u);
				i++;
			}
		}
		else
		{
			Helpers.drawTextStd(message, 149f, 20f, Alignment.Center, outline: true, fontSize);
		}
		Global.sprites["cursor"].drawToHUD(0, 70f + selectArrowPos.x, 76f + selectArrowPos.y * 20f);
		Helpers.drawTextStd("No", optionPos1.x, optionPos1.y);
		Helpers.drawTextStd("Yes", optionPos2.x, optionPos2.y);
		Helpers.drawTextStd(Helpers.controlText("[[X]: Choose, [Z]: Back]"), Global.halfScreenW, optionPos5.y + 20f, Alignment.Center, outline: true, 24u);
	}
}
