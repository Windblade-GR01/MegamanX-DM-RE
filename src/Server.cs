using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Lidgren.Network;
using Newtonsoft.Json;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class Server
{
	public static ConcurrentDictionary<Server, bool> servers = new ConcurrentDictionary<Server, bool>();

	[ProtoMember(1)]
	public string name;

	[ProtoMember(2)]
	public string level;

	[ProtoMember(3)]
	public string gameMode;

	[ProtoMember(4)]
	public int playTo;

	[ProtoMember(5)]
	public int botCount;

	[ProtoMember(6)]
	public int maxPlayers;

	[ProtoMember(7)]
	public Region region;

	[ProtoMember(8)]
	public int? timeLimit;

	[ProtoMember(9)]
	public bool fixedCamera;

	[ProtoMember(10)]
	public bool hidden;

	[ProtoMember(11)]
	public bool started;

	[ProtoMember(12)]
	public int port;

	[ProtoMember(13)]
	public List<ServerPlayer> players = new List<ServerPlayer>();

	[ProtoMember(14)]
	public List<BanEntry> kickedPlayers = new List<BanEntry>();

	[ProtoMember(15)]
	public decimal gameVersion;

	[ProtoMember(16)]
	public Dictionary<string, int> playerJoinCount = new Dictionary<string, int>();

	[ProtoMember(17)]
	public Dictionary<string, DateTime> playerLastJoinTime = new Dictionary<string, DateTime>();

	[ProtoMember(18)]
	public NetcodeModel netcodeModel;

	[ProtoMember(19)]
	public int netcodeModelPing;

	[ProtoMember(20)]
	public bool isLAN;

	[ProtoMember(21)]
	public bool mirrored;

	[ProtoMember(22)]
	public bool useLoadout;

	[ProtoMember(23)]
	public string gameChecksum;

	[ProtoMember(24)]
	public string customMapChecksum;

	[ProtoMember(25)]
	public string customMapUrl;

	[ProtoMember(26)]
	public ExtraCpuCharData extraCpuCharData;

	[ProtoMember(27)]
	public CustomMatchSettings customMatchSettings;

	[ProtoMember(28)]
	public string shortLevelName;

	[ProtoMember(29)]
	public string ip;

	[ProtoMember(30)]
	public bool disableHtSt;

	[ProtoMember(31)]
	public bool disableVehicles;

	public int redScore;

	public int blueScore;

	public int nonSpecPlayerCountOnStart;

	public const byte sendStringRPCByte = 0;

	public const int maxOverflowSpectatorCount = 2;

	public const int maxRejoinCount = 3;

	public const float connectionTimeoutSeconds = 15f;

	public const byte getServersQueryByte = 0;

	public const byte getServerQueryByte = 1;

	public const int maxPlayerCap = 10;

	[JsonIgnore]
	public int framesZeroPlayers;

	[JsonIgnore]
	public ServerPlayer playerToAutobalance;

	private long iterations;

	private NetServer s_server;

	public bool killServer;

	public Dictionary<string, int> weaponKillStats = new Dictionary<string, int>();

	private bool loggedOnce;

	[JsonIgnore]
	public ServerPlayer host { get; set; }

	public bool isCustomMap()
	{
		return !string.IsNullOrEmpty(customMapChecksum);
	}

	public Server()
	{
	}

	public Server(decimal gameVersion, Region region, string name, string level, string shortLevelName, string gameMode, int playTo, int botCount, int maxPlayers, int timeLimit, bool fixedCamera, bool hidden, NetcodeModel netcodeModel, int netcodeModelPing, bool isLAN, bool mirrored, bool useLoadout, string gameChecksum, string customMapChecksum, string customMapUrl, ExtraCpuCharData extra1v1CpuCharData, CustomMatchSettings customMatchSettings, bool disableHtSt, bool disableVehicles)
	{
		this.gameVersion = gameVersion;
		this.region = region;
		this.name = name;
		this.level = level;
		this.shortLevelName = shortLevelName;
		this.gameMode = gameMode;
		this.playTo = playTo;
		this.botCount = botCount;
		this.maxPlayers = Helpers.clamp(maxPlayers, 12, 12);
		this.timeLimit = ((timeLimit == 0) ? null : new int?(timeLimit));
		this.fixedCamera = fixedCamera;
		this.hidden = hidden;
		this.netcodeModel = netcodeModel;
		this.netcodeModelPing = netcodeModelPing;
		this.isLAN = isLAN;
		this.mirrored = mirrored;
		this.useLoadout = useLoadout;
		this.gameChecksum = gameChecksum;
		this.customMapChecksum = customMapChecksum;
		this.customMapUrl = customMapUrl;
		extraCpuCharData = extra1v1CpuCharData;
		this.customMatchSettings = customMatchSettings;
		this.disableHtSt = disableHtSt;
		this.disableVehicles = disableVehicles;
		players = new List<ServerPlayer>();
		port = getNextAvailablePort();
	}

	public LevelData getLevelData()
	{
		if (mirrored)
		{
			return Global.levelDatas[level + "_mirrored"];
		}
		return Global.levelDatas[level];
	}

	public string getMapShortName()
	{
		return shortLevelName.Replace("_mirrored", "").Replace("_inverted", "");
	}

	public string getMapDisplayName()
	{
		return level.Replace("_mirrored", "").Replace("_inverted", "");
	}

	public int getNextAvailablePort()
	{
		int i;
		for (i = 14243; i < 65535; i++)
		{
			if (!servers.Any((KeyValuePair<Server, bool> s) => s.Key.port == i))
			{
				return i;
			}
		}
		return 14243;
	}

	public int getNextAvailablePlayerId()
	{
		if (players.Count == 0)
		{
			return 0;
		}
		List<int> playerIds = players.Select((ServerPlayer p) => p.id).ToList();
		playerIds.Sort();
		for (int i = 0; i < playerIds.Count - 1; i++)
		{
			if (playerIds[i + 1] != playerIds[i] + 1)
			{
				return playerIds[i] + 1;
			}
		}
		return playerIds[playerIds.Count - 1] + 1;
	}

	public string getNextAvailableName(string playerName)
	{
		while (players.Any((ServerPlayer p) => p.name == playerName))
		{
			if (int.TryParse(playerName[playerName.Length - 1].ToString(), out var result))
			{
				if (result != 9)
				{
					result++;
					playerName = playerName.Substring(0, playerName.Length - 1) + result;
				}
				else
				{
					playerName += "(1)";
				}
			}
			else if (playerName.Length < 8)
			{
				playerName += "1";
			}
			else
			{
				playerName = playerName.Remove(playerName.Length - 1) + "1";
			}
		}
		return playerName;
	}

	public ServerPlayer addPlayer(string name, ServerPlayer serverPlayer, NetConnection connection, bool isBot, int? overrideCharNum = null, int? overrideAlliance = null)
	{
		if (isBot)
		{
			serverPlayer = serverPlayer.clone();
			serverPlayer.isHost = false;
			serverPlayer.charNum = overrideCharNum ?? Helpers.randomRange(0, 3);
			serverPlayer.preferredAlliance = overrideAlliance;
		}
		serverPlayer.name = getNextAvailableName(name);
		serverPlayer.id = getNextAvailablePlayerId();
		serverPlayer.connection = connection;
		serverPlayer.joinedLate = started;
		serverPlayer.isBot = isBot;
		if (GameMode.isStringTeamMode(gameMode, true))
		{
			if (serverPlayer.preferredAlliance.HasValue)
			{
				serverPlayer.alliance = serverPlayer.preferredAlliance.Value;
			}
			else
			{
				GameMode.getAllianceCounts(players, out var redCount, out var blueCount);
				if (redCount < blueCount)
				{
					serverPlayer.alliance = 1;
				}
				else if (blueCount < redCount)
				{
					serverPlayer.alliance = 0;
				}
				else if (Global.debug)
				{
					serverPlayer.alliance = 0;
				}
				else if (redScore > blueScore)
				{
					serverPlayer.alliance = 0;
				}
				else if (redScore < blueScore)
				{
					serverPlayer.alliance = 1;
				}
				else
				{
					serverPlayer.alliance = ((Helpers.randomRange(0, 1) != 0) ? 1 : 0);
				}
			}
		}
		else
		{
			serverPlayer.alliance = serverPlayer.id;
		}
		players.Add(serverPlayer);
		if (serverPlayer.isHost)
		{
			host = serverPlayer;
		}
		return serverPlayer;
	}

	public void start()
	{
		new Thread(work).Start();
	}

	public void periodicPing(NetServer s_server, ServerPlayer prioritizedAutobalancePlayer = null)
	{
		s_server.CreateMessage();
		foreach (ServerPlayer player in players)
		{
			player.ping = MathF.Round(player.connection.AverageRoundtripTime * 1000f);
		}
		if (!hidden && GameMode.isStringTeamMode(gameMode, true) && gameMode != "team elimination" && level != "training")
		{
			GameMode.getAllianceCounts(players, out var redCount, out var blueCount);
			bool tooManyReds = redCount > blueCount + 1;
			bool tooManyBlues = blueCount > redCount + 1;
			if (playerToAutobalance != null)
			{
				if (!players.Contains(playerToAutobalance))
				{
					playerToAutobalance = null;
				}
				else if (playerToAutobalance.alliance == playerToAutobalance.autobalanceAlliance)
				{
					playerToAutobalance.autobalanceAlliance = null;
					playerToAutobalance = null;
				}
				else if (!tooManyReds && !tooManyBlues)
				{
					playerToAutobalance.autobalanceAlliance = null;
					playerToAutobalance = null;
				}
			}
			else if (tooManyReds)
			{
				playerToAutobalance = selectPlayerToAutobalance(1, prioritizedAutobalancePlayer);
				if (!playerToAutobalance.isBot)
				{
					playerToAutobalance.alreadyAutobalanced = true;
				}
				playerToAutobalance.autobalanceAlliance = 0;
			}
			else if (tooManyBlues)
			{
				playerToAutobalance = selectPlayerToAutobalance(0, prioritizedAutobalancePlayer);
				if (!playerToAutobalance.isBot)
				{
					playerToAutobalance.alreadyAutobalanced = true;
				}
				playerToAutobalance.autobalanceAlliance = 1;
			}
		}
		byte[] bytes = Helpers.serialize(new PeriodicServerSyncModel
		{
			players = players
		});
		RPC.periodicServerSync.sendFromServer(s_server, bytes);
	}

	public ServerPlayer selectPlayerToAutobalance(int allianceToChooseFrom, ServerPlayer prioritizedAutobalancePlayer)
	{
		List<ServerPlayer> pool = players.FindAll((ServerPlayer p) => p.alliance == allianceToChooseFrom && !p.isSpectator);
		ServerPlayer firstBot = pool.FirstOrDefault((ServerPlayer p) => p.isBot);
		if (firstBot != null)
		{
			return firstBot;
		}
		if (prioritizedAutobalancePlayer != null && pool.Contains(prioritizedAutobalancePlayer))
		{
			return prioritizedAutobalancePlayer;
		}
		if (pool.All((ServerPlayer p) => p.alreadyAutobalanced))
		{
			pool.ForEach(delegate(ServerPlayer p)
			{
				p.alreadyAutobalanced = false;
			});
		}
		pool = pool.FindAll((ServerPlayer p) => !p.alreadyAutobalanced);
		return pool.GetRandomItem();
	}

	public void work()
	{
		try
		{
			Helpers.debugLog("Starting server " + name + " on port " + port);
			NetPeerConfiguration config = new NetPeerConfiguration(name);
			config.MaximumConnections = maxPlayers + 2;
			config.Port = port;
			config.AutoFlushSendQueue = false;
			config.ConnectionTimeout = 15f;
			config.EnableMessageType(NetIncomingMessageType.ConnectionApproval);
			s_server = new NetServer(config);
			s_server.Start();
			if (isLAN)
			{
				ip = LANIPHelper.GetLocalIPAddress();
			}
		}
		catch (Exception ex)
		{
			if (Global.debug)
			{
				throw;
			}
			Logger.logException(ex, isServer: true);
			servers.Remove(this, out var _);
			return;
		}
		while (true)
		{
			try
			{
				runIteration();
			}
			catch (ShutdownException)
			{
				break;
			}
			catch (Exception ex3)
			{
				Logger.logException(ex3, isServer: true);
			}
		}
	}

	public void shutdown(string reason)
	{
		s_server.Shutdown(reason);
		s_server.FlushSendQueue();
		servers.Remove(this, out var _);
		throw new ShutdownException();
	}

	public void runIteration()
	{
		Thread.Sleep(16);
		iterations++;
		if (killServer)
		{
			shutdown("Server shut down by in-game mod.");
			return;
		}
		if (s_server.Connections.Count == 0)
		{
			framesZeroPlayers++;
			if (framesZeroPlayers > 300)
			{
				Helpers.debugLog("Zero players for 5 second. Shutting down server");
				shutdown("Zero players, shutting down server.");
				return;
			}
		}
		else
		{
			if (iterations % 120 == 0L)
			{
				periodicPing(s_server);
				s_server.FlushSendQueue();
			}
			if (iterations % 6 == 0L)
			{
				RPC.periodicServerPing.sendFromServer(s_server, new byte[0]);
			}
			framesZeroPlayers = 0;
		}
		Stopwatch stopWatch = new Stopwatch();
		stopWatch.Start();
		NetIncomingMessage im;
		while ((im = s_server.ReadMessage()) != null)
		{
			List<NetConnection> all = s_server.Connections;
			all.Remove(im.SenderConnection);
			if (im.MessageType == NetIncomingMessageType.StatusChanged)
			{
				NetConnectionStatus status = (NetConnectionStatus)im.ReadByte();
				string reason = im.ReadString();
				Helpers.debugLog(NetUtility.ToHexString(im.SenderConnection.RemoteUniqueIdentifier) + " " + status.ToString() + ": " + reason);
				switch (status)
				{
				case NetConnectionStatus.Connected:
					onConnect(im);
					break;
				case NetConnectionStatus.Disconnected:
					if (started && reason == "Connection timed out")
					{
						ServerPlayer player = players.FirstOrDefault((ServerPlayer p) => p.connection == im.SenderConnection);
						string details = "";
						if (player != null)
						{
							details = player.deviceId + ":" + player.name;
						}
						Logger.logEvent("timeout", details, 0L, isServer: true, forceLog: true);
					}
					onDisconnect(im, reason);
					break;
				}
			}
			else if (im.MessageType == NetIncomingMessageType.Data)
			{
				byte rpcIndexByte = im.ReadByte();
				RPC rpcTemplate = RPC.templates[rpcIndexByte];
				if (rpcTemplate.isServerMessage)
				{
					processServerMessage(im, rpcTemplate);
				}
				else
				{
					processClientMessage(im, rpcTemplate, rpcIndexByte, all);
				}
			}
			else if (im.MessageType == NetIncomingMessageType.ConnectionApproval)
			{
				string ipAddress = im.SenderConnection.RemoteEndPoint.Address.ToString();
				if (Global.banList.FirstOrDefault((BanEntry b) => b.isBanned(ipAddress, "", 0)) == null)
				{
					im.SenderConnection.Approve();
				}
				else
				{
					im.SenderConnection.Deny();
				}
			}
			else
			{
				Helpers.debugLog(im.ReadString());
			}
			s_server.Recycle(im);
		}
		stopWatch.Stop();
		s_server.FlushSendQueue();
	}

	public void onConnect(NetIncomingMessage im)
	{
		ServerPlayer playerContract = JsonConvert.DeserializeObject<ServerPlayer>(im.SenderConnection.RemoteHailMessage.ReadString());
		bool shouldSpec = false;
		if (!started)
		{
			if (level.EndsWith("_1v1") && players.Count >= 4)
			{
				shouldSpec = true;
			}
		}
		else if (level.EndsWith("_1v1") || gameMode == "race")
		{
			shouldSpec = true;
		}
		if (players.Count >= maxPlayers + 2)
		{
			if (players.Count((ServerPlayer p) => p.isBot) <= 0)
			{
				im.SenderConnection.Disconnect("Could not join, over 12 players.");
				return;
			}
			ServerPlayer firstBot2 = players.First((ServerPlayer p) => p.isBot);
			players.RemoveAll((ServerPlayer p) => p.id == firstBot2.id);
			periodicPing(s_server);
		}
		if (players.Count((ServerPlayer p) => !p.isSpectator) >= maxPlayers)
		{
			if (players.Count((ServerPlayer p) => p.isBot) > 0)
			{
				ServerPlayer firstBot = players.First((ServerPlayer p) => p.isBot);
				players.RemoveAll((ServerPlayer p) => p.id == firstBot.id);
				periodicPing(s_server);
			}
			else
			{
				shouldSpec = true;
			}
		}
		ServerPlayer player = addPlayer(playerContract.name, playerContract, im.SenderConnection, isBot: false);
		if (playerContract.isHost && players.Count((ServerPlayer p) => p.isBot) == 0)
		{
			for (int i = 0; i < botCount; i++)
			{
				if (players.Count >= 10)
				{
					break;
				}
				PlayerCharData cpuData = extraCpuCharData.cpuDatas.ElementAtOrDefault(i);
				int? overrideCharNum = null;
				if (cpuData != null && !cpuData.isRandom)
				{
					overrideCharNum = cpuData?.charNum;
				}
				int? overrideAlliance = ((GameMode.isStringTeamMode(gameMode, true) && cpuData != null && cpuData.alliance >= 0) ? cpuData?.alliance : null);
				addPlayer("BOT", playerContract, im.SenderConnection, isBot: true, overrideCharNum, overrideAlliance);
			}
		}
		if (!player.isBot && !string.IsNullOrEmpty(player.deviceId))
		{
			if (!playerJoinCount.ContainsKey(player.deviceId))
			{
				playerJoinCount[player.deviceId] = 0;
			}
			if (playerJoinCount[player.deviceId] > 4)
			{
				playerJoinCount[player.deviceId] = 0;
			}
			playerJoinCount[player.deviceId]++;
			playerLastJoinTime[player.deviceId] = DateTime.UtcNow;
		}
		player.isSpectator = shouldSpec;
		Helpers.debugLog(string.Format("player {0} with id {1} and alliance {2} joined {3}", player.name, player.id.ToString(), player.alliance.ToString(), playerContract.isHost ? " as host" : ""));
		NetOutgoingMessage om = s_server.CreateMessage();
		om.Write((byte)0);
		om.Write("joinserverresponse:" + JsonConvert.SerializeObject(player));
		s_server.SendMessage(om, s_server.Connections, NetDeliveryMethod.ReliableOrdered, 0);
		NetOutgoingMessage omTargeted = s_server.CreateMessage();
		omTargeted.Write((byte)0);
		JoinServerResponse joinServerResponse = new JoinServerResponse(this);
		omTargeted.Write("joinservertargetedresponse:" + JsonConvert.SerializeObject(joinServerResponse));
		s_server.SendMessage(omTargeted, im.SenderConnection, NetDeliveryMethod.ReliableOrdered, 0);
	}

	public void onDisconnect(NetIncomingMessage im, string reason)
	{
		ServerPlayer disconnectedPlayer = players.FirstOrDefault((ServerPlayer p) => p.connection == im.SenderConnection && !p.isBot);
		players.Remove(disconnectedPlayer);
		bool hostDisconnectBeforeStart = disconnectedPlayer != null && disconnectedPlayer.isHost && !started;
		if (players.Count == 0 || reason == "Recreate" || host == null || hostDisconnectBeforeStart)
		{
			s_server.CreateMessage();
			Helpers.debugLog("host left, shutting down server " + name);
			if (Global.showDiagnostics && s_server?.Statistics != null)
			{
				float downloadedBytes = (float)s_server.Statistics.ReceivedBytes / 1000000f;
				float uploadedBytes = (float)s_server.Statistics.SentBytes / 1000000f;
				Helpers.debugLog("Received: " + downloadedBytes.ToString("0.00") + " mb");
				Helpers.debugLog("Sent: " + uploadedBytes.ToString("0.00") + " mb");
			}
			if (reason == "Recreate")
			{
				shutdown("Recreate");
			}
			else
			{
				shutdown("host left, shutting down server.");
			}
		}
		else if (s_server.Connections.Count > 0)
		{
			if (host != null && host.connection == im.SenderConnection)
			{
				host = players.FirstOrDefault((ServerPlayer p) => !p.isBot);
				if (host == null)
				{
					shutdown("All players left, shutting down server.");
					return;
				}
				host.isHost = true;
				foreach (ServerPlayer player2 in players)
				{
					if (player2.isBot)
					{
						player2.connection = host.connection;
					}
				}
				RPC.hostPromotion.sendFromServer(s_server, new byte[1] { (byte)host.id });
				foreach (ServerPlayer player in players.ToList())
				{
					if (player.isBot)
					{
						players.Remove(player);
					}
				}
				periodicPing(s_server);
			}
			if (disconnectedPlayer != null)
			{
				NetOutgoingMessage om = s_server.CreateMessage();
				om.Write((byte)0);
				om.Write("clientdisconnect:" + JsonConvert.SerializeObject(disconnectedPlayer));
				s_server.SendMessage(om, s_server.Connections, NetDeliveryMethod.ReliableOrdered, 0);
			}
		}
		else
		{
			shutdown("All players left, shutting down server.");
		}
	}

	public void processServerMessage(NetIncomingMessage im, RPC rpcTemplate)
	{
		if (rpcTemplate is RPCUpdateStarted)
		{
			started = true;
			nonSpecPlayerCountOnStart = players.Count((ServerPlayer p) => p.isSpectator);
		}
		else if (rpcTemplate is RPCLogWeaponKills)
		{
			logWeaponKills();
		}
		else if (rpcTemplate is RPCReportPlayerRequest)
		{
			string playerName = im.ReadString();
			ServerPlayer player3 = players.FirstOrDefault((ServerPlayer p) => p.name == playerName);
			if (player3 != null)
			{
				NetOutgoingMessage om2 = s_server.CreateMessage();
				om2.Write((byte)RPC.templates.IndexOf(RPC.reportPlayerResponse));
				string reportedPlayerJson = JsonConvert.SerializeObject(new ReportedPlayer(player3.name, player3.connection.RemoteEndPoint?.Address?.ToString(), player3.deviceId));
				om2.Write(reportedPlayerJson);
				s_server.SendMessage(om2, im.SenderConnection, rpcTemplate.netDeliveryMethod, 0);
			}
		}
		else if (rpcTemplate is RPCKickPlayerRequest)
		{
			string kickPlayerJson = im.ReadString();
			RPCKickPlayerJson kickPlayerObj = JsonConvert.DeserializeObject<RPCKickPlayerJson>(kickPlayerJson);
			if (kickPlayerObj.banTimeMinutes > 0)
			{
				string deviceId = kickPlayerObj.deviceId;
				string kickReason = kickPlayerObj.banReason;
				DateTime bannedUntil = DateTime.UtcNow.AddMinutes(kickPlayerObj.banTimeMinutes);
				kickedPlayers.Add(new BanEntry(null, deviceId, kickReason, bannedUntil, 0));
			}
			NetOutgoingMessage om = s_server.CreateMessage();
			om.Write((byte)RPC.templates.IndexOf(RPC.kickPlayerResponse));
			om.Write(kickPlayerJson);
			s_server.SendMessage(om, s_server.Connections, rpcTemplate.netDeliveryMethod, 0);
		}
		else if (rpcTemplate is RPCUpdatePlayer)
		{
			ushort argCount4 = BitConverter.ToUInt16(im.ReadBytes(2), 0);
			byte[] bytes3 = im.ReadBytes(argCount4);
			int playerId3 = bytes3[0];
			int kills = BitConverter.ToUInt16(new byte[2]
			{
				bytes3[1],
				bytes3[2]
			}, 0);
			int deaths = BitConverter.ToUInt16(new byte[2]
			{
				bytes3[3],
				bytes3[4]
			}, 0);
			ServerPlayer player2 = players.FirstOrDefault((ServerPlayer p) => p.id == playerId3);
			if (player2 != null)
			{
				player2.kills = kills;
				player2.deaths = deaths;
				periodicPing(s_server);
			}
		}
		else if (rpcTemplate is RPCAddBot)
		{
			if (players.Count < 12)
			{
				ushort argCount3 = BitConverter.ToUInt16(im.ReadBytes(2), 0);
				byte[] array = im.ReadBytes(argCount3);
				int charNum = array[0];
				int team = array[1];
				if (charNum == 255)
				{
					charNum = Helpers.randomRange(0, 3);
				}
				int? preferredAlliance = null;
				if (team == 0 || team == 1)
				{
					preferredAlliance = team;
				}
				ServerPlayer serverPlayer = new ServerPlayer("BOT", 0, isHost: false, charNum, preferredAlliance, "", im.SenderConnection, host?.startPing);
				addPlayer("BOT", serverPlayer, im.SenderConnection, isBot: true, charNum);
				periodicPing(s_server);
			}
		}
		else if (rpcTemplate is RPCRemoveBot)
		{
			ushort argCount2 = BitConverter.ToUInt16(im.ReadBytes(2), 0);
			byte[] bytes2 = im.ReadBytes(argCount2);
			int playerId2 = bytes2[0];
			players.RemoveAll((ServerPlayer p) => p.id == playerId2);
			periodicPing(s_server);
		}
		else
		{
			if (!(rpcTemplate is RPCMakeSpectator))
			{
				return;
			}
			ushort argCount = BitConverter.ToUInt16(im.ReadBytes(2), 0);
			byte[] bytes = im.ReadBytes(argCount);
			int playerId = bytes[0];
			bool isSpectator = bytes[1] == 0;
			if (isSpectator || players.Count((ServerPlayer p) => !p.isSpectator) < maxPlayers)
			{
				ServerPlayer player = players.FirstOrDefault((ServerPlayer p) => p.id == playerId);
				player.isSpectator = isSpectator;
				periodicPing(s_server, player);
			}
		}
	}

	public void processClientMessage(NetIncomingMessage im, RPC rpcTemplate, byte rpcIndexByte, List<NetConnection> all)
	{
		NetOutgoingMessage om = s_server.CreateMessage();
		if (!rpcTemplate.isString)
		{
			ushort argCount = BitConverter.ToUInt16(im.ReadBytes(2), 0);
			om.Write(rpcIndexByte);
			om.Write(argCount);
			byte[] bytes = im.ReadBytes(argCount);
			byte[] array = bytes;
			foreach (byte b in array)
			{
				om.Write(b);
			}
			if (rpcIndexByte == RPC.templates.IndexOf(RPC.killPlayer))
			{
				int hasOwnerId = bytes[0];
				int killerId = bytes[1];
				int assisterId = bytes[2];
				int? weaponIndex = null;
				ushort? projId = null;
				if (bytes.Length >= 6)
				{
					weaponIndex = bytes[5];
				}
				if (bytes.Length >= 7)
				{
					projId = BitConverter.ToUInt16(new byte[2]
					{
						bytes[6],
						bytes[7]
					}, 0);
				}
				if (hasOwnerId != 0 && weaponIndex.HasValue && projId.HasValue)
				{
					ServerPlayer killer = players.FirstOrDefault((ServerPlayer p) => p.id == killerId);
					ServerPlayer assister = players.FirstOrDefault((ServerPlayer p) => p.id == assisterId);
					if ((killer != null && !killer.isBot) || (assister != null && !assister.isBot))
					{
						addWeaponKillStat(projId, weaponIndex);
					}
				}
			}
			if ((gameMode == "ctf" || gameMode == "team deathmatch") && rpcIndexByte == RPC.templates.IndexOf(RPC.syncTeamScores))
			{
				redScore = bytes[0];
				blueScore = bytes[1];
			}
		}
		else
		{
			string message = im.ReadString();
			om.Write(rpcIndexByte);
			om.Write(message);
			if (rpcIndexByte == RPC.templates.IndexOf(RPC.switchTeam))
			{
				RPCSwitchTeam.getMessageParts(message, out var playerId, out var alliance);
				ServerPlayer player = players.FirstOrDefault((ServerPlayer p) => p.id == playerId);
				if (player != null)
				{
					player.alliance = alliance;
					Helpers.debugLog("Changed alliance of player " + playerId + " to " + alliance);
				}
			}
		}
		if (rpcTemplate.toHostOnly)
		{
			s_server.SendMessage(om, host.connection, rpcTemplate.netDeliveryMethod, 0);
		}
		else if (all.Count > 0)
		{
			s_server.SendMessage(om, all, rpcTemplate.netDeliveryMethod, 0);
		}
	}

	public string getNetcodeString()
	{
		if (netcodeModel == NetcodeModel.FavorAttacker)
		{
			return "A " + netcodeModelPing;
		}
		return "D";
	}

	public void addWeaponKillStat(int? projId, int? weaponIndex)
	{
		if (!projId.HasValue)
		{
			return;
		}
		try
		{
			ProjIds pid = (ProjIds)projId.Value;
			string key = pid.ToString();
			if (pid == ProjIds.Burn)
			{
				key = ((weaponIndex == 4) ? "FireWaveBurn" : ((weaponIndex == 54) ? "MK2NapalmBurn" : ((weaponIndex == 11) ? "RyuenjinBurn" : ((weaponIndex == 27) ? "SpeedBurnerBurn" : ((!weaponIndex.HasValue) ? "BurnUnknown" : "BurnAssist")))));
			}
			if (!weaponKillStats.ContainsKey(key))
			{
				weaponKillStats[key] = 0;
			}
			weaponKillStats[key]++;
		}
		catch
		{
		}
	}

	public void logWeaponKills()
	{
		if (loggedOnce)
		{
			return;
		}
		loggedOnce = true;
		foreach (KeyValuePair<string, int> kvp in weaponKillStats)
		{
			string weaponName = kvp.Key;
			Logger.logEvent("weapon_kills", weaponName, kvp.Value, isServer: false, forceLog: true);
		}
	}
}
