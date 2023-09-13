using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using DeviceId;
using DeviceId.Encoders;
using DeviceId.Formatters;
using Newtonsoft.Json;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace MMXOnline;

public static class Global
{
	public static int maxScrap = 999;
	
	public static int quickStartCharNum = 4;

	public static int quickStartBotCharNum = 0;

	public static bool _quickStart = false;

	public static string quickStartMap = "training";

	public static bool quickStartMirrored = false;

	public static int quickStartTrainingBotCount = 1;

	public static string quickStartTrainingGameMode = "deathmatch";

	public static bool spawnTrainingHealth = true;

	public static bool underwaterTraining = false;

	public static bool quickStartTrainingLoadout = true;

	public static bool disableBackwalls = true;

	public static bool quickStartDisableVehiclesTraining = true;

	public static string quickStartGameMode = "deathmatch";

	public static int quickStartBotCount = 0;

	public static int quickStartPlayTo = 40;

	public static int quickStartTeam = 1;

	public static bool quickStartDisableVehicles = false;

	public static bool quickStartFixedCam = false;

	public static int? quickStartSpawn = null;

	public static int? quickStartSameChar = null;

	public static int? quickStartMechNum = 0;

	public static bool? quickStartVileMK2 = false;

	public static bool? quickStartVileMK5 = false;

	public static string overrideSpawnPoint = null;

	public static bool quickStartOnline = false;

	public static string quickStartOnlineMap = "training";

	public static string quickStartOnlineGameMode = "ctf";

	public static NetcodeModel quickStartNetcodeModel = NetcodeModel.FavorAttacker;

	public static int quickStartNetcodePing = 500;

	public static int quickStartOnlineHostCharNum = 2;

	public static int quickStartOnlineClientCharNum = 0;

	public static int quickStartOnlineHostSound = 0;

	public static int quickStartOnlineHostMusic = 0;

	public static int quickStartOnlineClientSound = 1;

	public static int quickStartOnlineClientMusic = 1;

	public static int quickStartOnlineBotCount = 1;

	public static float simulatedLatency = 0f;

	public static float simulatedPacketLoss = 0f;

	public static float simulatedDuplicates = 0f;

	public static bool? overrideFullscreen = null;

	public static int? overrideAimMode = null;

	public static bool? autoFire = false;

	public static bool quickStartDisableHtSt = false;

	public static bool maverickWallClimb = false;

	public static bool debug = false;

	public static bool showHitboxes = false;

	public static bool showGridHitboxes = false;

	public static bool showAIDebug = false;

	public static bool debugDrop = false;

	public static bool debugCharMovement = false;

	public static int calledPerFrame = 0;

	public static int collisionCalls = 0;

	public static string debugString1 = "";

	public static string debugString2 = "";

	public static string debugString3 = "";

	public static bool skipCharWepSel = false;

	public static bool showDiagnostics = false;

	public static bool debugDNACores = false;

	public static bool breakpoint = false;

	public static int? overrideFPS = 60;

	public static bool disableShaderOverride = false;

	public static bool? useOptimizedAssetsOverride;

	public static bool useLocalIp = true;

	public static bool testDocumentsInDebug;

	public static int? fontTypeOverride = null;

	public static bool shouldAiAutoRevive;

	public static bool overrideDrawCursorChar = false;

	public static bool overrideDrawName = false;

	public static bool overrideDrawHealth = false;

	public static decimal version = 19.12m;

	public static bool hideMouse = false;

	public static int randomTipIndex = 0;

	public const int maxUnconnectedMTUSize = 8191;

	public static HashSet<string> shadersFailed = new HashSet<string>();

	public static bool shadersNotSupported;

	public static Dictionary<string, LevelData> levelDatas = new Dictionary<string, LevelData>();

	public static Dictionary<string, Texture> textures = new Dictionary<string, Texture>();

	public static Dictionary<string, Texture[,]> mapTextures = new Dictionary<string, Texture[,]>();

	public static Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

	public static Dictionary<string, SoundBufferWrapper> soundBuffers = new Dictionary<string, SoundBufferWrapper>();

	public static Dictionary<string, SoundBufferWrapper> voiceBuffers = new Dictionary<string, SoundBufferWrapper>();

	public static Dictionary<string, SoundBufferWrapper> charSoundBuffers = new Dictionary<string, SoundBufferWrapper>();

	public static Dictionary<string, MusicWrapper> musics = new Dictionary<string, MusicWrapper>();

	public static Dictionary<string, Shader> shaders = new Dictionary<string, Shader>();

	public static Dictionary<string, ShaderWrapper> shaderWrappers = new Dictionary<string, ShaderWrapper>();

	public static Dictionary<string, string> shaderCodes = new Dictionary<string, string>();

	private static List<string> _spriteNames;

	private static List<string> _soundNames;

	public static Dictionary<string, string> spriteAliases = new Dictionary<string, string>
	{
		{ "chillp_fall", "chillp_enter" },
		{ "chillp_jump", "chillp_exit" },
		{ "chillp_die", "chillp_hurt" },
		{ "sparkm_fall", "sparkm_enter" },
		{ "sparkm_jump", "sparkm_exit" },
		{ "sparkm_die", "sparkm_hurt" },
		{ "armoreda_roll", "armoreda_na_roll" },
		{ "armoreda_fall", "armoreda_enter" },
		{ "armoreda_jump", "armoreda_exit" },
		{ "armoreda_die", "armoreda_hurt" },
		{ "armoreda_na_die", "armoreda_na_hurt" },
		{ "launcho_fall", "launcho_enter" },
		{ "launcho_jump", "launcho_exit" },
		{ "launcho_die", "launcho_hurt" },
		{ "boomerk_fall", "boomerk_enter" },
		{ "boomerk_jump", "boomerk_exit" },
		{ "boomerk_die", "boomerk_hurt" },
		{ "stingc_fall", "stingc_enter" },
		{ "stingc_jump", "stingc_exit" },
		{ "stingc_die", "stingc_hurt" },
		{ "storme_fall", "storme_enter" },
		{ "storme_jump", "storme_exit" },
		{ "storme_die", "storme_hurt" },
		{ "flamem_fall", "flamem_enter" },
		{ "flamem_jump", "flamem_exit" },
		{ "flamem_die", "flamem_hurt" },
		{ "velg_fall", "velg_enter" },
		{ "velg_jump", "velg_exit" },
		{ "velg_die", "velg_hurt" },
		{ "sigma2_viral_enter", "sigma2_viral_possess,sigma2_viral_exit" },
		{ "wsponge_fall", "wsponge_enter" },
		{ "wsponge_jump", "wsponge_exit" },
		{ "wsponge_die", "wsponge_hurt" },
		{ "wheelg_fall", "wheelg_enter" },
		{ "wheelg_jump", "wheelg_exit" },
		{ "wheelg_die", "wheelg_hurt" },
		{ "bcrab_fall", "bcrab_enter" },
		{ "bcrab_jump", "bcrab_exit" },
		{ "bcrab_die", "bcrab_hurt" },
		{ "fstag_fall", "fstag_enter" },
		{ "fstag_jump", "fstag_exit" },
		{ "fstag_die", "fstag_hurt" },
		{ "morphm_fall", "morphm_enter" },
		{ "morphm_jump", "morphm_exit" },
		{ "morphm_die", "morphm_hurt" },
		{ "morphmc_fall", "morphmc_enter" },
		{ "morphmc_jump", "morphmc_exit" },
		{ "morphmc_die", "morphmc_hurt" },
		{ "morphmc_idle", "morphmc_latch" },
		{ "magnac_fall", "magnac_enter" },
		{ "magnac_jump", "magnac_exit" },
		{ "csnail_fall", "csnail_enter" },
		{ "csnail_jump", "csnail_exit" },
		{ "overdriveo_fall", "overdriveo_enter" },
		{ "overdriveo_jump", "overdriveo_exit" },
		{ "overdriveo_die", "overdriveo_hurt" },
		{ "fakezero_fall", "fakezero_enter" },
		{ "fakezero_jump", "fakezero_exit" },
		{ "fakezero_die", "fakezero_hurt" },
		{ "bbuffalo_fall", "bbuffalo_enter" },
		{ "bbuffalo_jump", "bbuffalo_exit" },
		{ "tseahorse_fall", "tseahorse_enter" },
		{ "tseahorse_jump", "tseahorse_exit" },
		{ "tunnelr_fall", "tunnelr_enter" },
		{ "tunnelr_jump", "tunnelr_exit" },
		{ "voltc_fall", "voltc_enter" },
		{ "voltc_jump", "voltc_exit" },
		{ "crushc_fall", "crushc_enter" },
		{ "crushc_jump", "crushc_exit" },
		{ "neont_fall", "neont_enter" },
		{ "neont_jump", "neont_exit" },
		{ "gbeetle_fall", "gbeetle_enter" },
		{ "gbeetle_jump", "gbeetle_exit" },
		{ "bhornet_fall", "bhornet_enter" },
		{ "bhornet_jump", "bhornet_exit" },
		{ "drdoppler_jump", "drdoppler_exit" },
		{ "sigma3_kaiser_idle_body", "sigma3_kaiser_taunt_body" },
		{ "sigma3_kaiser_empty", "sigma3_kaiser_empty_fadeout" },
		{ "vilemk5_fall_shoot", "vilemk5_jump_shoot" },

		{ "vile_dash_grab", "vile_dash_grab_st" },
		{ "vilemk2_dash_grab", "vilemk2_dash_grab_st" },
		{ "vilemk5_dash_grab", "vilemk5_dash_grab_st" },

		{ "mmx_die", "mmx_air_stunned" },
		{ "zero_die", "zero_air_stunned" },
		{ "axl_die", "axl_air_stunned" },
		{ "vile_die", "vile_air_stunned" },
		{ "vilemk2_die", "vilemk2_air_stunned" },
		{ "vilemk5_die", "vilemk5_air_stunned" },		
		{ "sigma_die", "sigma_air_stunned" },
		{ "sigma2_die", "sigma2_air_stunned" },
		{ "sigma3_die", "sigma3_air_stunned" },
	};

	private static MatchmakingQuerier _matchmakingQuerier;

	public static string exeModDisplayName = "hyperDm v0.21a";
	public static string exeModName {
		get { return "[" + exeModDisplayName + "] ";}
	}

	private static string prFileChecksumBlob = "";

	public static string fileChecksumBlob {
		get { return exeModName + prFileChecksumBlob;}
		set { prFileChecksumBlob = value.Replace(exeModName, ""); }
	}

	private static string prChecksum = "";

	public static string checksum  {
		get { return  exeModName + prChecksum;}
		set { prChecksum = value.Replace(exeModName, ""); }
	}

	public static string prProdChecksum  = "B8C035D4CF3424045446A7C0F3990334";

	public static string prodChecksum {
		get { return  exeModName + prProdChecksum;}
		set { prProdChecksum = value.Replace(exeModName, ""); }
	}

	public static string assetPath = "./";

	public static string writePath = "";

	public static float lastFrameProcessTime;

	public static List<float> lastFrameProcessTimes = new List<float>(120);

	public static List<long> lastFramePacketIncreases = new List<long>(120);

	public static List<long> last10SecondsPacketsReceived = new List<long>();

	public static long packetTotal1SecondAgo;

	public const int fpsCap = 60;

	public static float currentFPS = 60f;

	public static float crystalSlowAmount = 1f;

	private static float _spf = 1f / 60f;

	public static float spf2 = 1f / 60f;

	public static float time;

	public static int frameCount = 0;

	public static bool paused = false;

	public const int maxPlayerNameLength = 10;

	public static Point startPos;

	public static Input input;

	public static bool once = false;

	public static bool isMouseLocked;

	public static int defaultMusicVolume = 50;

	public static List<SoundWrapper> sounds = new List<SoundWrapper>();

	public static MusicWrapper music = null;

	public static int defaultThresholdPing = 200;

	public static Level level;

	public static ServerClient serverClient;

	public static LeaveMatchSignal leaveMatchSignal;

	public const int basePort = 14242;

	public static bool firstTimeVersionCheck = false;

	public static string encryptionKey;

	public static List<BanEntry> banList = new List<BanEntry>();

	public static bool checkBan;

	public static BanEntry banEntry;

	private static string _deviceId;

	public const int maxServers = 5;

	public const int tickRate = 2;

	public const int defFlinch = 26;

	public const int halfFlinch = 13;

	public const int miniFlinch = 1;

	public static bool ignoreUpgradeChecks;

	private static List<Region> _regions;

	public static List<Region> lanRegions = new List<Region>();

	public static Task mainStartupNetworkTask;

	public static Task regionPingTask;

	public static decimal serverVersion = decimal.MaxValue;

	public static decimal officialServerVersion = decimal.MaxValue;

	public static decimal githubServerVersion = decimal.MaxValue;

	public static RenderWindow window;

	public static bool fullscreen;

	public static RenderTexture renderTexture;

	public static RenderTexture screenRenderTexture;

	public static RenderTexture srtBuffer1;

	public static RenderTexture srtBuffer2;

	public static RenderTexture radarRenderTexture;

	public static RenderTexture screenRenderTextureS;

	public static RenderTexture srtBuffer1S;

	public static RenderTexture srtBuffer2S;

	public static RenderTexture screenRenderTextureL;

	public static RenderTexture srtBuffer1L;

	public static RenderTexture srtBuffer2L;

	public static View view;

	public static View backgroundView;

	public static uint screenW = 298u; // 398u;

	public static uint screenH = 224u;

	public static uint halfScreenW = Global.screenW / 2; //149u;

	public static uint halfScreenH = screenH/2;

	public static uint windowW;

	public static uint windowH;

	public static int viewSize = 1;

	public static bool quickStart
	{
		get
		{
			if (_quickStart)
			{
				return !quickStartOnline;
			}
			return false;
		}
	}

	public static bool anyQuickStart
	{
		get
		{
			if (!_quickStart)
			{
				return quickStartOnline;
			}
			return true;
		}
	}

	public static List<string> spriteNames
	{
		get
		{
			if (_spriteNames == null)
			{
				_spriteNames = new List<string>();
				foreach (KeyValuePair<string, Sprite> kvp in sprites)
				{
					if (string.IsNullOrEmpty(kvp.Value.customMapName))
					{
						_spriteNames.Add(kvp.Key);
					}
				}
				_spriteNames.Sort(Helpers.invariantStringCompare);
			}
			return _spriteNames;
		}
	}

	public static List<string> soundNames
	{
		get
		{
			if (_soundNames == null)
			{
				_soundNames = soundBuffers.Keys.ToList();
				_soundNames.Sort(Helpers.invariantStringCompare);
			}
			return _soundNames;
		}
	}

	public static MatchmakingQuerier matchmakingQuerier
	{
		get
		{
			if (_matchmakingQuerier == null)
			{
				_matchmakingQuerier = new MatchmakingQuerier();
			}
			return _matchmakingQuerier;
		}
	}

	public static float spf
	{
		get
		{
			if (crystalSlowAmount != 1f)
			{
				return _spf * crystalSlowAmount;
			}
			return _spf;
		}
		set
		{
			_spf = value;
		}
	}

	public static bool isOffline => serverClient == null;

	public static bool isHost
	{
		get
		{
			if (level != null)
			{
				return level.isHost;
			}
			return false;
		}
	}

	public static bool isChatBanned
	{
		get
		{
			if (banEntry != null)
			{
				return banEntry.banType == 1;
			}
			return false;
		}
	}

	public static string deviceId
	{
		get
		{
			if (_deviceId == null)
			{
				try
				{
					_deviceId = new DeviceIdBuilder().AddMachineName().AddMacAddress().UseFormatter(new HashDeviceIdFormatter(() => SHA256.Create(), new Base64UrlByteArrayEncoder()))
						.ToString();
				}
				catch (Exception ex3)
				{
					Logger.logException(ex3, isServer: false, "DeviceIdAttempt1", forceLog: true);
					try
					{
						_deviceId = new DeviceIdBuilder().AddMachineName().AddUserName().AddOsVersion()
							.UseFormatter(new HashDeviceIdFormatter(() => SHA256.Create(), new Base64UrlByteArrayEncoder()))
							.ToString();
					}
					catch (Exception ex2)
					{
						_deviceId = "";
						Logger.logException(ex2, isServer: false, "DeviceIdAttempt2", forceLog: true);
						if (Options.main.isDeveloperConsoleEnabled())
						{
							Logger.LogFatalException(ex2);
						}
					}
				}
			}
			return _deviceId;
		}
	}

	public static List<Region> regions
	{
		get
		{
			if (_regions == null)
			{
				if (debug && useLocalIp)
				{
					_regions = new List<Region>
					{
						new Region("LAN", LANIPHelper.GetLocalIPAddress())
					};
				}
				else
				{
					_regions = new List<Region>
					{
						new Region("LAN", LANIPHelper.GetLocalIPAddress()),
						new Region("Ruben(BR)", "26.219.221.98")
					};

					string text = Helpers.ReadFromFile("./region.txt");
					if (!string.IsNullOrEmpty(text))
					{
						Region region = JsonConvert.DeserializeObject<Region>(text);
						if (!string.IsNullOrEmpty(region.url)) {
							region.ip = System.Net.Dns.GetHostAddresses(region.url)[0].ToString();
						}
						if (string.IsNullOrEmpty(region.name) || string.IsNullOrEmpty(region.ip))
						{
							throw new Exception("region.txt has missing fields.");
						}
						if (!region.ip.IsValidIpAddress())
						{
							throw new Exception("region.txt has invalid ip.");
						}
						_regions.Add(region);
						ignoreUpgradeChecks = true;
					}
				}
			}
			return _regions;
		}
	}

	public static uint viewScreenW => (uint)(screenW * viewSize);

	public static uint viewScreenH => (uint)(screenH * viewSize);

	public static uint halfViewScreenW => viewScreenW / 2u;

	public static uint halfViewScreenH => viewScreenH / 2u;

	public static void promptDebugSettings()
	{
	}

	public static void Init()
	{
		spf = 1f / 60f;
		if (!debug)
		{
			showDiagnostics = false;
			_quickStart = false;
			quickStartOnline = false;
			quickStartSpawn = null;
			showHitboxes = false;
			showGridHitboxes = false;
			debugDrop = false;
			debugCharMovement = false;
			skipCharWepSel = false;
			simulatedLatency = 0f;
			simulatedPacketLoss = 0f;
			simulatedDuplicates = 0f;
			overrideFullscreen = null;
			overrideAimMode = null;
			autoFire = null;
			overrideFPS = null;
			quickStartMechNum = null;
			quickStartVileMK2 = null;
			spawnTrainingHealth = true;
			disableBackwalls = false;
			quickStartFixedCam = false;
			quickStartSameChar = null;
			breakpoint = false;
			disableShaderOverride = false;
			useOptimizedAssetsOverride = null;
			useLocalIp = false;
			quickStartTrainingLoadout = false;
			quickStartDisableHtSt = false;
			fontTypeOverride = 0;
			shouldAiAutoRevive = false;
			overrideDrawCursorChar = false;
			overrideDrawName = false;
			overrideDrawHealth = false;
			overrideSpawnPoint = null;
		}
	}

	public static void cheats()
	{
		if (level == null)
		{
			return;
		}
		input.isPressed(Keyboard.Key.F1);
		if (input.isPressed(Keyboard.Key.F2))
		{
			showHitboxes = !showHitboxes;
		}
		if (input.isPressed(Keyboard.Key.F3))
		{
			showGridHitboxes = !showGridHitboxes;
		}
		if (input.isPressed(Keyboard.Key.F4))
		{
			level?.mainPlayer?.forceKill();
		}
		if (input.isPressed(Keyboard.Key.F5))
		{
			showDiagnostics = !showDiagnostics;
		}
		if (input.isPressed(Keyboard.Key.F6))
		{
			level.mainPlayer.scrap = 100;
		}
		if (input.isPressed(Keyboard.Key.F7))
		{
			DevConsole.toggleInvulnFrames(10);
		}
		input.isPressed(Keyboard.Key.F8);
		if (input.isPressed(Keyboard.Key.F9))
		{
			if (AI.trainingBehavior == AITrainingBehavior.Default)
			{
				AI.trainingBehavior = AITrainingBehavior.Idle;
			}
			else if (AI.trainingBehavior == AITrainingBehavior.Idle)
			{
				AI.trainingBehavior = AITrainingBehavior.Attack;
			}
			else if (AI.trainingBehavior == AITrainingBehavior.Attack)
			{
				AI.trainingBehavior = AITrainingBehavior.Jump;
			}
			else if (AI.trainingBehavior == AITrainingBehavior.Jump)
			{
				AI.trainingBehavior = AITrainingBehavior.Default;
			}
		}
		if (input.isPressed(Keyboard.Key.F10))
		{
			Player aiPlayer = level.players[1];
			if (aiPlayer?.character != null)
			{
				if (level.mainPlayer.input == input)
				{
					level.mainPlayer.input = new Input(isAI: true);
					aiPlayer.isAI = false;
					aiPlayer.character.ai = null;
					aiPlayer.input = input;
				}
				else
				{
					level.mainPlayer.input = input;
					aiPlayer.character.ai = new AI(aiPlayer.character);
					aiPlayer.isAI = true;
					aiPlayer.input = new Input(isAI: true);
				}
			}
		}
		if (input.isPressed(Keyboard.Key.F11))
		{
			MusicWrapper ms = level.musicSources.FirstOrDefault();
			if (ms != null)
			{
				ms.setNearEnd();
			}
			else
			{
				music.setNearEnd();
			}
		}
	}

	public static string getShortChecksum()
	{
		string retStr = "";
		bool once = false;
		for (int i = 0; i < checksum.Length; i++)
		{
			char c = checksum[i];
			if (i < 3 || i > checksum.Length - 4)
			{
				retStr += c;
			}
			else if (!once)
			{
				once = true;
				retStr += "..";
			}
		}
		return retStr;
	}

	public static void computeChecksum()
	{
		byte[] checksumBytes = Encoding.UTF8.GetBytes(fileChecksumBlob);
		using (MD5 md5 = MD5.Create())
		{
			checksum = BitConverter.ToString(md5.ComputeHash(checksumBytes)).Replace("-", string.Empty);
		}
		fileChecksumBlob = "";
	}

	public static int normalizeFrames(int frames)
	{
		float fpsRatio = currentFPS / 60f;
		frames = MathF.Round((float)frames * fpsRatio);
		if (frames <= 0)
		{
			frames = 1;
		}
		return frames;
	}

	public static bool isOnFrame(int frame)
	{
		return frameCount % normalizeFrames(frame) == 0;
	}

	public static bool isOnFrameCycle(int cycle)
	{
		int frames = normalizeFrames(cycle);
		return frameCount % frames * 2 < frames;
	}

	public static bool levelStarted()
	{
		if (level != null)
		{
			return level.started;
		}
		return false;
	}

	public static void playSound(string soundKey, bool playIfExists = true)
	{
		if (playIfExists || !sounds.Any((SoundWrapper s) => s.soundBuffer.soundKey == soundKey))
		{
			SoundWrapper sound = new SoundWrapper(soundBuffers[soundKey], null);
			sounds.Add(sound);
			sound.sound.Play();
		}
	}

	public static void changeMusic(string newMusic)
	{
		if (music != null)
		{
			music.stop();
		}
		if (level?.mainPlayer != null)
		{
			if (level.mainPlayer.charNum == 0 && musics.ContainsKey(newMusic + ".mmx"))
			{
				newMusic += ".mmx";
			}
			if (level.mainPlayer.charNum == 1 && musics.ContainsKey(newMusic + ".zero"))
			{
				newMusic += ".zero";
			}
			if (level.mainPlayer.charNum == 2 && musics.ContainsKey(newMusic + ".vile"))
			{
				newMusic += ".vile";
			}
			if (level.mainPlayer.charNum == 3 && musics.ContainsKey(newMusic + ".axl"))
			{
				newMusic += ".axl";
			}
			if (level.mainPlayer.charNum == 4 && musics.ContainsKey(newMusic + ".sigma"))
			{
				newMusic += ".sigma";
			}
		}
		if (musics.ContainsKey(newMusic))
		{
			music = musics[newMusic];
		}
		else
		{
			music = new MusicWrapper();
		}
		music.updateVolume();
		music.play();
	}

	public static void updateRegionPings()
	{
		Task.Run(delegate
		{
			lock (regions)
			{
				foreach (Region region in regions)
				{
					region.computePing();
				}
			}
		});
	}

	public static void updateLANRegionPings()
	{
		Task.Run(delegate
		{
			lock (lanRegions)
			{
				foreach (Region lanRegion in lanRegions)
				{
					lanRegion.computePing();
				}
			}
		});
	}

	public static void fetchServerVersion()
	{
		Region mainRegion = Options.main.getRegionOrDefault();
		if (mainRegion != null)
		{
			int timeoutMs = (debug ? 500 : 5000);
			string response = matchmakingQuerier.send(mainRegion.ip, "GetVersion", "GetVersion", timeoutMs);
			if (response != null)
			{
				
				officialServerVersion = decimal.Parse(response, getCulture());
			}
		}
	}

	public static CultureInfo getCulture() {
		CultureInfo cultureInfo = new CultureInfo(CultureInfo.InvariantCulture.Name, false);
		cultureInfo.NumberFormat.CurrencyDecimalSeparator = ".";
		cultureInfo.NumberFormat.NumberGroupSeparator = "'";
		cultureInfo.NumberFormat.CurrencySymbol = "$";

		return cultureInfo;
	}

	public static void fetchLaunchDataFromGithub()
	{
		if (debug)
		{
			return;
		}
		Stopwatch stopWatch = new Stopwatch();
		try
		{
			stopWatch.Start();
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
			FastWebClient wc = new FastWebClient();
			try
			{
				githubServerVersion = decimal.Parse(
					wc.DownloadString("http://gamemaker19.github.io/MMXOnlineDesktop/launchData.txt").Split(',')[0],
					getCulture()
				);
			}
			finally
			{
				((IDisposable)wc)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			string additionalDetails = "Failed to fetch github server version.";
			Logger.logException(ex, isServer: false, additionalDetails);
		}
	}

	public static void changeWindowSize(uint windowScale)
	{
		windowW = screenW * windowScale;
		windowH = screenH * windowScale;
		if (window != null)
		{
			window.Size = new Vector2u(windowW, windowH);
		}
	}

	public static void initMainWindow(Options options)
	{
		fullscreen = options.fullScreen;
		changeWindowSize(options.windowScale);
		renderTexture = new RenderTexture(screenW, screenH);
		screenRenderTextureS = new RenderTexture(screenW, screenH);
		srtBuffer1S = new RenderTexture(screenW, screenH);
		srtBuffer2S = new RenderTexture(screenW, screenH);
		screenRenderTextureL = new RenderTexture(screenW*2, screenH*2);//(596u, 448u);
		srtBuffer1L = new RenderTexture(screenW*2, screenH*2);//(596u, 448u);
		srtBuffer2L = new RenderTexture(screenW*2, screenH*2);//(596u, 448u);
		FloatRect viewPort = new FloatRect(0f, 0f, 1f, 1f);
		if (!fullscreen)
		{
			window = new RenderWindow(new VideoMode(windowW, windowH), "MMX Online HyperDeathmatch");
			window.SetVerticalSyncEnabled(options.vsync);
			if (hideMouse)
			{
				window.SetMouseCursorVisible(visible: false);
			}
		}
		else
		{
			uint width = VideoMode.DesktopMode.Width;
			uint desktopHeight = VideoMode.DesktopMode.Height;
			window = new RenderWindow(new VideoMode(width, desktopHeight), "MMX Online HyperDeathmatch", Styles.Fullscreen);
			window.SetMouseCursorVisible(visible: false);
			viewPort = getFullScreenViewPort();
		}
		Image image = new Image(assetPath + "assets/menu/icon.png");
		window.SetIcon(image.Size.X, image.Size.Y, image.Pixels);
		view = new View(new Vector2f(0f, 0f), new Vector2f(screenW, screenH));
		view.Viewport = viewPort;
		DrawWrappers.initHUD();
		DrawWrappers.hudView.Viewport = viewPort;
		window.SetView(view);
		if (overrideFPS.HasValue)
		{
			window.SetFramerateLimit((uint)overrideFPS.Value);
		}
		else
		{
			window.SetFramerateLimit((uint)options.maxFPS);
		}
		window.SetActive();
	}

	public static FloatRect getFullScreenViewPort() {
		float desktopWidth = VideoMode.DesktopMode.Width;
		float desktopHeight = VideoMode.DesktopMode.Height;
		float heightMultiple = (float)VideoMode.DesktopMode.Height / (float)screenH;
		if (Options.main.integerFullscreen) {
			heightMultiple = MathF.Floor((float)VideoMode.DesktopMode.Height / (float)screenH);
		}
		float extraWidthPercent = (desktopWidth - (float)screenW * heightMultiple) / desktopWidth;
		float extraHeightPercent = (desktopHeight - (float)screenH * heightMultiple) / desktopHeight;
		return new FloatRect(
			extraWidthPercent / 2f,
			extraHeightPercent / 2f,
			1f - extraWidthPercent,
			1f - extraHeightPercent
		);
	}
}
