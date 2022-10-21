using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class CustomMatchSettingsMenu : IMainMenu
{
	public int selectArrowPosY;

	public const int startX = 30;

	public int startY = 50;

	public const int lineH = 10;

	public const uint fontSize = 24u;

	public IMainMenu prevMenu;

	public bool inGame;

	public List<MenuOption> menuOptions = new List<MenuOption>();

	public CustomMatchSettingsMenu(IMainMenu prevMenu, bool inGame, bool isOffline)
	{
		CustomMatchSettingsMenu customMatchSettingsMenu = this;
		this.prevMenu = prevMenu;
		this.inGame = inGame;
		int currentY = startY;
		SavedMatchSettings savedMatchSettings = (isOffline ? SavedMatchSettings.mainOffline : SavedMatchSettings.mainOnline);
		menuOptions.Add(new MenuOption(30, currentY, delegate
		{
			Helpers.menuLeftRightBool(ref savedMatchSettings.customMatchSettings.hyperModeMatch);
		}, delegate(Point pos, int index)
		{
			string textStr10 = "Hyper mode match: " + Helpers.boolYesNo(savedMatchSettings.customMatchSettings.hyperModeMatch);
			float x10 = pos.x;
			float y10 = pos.y;
			bool selected10 = customMatchSettingsMenu.selectArrowPosY == 0;
			Helpers.drawTextStd(TCat.Option, textStr10, x10, y10, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected10);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.startScrap, 0, Global.maxScrap, wrap: true);
		}, delegate(Point pos, int index)
		{
			string textStr9 = "Start scrap: " + savedMatchSettings.customMatchSettings.startScrap;
			float x9 = pos.x;
			float y9 = pos.y;
			bool selected9 = customMatchSettingsMenu.selectArrowPosY == 1;
			Helpers.drawTextStd(TCat.Option, textStr9, x9, y9, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected9);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.startHeartTanks, 0, Player.maxHeartTanks, wrap: true);
		}, delegate(Point pos, int index)
		{
			string textStr8 = "Start heart tanks: " + savedMatchSettings.customMatchSettings.startHeartTanks;
			float x8 = pos.x;
			float y8 = pos.y;
			bool selected8 = customMatchSettingsMenu.selectArrowPosY == 2;
			Helpers.drawTextStd(TCat.Option, textStr8, x8, y8, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected8);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.startSubTanks, 0, 4, wrap: true);
		}, delegate(Point pos, int index)
		{
			string textStr7 = "Start subtanks: " + savedMatchSettings.customMatchSettings.startSubTanks;
			float x7 = pos.x;
			float y7 = pos.y;
			bool selected7 = customMatchSettingsMenu.selectArrowPosY == 3;
			Helpers.drawTextStd(TCat.Option, textStr7, x7, y7, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected7);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.healthModifier, 1, 4);
		}, delegate(Point pos, int index)
		{
			string textStr6 = "Health modifier: " + savedMatchSettings.customMatchSettings.healthModifier * 100 + "%";
			float x6 = pos.x;
			float y6 = pos.y;
			bool selected6 = customMatchSettingsMenu.selectArrowPosY == 4;
			Helpers.drawTextStd(TCat.Option, textStr6, x6, y6, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected6);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.redHealthModifier, 1, 4);
		}, delegate(Point pos, int index)
		{
			string textStr5 = "Red health modifier: " + savedMatchSettings.customMatchSettings.redHealthModifier * 100 + "%";
			float x5 = pos.x;
			float y5 = pos.y;
			bool selected5 = customMatchSettingsMenu.selectArrowPosY == 5;
			Helpers.drawTextStd(TCat.Option, textStr5, x5, y5, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected5);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.damageModifier, 1, 4, wrap: true);
		}, delegate(Point pos, int index)
		{
			string textStr4 = "Damage modifier: " + savedMatchSettings.customMatchSettings.damageModifier * 100 + "%";
			float x4 = pos.x;
			float y4 = pos.y;
			bool selected4 = customMatchSettingsMenu.selectArrowPosY == 6;
			Helpers.drawTextStd(TCat.Option, textStr4, x4, y4, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected4);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.redDamageModifier, 1, 4, wrap: true);
		}, delegate(Point pos, int index)
		{
			string textStr3 = "Red damage modifier: " + savedMatchSettings.customMatchSettings.redDamageModifier * 100 + "%";
			float x3 = pos.x;
			float y3 = pos.y;
			bool selected3 = customMatchSettingsMenu.selectArrowPosY == 7;
			Helpers.drawTextStd(TCat.Option, textStr3, x3, y3, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected3);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.sameCharNum, -1, 4);
		}, delegate(Point pos, int index)
		{
			string textStr2 = "Mono character: " + customMatchSettingsMenu.getSameCharString(savedMatchSettings.customMatchSettings.sameCharNum);
			float x2 = pos.x;
			float y2 = pos.y;
			bool selected2 = customMatchSettingsMenu.selectArrowPosY == 8;
			Helpers.drawTextStd(TCat.Option, textStr2, x2, y2, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected2);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.redSameCharNum, -1, 4);
		}, delegate(Point pos, int index)
		{
			string textStr = "Red mono character: " + customMatchSettingsMenu.getSameCharString(savedMatchSettings.customMatchSettings.redSameCharNum);
			float x = pos.x;
			float y = pos.y;
			bool selected = customMatchSettingsMenu.selectArrowPosY == 9;
			Helpers.drawTextStd(TCat.Option, textStr, x, y, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		}));
	}

	public string getSameCharString(int charNum)
	{
		if (charNum == -1)
		{
			return "No";
		}
		return Character.charDisplayNames[charNum];
	}

	public void update()
	{
		Helpers.menuUpDown(ref selectArrowPosY, 0, menuOptions.Count - 1);
		if (!Global.input.isPressedMenu("menuselectprimary") && Global.input.isPressedMenu("menuback"))
		{
			Menu.change(prevMenu);
		}
		menuOptions[selectArrowPosY].update();
	}

	public void render()
	{
		if (!inGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
			DrawWrappers.DrawTextureHUD(Global.textures["cursor"], menuOptions[selectArrowPosY].pos.x - 8f, menuOptions[selectArrowPosY].pos.y - 1f);
		}
		else
		{
			DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
			//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
			Global.sprites["cursor"].drawToHUD(0, menuOptions[selectArrowPosY].pos.x - 8f, menuOptions[selectArrowPosY].pos.y + 5f);
		}
		Helpers.drawTextStd(TCat.Title, "Custom Match Options", Global.halfScreenW, 15f, Alignment.Center, outline: true, 48u);
		int i = 0;
		foreach (MenuOption menuOption in menuOptions)
		{
			menuOption.render(menuOption.pos, i);
			i++;
		}
		Helpers.drawTextStd(TCat.BotHelp, "Left/Right: Change setting, [Z]: Back", 149f, 200f, Alignment.Center, outline: true, 24u);
	}
}
