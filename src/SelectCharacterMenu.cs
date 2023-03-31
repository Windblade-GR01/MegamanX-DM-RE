using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class SelectCharacterMenu : IMainMenu
{
	public IMainMenu prevMenu;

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

	public Action completeAction;

	private static PlayerCharData _playerData;

	public List<CharSelection> charSelections;

	public static PlayerCharData playerData
	{
		get
		{
			if (_playerData == null)
			{
				_playerData = new PlayerCharData(Options.main.preferredCharacter);
			}
			return _playerData;
		}
		set
		{
			_playerData = value;
		}
	}

	public Player mainPlayer => Global.level.mainPlayer;

	public SelectCharacterMenu(PlayerCharData playerData)
	{
		SelectCharacterMenu.playerData = playerData;
	}

	public SelectCharacterMenu(int charNum)
	{
		playerData = new PlayerCharData(charNum);
	}

	public SelectCharacterMenu(IMainMenu prevMenu, bool is1v1, bool isOffline, bool isInGame, bool isInGameEndSelect, bool isTeamMode, bool isHost, Action completeAction)
	{
		this.prevMenu = prevMenu;
		this.is1v1 = is1v1;
		this.isOffline = isOffline;
		this.isInGame = isInGame;
		this.isInGameEndSelect = isInGameEndSelect;
		this.completeAction = completeAction;
		this.isTeamMode = isTeamMode;
		this.isHost = isHost;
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
	}

	public void update()
	{
		if (Global.input.isPressedMenu("menuselectprimary") || (Global.quickStartOnline && !isInGame))
		{
			if (!isInGame && Global.quickStartOnline)
			{
				playerData.charNum = Global.quickStartOnlineClientCharNum;
			}
			if (isInGame && !isInGameEndSelect)
			{
				if (!Options.main.killOnCharChange && !Global.level.mainPlayer.isDead)
				{
					Global.level.gameMode.setHUDErrorMessage(mainPlayer, "Change will apply on next death", playSound: false);
					mainPlayer.delayedNewCharNum = playerData.charNum;
				}
				else if (mainPlayer.newCharNum != playerData.charNum)
				{
					mainPlayer.newCharNum = playerData.charNum;
					Global.serverClient?.rpc(RPC.switchCharacter, (byte)mainPlayer.id, (byte)playerData.charNum);
					mainPlayer.forceKill();
				}
			}
			completeAction();
			return;
		}
		Helpers.menuLeftRightInc(ref playerData.uiSelectedCharIndex, 0, charSelections.Count - 1, wrap: true, playSound: true);
		try
		{
			playerData.charNum = charSelections[playerData.uiSelectedCharIndex].mappedCharNum;
			playerData.armorSet = charSelections[playerData.uiSelectedCharIndex].mappedCharArmor;
		}
		catch (IndexOutOfRangeException)
		{
			playerData.uiSelectedCharIndex = 0;
			playerData.charNum = charSelections[0].mappedCharNum;
			playerData.armorSet = charSelections[0].mappedCharArmor;
		}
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
		else if (Global.input.isPressedMenu("menuback"))
		{
			if (Global.isHost)
			{
				Menu.change(prevMenu);
			}
		}
		else if (Global.input.isPressedMenu("menuenter") && !Global.isHost) {
			Menu.change(new ConfirmLeaveMenu(
				this, "Are you sure you want to leave?",
				delegate {
					Global._quickStart = false;
					Global.leaveMatchSignal = new LeaveMatchSignal(LeaveMatchScenario.LeftManually, null, null);
				},
				inGame: false
				)
			);
		}
	}

	public void render()
	{
		if (!charSelections.InRange(playerData.uiSelectedCharIndex))
		{
			playerData.uiSelectedCharIndex = 0;
		}
		CharSelection charSelection = charSelections[playerData.uiSelectedCharIndex];
		if (!isInGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
		}
		else
		{
			DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
			//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
		}
		if (!isInGame)
		{
			Helpers.drawTextStd(TCat.Title, "Select Character", Global.halfScreenW, 15f, Alignment.Center, outline: true, 48u);
		}
		else if (Global.level.gameMode.isOver)
		{
			Helpers.drawTextStd(TCat.Title, "Select Character For Next Match", Global.halfScreenW, 16f, Alignment.Center, outline: true, 32u);
		}
		else
		{
			Helpers.drawTextStd(TCat.Title, "Select Character", Global.halfScreenW, 12f, Alignment.Center, outline: true, 48u);
		}
		uint charPosX1 = Global.halfScreenW;
		int charPosY1 = 85;
		Global.sprites["playerbox"].drawToHUD(0, charPosX1, charPosY1);
		string sprite = charSelection.sprite;
		int frameIndex = charSelection.frameIndex;
		float yOff = (sprite.EndsWith("_idle") ? (Global.sprites[sprite].frames[0].rect.h() * 0.5f) : 0f);
		Global.sprites[sprite].drawToHUD(frameIndex, charPosX1, (float)charPosY1 + yOff);
		if (Global.frameCount % 60 < 30)
		{
			Helpers.drawTextStd(TCat.Option, "<", Global.halfScreenW - 50, Global.halfScreenH + 19, Alignment.Center, outline: true, 32u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected: true);
			Helpers.drawTextStd(TCat.Option, ">", Global.halfScreenW + 50, Global.halfScreenH + 19, Alignment.Center, outline: true, 32u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected: true);
		}
		Helpers.drawTextStd(TCat.Option, charSelection.name, Global.halfScreenW, Global.halfScreenH + 19, Alignment.Center, outline: true, 32u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected: true);
		string[] description = new string[0];
		if (playerData.charNum == 0)
		{
			description = new string[2] { "All-around ranged shooter.", "Can equip a variety of weapons and armor." };
		}
		if (playerData.charNum == 1)
		{
			description = new string[2] { "Powerful melee warrior", "with high damage combos." };
		}
		if (playerData.charNum == 2)
		{
			description = new string[2] { "Unpredictable threat that can self-revive", "and call down Ride Armors." };
		}
		if (playerData.charNum == 3)
		{
			description = new string[2] { "Precise and deadly ranged assassin", "with aiming and rapid fire capabilities." };
		}
		if (playerData.charNum == 4)
		{
			description = new string[2] { "A fearsome military commander that can", "summon Mavericks on the battlefield." };
		}
		if (playerData.charNum == 105)
		{
			description = new string[2] { "A law enforcement organization that is able", "to bring a huge number of troops into battle." };
		}
		if (description.Length != 0)
		{
			DrawWrappers.DrawRect(25f, startY + 98, 273f, startY + 140, filled: true, new Color(0, 0, 0, 100), 0.5f, 1000000L, isWorldPos: false, Color.White);
			for (int i = 0; i < description.Length; i++)
			{
				Helpers.drawTextStd(description[i], Global.halfScreenW, startY + 94 + 14 * (i + 1), Alignment.Center, outline: true, 21u, null, null, Text.Styles.Italic);
			}
		}
		Helpers.drawTextStd(TCat.BotHelp, "Left/Right: Change character", 149f, 200f, Alignment.Center, outline: true, 24u);
		if (!isInGame)
		{
			Helpers.drawTextStd(TCat.BotHelp, "[X]: Continue, [Z]: Back", 149f, 210f, Alignment.Center, outline: true, 24u);
		}
		else if (!Global.isHost)
		{
			Helpers.drawTextStd(TCat.BotHelp, "[ESC]: Quit", 149f, 210f, Alignment.Center, outline: true, 24u);
		}
		else
		{
			Helpers.drawTextStd(TCat.BotHelp, "[X]: Continue, [Z]: Back", 149f, 210f, Alignment.Center, outline: true, 24u);
		}
	}
}
