using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SFML.Graphics;
using SFML.Window;

namespace MMXOnline;

public class MainMenu : IMainMenu
{
	public const int startPos = 105;

	public const int yDistance = 13;

	public int selectY;

	public Point optionPos1 = new Point(90f, 105f);

	public Point optionPos2 = new Point(90f, 118f);

	public Point optionPos3 = new Point(90f, 131f);

	public Point optionPos4 = new Point(90f, 144f);

	public Point optionPos5 = new Point(90f, 157f);

	public Point optionPos6 = new Point(90f, 170f);

	public Point optionPos7 = new Point(90f, 183f);

	public float blinkTime;

	public string playerName = "";

	public int state;

	private float state1Time;

	private List<Region> sortedRegionsByPing;

	private int frames;

	public MainMenu()
	{
		if (string.IsNullOrWhiteSpace(Options.main.playerName))
		{
			state = 0;
		}
		else if (!Options.main.regionIndex.HasValue)
		{
			state = 1;
		}
		else
		{
			state = 3;
		}
	}

	public void update()
	{
		if (state == 0)
		{
			blinkTime += Global.spf;
			if (blinkTime >= 1f)
			{
				blinkTime = 0f;
			}
			playerName = Helpers.getTypedString(playerName, 10);
			if (Global.input.isPressed(Keyboard.Key.Enter) && !string.IsNullOrWhiteSpace(playerName.Trim()))
			{
				Options.main.playerName = Helpers.censor(playerName).Trim();
				Options.main.saveToFile();
				state = 1;
			}
			return;
		}
		if (state == 1)
		{
			Task mainStartupNetworkTask = Global.mainStartupNetworkTask;
			if (mainStartupNetworkTask != null && mainStartupNetworkTask.IsCompleted)
			{
				Task regionPingTask = Global.regionPingTask;
				if (regionPingTask != null && regionPingTask.IsCompleted)
				{
					if (Global.officialServerVersion != decimal.MaxValue)
					{
						state = 2;
						return;
					}
					Options.main.regionIndex = 0;
					Options.main.saveToFile();
					state = 3;
					return;
				}
			}
			state1Time += Global.spf;
			if (state1Time > 5f)
			{
				state = 3;
			}
			return;
		}
		if (state == 2)
		{
			Helpers.menuUpDown(ref selectY, 0, Global.regions.Count - 1);
			if (Global.input.isPressedMenu("menuselectprimary"))
			{
				List<Region> sortedRegions = getSortedRegionsByPing();
				Options.main.regionIndex = Global.regions.IndexOf(sortedRegions[selectY]);
				selectY = 0;
				Options.main.saveToFile();
				state = 3;
			}
			return;
		}
		if (Global.input.isPressed(Keyboard.Key.F1))
		{
			Menu.change(new TextExportMenu(new string[1] { "Below is your checksum version:" }, "checksum", Global.checksum, this));
			return;
		}
		Helpers.menuUpDown(ref selectY, 0, 6);
		if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (selectY == 0 || selectY == 1)
			{
				Menu.change(new PreJoinOrHostMenu(this, selectY == 0));
			}
			else if (selectY == 2)
			{
				Menu.change(new HostMenu(this, null, isOffline: true, isLAN: true));
			}
			else if (selectY == 3)
			{
				Menu.change(new PreLoadoutMenu(this));
			}
			else if (selectY == 4)
			{
				Menu.change(new PreControlMenu(this, inGame: false));
			}
			else if (selectY == 5)
			{
				Menu.change(new PreOptionsMenu(this, inGame: false));
			}
			else if (selectY == 6)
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
				Server serverData2 = new Server(Global.version, Options.main.getRegion(), "testserver", Global.quickStartOnlineMap, Global.quickStartOnlineMap, Global.quickStartOnlineGameMode, 100, Global.quickStartOnlineBotCount, 2, 300, fixedCamera: false, hidden: false, Global.quickStartNetcodeModel, Global.quickStartNetcodePing, isLAN: true, Global.quickStartMirrored, Global.quickStartTrainingLoadout, Global.checksum, null, null, SavedMatchSettings.mainOffline.extraCpuCharData, null, Global.quickStartDisableHtSt, Global.quickStartDisableVehicles);
				HostMenu.createServer(Global.quickStartOnlineHostCharNum, serverData2, null, isRecreate: false, new MainMenu(), out errorMessage);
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
			Server serverData = new Server(Global.version, Options.main.getRegion(), "testserver", Global.quickStartOnlineMap, Global.quickStartOnlineMap, Global.quickStartOnlineGameMode, 100, Global.quickStartOnlineBotCount, 2, 300, fixedCamera: false, hidden: false, Global.quickStartNetcodeModel, Global.quickStartNetcodePing, isLAN: true, Global.quickStartMirrored, Global.quickStartTrainingLoadout, Global.checksum, null, null, SavedMatchSettings.mainOffline.extraCpuCharData, null, Global.quickStartDisableHtSt, Global.quickStartDisableVehicles);
			HostMenu.createServer(Global.quickStartCharNum, serverData, null, isRecreate: false, new MainMenu(), out errorMessage);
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
			new SelectCharacterMenu(Global.quickStartCharNum);
			ServerPlayer me = new ServerPlayer(Options.main.playerName, 0, isHost: true, Global.quickStartCharNum, Global.quickStartTeam, Global.deviceId, null, 0);
			if (selectedLevel.name == "training" && GameMode.isStringTeamMode(Global.quickStartTrainingGameMode))
			{
				me.alliance = Global.quickStartTeam;
			}
			if (selectedLevel.name != "training" && GameMode.isStringTeamMode(Global.quickStartGameMode))
			{
				me.alliance = Global.quickStartTeam;
			}
			string gameMode = ((selectedLevel.name == "training") ? Global.quickStartTrainingGameMode : Global.quickStartGameMode);
			int botCount = ((selectedLevel.name == "training") ? Global.quickStartTrainingBotCount : Global.quickStartBotCount);
			bool disableVehicles = ((selectedLevel.name == "training") ? Global.quickStartDisableVehiclesTraining : Global.quickStartDisableVehicles);
			Server localServer = new Server(Global.version, null, null, selectedLevel.name, selectedLevel.shortName, gameMode, Global.quickStartPlayTo, botCount, selectedLevel.maxPlayers, 0, fixedCamera: false, hidden: false, NetcodeModel.FavorAttacker, 200, isLAN: true, Global.quickStartMirrored, Global.quickStartTrainingLoadout, Global.checksum, selectedLevel.checksum, selectedLevel.customMapUrl, SavedMatchSettings.mainOffline.extraCpuCharData, null, Global.quickStartDisableHtSt, disableVehicles);
			localServer.players = new List<ServerPlayer> { me };
			Global.level = new Level(localServer.getLevelData(), SelectCharacterMenu.playerData, localServer.extraCpuCharData, joinedLate: false);
			Global.level.startLevel(localServer, joinedLate: false);
		}
	}

	public MMXFont getFont(int index)
	{
		if (selectY == index)
		{
			return MMXFont.Select;
		}
		return MMXFont.Menu;
	}

	public void render()
	{
		float startX = 35f;
		string selectionImage = "";
		if (selectY == 0)
		{
			selectionImage = "joinserver";
		}
		else if (selectY == 1)
		{
			selectionImage = "hostserver";
		}
		else if (selectY == 2)
		{
			selectionImage = "vscpu";
		}
		else if (selectY == 3)
		{
			selectionImage = "loadout";
		}
		else if (selectY == 4)
		{
			selectionImage = "controls";
		}
		else if (selectY == 5)
		{
			selectionImage = "options";
		}
		else if (selectY == 6)
		{
			selectionImage = "quit";
		}
		DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
		DrawWrappers.DrawTitleTexture(Global.textures["mainmenutitle"]);
		DrawWrappers.DrawTextureHUD(Global.textures["cursor"], startX - 10f, 106 + selectY * 13);
		DrawWrappers.DrawTextureHUD(Global.textures[selectionImage], 165f, 107f);
		DrawWrappers.DrawTextureHUD(Global.textures["mainmenubox"], 156f, 98f);
		float y = optionPos1.y;
		bool selected = selectY == 0;
		Helpers.drawTextStd(TCat.Option, "JOIN MATCH", startX, y, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float y2 = optionPos2.y;
		selected = selectY == 1;
		Helpers.drawTextStd(TCat.Option, "CREATE MATCH", startX, y2, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float y3 = optionPos3.y;
		selected = selectY == 2;
		Helpers.drawTextStd(TCat.Option, "VS. CPU", startX, y3, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float y4 = optionPos4.y;
		selected = selectY == 3;
		Helpers.drawTextStd(TCat.Option, "LOADOUT", startX, y4, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float y5 = optionPos5.y;
		selected = selectY == 4;
		Helpers.drawTextStd(TCat.Option, "CONTROLS", startX, y5, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float y6 = optionPos6.y;
		selected = selectY == 5;
		Helpers.drawTextStd(TCat.Option, "SETTINGS", startX, y6, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		float y7 = optionPos7.y;
		selected = selectY == 6;
		Helpers.drawTextStd(TCat.Option, "QUIT", startX, y7, Alignment.Left, outline: true, 36u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
		Helpers.drawTextStd(TCat.BotHelp, "Up/down: Change selection, [X]: Choose", 149f, 209f, Alignment.Center, outline: true, 24u);
		if (state == 0)
		{
			float top = 89.6f;
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd("Type in a multiplayer name", 149f, top, Alignment.Center);
			float xPos = 98.340004f;
			Helpers.drawTextStd(playerName, xPos, 20f + top);
			if (blinkTime >= 0.5f)
			{
				float width = Helpers.measureTextStd(TCat.Default, playerName).x;
				Helpers.drawTextStd("<", xPos + width + 3f, 20f + top);
			}
			Helpers.drawTextStd("Press Enter to continue", 149f, 40f + top, Alignment.Center);
		}
		else if (state == 1)
		{
			float top2 = 56f;
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd("Loading...", 149f, top2, Alignment.Center, outline: true, 24u);
		}
		else if (state == 2)
		{
			float top3 = 56f;
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd("Select a multiplayer region closest", 149f, top3, Alignment.Center, outline: true, 24u);
			Helpers.drawTextStd("to your current geographical location.", 149f, 12f + top3, Alignment.Center, outline: true, 24u);
			Helpers.drawTextStd("You can change this anytime later in Settings.", 149f, 24f + top3, Alignment.Center, outline: true, 24u);
			List<Region> regions = getSortedRegionsByPing();
			for (int i = 0; i < regions.Count; i++)
			{
				Region region = regions[i];
				Helpers.drawTextStd(region.name + " (" + region.getDisplayPing() + " ping)", 100f, optionPos1.y + 2f + (float)(i * 13), Alignment.Left, outline: true, 24u);
			}
			DrawWrappers.DrawTextureHUD(Global.textures["cursor"], 90f, 106 + selectY * 13);
			Helpers.drawTextStd(TCat.BotHelp, "Up/down: Change selection, [X]: Choose", 149f, 205f, Alignment.Center, outline: true, 24u);
		}
		else
		{
			string versionText = "v" + Global.version + "(" + Global.exeModDisplayName + ")";
			if (Helpers.compareVersions(Global.version, Global.serverVersion) == -1 && Global.serverVersion != decimal.MaxValue)
			{
				versionText += "(Update available)";
			}
			if (Global.checksum != Global.prodChecksum)
			{
				versionText = versionText + "\n" + Global.checksum;
			}
			Helpers.drawTextStd(versionText, 2f, 1f, Alignment.Left, outline: true, 16u);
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
