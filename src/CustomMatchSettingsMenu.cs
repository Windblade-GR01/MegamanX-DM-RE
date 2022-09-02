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
		}, delegate(Point pos)
		{
			Helpers.drawTextStd("Hyper mode match (1v1): " + Helpers.boolYesNo(savedMatchSettings.customMatchSettings.hyperModeMatch), pos.x, pos.y, Alignment.Left, outline: true, 24u);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.startScrap, 0, 9999, wrap: true);
		}, delegate(Point pos)
		{
			Helpers.drawTextStd("Start scrap: " + savedMatchSettings.customMatchSettings.startScrap, pos.x, pos.y, Alignment.Left, outline: true, 24u);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.startHeartTanks, 0, 8, wrap: true);
		}, delegate(Point pos)
		{
			Helpers.drawTextStd("Start heart tanks: " + savedMatchSettings.customMatchSettings.startHeartTanks, pos.x, pos.y, Alignment.Left, outline: true, 24u);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.startSubTanks, 0, 4, wrap: true);
		}, delegate(Point pos)
		{
			Helpers.drawTextStd("Start subtanks: " + savedMatchSettings.customMatchSettings.startSubTanks, pos.x, pos.y, Alignment.Left, outline: true, 24u);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.healthModifier, 1, 4);
		}, delegate(Point pos)
		{
			Helpers.drawTextStd("Health modifier: " + savedMatchSettings.customMatchSettings.healthModifier * 100 + "%", pos.x, pos.y, Alignment.Left, outline: true, 24u);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.redHealthModifier, 1, 4);
		}, delegate(Point pos)
		{
			Helpers.drawTextStd("Red health modifier: " + savedMatchSettings.customMatchSettings.redHealthModifier * 100 + "%", pos.x, pos.y, Alignment.Left, outline: true, 24u);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.damageModifier, 1, 4, wrap: true);
		}, delegate(Point pos)
		{
			Helpers.drawTextStd("Damage modifier: " + savedMatchSettings.customMatchSettings.damageModifier * 100 + "%", pos.x, pos.y, Alignment.Left, outline: true, 24u);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.redDamageModifier, 1, 4, wrap: true);
		}, delegate(Point pos)
		{
			Helpers.drawTextStd("Red damage modifier: " + savedMatchSettings.customMatchSettings.redDamageModifier * 100 + "%", pos.x, pos.y, Alignment.Left, outline: true, 24u);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.sameCharNum, -1, 4);
		}, delegate(Point pos)
		{
			Helpers.drawTextStd("Mono character: " + customMatchSettingsMenu.getSameCharString(savedMatchSettings.customMatchSettings.sameCharNum), pos.x, pos.y, Alignment.Left, outline: true, 24u);
		}));
		menuOptions.Add(new MenuOption(30, currentY += 10, delegate
		{
			Helpers.menuLeftRightInc(ref savedMatchSettings.customMatchSettings.redSameCharNum, -1, 4);
		}, delegate(Point pos)
		{
			Helpers.drawTextStd("Red mono character: " + customMatchSettingsMenu.getSameCharString(savedMatchSettings.customMatchSettings.redSameCharNum), pos.x, pos.y, Alignment.Left, outline: true, 24u);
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
		if (Global.input.isPressedMenu("menuup"))
		{
			selectArrowPosY--;
			if (selectArrowPosY < 0)
			{
				selectArrowPosY = menuOptions.Count - 1;
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selectArrowPosY++;
			if (selectArrowPosY > menuOptions.Count - 1)
			{
				selectArrowPosY = 0;
			}
		}
		else if (!Global.input.isPressedMenu("menuselectprimary") && Global.input.isPressedMenu("menuback"))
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
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(32, 32, 32, 224), 0f, 1000200L, isWorldPos: false);
			Global.sprites["cursor"].drawToHUD(0, menuOptions[selectArrowPosY].pos.x - 8f, menuOptions[selectArrowPosY].pos.y + 5f);
		}
		Helpers.drawTextStd("Custom Match Options", Global.halfScreenW, 15f, Alignment.Center, outline: true, 48u);
		foreach (MenuOption menuOption in menuOptions)
		{
			menuOption.render(menuOption.pos);
		}
		Helpers.drawTextStd(Helpers.controlText("[Left/Right: Change setting, [Z]: Back]"), 149f, 200f, Alignment.Center, outline: true, 24u);
	}
}
