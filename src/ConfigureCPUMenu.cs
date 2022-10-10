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
			}, delegate(Point pos, int index)
			{
				Helpers.drawTextStd(TCat.Title, "CPU" + (iCopy + 1), pos.x - 40f, pos.y, Alignment.Left, outline: true, 24u, Color.White);
				string textStr2 = "Character: " + charSelections[cpuData.uiSelectedCharIndex].name;
				float x2 = pos.x;
				float y2 = pos.y;
				Color? color2 = Color.White;
				bool selected2 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr2, x2, y2, Alignment.Left, outline: true, 24u, color2, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected2);
			}));
			if (!isTeamMode)
			{
				continue;
			}
			menuOptions.Add(new MenuOption(60, currentY += 10, delegate
			{
				Helpers.menuLeftRightInc(ref cpuData.alliance, -1, 1);
			}, delegate(Point pos, int index)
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
				string textStr = "Team: " + text;
				float x = pos.x;
				float y = pos.y;
				Color? color = Color.White;
				bool selected = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr, x, y, Alignment.Left, outline: true, 24u, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			}));
		}
	}

	public void update()
	{
		Helpers.menuUpDown(ref selectArrowPosY, 0, menuOptions.Count - 1);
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
			DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
			//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
		}
		Helpers.drawTextStd(TCat.Title, "Configure CPU players", Global.halfScreenW, 7f, Alignment.Center, outline: true, 48u);
		DrawWrappers.DrawTextureHUD(Global.textures["cursor"], menuOptions[0].pos.x - 10f, menuOptions[selectArrowPosY].pos.y - 1f);
		int i = 0;
		foreach (MenuOption menuOption in menuOptions)
		{
			menuOption.render(menuOption.pos, i);
			i++;
		}
		Helpers.drawTextStd(TCat.BotHelp, "Left/Right: Change, [Z]: Back", 149f, 210f, Alignment.Center, outline: true, 24u);
	}
}
