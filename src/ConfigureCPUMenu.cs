using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class ConfigureCPUMenu : IMainMenu
{
	public IMainMenu prevMenu;

	public List<MenuOption> menuOptions = new List<MenuOption>();

	public int selectArrowPosY;

	public const int startX = 30;

	public int startY = 30;

	public const int lineH = 10;

	public const uint fontSize = 24u;

	public bool is1v1;

	public bool isOffline;

	public bool isInGame;

	public bool isInGameEndSelect;

	public bool isTeamMode;

	public bool isHost;

	public List<CharSelection> charSelections;

	public ConfigureCPUMenu(IMainMenu prevMenu, int cpuCount, bool is1v1, bool isOffline, bool isInGame, bool isInGameEndSelect, bool isTeamMode, bool isHost)
	{
		this.prevMenu = prevMenu;
		this.is1v1 = is1v1;
		this.isOffline = isOffline;
		this.isInGame = isInGame;
		this.isInGameEndSelect = isInGameEndSelect;
		this.isTeamMode = isTeamMode;
		this.isHost = isHost;
		int currentY = startY;
		if (cpuCount >= 9 && isTeamMode)
		{
			currentY -= 10;
		}
		SavedMatchSettings savedMatchSettings = (isOffline ? SavedMatchSettings.mainOffline : SavedMatchSettings.mainOnline);
		while (savedMatchSettings.extraCpuCharData.cpuDatas.Count < cpuCount)
		{
			savedMatchSettings.extraCpuCharData.cpuDatas.Add(new PlayerCharData());
		}
		while (savedMatchSettings.extraCpuCharData.cpuDatas.Count > cpuCount)
		{
			savedMatchSettings.extraCpuCharData.cpuDatas.Pop();
		}
		charSelections = (is1v1 ? CharSelection.selections1v1 : CharSelection.selections);
		charSelections = new List<CharSelection>(charSelections);
		charSelections.Insert(0, new CharSelection("Random", 0, 1, 0, "", 0));
		for (int i = 0; i < Math.Min(savedMatchSettings.extraCpuCharData.cpuDatas.Count, 9); i++)
		{
			PlayerCharData cpuData = savedMatchSettings.extraCpuCharData.cpuDatas[i];
			cpuData.uiSelectedCharIndex = Helpers.clamp(cpuData.uiSelectedCharIndex, 0, charSelections.Count - 1);
			int iCopy = i;
			menuOptions.Add(new MenuOption(60, currentY += 10, delegate
			{
				Helpers.menuLeftRightInc(ref cpuData.uiSelectedCharIndex, 0, charSelections.Count - 1);
				cpuData.charNum = charSelections[cpuData.uiSelectedCharIndex].mappedCharNum;
				cpuData.armorSet = charSelections[cpuData.uiSelectedCharIndex].mappedCharArmor;
				cpuData.isRandom = charSelections[cpuData.uiSelectedCharIndex].name == "Random";
			}, delegate(Point pos)
			{
				Helpers.drawTextStd("CPU" + (iCopy + 1), pos.x - 40f, pos.y, Alignment.Left, outline: true, 24u, Color.White);
				Helpers.drawTextStd("Character: " + charSelections[cpuData.uiSelectedCharIndex].name, pos.x, pos.y, Alignment.Left, outline: true, 24u, Color.White);
			}));
			if (!isTeamMode)
			{
				continue;
			}
			menuOptions.Add(new MenuOption(60, currentY += 10, delegate
			{
				Helpers.menuLeftRightInc(ref cpuData.alliance, -1, 1);
			}, delegate(Point pos)
			{
				string text = "auto";
				if (cpuData.alliance == 0)
				{
					text = "blue";
				}
				if (cpuData.alliance == 1)
				{
					text = "red";
				}
				Helpers.drawTextStd("Team: " + text, pos.x, pos.y, Alignment.Left, outline: true, 24u, Color.White);
			}));
		}
	}

	public void update()
	{
		if (Global.input.isPressedMenu("menuup"))
		{
			selectArrowPosY--;
			if (selectArrowPosY < 0)
			{
				selectArrowPosY = 0;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selectArrowPosY++;
			if (selectArrowPosY > menuOptions.Count - 1)
			{
				selectArrowPosY = menuOptions.Count - 1;
			}
		}
		menuOptions[selectArrowPosY].update();
		if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
	}

	public void render()
	{
		if (!isInGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
		}
		else
		{
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(32, 32, 32, 224), 0f, 1000200L, isWorldPos: false);
		}
		Helpers.drawTextStd("Configure CPU players", Global.halfScreenW, 15f, Alignment.Center, outline: true, 48u);
		DrawWrappers.DrawTextureHUD(Global.textures["cursor"], menuOptions[0].pos.x - 10f, menuOptions[selectArrowPosY].pos.y - 1f);
		foreach (MenuOption menuOption in menuOptions)
		{
			menuOption.render(menuOption.pos);
		}
		Helpers.drawTextStd(Helpers.controlText("[Left/Right: Change, [Z]: Back]"), 149f, 210f, Alignment.Center, outline: true, 24u);
	}
}
