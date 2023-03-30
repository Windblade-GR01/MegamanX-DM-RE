using System;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class HostMenu : IMainMenu
{
	public List<MenuOption> menuOptions;

	public int selectArrowPosY;

	public const int startX = 20;

	public const int startY = 45;

	public const int lineH = 10;

	public const uint fontSize = 24u;

	public MainMenu previous;

	public bool listenForKey;

	public Point mapPos = new Point(178f, 43f);

	public string serverName;

	public bool isOffline;

	public bool isLAN;

	public string localIPAddress;

	public static int prevMapSizeIndex;

	public bool playToDirty;

	public bool timeLimitDirty;

	public string[] mapSizes = new string[3] { "1v1", "Medium", "Large" };

	private List<LevelData> smallMaps = new List<LevelData>();

	private List<LevelData> mediumMaps = new List<LevelData>();

	private List<LevelData> largeMaps = new List<LevelData>();

	private List<LevelData> smallCustomMaps = new List<LevelData>();

	private List<LevelData> mediumCustomMaps = new List<LevelData>();

	private List<LevelData> largeCustomMaps = new List<LevelData>();

	public string errorMessage;

	public bool inGame;

	public bool isMapSelected;

	public int playerCount;

	public string[] mapSortOrder = new string[55]
	{
		"factory_md", "airport_md", "maverickfactory_md", "desertbase_md", "weathercontrol_md", "centralcomputer_1v1", "zerovirus_1v1", "sigma4_1v1", "dopplerlab_1v1", "sigma1_1v1",
		"airport_1v1", "factory_1v1", "hunterbase_1v1", "forest_1v1", "highway", "highway2", "bossroom", "powerplant", "factory", "gallery",
		"tower", "mountain", "ocean", "forest", "forest2", "airport", "sigma", "sigma2", "japetribute_1v1", "training",
		"maverickfactory", "weathercontrol", "dinosaurtank", "deepseabase", "volcaniczone", "robotjunkyard", "desertbase", "desertbase2", "crystalmine", "centralcomputer",
		"xhunter1", "xhunter2", "hunterbase", "highway2", "giantdam", "giantdam2", "weaponsfactory", "frozentown", "aircraftcarrier", "powercenter",
		"shipyard", "quarry", "safaripark", "dopplerlab", "hunterbase2"
	};

	public SavedMatchSettings savedMatchSettings
	{
		get
		{
			if (isOffline)
			{
				return SavedMatchSettings.mainOffline;
			}
			return SavedMatchSettings.mainOnline;
		}
	}

	public int gameModeIndex
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.gameModeIndex;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.gameModeIndex = value;
		}
	}

	public int mapSizeIndex
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.mapSizeIndex;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.mapSizeIndex = value;
		}
	}

	public int mapIndex
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.mapIndex.Value;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.mapIndex = value;
			savedMatchSettings.hostMenuSettings.mapName = selectedLevel.name;
		}
	}

	public int botCount
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.botCount;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.botCount = value;
		}
	}

	public int playTo
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.playTo;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.playTo = value;
		}
	}

	public bool hidden
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.hidden;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.hidden = value;
		}
	}

	public int netcodeModel
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.netcodeModel;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.netcodeModel = value;
		}
	}

	public int netcodeModelUnderPing
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.netcodeModelUnderPing;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.netcodeModelUnderPing = value;
		}
	}

	public bool mirrored
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.mirrored;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.mirrored = value;
		}
	}

	public bool useLoadout
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.useLoadout;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.useLoadout = value;
		}
	}

	public bool isCustomMapPool
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.isCustomMapPool;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.isCustomMapPool = value;
		}
	}

	public bool useCustomMatchSettings
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.useCustomMatchSettings;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.useCustomMatchSettings = value;
		}
	}

	public int team
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.team;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.team = value;
		}
	}

	public int timeLimit
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.timeLimit;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.timeLimit = value;
		}
	}

	public bool fixedCamera
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.fixedCamera;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.fixedCamera = value;
		}
	}

	public bool disableHtSt
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.disableHtSt;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.disableHtSt = value;
		}
	}

	public bool disableVehicles
	{
		get
		{
			return savedMatchSettings.hostMenuSettings.disableVehicles;
		}
		set
		{
			savedMatchSettings.hostMenuSettings.disableVehicles = value;
		}
	}

	public string selectedMapSize
	{
		get
		{
			if (!mapSizes.InRange(mapSizeIndex))
			{
				mapSizeIndex = 0;
			}
			return mapSizes[mapSizeIndex];
		}
	}

	public LevelData selectedLevel
	{
		get
		{
			if (mapIndex < 0)
			{
				mapIndex = currentMapSizePool.Count - 1;
			}
			if (mapIndex >= currentMapSizePool.Count)
			{
				mapIndex = 0;
			}
			return currentMapSizePool[mapIndex];
		}
	}

	public string selectedGameMode
	{
		get
		{
			if (!currentGameModePool.InRange(gameModeIndex))
			{
				gameModeIndex = 0;
			}
			return currentGameModePool[gameModeIndex];
		}
	}

	public LevelData selectedLevelMirrored
	{
		get
		{
			string mirroredKey = selectedLevel.name + "_mirrored";
			return Global.levelDatas.GetValueOrDefault(mirroredKey);
		}
	}

	public List<LevelData> currentMapSizePool
	{
		get
		{
			if (mapSizeIndex == 0)
			{
				if (!isCustomMapPool)
				{
					return smallMaps;
				}
				return smallCustomMaps;
			}
			if (mapSizeIndex == 1)
			{
				if (!isCustomMapPool)
				{
					return mediumMaps;
				}
				return mediumCustomMaps;
			}
			if (mapSizeIndex == 2)
			{
				if (!isCustomMapPool)
				{
					return largeMaps;
				}
				return largeCustomMaps;
			}
			return null;
		}
	}

	public List<string> currentGameModePool => selectedLevel.supportedGameModes;

	private bool isTraining => selectedLevel.isTraining();

	private bool isRace => selectedGameMode == "race";

	private bool is1v1 => selectedLevel.is1v1();

	public bool isHiddenOrLan()
	{
		if (!hidden)
		{
			return isLAN;
		}
		return true;
	}

	public HostMenu(MainMenu mainMenu, Server inGameServer, bool isOffline, bool isLAN)
	{
		inGame = inGameServer != null;
		this.isOffline = isOffline;
		this.isLAN = isLAN;
		if (isLAN)
		{
			hidden = false;
		}
		prevMapSizeIndex = mapSizeIndex;
		if (inGameServer != null)
		{
			playerCount = inGameServer.players.Count;
			netcodeModel = (int)inGameServer.netcodeModel;
			netcodeModelUnderPing = inGameServer.netcodeModelPing;
		}
		else
		{
			playerCount = 5;
		}
		foreach (KeyValuePair<string, LevelData> levelData2 in Global.levelDatas)
		{
			LevelData levelData = levelData2.Value;
			if (levelData.isMirrored || levelData.name.EndsWith("_inverted") || levelData.name == "nodetest")
			{
				continue;
			}
			if (!levelData.isCustomMap)
			{
				if (levelData.is1v1() || levelData.isTraining())
				{
					smallMaps.Add(levelData);
				}
				else if (levelData.isMedium())
				{
					mediumMaps.Add(levelData);
				}
				else if (!levelData.isTraining())
				{
					largeMaps.Add(levelData);
				}
				smallMaps.Sort(mapSortFunc);
				mediumMaps.Sort(mapSortFunc);
				largeMaps.Sort(mapSortFunc);
			}
			else if (levelData.is1v1() || levelData.isTraining())
			{
				smallCustomMaps.Add(levelData);
			}
			else if (levelData.isMedium())
			{
				mediumCustomMaps.Add(levelData);
			}
			else if (!levelData.isTraining())
			{
				largeCustomMaps.Add(levelData);
			}
		}
		if (!string.IsNullOrEmpty(savedMatchSettings.hostMenuSettings.mapName))
		{
			savedMatchSettings.hostMenuSettings.mapIndex = currentMapSizePool.FindIndex((LevelData m) => m.name == savedMatchSettings.hostMenuSettings.mapName);
			if (savedMatchSettings.hostMenuSettings.mapIndex == -1)
			{
				savedMatchSettings.hostMenuSettings.mapIndex = 0;
			}
		}
		else if (!savedMatchSettings.hostMenuSettings.mapIndex.HasValue)
		{
			savedMatchSettings.hostMenuSettings.mapIndex = 0;
		}
		setMenuOptions();
		previous = mainMenu;
		if (inGame)
		{
			serverName = inGameServer.name;
			hidden = inGameServer.hidden;
			botCount = inGameServer.botCount;
		}
		else
		{
			serverName = getRandomServerName();
		}
		isMapSelected = true;
		if (inGame)
		{
			isMapSelected = false;
			LevelData currentLevelData = Global.level.server.getLevelData();
			if (smallMaps.IndexOf(currentLevelData) >= 0)
			{
				mapSizeIndex = 0;
				mapIndex = smallMaps.IndexOf(currentLevelData);
			}
			else if (mediumMaps.IndexOf(currentLevelData) >= 0)
			{
				mapSizeIndex = 1;
				mapIndex = mediumMaps.IndexOf(currentLevelData);
			}
			else if (largeMaps.IndexOf(currentLevelData) >= 0)
			{
				mapSizeIndex = 2;
				mapIndex = largeMaps.IndexOf(currentLevelData);
			}
		}
		if (isOffline && botCount == 0)
		{
			botCount = (is1v1 ? 1 : 7);
		}
	}

	public void setMenuOptions()
	{
		menuOptions = new List<MenuOption>();
		if (!isOffline && !inGame)
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (Global.input.isPressedMenu("menuselectsecondary"))
				{
					Menu.change(new EnterTextMenu("Enter a custom server name", 10, delegate(string text)
					{
						serverName = text;
						Menu.change(this);
					}));
				}
			}, delegate(Point pos, int index)
			{
				string textStr18 = "MATCH NAME: " + serverName;
				float x18 = pos.x;
				float y18 = pos.y;
				bool selected18 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr18, x18, y18, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected18);
			}, "Change Name"));
		}
		menuOptions.Add(new MenuOption(20, 45, delegate
		{
			if (Global.input.isPressedMenu("menuleft"))
			{
				if (isCustomMapPool)
				{
					isCustomMapPool = false;
					mapIndex = 0;
					onMapChange();
				}
			}
			else if (Global.input.isPressedMenu("menuright") && !isCustomMapPool)
			{
				isCustomMapPool = true;
				mapIndex = 0;
				onMapChange();
			}
		}, delegate(Point pos, int index)
		{
			string textStr17 = "MAP POOL: " + (isCustomMapPool ? "Custom" : "Official");
			float x17 = pos.x;
			float y17 = pos.y;
			bool selected17 = index == selectArrowPosY;
			Helpers.drawTextStd(TCat.Option, textStr17, x17, y17, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected17);
		}));
		menuOptions.Add(new MenuOption(20, 45, delegate
		{
			if (Global.input.isPressedMenu("menuleft") && mapSizeIndex > 0)
			{
				onMapSizeChange(mapSizeIndex, --mapSizeIndex);
			}
			else if (Global.input.isPressedMenu("menuright") && mapSizeIndex < mapSizes.Length - 1)
			{
				onMapSizeChange(mapSizeIndex, ++mapSizeIndex);
			}
		}, delegate(Point pos, int index)
		{
			string textStr16 = "MAP SIZE: " + selectedMapSize;
			float x16 = pos.x;
			float y16 = pos.y;
			bool selected16 = index == selectArrowPosY;
			Helpers.drawTextStd(TCat.Option, textStr16, x16, y16, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected16);
		}));
		menuOptions.Add(new MenuOption(20, 45, delegate
		{
			if (Global.input.isPressedMenu("menuleft"))
			{
				mapIndex--;
				if (mapIndex < 0)
				{
					mapIndex = currentMapSizePool.Count - 1;
				}
				onMapChange();
			}
			else if (Global.input.isPressedMenu("menuright"))
			{
				mapIndex++;
				if (mapIndex >= currentMapSizePool.Count)
				{
					mapIndex = 0;
				}
				onMapChange();
			}
			else if (Global.input.isPressedMenu("menuselectsecondary"))
			{
				mapIndex = Helpers.randomRange(0, currentMapSizePool.Count - 1);
				onMapChange();
			}
		}, delegate(Point pos, int index)
		{
			string textStr15 = "MAP: " + (isMapSelected ? selectedLevel.displayName : "[Select]");
			float x15 = pos.x;
			float y15 = pos.y;
			bool selected15 = index == selectArrowPosY;
			Helpers.drawTextStd(TCat.Option, textStr15, x15, y15, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected15);
		}, "Random Map"));
		if (isTraining)
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (Global.input.isPressedMenu("menuleft"))
				{
					useLoadout = false;
				}
				else if (Global.input.isPressedMenu("menuright"))
				{
					useLoadout = true;
				}
			}, delegate(Point pos, int index)
			{
				string textStr14 = "USE LOADOUT: " + Helpers.boolYesNo(useLoadout);
				float x14 = pos.x;
				float y14 = pos.y;
				Color? color11 = Color.White;
				bool selected14 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr14, x14, y14, Alignment.Left, outline: true, 24u, color11, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected14);
			}));
		}
		if (!isTraining)
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (Global.input.isPressedMenu("menuleft") && gameModeIndex > 0)
				{
					gameModeIndex--;
					onModeChange();
				}
				else if (Global.input.isPressedMenu("menuright") && gameModeIndex < currentGameModePool.Count - 1)
				{
					gameModeIndex++;
					onModeChange();
				}
			}, delegate(Point pos, int index)
			{
				string textStr13 = "MODE: " + selectedGameMode;
				float x13 = pos.x;
				float y13 = pos.y;
				Color? color10 = Color.White;
				bool selected13 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr13, x13, y13, Alignment.Left, outline: true, 24u, color10, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected13);
			}));
		}
		if (changeTeamEnabled())
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (changeTeamEnabled())
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						team = 0;
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						team = 1;
					}
				}
			}, delegate(Point pos, int index)
			{
				string textStr12 = "TEAM: " + GameMode.getTeamName(team);
				float x12 = pos.x;
				float y12 = pos.y;
				Color? color9 = (changeTeamEnabled() ? Color.White : Helpers.Gray);
				bool selected12 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr12, x12, y12, Alignment.Left, outline: true, 24u, color9, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected12);
			}));
		}
		if (playToSupported())
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (playToSupported())
				{
					if (Global.input.isPressedOrHeldMenu("menuleft") && playTo > 1)
					{
						playTo--;
						playToDirty = true;
					}
					else if (Global.input.isPressedOrHeldMenu("menuright") && playTo < 100)
					{
						playTo++;
						playToDirty = true;
					}
				}
			}, delegate(Point pos, int index)
			{
				string text2 = "PLAY TO: ";
				if (selectedGameMode == "elimination" || selectedGameMode == "team elimination")
				{
					text2 = "Lives: ";
				}
				string textStr11 = text2 + playTo;
				float x11 = pos.x;
				float y11 = pos.y;
				Color? color8 = (playToSupported() ? Color.White : Helpers.Gray);
				bool selected11 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr11, x11, y11, Alignment.Left, outline: true, 24u, color8, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected11);
			}));
		}
		menuOptions.Add(new MenuOption(20, 45, delegate
		{
			if (Global.input.isPressedOrHeldMenu("menuleft") && botCount > 0)
			{
				botCount--;
				resetCpuDataTeams();
			}
			else if (Global.input.isPressedOrHeldMenu("menuright") && botCount < Math.Max(selectedLevel.maxPlayers - 1, 3))
			{
				botCount++;
				resetCpuDataTeams();
			}
			if (Global.input.isPressedMenu("menuselectsecondary") && botCount > 0)
			{
				Menu.change(new ConfigureCPUMenu(this, botCount, is1v1, isOffline, inGame, inGame, GameMode.isStringTeamMode(selectedGameMode), isHost: true));
			}
		}, delegate(Point pos, int index)
		{
			string textStr10 = "CPU COUNT: " + botCount;
			float x10 = pos.x;
			float y10 = pos.y;
			bool selected10 = index == selectArrowPosY;
			Helpers.drawTextStd(TCat.Option, textStr10, x10, y10, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected10);
		}, "Configure CPUs"));
		if (!isTraining && !isRace)
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (Global.input.isPressedOrHeldMenu("menuleft"))
				{
					timeLimitDirty = true;
					timeLimit--;
					int num = 0;
					if ((selectedGameMode == "control point" || selectedGameMode == "king of the hill" || selectedGameMode == "elimination" || selectedGameMode == "team elimination") && !is1v1)
					{
						num = 1;
					}
					if (timeLimit < num)
					{
						timeLimit = num;
					}
				}
				else if (Global.input.isPressedOrHeldMenu("menuright"))
				{
					timeLimitDirty = true;
					timeLimit++;
					if (timeLimit > 30)
					{
						timeLimit = 30;
					}
				}
			}, delegate(Point pos, int index)
			{
				string textStr9 = "TIME LIMIT: " + ((timeLimit > 0) ? (timeLimit + " minutes") : "None");
				float x9 = pos.x;
				float y9 = pos.y;
				bool selected9 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr9, x9, y9, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected9);
			}));
		}
		if (selectedLevel.canChangeMirror(selectedGameMode))
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (selectedLevel.canChangeMirror(selectedGameMode))
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						mirrored = false;
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						mirrored = true;
					}
				}
			}, delegate(Point pos, int index)
			{
				string textStr8 = "MIRRORED: " + Helpers.boolYesNo(mirrored);
				float x8 = pos.x;
				float y8 = pos.y;
				Color? color7 = (selectedLevel.canChangeMirror(selectedGameMode) ? Color.White : Helpers.Gray);
				bool selected8 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr8, x8, y8, Alignment.Left, outline: true, 24u, color7, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected8);
			}));
		}
		if (selectedLevel.supportsLargeCam)
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (selectedLevel.supportsLargeCam)
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						fixedCamera = false;
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						fixedCamera = true;
					}
				}
			}, delegate(Point pos, int index)
			{
				string textStr7 = "LARGE CAMERA: " + (fixedCamera ? "yes" : "no");
				float x7 = pos.x;
				float y7 = pos.y;
				Color? color6 = (selectedLevel.supportsLargeCam ? Color.White : Helpers.Gray);
				bool selected7 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr7, x7, y7, Alignment.Left, outline: true, 24u, color6, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected7);
			}));
		}
		if (!is1v1)
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (Global.input.isPressedMenu("menuleft"))
				{
					disableHtSt = false;
				}
				else if (Global.input.isPressedMenu("menuright"))
				{
					disableHtSt = true;
				}
			}, delegate(Point pos, int index)
			{
				string textStr6 = "HEART/SUB TANKS: " + (disableHtSt ? "Disabled" : "Enabled");
				float x6 = pos.x;
				float y6 = pos.y;
				Color? color5 = Color.White;
				bool selected6 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr6, x6, y6, Alignment.Left, outline: true, 24u, color5, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected6);
			}));
		}
		if (selectedLevel.supportsVehicles)
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (Global.input.isPressedMenu("menuleft"))
				{
					disableVehicles = false;
				}
				else if (Global.input.isPressedMenu("menuright"))
				{
					disableVehicles = true;
				}
			}, delegate(Point pos, int index)
			{
				string textStr5 = "VEHICLES: " + (disableVehicles ? "Disabled" : "Enabled");
				float x5 = pos.x;
				float y5 = pos.y;
				Color? color4 = Color.White;
				bool selected5 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr5, x5, y5, Alignment.Left, outline: true, 24u, color4, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected5);
			}));
		}
		if (!isOffline && !isLAN)
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (!isOffline)
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						hidden = false;
						setMenuOptions();
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						hidden = true;
						setMenuOptions();
					}
				}
			}, delegate(Point pos, int index)
			{
				string textStr4 = "PRIVATE MATCH: " + (hidden ? "yes" : "no");
				float x4 = pos.x;
				float y4 = pos.y;
				Color? color3 = (isOffline ? Helpers.Gray : Color.White);
				bool selected4 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr4, x4, y4, Alignment.Left, outline: true, 24u, color3, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected4);
			}));
		}
		if (!isOffline)
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (!isOffline)
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						netcodeModel--;
						if (netcodeModel < 0)
						{
							netcodeModel = 0;
						}
						else
						{
							setMenuOptions();
						}
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						netcodeModel++;
						if (netcodeModel > 1)
						{
							netcodeModel = 1;
						}
						else
						{
							setMenuOptions();
						}
					}
				}
			}, delegate(Point pos, int index)
			{
				string textStr3 = "NETCODE: " + Helpers.getNetcodeModelString((NetcodeModel)netcodeModel);
				float x3 = pos.x;
				float y3 = pos.y;
				Color? color2 = (isOffline ? Helpers.Gray : Color.White);
				bool selected3 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr3, x3, y3, Alignment.Left, outline: true, 24u, color2, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected3);
			}));
		}
		if (netcodePingEnabled())
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				if (netcodePingEnabled())
				{
					if (Global.input.isPressedOrHeldMenu("menuleft"))
					{
						netcodeModelUnderPing -= 10;
						if (netcodeModelUnderPing < 10)
						{
							netcodeModelUnderPing = 10;
						}
					}
					else if (Global.input.isPressedOrHeldMenu("menuright"))
					{
						netcodeModelUnderPing += 10;
						if (netcodeModelUnderPing > 500)
						{
							netcodeModelUnderPing = 500;
						}
					}
				}
			}, delegate(Point pos, int index)
			{
				string textStr2 = "FAVOR BELOW PING: " + netcodeModelUnderPing;
				float x2 = pos.x;
				float y2 = pos.y;
				Color? color = (netcodePingEnabled() ? Color.White : Helpers.Gray);
				bool selected2 = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr2, x2, y2, Alignment.Left, outline: true, 24u, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected2);
			}));
		}
		if (isOffline || isHiddenOrLan())
		{
			menuOptions.Add(new MenuOption(20, 45, delegate
			{
				Helpers.menuLeftRightBool(ref savedMatchSettings.hostMenuSettings.useCustomMatchSettings);
				if (Global.input.isPressedMenu("menuselectsecondary"))
				{
					Menu.change(new CustomMatchSettingsMenu(this, inGame, isOffline));
				}
			}, delegate(Point pos, int index)
			{
				string textStr = "CUSTOM SETTINGS: " + Helpers.boolYesNo(useCustomMatchSettings);
				float x = pos.x;
				float y = pos.y;
				bool selected = index == selectArrowPosY;
				Helpers.drawTextStd(TCat.Option, textStr, x, y, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected);
			}, "Configure Custom Settings"));
		}
		for (int i = 0; i < menuOptions.Count; i++)
		{
			menuOptions[i].pos.y = 45 + 10 * i;
		}
	}

	public int mapSortFunc(LevelData a, LevelData b)
	{
		int aIndex = -1;
		int bIndex = -1;
		for (int j = 0; j < mapSortOrder.Length; j++)
		{
			if (a.name.StartsWith(mapSortOrder[j], StringComparison.OrdinalIgnoreCase))
			{
				aIndex = j;
				break;
			}
		}
		for (int i = 0; i < mapSortOrder.Length; i++)
		{
			if (b.name.StartsWith(mapSortOrder[i], StringComparison.OrdinalIgnoreCase))
			{
				bIndex = i;
				break;
			}
		}
		int compareTo = aIndex.CompareTo(bIndex);
		if (compareTo == 0)
		{
			return a.name.CompareTo(b.name);
		}
		return compareTo;
	}

	public string getRandomServerName()
	{
		return "match" + Helpers.randomRange(1, 999);
	}

	public void update()
	{
		if (Global.leaveMatchSignal != null)
		{
			return;
		}
		if (inGame)
		{
			botCount = Helpers.clamp(botCount, 0, 10 - Global.level.players.Count((Player p) => !p.isBot));
		}
		if (string.IsNullOrEmpty(errorMessage))
		{
			Helpers.menuUpDown(ref selectArrowPosY, 0, menuOptions.Count - 1);
		}
		if (Global.input.isPressedMenu("menuselectprimary"))
		{
			if (!string.IsNullOrEmpty(errorMessage))
			{
				errorMessage = null;
				return;
			}
			if (inGame && !isMapSelected)
			{
				errorMessage = "Please select a map.";
				return;
			}
			if (selectedLevel.isTraining() && !isOffline && !isHiddenOrLan())
			{
				errorMessage = "Can't select training in public matches.";
				return;
			}
			if (!selectedLevel.isCustomMap && !isOffline && !isHiddenOrLan() && selectedGameMode == "race")
			{
				errorMessage = "Race only in private match or custom maps.";
				return;
			}
			if (isLAN)
			{
				localIPAddress = LANIPHelper.GetLocalIPAddress();
				if (string.IsNullOrEmpty(localIPAddress))
				{
					errorMessage = "Couldn't get LAN IP address.";
					return;
				}
			}
			if (inGame && !Global.level.is1v1())
			{
				completeAction();
			}
			else
			{
				Menu.change(new SelectCharacterMenu(this, is1v1, isOffline, inGame, inGame, GameMode.isStringTeamMode(selectedGameMode), isHost: true, completeAction));
			}
		}
		else if (string.IsNullOrEmpty(errorMessage))
		{
			menuOptions[selectArrowPosY].update();
			if (Global.input.isPressedMenu("menuback") && !inGame)
			{
				Global.serverClient = null;
				Menu.change(previous);
			}
		}
	}

	public CustomMatchSettings getCustomMatchSettings()
	{
		if (Global.quickStart)
		{
			return null;
		}
		if (!isHiddenOrLan() && !isOffline)
		{
			return null;
		}
		if (useCustomMatchSettings)
		{
			return savedMatchSettings.customMatchSettings;
		}
		return null;
	}

	public void completeAction()
	{
		if (inGame)
		{
			Server oldServer = Global.level.server;
			Server server = new Server(oldServer.gameVersion, oldServer.region, serverName, selectedLevel.name, selectedLevel.shortName, selectedGameMode, playTo, botCount, oldServer.maxPlayers, timeLimit, fixedCamera, hidden, (NetcodeModel)netcodeModel, netcodeModelUnderPing, isLAN, mirrored, useLoadout, Global.checksum, selectedLevel.checksum, selectedLevel.customMapUrl, savedMatchSettings.extraCpuCharData, getCustomMatchSettings(), disableHtSt, disableVehicles);
			Global.leaveMatchSignal = new LeaveMatchSignal(LeaveMatchScenario.Recreate, server, null);
		}
		else if (!isOffline)
		{
			Server serverData = new Server(region: (!isLAN) ? Options.main.getRegion() : new Region("LAN", localIPAddress), gameVersion: Global.version, name: serverName, level: selectedLevel.name, shortLevelName: selectedLevel.shortName, gameMode: selectedGameMode, playTo: playTo, botCount: botCount, maxPlayers: 10, timeLimit: timeLimit, fixedCamera: fixedCamera, hidden: hidden, netcodeModel: (NetcodeModel)netcodeModel, netcodeModelPing: netcodeModelUnderPing, isLAN: isLAN, mirrored: mirrored, useLoadout: useLoadout, gameChecksum: Global.checksum, customMapChecksum: selectedLevel.checksum, customMapUrl: selectedLevel.customMapUrl, extra1v1CpuCharData: savedMatchSettings.extraCpuCharData, customMatchSettings: getCustomMatchSettings(), disableHtSt: disableHtSt, disableVehicles: disableVehicles);
			createServer(SelectCharacterMenu.playerData.charNum, serverData, team, isRecreate: false, previous, out errorMessage);
		}
		else
		{
			createOfflineMatch();
		}
		if (!string.IsNullOrEmpty(errorMessage))
		{
			Menu.change(new ErrorMenu(errorMessage, this, inGame));
			errorMessage = null;
		}
	}

	public static void createServer(int charNum, Server serverData, int? hostTeam, bool isRecreate, IMainMenu menu, out string errorMessage)
	{
		serverData.name = serverData.name.Trim();
		errorMessage = null;
		if (string.IsNullOrWhiteSpace(serverData.name))
		{
			errorMessage = "Error: Empty match name.";
			return;
		}
		string playerName = Options.main.playerName;
		CreateServerResponse response = Global.matchmakingQuerier.createServer(serverData);
		if (response.server != null)
		{
			ServerPlayer inputServerPlayer = new ServerPlayer(playerName, -1, isHost: true, charNum, hostTeam, Global.deviceId, null, serverData.region.getPing());
			Global.serverClient = ServerClient.Create(serverData.region.ip, serverData.name, response.server.port, inputServerPlayer, out var joinServerResponse, out var error);
			if (Global.serverClient == null)
			{
				Menu.change(new ErrorMenu(new string[2] { error, "Please try recreating match." }, new HostMenu(new MainMenu(), null, isOffline: false, serverData.isLAN)));
			}
			else
			{
				Menu.change(new WaitMenu(menu, joinServerResponse.server, isRecreate));
			}
		}
		else
		{
			errorMessage = response.failReason;
			if (string.IsNullOrEmpty(errorMessage) && serverData.region.name == "LAN")
			{
				errorMessage = "Could not connect to LAN Relay Server.";
			}
		}
	}

	public void createOfflineMatch()
	{
		ServerPlayer me = new ServerPlayer(Options.main.playerName, 0, isHost: true, SelectCharacterMenu.playerData.charNum, team, Global.deviceId, null, 0);
		if (GameMode.isStringTeamMode(selectedGameMode))
		{
			me.alliance = team;
		}
		string gameMode = selectedGameMode;
		if (selectedLevel.isTraining())
		{
			playTo = 9999;
			gameMode = "deathmatch";
		}
		Server localServer = new Server(Global.version, null, null, selectedLevel.name, selectedLevel.shortName, gameMode, playTo, botCount, selectedLevel.maxPlayers, timeLimit, fixedCamera, hidden: false, (NetcodeModel)netcodeModel, netcodeModelUnderPing, isLAN, mirrored, useLoadout, Global.checksum, selectedLevel.checksum, selectedLevel.customMapUrl, savedMatchSettings.extraCpuCharData, getCustomMatchSettings(), disableHtSt, disableVehicles);
		localServer.players = new List<ServerPlayer> { me };
		Global.level = new Level(localServer.getLevelData(), SelectCharacterMenu.playerData, localServer.extraCpuCharData, joinedLate: false);
		Global.level.startLevel(localServer, joinedLate: false);
	}

	public void onMapSizeChange(int prevMapSizeIndex, int newMapSizeIndex)
	{
		playToDirty = false;
		timeLimitDirty = false;
		mapIndex = 0;
		gameModeIndex = 0;
		if (prevMapSizeIndex != 0 && newMapSizeIndex == 0)
		{
			netcodeModel = 1;
			playTo = 1;
		}
		if (prevMapSizeIndex == 0 && newMapSizeIndex != 0)
		{
			netcodeModel = 0;
			removeMaverickCpuDatas();
		}
		if (!isOffline && is1v1)
		{
			botCount = 0;
		}
		onMapChange();
	}

	public void onMapChange()
	{
		isMapSelected = true;
		string oldSelectedGameMode = selectedGameMode;
		gameModeIndex = currentGameModePool.IndexOf(selectedGameMode);
		if (gameModeIndex == -1)
		{
			gameModeIndex = 0;
		}
		if (selectedGameMode != oldSelectedGameMode)
		{
			onModeChange();
		}
		if (selectedLevel.isTraining())
		{
			timeLimit = 0;
			removeMaverickCpuDatas();
		}
		if (!selectedLevel.supportsLargeCam)
		{
			fixedCamera = false;
		}
		else if (selectedLevel.defaultLargeCam)
		{
			fixedCamera = true;
		}
		else
		{
			fixedCamera = false;
		}
		if (isOffline)
		{
			if (selectedLevel.is1v1() || selectedLevel.isTraining())
			{
				botCount = 1;
			}
			else if (selectedLevel.isMedium())
			{
				botCount = 3;
			}
			else
			{
				botCount = 9;
			}
		}
		setPlayToAndTimeLimitBasedOnGameMode();
		setMirroredBasedOnMapAndGameMode();
		setMirroredBasedOnMap();
		setMenuOptions();
	}

	private void removeMaverickCpuDatas()
	{
		foreach (PlayerCharData cpuData in savedMatchSettings.extraCpuCharData.cpuDatas)
		{
			if (cpuData.charNum > 4)
			{
				cpuData.charNum = 4;
			}
		}
	}

	private void resetCpuDataTeams()
	{
		foreach (PlayerCharData cpuData in savedMatchSettings.extraCpuCharData.cpuDatas)
		{
			cpuData.alliance = -1;
		}
	}

	public void onModeChange()
	{
		playToDirty = false;
		timeLimitDirty = false;
		setPlayToAndTimeLimitBasedOnGameMode();
		setMirroredBasedOnMapAndGameMode();
		setMirroredBasedOnMap();
		setMenuOptions();
	}

	public void setPlayToAndTimeLimitBasedOnGameMode()
	{
		if (selectedGameMode == "deathmatch")
		{
			if (!playToDirty)
			{
				if (playerCount <= 2)
				{
					playTo = 10;
				}
				else if (playerCount == 3)
				{
					playTo = 15;
				}
				else if (playerCount == 4)
				{
					playTo = 20;
				}
				else if (playerCount == 5)
				{
					playTo = 25;
				}
				else if (playerCount == 6)
				{
					playTo = 25;
				}
				else if (playerCount == 7)
				{
					playTo = 30;
				}
				else if (playerCount == 8)
				{
					playTo = 30;
				}
				else if (playerCount == 9)
				{
					playTo = 40;
				}
				else if (playerCount >= 10)
				{
					playTo = 40;
				}
			}
			timeLimit = 0;
		}
		else if (selectedGameMode == "team deathmatch")
		{
			if (!playToDirty)
			{
				if (playerCount <= 3)
				{
					playTo = 15;
				}
				else if (playerCount == 4)
				{
					playTo = 25;
				}
				else if (playerCount == 5)
				{
					playTo = 30;
				}
				else if (playerCount == 6)
				{
					playTo = 50;
				}
				else if (playerCount == 7)
				{
					playTo = 50;
				}
				else if (playerCount == 8)
				{
					playTo = 75;
				}
				else if (playerCount == 9)
				{
					playTo = 75;
				}
				else if (playerCount >= 10)
				{
					playTo = 75;
				}
			}
			timeLimit = 0;
		}
		else if (selectedGameMode == "elimination")
		{
			if (!playToDirty)
			{
				if (is1v1)
				{
					playTo = 1;
				}
				else
				{
					playTo = 3;
				}
			}
			timeLimit = 7;
		}
		else if (selectedGameMode == "team elimination")
		{
			if (!playToDirty)
			{
				if (is1v1)
				{
					playTo = 1;
				}
				else
				{
					playTo = 3;
				}
			}
			timeLimit = 7;
		}
		else if (selectedGameMode == "ctf")
		{
			if (!playToDirty)
			{
				playTo = 3;
			}
			timeLimit = 10;
		}
		else if (selectedGameMode == "control point")
		{
			timeLimit = 7;
		}
		else if (selectedGameMode == "king of the hill")
		{
			timeLimit = 5;
		}
	}

	public void setMirroredBasedOnMapAndGameMode()
	{
		if (selectedGameMode == "ctf" || selectedGameMode == "king of the hill")
		{
			if (selectedLevel.supportedGameModesToMirrorSupport[selectedGameMode].mirrored)
			{
				mirrored = true;
			}
			else
			{
				mirrored = false;
			}
		}
		else if (selectedLevel.supportedGameModesToMirrorSupport[selectedGameMode].nonMirrored)
		{
			mirrored = false;
		}
		else
		{
			mirrored = true;
		}
	}

	public void setMirroredBasedOnMap()
	{
		if (selectedLevel.mirroredOnly)
		{
			mirrored = true;
		}
		else if (!selectedLevel.supportsMirrored)
		{
			mirrored = false;
		}
	}

	public void setBotCounts()
	{
		if (isOffline)
		{
			botCount = selectedLevel.maxPlayers - 1;
		}
	}

	public bool changeTeamEnabled()
	{
		if (isOffline && GameMode.isStringTeamMode(selectedGameMode))
		{
			return !inGame;
		}
		return false;
	}

	private bool netcodePingEnabled()
	{
		if (!isOffline)
		{
			return netcodeModel == 0;
		}
		return false;
	}

	private bool playToSupported()
	{
		if (selectedGameMode != "control point" && selectedGameMode != "king of the hill" && !isTraining)
		{
			return !isRace;
		}
		return false;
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
		string titleText = "";
		DrawWrappers.DrawTextureHUD(selectedLevel.getMapThumbnail(), mapPos.x, mapPos.y);
		titleText = (inGame ? "Create Mext Match" : (isOffline ? "VS. CPU" : ((!isLAN) ? "CREATE MATCH" : "HOST LAN")));
		Helpers.drawTextStd(TCat.Title, titleText, Global.halfScreenW, 20f, Alignment.Center, outline: true, 48u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Center);
		int i = 0;
		foreach (MenuOption menuOption in menuOptions)
		{
			menuOption.render(menuOption.pos, i++);
		}
		string msg = (inGame ? "[X]: Next, [ESC]: Menu" : ((!isOffline) ? "[X]: Next, [C]: Change Name, [Z]: Back" : "[X]: Next, [Z]: Back"));
		Helpers.drawTextStd(TCat.BotHelp, msg, 149f, 210f, Alignment.Center, outline: true, 24u);
		Helpers.drawTextStd(TCat.BotHelp, "Left/Right: Change setting", 149f, 200f, Alignment.Center, outline: true, 24u);
		if (!string.IsNullOrEmpty(menuOptions[selectArrowPosY].configureMessage))
		{
			Helpers.drawTextStd(TCat.BotHelp, "[C]: " + menuOptions[selectArrowPosY].configureMessage, 149f, 190f, Alignment.Center, outline: true, 24u);
		}
		if (errorMessage != null)
		{
			float top = 89.6f;
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0, 224), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd(errorMessage, 149f, top, Alignment.Center, outline: true, 24u);
			Helpers.drawTextStd(Helpers.controlText("Press [X] to continue"), 149f, 20f + top, Alignment.Center, outline: true, 24u);
		}
	}
}
