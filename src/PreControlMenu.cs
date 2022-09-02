using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class PreControlMenu : IMainMenu
{
	public int selArrowPosY;

	public Point optionPos1 = new Point(40f, 70f);

	public Point optionPos2 = new Point(40f, 90f);

	public Point optionPos3 = new Point(40f, 110f);

	public Point optionPos5 = new Point(50f, 170f);

	public IMainMenu prevMenu;

	public string message;

	public Action yesAction;

	public bool inGame;

	public bool isAxl;

	public List<int> cursorToCharNum;

	public PreControlMenu(IMainMenu prevMenu, bool inGame)
	{
		this.prevMenu = prevMenu;
		this.inGame = inGame;
		cursorToCharNum = new List<int> { -1, -1 };
	}

	public void update()
	{
		if (Global.input.isPressedMenu("menuleft"))
		{
			cursorToCharNum[selArrowPosY]--;
			if (cursorToCharNum[selArrowPosY] < -1)
			{
				cursorToCharNum[selArrowPosY] = -1;
			}
		}
		else if (Global.input.isPressedMenu("menuright"))
		{
			cursorToCharNum[selArrowPosY]++;
			if (cursorToCharNum[selArrowPosY] > 5)
			{
				cursorToCharNum[selArrowPosY] = 5;
			}
		}
		if (Global.input.isPressedMenu("menuup"))
		{
			selArrowPosY--;
			if (selArrowPosY < 0)
			{
				selArrowPosY = 0;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selArrowPosY++;
			if (selArrowPosY > 1)
			{
				selArrowPosY = 1;
			}
		}
		else if (Global.input.isPressedMenu("menuselectprimary"))
		{
			getCharNumAndAimMode(cursorToCharNum[selArrowPosY], out var charNum, out var aimMode);
			if (selArrowPosY == 0)
			{
				Menu.change(new ControlMenu(this, inGame, isController: false, charNum, aimMode));
			}
			else if (selArrowPosY == 1 && Control.isJoystick())
			{
				Menu.change(new ControlMenu(this, inGame, isController: true, charNum, aimMode));
			}
		}
		else if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
	}

	private void getCharNumAndAimMode(int rawCharNum, out int charNum, out int aimMode)
	{
		charNum = rawCharNum;
		aimMode = 0;
		if (rawCharNum == 4)
		{
			charNum = 3;
			aimMode = 2;
		}
		if (rawCharNum == 5)
		{
			charNum = 4;
		}
	}

	public void render()
	{
		if (!inGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
			Global.sprites["cursor"].drawToHUD(0, optionPos1.x - 10f, 73 + selArrowPosY * 20);
		}
		else
		{
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(32, 32, 32, 224), 0f, 1000200L, isWorldPos: false);
			Global.sprites["cursor"].drawToHUD(0, optionPos1.x - 10f, 73 + selArrowPosY * 20);
		}
		Helpers.drawTextStd("Select input to configure", 149f, 20f, Alignment.Center, outline: true, 30u);
		Helpers.drawTextStd("Keyboard " + getCharStr(0), optionPos1.x, optionPos1.y, Alignment.Left, outline: true, 20u);
		if (Control.isJoystick())
		{
			Helpers.drawTextStd("Controller " + getCharStr(1), optionPos2.x, optionPos2.y, Alignment.Left, outline: true, 20u);
		}
		else
		{
			Helpers.drawTextStd("(Controller Not detected)", optionPos2.x, optionPos2.y, Alignment.Left, outline: true, 24u, Helpers.Gray);
		}
		Helpers.drawTextStd(Helpers.controlText("Use LEFT/RIGHT to switch character to configure controls for."), Global.halfScreenW, 130f, Alignment.Center, outline: true, 16u);
		Helpers.drawTextStd(Helpers.controlText("If a binding does not exist on a char-specific control config,"), Global.halfScreenW, 140f, Alignment.Center, outline: true, 16u);
		Helpers.drawTextStd(Helpers.controlText("it will fall back to the ALL config, if applicable."), Global.halfScreenW, 150f, Alignment.Center, outline: true, 16u);
		Helpers.drawTextStd(Helpers.controlText("[[X]: Choose, [Z]: Back]"), Global.halfScreenW, optionPos5.y + 20f, Alignment.Center, outline: true, 24u);
	}

	public string getCharStr(int yPos)
	{
		return cursorToCharNum[yPos] switch
		{
			-1 => "(ALL)", 
			0 => "(X)", 
			1 => "(ZERO)", 
			2 => "(VILE)", 
			3 => "(AXL, DIRECTIONAL)", 
			4 => "(AXL, CURSOR)", 
			5 => "(SIGMA)", 
			_ => "(ERROR)", 
		};
	}
}
