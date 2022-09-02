using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class SelectCharacterMenu : IMainMenu
{
	public IMainMenu prevMenu;

	public List<MenuOption> menuOptions = new List<MenuOption>();

	public int selectArrowPosY;

	public const int startX = 30;

	public int startY = 50;

	public const int lineH = 10;

	public const uint fontSize = 24u;

	public bool is1v1;

	public bool isOffline;

	public bool isInGame;

	public bool isInGameEndSelect;

	public bool isTeamMode;

	public bool isHost;

	public Action<SelectCharacterMenu> completeAction;

	public PlayerCharData playerData;

	public ExtraCpuCharData extra1v1CpuCharData;

	public List<CharSelection> charSelections;

	public SelectCharacterMenu(PlayerCharData playerData)
	{
		this.playerData = playerData;
	}

	public SelectCharacterMenu(int charNum)
	{
		playerData = new PlayerCharData(charNum);
	}

	public SelectCharacterMenu(IMainMenu prevMenu, bool is1v1, bool isOffline, bool isInGame, bool isInGameEndSelect, bool isTeamMode, bool isHost, Action<SelectCharacterMenu> completeAction)
	{
		this.prevMenu = prevMenu;
		this.is1v1 = is1v1;
		this.isOffline = isOffline;
		this.isInGame = isInGame;
		this.isInGameEndSelect = isInGameEndSelect;
		this.completeAction = completeAction;
		this.isTeamMode = isTeamMode;
		this.isHost = isHost;
		playerData = new PlayerCharData();
		charSelections = (is1v1 ? CharSelection.selections1v1 : CharSelection.selections);
		playerData.charNum = (isInGame ? Global.level.mainPlayer.newCharNum : Options.main.preferredCharacter);
		if (is1v1)
		{
			playerData.uiSelectedCharIndex = charSelections.FindIndex((CharSelection c) => c.mappedCharNum == playerData.charNum && c.mappedCharArmor == playerData.armorSet);
		}
		else
		{
			playerData.uiSelectedCharIndex = charSelections.FindIndex((CharSelection c) => c.mappedCharNum == playerData.charNum);
		}
		int currentY = startY;
		menuOptions.Add(new MenuOption(30, currentY, delegate
		{
			Helpers.menuLeftRightInc(ref playerData.uiSelectedCharIndex, 0, charSelections.Count - 1);
			playerData.charNum = charSelections[playerData.uiSelectedCharIndex].mappedCharNum;
			playerData.armorSet = charSelections[playerData.uiSelectedCharIndex].mappedCharArmor;
		}, delegate(Point pos)
		{
			Helpers.drawTextStd("Character: " + charSelections[playerData.uiSelectedCharIndex].name, pos.x, pos.y, Alignment.Left, outline: true, 24u);
		}));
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
		if (Global.input.isPressedMenu("menuselectprimary") || (Global.quickStartOnline && !isInGame))
		{
			if (!isInGame && Global.quickStartOnline)
			{
				playerData.charNum = Global.quickStartOnlineClientCharNum;
			}
			if (isInGame && !isInGameEndSelect && Global.level.mainPlayer.newCharNum != playerData.charNum)
			{
				Global.level.mainPlayer.newCharNum = playerData.charNum;
				Global.serverClient?.rpc(RPC.switchCharacter, (byte)Global.level.mainPlayer.id, (byte)playerData.charNum);
				Global.level.mainPlayer.forceKill();
			}
			completeAction(this);
			return;
		}
		menuOptions[selectArrowPosY].update();
		if (!isInGameEndSelect)
		{
			if (!isInGame)
			{
				if (Global.input.isPressedMenu("menuback"))
				{
					Global.serverClient = null;
					Menu.change(prevMenu);
				}
			}
			else if (Global.input.isPressedMenu("menuback"))
			{
				Menu.change(prevMenu);
			}
		}
		else
		{
			if (!Global.input.isPressedMenu("menuenter"))
			{
				return;
			}
			if (Global.isHost)
			{
				Menu.change(prevMenu);
				return;
			}
			Menu.change(new ConfirmLeaveMenu(this, "Are you sure you want to leave?", delegate
			{
				Global.leaveMatchSignal = new LeaveMatchSignal(LeaveMatchScenario.MatchOver, null, null, null);
			}));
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
		DrawWrappers.DrawTextureHUD(Global.textures["cursor"], 20f, menuOptions[selectArrowPosY].pos.y - 1f);
		if (!isInGame)
		{
			Helpers.drawTextStd("Select Character", Global.halfScreenW, 15f, Alignment.Center, outline: true, 32u);
		}
		else
		{
			string endText = (Global.level.gameMode.isOver ? " For Next Match" : "");
			Helpers.drawTextStd("Select Character" + endText, Global.halfScreenW, 15f, Alignment.Center, outline: true, 24u);
		}
		float charPosX1 = 208.59999f;
		float charPosY1 = 73.920006f;
		Global.sprites["playerbox"].drawToHUD(0, charPosX1, charPosY1);
		string sprite = charSelections[playerData.uiSelectedCharIndex].sprite;
		int frameIndex = charSelections[playerData.uiSelectedCharIndex].frameIndex;
		float yOff = (sprite.EndsWith("_idle") ? (Global.sprites[sprite].frames[0].rect.h() * 0.5f) : 0f);
		Global.sprites[sprite].drawToHUD(frameIndex, charPosX1, charPosY1 + yOff);
		string[] description = new string[0];
		if (playerData.charNum == 0)
		{
			description = new string[3] { "All-around ranged shooter.", "Can equip a wide variety", "of weapons and armor." };
		}
		if (playerData.charNum == 1)
		{
			description = new string[2] { "Powerful melee warrior", "with high damage combos." };
		}
		if (playerData.charNum == 2)
		{
			description = new string[3] { "An unpredictable threat", "that can call down Ride Armors", "for maximum destruction." };
		}
		if (playerData.charNum == 3)
		{
			description = new string[3] { "A precise and deadly", "ranged assassin with aiming", "and rapid fire capabilities." };
		}
		if (playerData.charNum == 4)
		{
			description = new string[3] { "A fearsome military commander", "that can summon Mavericks", "on the battlefield." };
		}
		for (int i = 0; i < description.Length; i++)
		{
			Helpers.drawTextStd(description[i], 30f, startY + 15 + 8 * (i + 1), Alignment.Left, outline: true, 18u, null, null, Text.Styles.Italic);
		}
		foreach (MenuOption menuOption in menuOptions)
		{
			menuOption.render(menuOption.pos);
		}
		Helpers.drawTextStd(Helpers.controlText("[Left/Right: Change character]"), 149f, 200f, Alignment.Center, outline: true, 24u);
		if (!isInGame)
		{
			Helpers.drawTextStd(Helpers.controlText("[[X]: Continue, [Z]: Back]"), 149f, 210f, Alignment.Center, outline: true, 24u);
		}
		else if (!Global.isHost)
		{
			Helpers.drawTextStd(Helpers.controlText("[[ESC]: Quit]"), 149f, 210f, Alignment.Center, outline: true, 24u);
		}
		else
		{
			Helpers.drawTextStd(Helpers.controlText("[[X]: Continue, [ESC]: Back]"), 149f, 210f, Alignment.Center, outline: true, 24u);
		}
	}
}
