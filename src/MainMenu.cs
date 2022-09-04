using System;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;
using SFML.Window;

namespace MMXOnline;

public class MainMenu : IMainMenu
{
	public const int startPos = 105;

	public const int yDistance = 13;

	public Point selectArrowPos = new Point(0f, 0f);

	public Point optionPos1 = new Point(30f, 105f);

	public Point optionPos2 = new Point(30f, 118f);

	public Point optionPos3 = new Point(30f, 131f);

	public Point optionPos4 = new Point(30f, 144f);

	public Point optionPos5 = new Point(30f, 157f);

	public Point optionPos6 = new Point(30f, 170f);

	public Point optionPos7 = new Point(30f, 183f);

	public float blinkTime;

	public string playerName = "";

	private List<Region> sortedRegionsByPing;

	private int frames;

	public void update()
	{
		if (string.IsNullOrWhiteSpace(Options.main.playerName))
		{
			blinkTime += Global.spf;
			if (blinkTime >= 1f)
			{
				blinkTime = 0f;
			}
			playerName = Helpers.getTypedString(playerName, 7);
			if (Global.input.isPressed(Keyboard.Key.Enter) && !string.IsNullOrWhiteSpace(playerName.Trim()))
			{
				Options.main.playerName = Helpers.censor(playerName).Trim();
				Options.main.saveToFile();
			}
			return;
		}
		if (!Options.main.regionIndex.HasValue)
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
				if (selectArrowPos.y > (float)(Global.regions.Count - 1))
				{
					selectArrowPos.y = Global.regions.Count - 1;
				}
			}
			else if (Global.input.isPressedMenu("menuselectprimary"))
			{
				Options.main.regionIndex = MathF.Round(selectArrowPos.y);
				selectArrowPos.y = 0f;
				Options.main.saveToFile();
			}
			return;
		}
		if (Global.input.isPressed(Keyboard.Key.F1))
		{
			Menu.change(new TextExportMenu(new string[1] { "Below is your checksum version:" }, "checksum", Global.checksum, this));
			return;
		}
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
			if (selectArrowPos.y == 0f || selectArrowPos.y == 1f)
			{
				Menu.change(new PreJoinOrHostMenu(this, selectArrowPos.y == 0f));
			}
			else if (selectArrowPos.y == 2f)
			{
				Menu.change(new HostMenu(this, null, isOffline: true, isLAN: true));
			}
			else if (selectArrowPos.y == 3f)
			{
				Menu.change(new PreLoadoutMenu(this));
			}
			else if (selectArrowPos.y == 4f)
			{
				Menu.change(new PreControlMenu(this, inGame: false));
			}
			else if (selectArrowPos.y == 5f)
			{
				Menu.change(new PreOptionsMenu(this, inGame: false));
			}
			else if (selectArrowPos.y == 6f)
			{
				Environment.Exit(1);
			}
		}
		if (!Global.debug)
		{
			return;
		}
		string errorMessage;
		if (Global.quickStartOnline)
		{
			List<Server> servers = new List<Server>();
			byte[] response = Global.matchmakingQuerier.send("127.0.0.1", "GetServers");
			if (!response.IsNullOrEmpty())
			{
				servers = Helpers.deserialize<List<Server>>(response);
			}
			if (servers == null || servers.Count == 0)
			{
				Global.skipCharWepSel = true;
				Menu.change(new HostMenu(this, null, isOffline: false, isLAN: false));
				Options.main.soundVolume = Global.quickStartOnlineHostSound;
				Options.main.musicVolume = Global.quickStartOnlineHostMusic;
				SelectCharacterMenu scm2 = new SelectCharacterMenu(Global.quickStartOnlineHostCharNum);
				Server serverData2 = new Server(Global.version, Options.main.getRegion(), "testserver", Global.quickStartOnlineMap, Global.quickStartOnlineMap, Global.quickStartOnlineGameMode, 100, Global.quickStartOnlineBotCount, 2, 300, fixedCamera: false, hidden: false, Global.quickStartNetcodeModel, Global.quickStartNetcodePing, isLAN: true, Global.quickStartMirrored, useLoadout: false, Global.checksum, null, null, SavedMatchSettings.mainOffline.extraCpuCharData, null);
				HostMenu.createServer(scm2, serverData2, null, isRecreate: false, new MainMenu(), out errorMessage);
			}
			else
			{
				Global.skipCharWepSel = true;
				Options.main.soundVolume = Global.quickStartOnlineClientSound;
				Options.main.musicVolume = Global.quickStartOnlineClientMusic;
				Menu.change(new JoinMenu(isLAN: false));
			}
		}
		if (Global.input.isPressed(Keyboard.Key.Num1))
		{
			Global.skipCharWepSel = true;
			Menu.change(new HostMenu(this, null, isOffline: false, isLAN: false));
			SelectCharacterMenu scm3 = new SelectCharacterMenu(Global.quickStartCharNum);
			Server serverData = new Server(Global.version, Options.main.getRegion(), "testserver", Global.quickStartOnlineMap, Global.quickStartOnlineMap, Global.quickStartOnlineGameMode, 100, Global.quickStartOnlineBotCount, 2, 300, fixedCamera: false, hidden: false, Global.quickStartNetcodeModel, Global.quickStartNetcodePing, isLAN: true, Global.quickStartMirrored, useLoadout: false, Global.checksum, null, null, SavedMatchSettings.mainOffline.extraCpuCharData, null);
			HostMenu.createServer(scm3, serverData, null, isRecreate: false, new MainMenu(), out errorMessage);
		}
		else if (Global.input.isPressed(Keyboard.Key.Num2))
		{
			Global.skipCharWepSel = true;
			Menu.change(new JoinMenu(isLAN: false));
		}
		else if (Global.input.isPressed(Keyboard.Key.Num3))
		{
			HostMenu offlineMenu = new HostMenu(this, null, isOffline: true, isLAN: false);
			offlineMenu.mapSizeIndex = 0;
			offlineMenu.mapIndex = offlineMenu.currentMapSizePool.IndexOf(offlineMenu.currentMapSizePool.FirstOrDefault((LevelData m) => m.isTraining()));
			offlineMenu.botCount = 1;
			Menu.change(offlineMenu);
		}
		else if (Global.quickStart)
		{
			LevelData selectedLevel = Global.levelDatas.FirstOrDefault((KeyValuePair<string, LevelData> ld) => ld.Key == Global.quickStartMap).Value;
			SelectCharacterMenu scm = new SelectCharacterMenu(Global.quickStartCharNum);
			ServerPlayer me = new ServerPlayer(Options.main.playerName, 0, isHost: true, Global.quickStartCharNum, Global.quickStartTeam, Global.deviceId, null, 0);
			if (GameMode.isStringTeamMode(Global.quickStartGameMode))
			{
				me.alliance = Global.quickStartTeam;
			}
			string gameMode = ((selectedLevel.name == "training") ? Global.quickStartTrainingGameMode : Global.quickStartGameMode);
			int botCount = ((selectedLevel.name == "training") ? Global.quickStartTrainingBotCount : Global.quickStartBotCount);
			Server localServer = new Server(Global.version, null, null, selectedLevel.name, selectedLevel.shortName, gameMode, Global.quickStartPlayTo, botCount, selectedLevel.maxPlayers, 0, fixedCamera: false, hidden: false, NetcodeModel.FavorAttacker, 200, isLAN: true, Global.quickStartMirrored, useLoadout: false, Global.checksum, selectedLevel.checksum, selectedLevel.customMapUrl, SavedMatchSettings.mainOffline.extraCpuCharData, null);
			localServer.players = new List<ServerPlayer> { me };
			Global.level = new Level(localServer.getLevelData(), scm.playerData, localServer.extraCpuCharData, joinedLate: false);
			Global.level.startLevel(localServer, joinedLate: false);
		}
	}

	public void render()
	{
		string selectionImage = "";
		if (selectArrowPos.y == 0f)
		{
			selectionImage = "joinserver";
		}
		else if (selectArrowPos.y == 1f)
		{
			selectionImage = "hostserver";
		}
		else if (selectArrowPos.y == 2f)
		{
			selectionImage = "vscpu";
		}
		else if (selectArrowPos.y == 3f)
		{
			selectionImage = "loadout";
		}
		else if (selectArrowPos.y == 4f)
		{
			selectionImage = "options";
		}
		else if (selectArrowPos.y == 5f)
		{
			selectionImage = "controls";
		}
		else if (selectArrowPos.y == 6f)
		{
			selectionImage = "quit";
		}
		DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
		DrawWrappers.DrawTextureHUD(Global.textures["mainmenutitle"], 0f, 0f);
		DrawWrappers.DrawTextureHUD(Global.textures["cursor"], 20f + selectArrowPos.x, 106f + selectArrowPos.y * 13f);
		DrawWrappers.DrawTextureHUD(Global.textures[selectionImage], 165f, 105f);
		string versionText = "Current version: v" + Global.version;
		if (Global.version < Global.serverVersion && Global.serverVersion != decimal.MaxValue)
		{
			versionText += "(Update available)";
		}
		if (Global.checksum == Global.prodChecksum)
		{
			Helpers.drawTextStd(versionText, Global.halfScreenW, optionPos1.y - 17f, Alignment.Center, outline: true, 24u, Color.White);
		}
		else
		{
			Helpers.drawTextStd(versionText + " Mod ID: " + Global.exeModDisplayName, Global.halfScreenW, optionPos1.y - 20f, Alignment.Center, outline: true, 24u, Color.White);
			Helpers.drawTextStd("Mod Checksum: " + Global.checksum, Global.halfScreenW, optionPos1.y - 10f, Alignment.Center, outline: true, 18u, Color.White);
		}
		Helpers.drawTextStd("Join Match", optionPos1.x, optionPos1.y);
		Helpers.drawTextStd("Create Match", optionPos2.x, optionPos2.y);
		Helpers.drawTextStd("Vs. CPU", optionPos3.x, optionPos3.y);
		Helpers.drawTextStd("Loadout", optionPos4.x, optionPos4.y);
		Helpers.drawTextStd("Controls", optionPos5.x, optionPos5.y);
		Helpers.drawTextStd("Settings", optionPos6.x, optionPos6.y);
		Helpers.drawTextStd("Quit", optionPos7.x, optionPos7.y);
		Helpers.drawTextStd(Helpers.controlText("[Up/down: Change selection, [X]: Choose]"), 149f, 205f, Alignment.Center, outline: true, 24u);
		if (string.IsNullOrEmpty(Options.main.playerName))
		{
			float top = 89.6f;
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd("Type in a multiplayer name", 149f, top, Alignment.Center);
			float xPos = 98.340004f;
			Helpers.drawTextStd(playerName, xPos, 20f + top);
			if (blinkTime >= 0.5f)
			{
				float width = Helpers.measureTextStd(playerName).x;
				Helpers.drawTextStd("<", xPos + width + 3f, 20f + top);
			}
			Helpers.drawTextStd("Press Enter to continue", 149f, 40f + top, Alignment.Center);
		}
		else if (!Options.main.regionIndex.HasValue)
		{
			float top2 = 56f;
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd("Select a multiplayer region closest", 149f, top2, Alignment.Center, outline: true, 24u);
			Helpers.drawTextStd("to your current geographical location.", 149f, 12f + top2, Alignment.Center, outline: true, 24u);
			Helpers.drawTextStd("You can change this anytime later in Settings.", 149f, 24f + top2, Alignment.Center, outline: true, 24u);
			List<Region> regions = getSortedRegionsByPing();
			for (int i = 0; i < regions.Count; i++)
			{
				Region region = regions[i];
				Helpers.drawTextStd(region.name + " (" + region.getDisplayPing() + " ping)", 100f, optionPos1.y + 2f + (float)(i * 13), Alignment.Left, outline: true, 24u);
			}
			DrawWrappers.DrawTextureHUD(Global.textures["cursor"], 90f, 106f + selectArrowPos.y * 13f);
			Helpers.drawTextStd(Helpers.controlText("[Up/down: Change selection, [X]: Choose]"), 149f, 205f, Alignment.Center, outline: true, 24u);
		}
	}

	public List<Region> getSortedRegionsByPing()
	{
		if (!Global.regionPingTask.IsCompleted)
		{
			Global.regionPingTask.Wait();
		}
		else
		{
			frames++;
			if (frames > 240)
			{
				frames = 0;
				Global.updateRegionPings();
			}
		}
		if (sortedRegionsByPing == null)
		{
			sortedRegionsByPing = new List<Region>();
			foreach (Region region in Global.regions)
			{
				region.computePing();
				sortedRegionsByPing.Add(region);
			}
			sortedRegionsByPing = sortedRegionsByPing.OrderBy((Region r) => r.ping).ToList();
		}
		return sortedRegionsByPing;
	}
}
