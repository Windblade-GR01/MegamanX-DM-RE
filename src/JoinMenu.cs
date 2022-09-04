using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SFML.Graphics;

namespace MMXOnline;

public class JoinMenu : IMainMenu
{
	public bool refreshing;

	public bool networkError;

	public List<Server> allServers = new List<Server>();

	public int refreshFrames;

	public bool joinedLateDone;

	public LANIPHelper lanIPHelper;

	public bool isLAN;

	public HashSet<Region> failedRegions = new HashSet<Region>();

	private Task refreshTask;

	private int frameCount;

	public string topMsg = "";

	public float col1Pos = 20f;

	public float col2Pos = 75f;

	public float col3Pos = 145f;

	public float col4Pos = 175f;

	public float col5Pos = 225f;

	public float col6Pos = 265f;

	public float headerPos = 40f;

	public float rowHeight = 20f;

	public float rowHeight2 = 14f;

	public int selServerIndex;

	public List<Server> publicServers => allServers.Where((Server s) => !s.hidden).ToList();

	public JoinMenu(bool isLAN)
	{
		this.isLAN = isLAN;
		if (!Global.regionPingTask.IsCompleted)
		{
			Global.regionPingTask.Wait();
		}
		queueRefresh();
	}

	public void queueRefresh()
	{
		refreshing = true;
		refreshFrames = 2;
	}

	public List<Region> getRegions()
	{
		if (!isLAN)
		{
			return Global.regions;
		}
		lock (Global.lanRegions)
		{
			List<Task<Region>> tasks = new List<Task<Region>>();
			foreach (string lanIP in getLANIPs())
			{
				if (!Global.lanRegions.Any((Region r) => r.ip == lanIP))
				{
					tasks.Add(Region.tryCreateWithPingClient("LAN", lanIP));
				}
			}
			Task[] tasks2 = tasks.ToArray();
			Task.WaitAll(tasks2);
			foreach (Task<Region> task in tasks)
			{
				if (task.Result != null)
				{
					Global.lanRegions.Add(task.Result);
				}
			}
		}
		Global.updateLANRegionPings();
		return Global.lanRegions;
	}

	public List<string> getLANIPs()
	{
		if (lanIPHelper == null)
		{
			lanIPHelper = new LANIPHelper();
		}
		return lanIPHelper.getIps();
	}

	public GetRegionResponse getRegionServers(Region region)
	{
		byte[] response = Global.matchmakingQuerier.send(region.ip, "GetServers");
		if (response.IsNullOrEmpty())
		{
			if (response == null && region.name != "LAN")
			{
				return new GetRegionResponse(region, null);
			}
			return new GetRegionResponse(region, new List<Server>());
		}
		List<Server> serverList = Helpers.deserialize<List<Server>>(response);
		return new GetRegionResponse(region, serverList);
	}

	public void refreshTaskMethod()
	{
		List<Task<GetRegionResponse>> tasks = new List<Task<GetRegionResponse>>();
		foreach (Region region in getRegions())
		{
			tasks.Add(Task.Run(() => getRegionServers(region)));
		}
		Task[] tasks2 = tasks.ToArray();
		Task.WaitAll(tasks2);
		foreach (Task<GetRegionResponse> task in tasks)
		{
			if (task.Result.servers == null)
			{
				failedRegions.Add(task.Result.region);
			}
			else
			{
				allServers.AddRange(task.Result.servers);
			}
		}
		refreshing = false;
	}

	public void refresh()
	{
		allServers.Clear();
		failedRegions.Clear();
		refreshing = true;
		if (refreshTask == null || refreshTask.IsCompleted)
		{
			refreshTask = Task.Run((Action)refreshTaskMethod);
		}
		if (selServerIndex >= allServers.Count)
		{
			selServerIndex = MathF.Clamp(allServers.Count - 1, 0, int.MaxValue);
		}
	}

	public void update()
	{
		if (!refreshing)
		{
			frameCount++;
			if (frameCount > 240)
			{
				frameCount = 0;
				Global.updateRegionPings();
				Global.updateLANRegionPings();
			}
		}
		if (refreshFrames > 0)
		{
			refreshFrames--;
			if (refreshFrames <= 0)
			{
				refreshFrames = 0;
				refresh();
			}
		}
		if (publicServers.Count > 0)
		{
			Helpers.menuUpDown(ref selServerIndex, 0, publicServers.Count - 1);
			if (Global.input.isPressedMenu("menuselectprimary") || Global.quickStartOnline)
			{
				Server server = publicServers[selServerIndex];
				Menu.change(new SelectCharacterMenu(this, server.level.EndsWith("1v1"), isOffline: false, isInGame: false, isInGameEndSelect: false, GameMode.isStringTeamMode(server.gameMode), isHost: false, delegate
				{
					joinServer(server);
				}));
			}
		}
		if (publicServers.Count > 10)
		{
			rowHeight2 = 9f;
		}
		else
		{
			rowHeight2 = 14f;
		}
		if (Global.input.isPressedMenu("menuselectsecondary"))
		{
			queueRefresh();
		}
		else if (Global.input.isPressedMenu("menuback"))
		{
			Menu.change(new MainMenu());
		}
		else
		{
			if (!Global.input.isPressedMenu("menuenter"))
			{
				return;
			}
			if (!isLAN)
			{
				Menu.change(new EnterTextMenu("Enter private server name", 10, delegate(string text)
				{
					Server server2 = allServers.Where((Server s) => s.hidden && s.name == text).FirstOrDefault();
					if (server2 != null)
					{
						Menu.change(new SelectCharacterMenu(this, server2.level.EndsWith("1v1"), isOffline: false, isInGame: false, isInGameEndSelect: false, GameMode.isStringTeamMode(server2.gameMode), isHost: false, delegate
						{
							joinServer(server2);
						}));
					}
					else
					{
						foreach (Region current in getRegions())
						{
							byte[] array = Global.matchmakingQuerier.send(current.ip, "GetServer:" + text);
							if (!array.IsNullOrEmpty())
							{
								server2 = Helpers.deserialize<Server>(array);
							}
							else if (array == null)
							{
								Menu.change(new ErrorMenu(new string[1] { "Error when looking up private match." }, this));
								return;
							}
							if (server2 != null)
							{
								Menu.change(new SelectCharacterMenu(this, server2.level.EndsWith("1v1"), isOffline: false, isInGame: false, isInGameEndSelect: false, GameMode.isStringTeamMode(server2.gameMode), isHost: false, delegate
								{
									joinServer(server2);
								}));
								return;
							}
						}
						Menu.change(new ErrorMenu(new string[2] { "Private server not found.", "Note: match names are case sensitive." }, this));
					}
				}));
				return;
			}
			Menu.change(new EnterTextMenu("Enter IP Address", 15, delegate(string ipAddressStr)
			{
				if (ipAddressStr.IsValidIpAddress())
				{
					lock (Global.lanRegions)
					{
						if (!Global.lanRegions.Any((Region r) => r.ip == ipAddressStr))
						{
							Global.lanRegions.Add(new Region("LAN", ipAddressStr));
						}
					}
					queueRefresh();
					Menu.change(this);
				}
				else
				{
					Menu.change(new ErrorMenu(new string[1] { "Invalid IP address." }, this));
				}
			}));
		}
	}

	public static void joinServer(Server serverToJoin)
	{
		if (Global.version < serverToJoin.gameVersion)
		{
			Menu.change(new ErrorMenu(new string[1] { "Your game version is too old. Update to v" + serverToJoin.gameVersion }, new MainMenu()));
			return;
		}
		if (Global.version > serverToJoin.gameVersion)
		{
			Menu.change(new ErrorMenu(new string[1] { "The match game version (v" + serverToJoin.gameVersion + ") is too old." }, new MainMenu()));
			return;
		}
		if (Global.checksum != serverToJoin.gameChecksum)
		{
			Menu.change(new ErrorMenu(new string[4]
			{
				"Client and server have different",
				"checksum version numbers.",
				"Yours: " + Global.checksum,
				"Theirs: " + serverToJoin.gameChecksum
			}, new MainMenu()));
			return;
		}
		if (!string.IsNullOrEmpty(serverToJoin.customMapChecksum))
		{
			string myLevelChecksum = LevelData.getChecksumFromName(serverToJoin.level);
			if (string.IsNullOrEmpty(myLevelChecksum))
			{
				string customMapUrl2 = serverToJoin.customMapUrl;
				List<string> errorLines2 = new List<string>
				{
					"Custom map \"" + serverToJoin.level + "\"",
					"not found in maps_custom folder."
				};
				if (!string.IsNullOrEmpty(customMapUrl2))
				{
					errorLines2.Add("Download the map below:");
					Menu.change(new TextExportMenu(errorLines2.ToArray(), "customMapUrl", customMapUrl2, new MainMenu(), inGame: false, 18u));
				}
				else
				{
					Menu.change(new ErrorMenu(errorLines2.ToArray(), new MainMenu()));
				}
				return;
			}
			if (myLevelChecksum != serverToJoin.customMapChecksum)
			{
				string customMapUrl = serverToJoin.customMapUrl;
				List<string> errorLines = new List<string>
				{
					"Client and server custom map",
					"checksums do not match.",
					"Yours: " + myLevelChecksum,
					"Theirs: " + serverToJoin.customMapChecksum
				};
				if (!string.IsNullOrEmpty(customMapUrl))
				{
					errorLines.Add("Re-download the map below:");
					errorLines.Add(customMapUrl);
					Menu.change(new TextExportMenu(errorLines.ToArray(), "customMapUrl", customMapUrl, new MainMenu(), inGame: false, 18u));
				}
				else
				{
					Menu.change(new ErrorMenu(errorLines.ToArray(), new MainMenu()));
				}
				return;
			}
		}
		if (!Global.debug && !serverToJoin.hidden && serverToJoin.playerJoinCount.ContainsKey(Global.deviceId) && serverToJoin.playerJoinCount[Global.deviceId] > 4)
		{
			double minutes2 = (serverToJoin.playerLastJoinTime[Global.deviceId].AddMinutes(5.0) - DateTime.UtcNow).TotalMinutes;
			if (minutes2 > 0.0)
			{
				int min = (int)Math.Ceiling(minutes2);
				Menu.change(new ErrorMenu(new string[2]
				{
					"You have joined/disconnected too many times.",
					"Can rejoin in " + min + " minutes."
				}, new MainMenu()));
				return;
			}
		}
		foreach (BanEntry banEntry in serverToJoin.kickedPlayers)
		{
			if (banEntry.isBanned(null, Global.deviceId, 0))
			{
				string nextJoinTime = "You cannot rejoin.";
				if (banEntry.bannedUntil.HasValue)
				{
					double minutes = (banEntry.bannedUntil.Value - DateTime.UtcNow).TotalMinutes;
					nextJoinTime = $"Can rejoin in {(int)Math.Ceiling(minutes)} minutes.";
				}
				Menu.change(new ErrorMenu(new string[2] { "You were kicked from this server!", nextJoinTime }, new MainMenu()));
				return;
			}
		}
		ServerPlayer inputServerPlayer = new ServerPlayer(Options.main.playerName, -1, isHost: false, SelectCharacterMenu.playerData.charNum, null, Global.deviceId, null, serverToJoin.region.getPing());
		Global.serverClient = ServerClient.Create(serverToJoin.region.ip, serverToJoin.name, serverToJoin.port, inputServerPlayer, out var joinServerResponse, out var error);
		if (Global.serverClient == null)
		{
			Menu.change(new ErrorMenu(new string[2] { error, "Please try rejoining." }, new JoinMenu(serverToJoin.isLAN)));
			return;
		}
		List<ServerPlayer> players = joinServerResponse.server.players;
		Server server = joinServerResponse.server;
		if (Global.serverClient.serverPlayer.joinedLate)
		{
			Global.level = new Level(server.getLevelData(), SelectCharacterMenu.playerData, server.extraCpuCharData, joinedLate: true);
			Global.level.startLevel(joinServerResponse.server, joinedLate: true);
			if (players.Count > 1)
			{
				Logger.logEvent("joinlate_2ormore", Logger.getMatchLabel(server.region.name, server.level, server.gameMode), players.Count);
			}
		}
		else
		{
			Menu.change(new WaitMenu(new MainMenu(), server, isRecreate: false));
		}
	}

	public void render()
	{
		_ = isLAN;
		DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
		DrawWrappers.DrawTextureHUD(Global.textures["joinborder"], 0f, 30f);
		Helpers.drawTextStd(TCat.Title, "Join Match", Global.halfScreenW, 10f, Alignment.Center, outline: true, 48u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Center);
		Helpers.drawTextStd("Name", col1Pos, headerPos, Alignment.Left, outline: false, 24u);
		Helpers.drawTextStd("Map", col2Pos, headerPos, Alignment.Left, outline: false, 24u);
		Helpers.drawTextStd("Mode", col3Pos, headerPos, Alignment.Left, outline: false, 24u);
		Helpers.drawTextStd("Players", col4Pos, headerPos, Alignment.Left, outline: false, 24u);
		Helpers.drawTextStd("Region", col5Pos, headerPos, Alignment.Left, outline: false, 24u);
		Helpers.drawTextStd("Ping", col6Pos, headerPos, Alignment.Left, outline: false, 24u);
		if (refreshing)
		{
			Helpers.drawTextStd("Searching...", col1Pos, headerPos + rowHeight, Alignment.Left, outline: false);
		}
		else if (networkError)
		{
			Helpers.drawTextStd("Could not contact server.", col1Pos, headerPos + rowHeight, Alignment.Left, outline: false);
		}
		else if (publicServers.Count == 0)
		{
			Helpers.drawTextStd(isLAN ? "(No LAN matches found)" : "(No matches found)", col1Pos, headerPos + rowHeight, Alignment.Left, outline: false);
			if (isLAN)
			{
				Helpers.drawTextStd(" Try connecting by IP (press ESC)", col1Pos, headerPos + rowHeight * 2f, Alignment.Left, outline: false, 24u);
			}
		}
		else
		{
			float startServerRow = rowHeight + headerPos;
			for (int i = 0; i < publicServers.Count; i++)
			{
				Server server = publicServers[i];
				Region region = null;
				region = (isLAN ? Global.lanRegions.FirstOrDefault((Region r) => r.ip == server.region.ip) : Global.regions.FirstOrDefault((Region r) => r.ip == server.region.ip));
				string name = server.name;
				float x = col1Pos;
				float y = startServerRow + (float)i * rowHeight2;
				bool selected = selServerIndex == i;
				Helpers.drawTextStd(TCat.Option, name, x, y, Alignment.Left, outline: false, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				string mapShortName = server.getMapShortName();
				float x2 = col2Pos;
				float y2 = startServerRow + (float)i * rowHeight2;
				selected = selServerIndex == i;
				Helpers.drawTextStd(TCat.Option, mapShortName, x2, y2, Alignment.Left, outline: false, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				string textStr = GameMode.abbreviatedMode(server.gameMode);
				float x3 = col3Pos;
				float y3 = startServerRow + (float)i * rowHeight2;
				selected = selServerIndex == i;
				Helpers.drawTextStd(TCat.Option, textStr, x3, y3, Alignment.Left, outline: false, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				string playerCountStr = getPlayerCountStr(server);
				float x4 = col4Pos;
				float y4 = startServerRow + (float)i * rowHeight2;
				selected = selServerIndex == i;
				Helpers.drawTextStd(TCat.Option, playerCountStr, x4, y4, Alignment.Left, outline: false, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				string name2 = server.region.name;
				float x5 = col5Pos;
				float y5 = startServerRow + (float)i * rowHeight2;
				selected = selServerIndex == i;
				Helpers.drawTextStd(TCat.Option, name2, x5, y5, Alignment.Left, outline: false, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
				if (region != null)
				{
					Helpers.drawTextStd(region.getDisplayPing(), col6Pos, startServerRow + (float)i * rowHeight2, Alignment.Left, outline: false, 20u, region.getPingColor());
				}
			}
			DrawWrappers.DrawTextureHUD(Global.textures["cursor"], 12f, startServerRow - 2f + (float)selServerIndex * rowHeight2);
		}
		if (failedRegions.Count > 0)
		{
			IEnumerable<string> failedRegionsList = failedRegions.Select((Region r) => r.name);
			string failedRegionsText = string.Join(", ", failedRegionsList);
			Helpers.drawTextStd("!Failed to get match list from regions: " + failedRegionsText + ".", col1Pos, 52f, Alignment.Left, outline: false, 14u, Color.Red, null, Text.Styles.Italic);
		}
		if (!refreshing)
		{
			string escText = (isLAN ? "[ESC]: Search by IP" : "[ESC]: Join private match");
			Helpers.drawTextStd(TCat.BotHelp, "[X]: Join, [C]: Refresh, [Z]: Back", Global.halfScreenW, 208f, Alignment.Center, outline: true, 24u);
			Helpers.drawTextStd(TCat.BotHelp, escText, Global.halfScreenW, 216f, Alignment.Center, outline: true, 24u);
		}
	}

	public string getPlayerCountStr(Server server)
	{
		List<ServerPlayer> players = server.players;
		int botCount = players.Count((ServerPlayer p) => p.isBot);
		int humanCount = players.Count((ServerPlayer p) => !p.isBot);
		if (botCount == 0)
		{
			return humanCount + "/" + server.maxPlayers;
		}
		return players.Count + "(" + botCount + "b)/" + server.maxPlayers;
	}
}
