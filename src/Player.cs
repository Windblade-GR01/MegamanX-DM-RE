using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using SFML.Graphics;
using SFML.Window;

namespace MMXOnline;

public class Player
{
	// Shader code for optimization.
	public ShaderWrapper xPaletteShader;
	public ShaderWrapper[] xPaletteShaderSub;
	public ShaderWrapper zeroPaletteShader;
	public ShaderWrapper twinPhantasmShader;
	public ShaderWrapper nightmareZeroShader;
	public ShaderWrapper axlPaletteShader;
	public ShaderWrapper viralSigmaShader;
	public ShaderWrapper sigmaShieldShader;
	public ShaderWrapper acidShader;
	public ShaderWrapper oilShader;
	public ShaderWrapper igShader;
	public ShaderWrapper infectedShader;
	public ShaderWrapper frozenCastleShader;
	public ShaderWrapper vaccineShader;
	public ShaderWrapper darkHoldShader;
	public ShaderWrapper possessedShader;
	// From "actor" class.
	public ShaderWrapper invisibleShader;
	// Other shaders outside character classs
	public ShaderWrapper speedDevilShader;
	public ShaderWrapper gatorEatenShader;
	public ShaderWrapper spnongeChargeShader;
	// HDM Shaders
	public List<ShaderWrapper> omegaAuraShader;
	public List<ShaderWrapper> lastStandShader;

	public Dictionary<string, MusicWrapper> musicWrappers = new Dictionary<string, MusicWrapper> {
		{"theme_of_zero", Global.musics["theme_of_zero"].clone()},
		{"x_vs_zero_x5", Global.musics["x_vs_zero_x5"].clone()},
		{"wild_fang", Global.musics["wild_fang"].clone()},
	};

	public void intitalizeShaders() {
		xPaletteShader = Helpers.cloneShaderSafe("palette");
		// For Chips and Xtreme Armor
		xPaletteShaderSub = new ShaderWrapper[]{
			Helpers.cloneShaderSafe("palette"),
			Helpers.cloneShaderSafe("palette"),
			Helpers.cloneShaderSafe("palette"),
			Helpers.cloneShaderSafe("palette")
		};
		// Other shaders.
		zeroPaletteShader = Helpers.cloneShaderSafe("hyperzero");
		twinPhantasmShader = Helpers.cloneShaderSafe("twinPhantasm");
		nightmareZeroShader = Helpers.cloneNightmareZeroPaletteShader("paletteNightmareZero");
		axlPaletteShader = Helpers.cloneShaderSafe("hyperaxl");
		viralSigmaShader = Helpers.cloneShaderSafe("viralsigma");
		sigmaShieldShader = Helpers.cloneGenericPaletteShader("paletteSigma3Shield");

		acidShader = Helpers.cloneShaderSafe("acid");
		oilShader = Helpers.cloneShaderSafe("oil");
		igShader = Helpers.cloneShaderSafe("igIce");
		infectedShader = Helpers.cloneShaderSafe("infected");
		frozenCastleShader = Helpers.cloneShaderSafe("frozenCastle");
		possessedShader = Helpers.cloneShaderSafe("possessed");
		vaccineShader = Helpers.cloneShaderSafe("vaccine");
		darkHoldShader = Helpers.cloneShaderSafe("darkhold");

		// Shaders outside character classs
		invisibleShader = Helpers.cloneShaderSafe("invisible");
		speedDevilShader = Helpers.cloneShaderSafe("speedDevilTrail");
		speedDevilShader?.SetUniform("alpha", 0.5f);
		gatorEatenShader = Helpers.cloneShaderSafe("wheelgEaten");
		spnongeChargeShader = Helpers.cloneShaderSafe("wspongeCharge");

		// HDM Shaders
		omegaAuraShader = new(){Helpers.cloneShaderSafe("omega")};
		lastStandShader = new(){Helpers.cloneShaderSafe("trail")};
	}

	public Input input;

	public Character character;

	public Character lastCharacter;

	public bool ownedByLocalPlayer;

	public int? awakenedScrapEnd;

	public int autoScrapTimer;

	public float fgMoveAmmo = 32f;

	public Character preTransformedAxl;

	public List<Weapon> savedDNACoreWeapons = new List<Weapon>();

	public int axlBulletType;

	public List<bool> axlBulletTypeBought = new List<bool> { true, false, false, false, false, false, false };

	public int[] axlBulletAmmo = new int[7];

	public int[] axlBulletAmmoPerShot = {1, 1, 5, 1, 1, 1, 1};

	public int[] axlBulletDefaultAmmo = {72, 72, 72, 72, 72, 80, 50};
	
	//public List<float> axlBulletTypeAmmo = new List<float> { 0f, 0f, 0f, 0f, 0f, 0f, 0f };

	//public List<float> axlBulletTypeLastAmmo = new List<float> { 32f, 32f, 32f, 32f, 32f, 32f, 32f };

	public int lastDNACoreIndex;

	public DNACore lastDNACore;

	public Point axlCursorPos;

	public Point? assassinCursorPos;

	public Point axlScopeCursorWorldPos;

	public Point axlScopeCursorWorldLerpPos;

	public Point axlZoomOutCursorDestPos;

	public Point axlLockOnCursorPos;

	public RaycastHitData assassinHitPos;

	public Point? lastDeathPos;

	public bool lastDeathWasVileMK2;

	public bool lastDeathWasVileMK5;
	
	public bool lastDeathWasLastStand;

	public bool lastDeathWasSigmaHyper;

	public bool lastDeathWasXHyper;

	public const int reviveVileScrapCost = 5;

	public static int reviveSigmaScrapCost = 10;

	public int reviveXScrapCost {
		get {
			if (hasUltimateArmor() == true) {
				return 5;
			} else {
				return 7;
			}
		}
	}

	public static int ultimateArmorCost {
		get {
			return 8;
		}
	}

	public bool lastDeathCanRevive;

	public int vileFormToRespawnAs;

	public bool hyperSigmaRespawn;

	public bool hyperXRespawn;

	public float trainingDpsTotalDamage;

	public float trainingDpsStartTime;

	public bool aiTakeover;

	public MaverickAIBehavior currentMaverickCommand;

	public float health;

	public float maxHealth;

	public float shieldHealth;

	public const float armorHealth = 16f;

	public float respawnTime;

	public bool lockWeapon;

	public string[] randomTip;

	public int aiArmorPath;

	public float teamHealAmount;

	public List<CopyShotDamageEvent> copyShotDamageEvents = new List<CopyShotDamageEvent>();

	public bool usedChipOnce;

	public bool scanned;

	public bool tagged;

	public List<int> aiArmorUpgradeOrder;

	public int aiArmorUpgradeIndex;

	public bool isAI;

	public bool warpedInOnce;

	public bool spawnedOnce;

	public bool isMuted;

	public Dictionary<int, List<SubTank>> charSubTanks = new Dictionary<int, List<SubTank>>
	{
		{
			0,
			new List<SubTank>()
		},
		{
			1,
			new List<SubTank>()
		},
		{
			2,
			new List<SubTank>()
		},
		{
			3,
			new List<SubTank>()
		},
		{
			4,
			new List<SubTank>()
		},
		{ 105, new List<SubTank>() }
	};

	public Dictionary<int, int> charHeartTanks = new Dictionary<int, int>
	{
		{ 0, 0 },
		{ 1, 0 },
		{ 2, 0 },
		{ 3, 0 },
		{ 4, 0 },
		{ 105, 0 }
	};

	public Dictionary<int, int> charScrap = new Dictionary<int, int>();

	private bool isOfflineSpectator;

	public bool is1v1Combatant;

	public int selectedRAIndex = Global.quickStartMechNum.GetValueOrDefault();

	public int selectedCommandIndex;

	public int kills;

	public int assists;

	public int deaths;

	public int rideKills = 0;
	
	public int assistKills = 0;
	
	public int maverickKills = 0;

	public ushort curMaxNetId;

	public bool warpedIn;

	public float readyTime;

	public const float maxReadyTime = 1.75f;

	public bool readyTextOver;

	public ServerPlayer serverPlayer;

	public LoadoutData loadout;

	public LoadoutData previousLoadout;

	public LoadoutData oldAxlLoadout;

	public bool isRaidBoss {
		get {
			if (Global.level.isRaidBossMode() && teamAlliance == 1) {
				return true;
			}
			return false;
		}
	}

	public bool frozenCastlePurchased;

	public bool speedDevilPurchased;

	public ushort armorFlag;

	public ushort oldArmorFlag;

	public bool ultimateArmor;

	public bool oldUltimateArmor;

	public bool[] altArmor = new bool[14];

	public bool frozenCastle {
		get{
			if (!isVile) {
				return false;
			}
			if (loadout.vileLoadout.ex1 == (byte)VileModuleIds.FrozenCastle) {
				return true;
			}
			else if (loadout.vileLoadout.ex2 == (byte)VileModuleIds.FrozenCastle) {
				return true;
			}
			else if (loadout.vileLoadout.ex3 == (byte)VileModuleIds.FrozenCastle) {
				return true;
			}
			return false;
		}
	}

	//public bool oldFrozenCastle;

	/*
	public bool speedDevil {
		get {
			if (!isVile) {
				return false;
			}
			if (loadout.vileLoadout.ex1 == (byte)VileModuleIds.SpeedDevil) {
				return true;
			} else if (loadout.vileLoadout.ex2 == (byte)VileModuleIds.SpeedDevil) {
				return true;
			} else if (loadout.vileLoadout.ex3 == (byte)VileModuleIds.SpeedDevil) {
				return true;
			}
			return false;
		}
	}
	*/

	public bool hasModule(VileModuleIds module) {
		if (!isVile) {
			return false;
		}
		if (loadout.vileLoadout.ex1 == (byte)module) {
			return true;
		} else if (loadout.vileLoadout.ex2 == (byte)module) {
			return true;
		} else if (loadout.vileLoadout.ex3 == (byte)module) {
			return true;
		}
		return false;
	}

	//public bool oldSpeedDevil;

	public Disguise disguise;

	public DNACore currentDnaCore;

	public int newAlliance;

	public string name;

	public int id;

	public int alliance;

	public int charNum;

	public int newCharNum;

	public int? delayedNewCharNum;

	public int? ping;

	public ushort? charNetId;

	public ushort? charRollingShieldNetId;

	public float charXPos;

	public float charYPos;

	public int charXDir;

	public Dictionary<int, int> charNumToKills = new Dictionary<int, int>
	{
		{ 0, 0 },
		{ 1, 0 },
		{ 2, 0 },
		{ 3, 0 },
		{ 4, 0 }
	};

	private int hyperChargeSlotInternal;

	public int hyperChargeSlot;

	public int xArmor1v1;

	public float vileAmmo = 32f;

	public float vileMaxAmmo = 32f;

	public float sigmaAmmo = 32f;

	public float sigmaMaxAmmo = 32f;

	public int? maverick1v1;

	public bool maverick1v1Spawned;

	public HyperSigmaManager hyperSigmaManager;

	public int hyperMaverickCount = 0;

	public const int netIdsPerPlayer = 5000;

	public float possessedTime;

	public const float maxPossessedTime = 12f;

	public Player possesser;

	public List<MagnetMineProj> magnetMines = new List<MagnetMineProj>();

	public List<RaySplasherTurret> turrets = new List<RaySplasherTurret>();

	public List<GrenadeProj> grenades = new List<GrenadeProj>();

	public List<ChillPIceStatueProj> iceStatues = new List<ChillPIceStatueProj>();

	public List<WSpongeSpike> seeds = new List<WSpongeSpike>();

	public List<Actor> mechaniloids = new List<Actor>();

	private ExplodeDieEffect explodeDieEffect;

	public Character limboChar;

	public bool suicided;

	private ushort savedArmorFlag;

	public bool[] headArmorsPurchased = new bool[20];

	public bool[] bodyArmorsPurchased = new bool[20];

	public bool[] armArmorsPurchased = new bool[20];

	public bool[] bootsArmorsPurchased = new bool[20];

	public float lastMashAmount;

	public int lastMashAmountSetFrame;

	public List<Weapon> weapons;

	public List<Weapon> oldWeapons;

	public Weapon nonOwnerWeapon;

	public int prevWeaponSlot;

	private int _weaponSlot;

	public bool isShootingSpecialBuster;

	public Buster specialBusterWeapon = new Buster();

	public ZSaber zSaberWeapon;

	public KKnuckleWeapon kKnuckleWeapon;

	public ZeroBuster zeroBusterWeapon;

	public ZSaberProjSwing zSaberProjSwingWeapon;

	public ShippuugaWeapon shippuugaWeapon;

	public Weapon raijingekiWeapon;

	public Raijingeki2Weapon raijingeki2Weapon;

	public ShinMessenkou zeroShinMessenkouWeapon;

	public AwakenedAura awakenedAuraWeapon;

	public DarkHoldWeapon zeroDarkHoldWeapon;

	public Weapon zeroAirSpecialWeapon;

	public Weapon zeroUppercutWeaponA;

	public Weapon zeroUppercutWeaponS;

	public Weapon zeroDownThrustWeaponA;

	public Weapon zeroDownThrustWeaponS;

	private Weapon _zeroGigaAttackWeapon;

	public int zeroHyperMode;

	public int axlHyperMode;

	public HadoukenWeapon hadoukenWeapon;

	public ShoryukenWeapon shoryukenWeapon;

	public Headbutt headbuttWeapon;

	public SigmaSlashWeapon sigmaSlashWeapon;

	public SigmaClawWeapon sigmaClawWeapon;

	public SigmaBallWeapon sigmaBallWeapon;

	public SigmaShieldWeapon sigmaShieldWeapon;

	public Sigma3FireWeapon sigmaFireWeapon;

	/*
	public VileCannon vileCannonWeapon;

	public Vulcan vileVulcanWeapon;

	public VileMissile vileStunShotWeapon;

	public VileMissile vileMissileWeapon;

	public RocketPunch vileRocketPunchWeapon;

	public Napalm vileNapalmWeapon;

	public VileBall vileBallWeapon;

	public VileCutter vileCutterWeapon;

	public VileFlamethrower vileFlamethrowerWeapon;

	public VileLaser vileLaserWeapon;
	*/

	public Weapon[] vileModules = { null, null, null };

	public int[] vileModulesIds = { 0, 0, 0 };

	public bool[] vileModulesPucrashed = new bool[(int)VileModuleIds.MaxValue];

	public Weapon[] vileRideWeapon = { null, null };

	public int darknessTriggerStacks = 0;

	public bool darknessTrigger => (darknessTriggerStacks > 0);

	public bool darknessTriggerBuffs => (darknessTriggerStacks > 0 && health > 1);

	public bool darknessTriggerDebuff => (darknessTriggerStacks > 0 && health <= 1);

	public bool gridModeHeld;

	public Point gridModePos;

	public List<Weapon> preSigmaReviveWeapons;

	public float disguiseRevealTime = 0;

	public bool useDisguiseId {
		get => (isDisguisedAxl && disguiseRevealTime <= 0);
	}

	public bool isDefenderFavored
	{
		get
		{
			if (character != null && !character.ownedByLocalPlayer)
			{
				return character.isDefenderFavoredBS.getValue();
			}
			if (Global.level?.server == null)
			{
				return false;
			}
			if (Global.serverClient == null)
			{
				return false;
			}
			if (Global.level.server.netcodeModel == NetcodeModel.FavorAttacker)
			{
				return getPingOrStartPing() >= Global.level.server.netcodeModelPing;
			}
			return true;
		}
	}

	public bool isDisguisedAxl => disguise != null;

	public Point axlCursorWorldPos => axlCursorPos.addxy(Global.level.camX, Global.level.camY);

	public Point axlGenericCursorWorldPos
	{
		get
		{
			if (character == null || !character.isZooming() || character.isZoomingIn || character.isZoomOutPhase1Done)
			{
				return axlCursorWorldPos;
			}
			return axlScopeCursorWorldPos;
		}
	}

	public float zoomRange
	{
		get
		{
			if (character != null && (character.isWhiteAxl() || character.hyperAxlStillZoomed))
			{
				return 100000f;
			}
			return (float)Global.viewScreenW * 2.5f;
		}
	}

	public float adjustedZoomRange => zoomRange - 40f;

	public bool showTrainingDps
	{
		get
		{
			if (isAI && Global.serverClient == null)
			{
				return Global.level.isTraining();
			}
			return false;
		}
	}

	public bool isX => charNum == 0;

	public bool isZero => charNum == 1;

	public bool isVile => charNum == 2;

	public bool isAxl => charNum == 3;

	public bool isSigma => charNum == 4;

	public bool isHunters => charNum == 105;

	public bool isDead
	{
		get
		{
			if (isSigma && currentMaverick != null)
			{
				return false;
			}
			if (character == null)
			{
				return true;
			}
			if (ownedByLocalPlayer && character.charState is Die)
			{
				return true;
			}
			if (!ownedByLocalPlayer)
			{
				return health <= 0f;
			}
			return false;
		}
	}

	public bool isBot
	{
		get
		{
			if (serverPlayer == null)
			{
				return isAI;
			}
			return serverPlayer.isBot;
		}
	}

	public bool isLocalAI
	{
		get
		{
			if (isAI)
			{
				return Global.serverClient == null;
			}
			return false;
		}
	}

	public int realCharNum
	{
		get
		{
			if (isAxl || isDisguisedAxl)
			{
				return 3;
			}
			return charNum;
		}
	}

	public List<SubTank> subtanks
	{
		get
		{
			return charSubTanks[isDisguisedAxl ? 3 : charNum];
		}
		set
		{
			charSubTanks[isDisguisedAxl ? 3 : charNum] = value;
		}
	}

	public const int maxHeartTanks = 4;

	public const int maxSubTanks = 2;

	public int heartTanks
	{
		get
		{
			return charHeartTanks[isDisguisedAxl ? 3 : charNum];
		}
		set
		{
			charHeartTanks[isDisguisedAxl ? 3 : charNum] = value;
		}
	}

	public int scrap
	{
		get
		{
			return charScrap[isDisguisedAxl ? 3 : charNum];
		}
		set
		{
			charScrap[isDisguisedAxl ? 3 : charNum] = value;
			if (charScrap[isDisguisedAxl ? 3 : charNum] > Global.maxScrap) {
				charScrap[isDisguisedAxl ? 3 : charNum] = Global.maxScrap;
			}
		}
	}

	public bool isSpectator
	{
		get
		{
			if (isNonSpectatorOverride) {
				return false;
			}
			if (Global.serverClient == null)
			{
				return isOfflineSpectator;
			}
			return serverPlayer.isSpectator;
		}
		set
		{
			if (Global.serverClient == null)
			{
				isOfflineSpectator = value;
			}
			else
			{
				serverPlayer.isSpectator = value;
			}
		}
	}

	public bool isNonSpectatorOverride;

	public AxlLoadout axlLoadout => loadout.axlLoadout;

	public int? teamAlliance
	{
		get
		{
			if (Global.level.gameMode.isTeamMode)
			{
				return alliance;
			}
			return null;
		}
	}

	public bool isMainPlayer => Global.level.mainPlayer == this;

	public bool isCamPlayer => this == Global.level.camPlayer;

	public bool canControl
	{
		get
		{
			if (Global.level.gameMode.isOver)
			{
				return false;
			}
			if (!isAI && Menu.inChat)
			{
				return false;
			}
			if (!isAI && Menu.inMenu)
			{
				return false;
			}
			if (character != null && currentMaverick == null)
			{
				if (character?.charState is InRideArmor inRideArmor && (inRideArmor.frozenTime > 0f || inRideArmor.stunTime > 0f || inRideArmor.crystalizeTime > 0f))
				{
					return false;
				}
				if (character.shotgunIceChargeTime > 0f || character.charState is Frozen)
				{
					return false;
				}
				if (character.charState is Stunned || character.charState is Crystalized)
				{
					return false;
				}
				if (character.aiming)
				{
					return false;
				}
				if (character.rideArmor?.rideArmorState is RADropIn)
				{
					return false;
				}
			}
			if (isSigma && character != null && character.tagTeamSwapProgress > 0f)
			{
				return false;
			}
			if (isPossessed())
			{
				return false;
			}
			return true;
		}
	}

	public int bootsArmorNum
	{
		get
		{
			return getArmorNum(armorFlag, 0, isChipCheck: false);
		}
		set
		{
			setArmorNum(0, value);
		}
	}

	public int bodyArmorNum
	{
		get
		{
			return getArmorNum(armorFlag, 1, isChipCheck: false);
		}
		set
		{
			setArmorNum(1, value);
		}
	}

	public int helmetArmorNum
	{
		get
		{
			return getArmorNum(armorFlag, 2, isChipCheck: false);
		}
		set
		{
			setArmorNum(2, value);
		}
	}

	public int armArmorNum
	{
		get
		{
			return getArmorNum(armorFlag, 3, isChipCheck: false);
		}
		set
		{
			setArmorNum(3, value);
		}
	}

	public int weaponSlot
	{
		get
		{
			return _weaponSlot;
		}
		set
		{
			if (_weaponSlot != value)
			{
				prevWeaponSlot = _weaponSlot;
				_weaponSlot = value;
			}
		}
	}

	public Weapon weapon {
		get {
			if (ownedByLocalPlayer) {
				if (isShootingSpecialBuster) {
					return weapons.FirstOrDefault((Weapon w) => w is Buster) ?? specialBusterWeapon;
				}
				if (weapons.InRange(weaponSlot)) {
					return weapons[weaponSlot];
				}
				return new Weapon();
			}
			return nonOwnerWeapon ?? new Weapon();
		}
	}

	public AxlWeapon axlWeapon {
		get {
			if (weapon is AxlWeapon axlWp) {
				return axlWp;
			} else if (weapons != null && weapons.Count >= 1 && weapon is AxlWeapon axlWp0) {
				return axlWp0;
			} else {
				return null;
			}
		}
	}

	public MaverickWeapon maverickWeapon => weapon as MaverickWeapon;

	public List<Maverick> mavericks
	{
		get
		{
			List<Maverick> mavericks = new List<Maverick>();
			foreach (Weapon weapon in weapons)
			{
				if (weapon is MaverickWeapon mw && mw.maverick != null)
				{
					mavericks.Add(mw.maverick);
				}
			}
			return mavericks;
		}
	}

	public MaverickWeapon currentMaverickWeapon
	{
		get
		{
			new List<Maverick>();
			foreach (Weapon weapon in weapons)
			{
				if (weapon is MaverickWeapon mw && mw.maverick != null && mw.maverick == currentMaverick)
				{
					return mw;
				}
			}
			return null;
		}
	}

	public VileCannon cannonWeapon => (weapons.FirstOrDefault((Weapon w) => w is VileCannon) as VileCannon) ?? new VileCannon(VileCannonType.FrontRunner);

	public Weapon zeroGigaAttackWeapon
	{
		get
		{
			if (character != null && character.isAwakenedZero())
			{
				return zeroShinMessenkouWeapon;
			}
			if (character != null && character.isNightmareZeroBS.getValue())
			{
				return zeroDarkHoldWeapon;
			}
			return _zeroGigaAttackWeapon;
		}
		set
		{
			_zeroGigaAttackWeapon = value;
		}
	}

	public Maverick currentMaverick {
		get {
			if (isTagTeam()) {
				return getCurrentTagMaverick();
			}
			return (weapons.FirstOrDefault(delegate(Weapon w) {
				if (w is MaverickWeapon maverickWeapon) {
					Maverick maverick = maverickWeapon.maverick;
					if (maverick == null) {
						return false;
					}
					return maverick.aiBehavior == MaverickAIBehavior.Control;
				}
				return false;
			}) as MaverickWeapon)?.maverick;
		}
	}

	public Maverick getCurrentTagMaverick() {
		if (currentTagMaverickId >= weapons.Count) {
			return null;
		}
		if (weapons[currentTagMaverickId] is MaverickWeapon maverickWeapon) {
			return maverickWeapon.maverick;
		}
		return null;
	}

	public int currentTagMaverickId = 0;

	public string getDisplayPing()
	{
		int? pingOrStartPing = getPingOrStartPing();
		if (!pingOrStartPing.HasValue)
		{
			return "?";
		}
		return pingOrStartPing.Value.ToString();
	}

	public int? getPingOrStartPing()
	{
		if (!ping.HasValue)
		{
			return serverPlayer?.startPing;
		}
		return ping.Value;
	}

	public bool canUpgradeXArmor()
	{
		if (charNum == 0 && !isDisguisedAxl)
		{
			Character obj = character;
			if ((obj == null || !obj.isHyperX) && !(character?.charState is XRevive))
			{
				return !(character?.charState is XReviveStart);
			}
		}
		return false;
	}

	public int getVileWeight(int? overrideLoadoutWeight = null)
	{
		if (!overrideLoadoutWeight.HasValue)
		{
			overrideLoadoutWeight = loadout.vileLoadout.getTotalWeight();
		}
		return overrideLoadoutWeight.Value;
	}

	/*
	public int getVileWeightActive()
	{
		return 0; // TODO: implement this.
	}
	*/

	public static int getMaxWeight(int core, int body) {
		if (core < 0 || core > 2) {
			return 2;
		}
		int maxWeight = 16;
		if (core == 1) {
			maxWeight -= 2;
			if (body != 0) {
				maxWeight -= 2;
			}
		}
		if (core == 0) {
			if (body == 1) {
				maxWeight -= 2;
			} else if (body == 2) {
				maxWeight -= 2;
			}
		}
		if (core == 2) {
			maxWeight += 2;
			if (body == 1) {
				maxWeight -= 2;
			}
			if (body == 2) {
				maxWeight -= 2;
			}
		}
		return maxWeight;
	}

	public void setSpectate(bool newSpectateValue)
	{
		if (Global.serverClient != null)
		{
			string msg = name + " now spectating.";
			if (!newSpectateValue)
			{
				msg = name + " stopped spectating.";
			}
			Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry(msg, null, null, alwaysShow: true), sendRpc: true);
			RPC.makeSpectator.sendRpc(id, newSpectateValue);
		}
		else
		{
			isSpectator = newSpectateValue;
		}
	}

	public bool isSelectingRA()
	{
		if (weapon is MechMenuWeapon mmw && mmw.isMenuOpened)
		{
			return true;
		}
		return false;
	}

	public bool isSelectingCommand()
	{
		if (weapon is MaverickWeapon mw && mw.isMenuOpened)
		{
			return true;
		}
		return false;
	}

	public string getDeathScore()
	{
		if (Global.level.gameMode is Elimination || Global.level.gameMode is TeamElimination)
		{
			return (Global.level.gameMode.playingTo - deaths).ToString();
		}
		return deaths.ToString();
	}

	public void syncFromServerPlayer(ServerPlayer serverPlayer)
	{
		if (!this.serverPlayer.isHost && serverPlayer.isHost)
		{
			promoteToHost();
		}
		this.serverPlayer = serverPlayer;
		name = serverPlayer.name;
		ping = serverPlayer.ping;
		if (!ownedByLocalPlayer)
		{
			kills = serverPlayer.kills;
			deaths = serverPlayer.deaths;
		}
		if (ownedByLocalPlayer && serverPlayer.autobalanceAlliance.HasValue && newAlliance != serverPlayer.autobalanceAlliance.Value)
		{
			Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry(name + " was autobalanced to " + GameMode.getTeamName(serverPlayer.autobalanceAlliance.Value), null, null, alwaysShow: true), sendRpc: true);
			forceKill();
			scrap += 5;
			Global.serverClient?.rpc(RPC.switchTeam, RPCSwitchTeam.getSendMessage(id, serverPlayer.autobalanceAlliance.Value));
			newAlliance = serverPlayer.autobalanceAlliance.Value;
		}
	}

	public bool isNon1v1MaverickSigma()
	{
		if (isSigma)
		{
			return !maverick1v1.HasValue;
		}
		return false;
	}

	public bool is1v1MaverickX1()
	{
		return maverick1v1 <= 8;
	}

	public bool is1v1MaverickX2()
	{
		if (maverick1v1 > 8)
		{
			return maverick1v1 <= 17;
		}
		return false;
	}

	public bool is1v1MaverickX3()
	{
		return maverick1v1 > 17;
	}

	public bool is1v1MaverickFakeZero()
	{
		return maverick1v1 == 17;
	}

	public int getStartHeartTanks()
	{
		/*
		if (Global.level.isNon1v1Elimination() && Global.level.gameMode.playingTo <= 3)
		{
			return 8;
		}
		if (Global.level.is1v1())
		{
			return 8;
		}
		*/
		if (isRaidBoss) {
			return UpgradeMenu.getMaxHeartTanks();
		}
		if (Global.level?.server?.customMatchSettings != null)
		{
			return Global.level.server.customMatchSettings.startHeartTanks;
		}
		return 0;
	}

	public int getStartHeartTanksForChar() {
		if (Global.level?.server?.customMatchSettings == null && !Global.level.gameMode.isTeamMode) {
			int startHeartTanks = 0;
			int leaderKills = Global.level.getLeaderKills();
			if (leaderKills > 0) {
				startHeartTanks = (int)Math.Floor((decimal)leaderKills / 4m);
			}
			if (startHeartTanks > UpgradeMenu.getMaxHeartTanks()) {
				startHeartTanks = UpgradeMenu.getMaxHeartTanks();
			}
			return startHeartTanks;
		}
		return 0;
	}

	public int getStartSubTanks() {
		if (Global.level?.server?.customMatchSettings != null) {
			return Global.level.server.customMatchSettings.startSubTanks;
		}
		return 0;
	}

	public int getStartSubTanksForChar()
	{
		if (Global.level?.server?.customMatchSettings == null && !Global.level.gameMode.isTeamMode) {
			int startSubTanks = 0;
			int leaderKills = Global.level.getLeaderKills();
			if (leaderKills > 0) {
				startSubTanks = (int)Math.Floor((decimal)leaderKills / 8m);
			}
			if (startSubTanks > UpgradeMenu.getMaxSubTanks()) {
				startSubTanks = UpgradeMenu.getMaxSubTanks();
			}
			return startSubTanks;
		}
		return 0;
	}

	public int getSameCharNum()
	{
		if (Global.level?.server?.customMatchSettings != null)
		{
			if (Global.level.gameMode.isTeamMode && alliance == 1)
			{
				return Global.level.server.customMatchSettings.redSameCharNum;
			}
			return Global.level.server.customMatchSettings.sameCharNum;
		}
		return -1;
	}

	public Player(string name, int id, int charNum, PlayerCharData playerData, bool isAI, bool ownedByLocalPlayer, int alliance, Input input, ServerPlayer serverPlayer)
	{
		intitalizeShaders();
		this.name = name;
		this.id = id;
		curMaxNetId = getFirstAvailableNetId();
		this.alliance = alliance;
		newAlliance = alliance;
		this.isAI = isAI;
		if (getSameCharNum() != -1)
		{
			charNum = getSameCharNum();
		}
		if (charNum > 4 && charNum < 100)
		{
			if (Global.level.is1v1())
			{
				maverick1v1 = charNum - 5;
				charNum = 4;
			}
			else
			{
				charNum = 4;
				playerData.charNum = 4;
			}
		}
		this.charNum = charNum;
		newCharNum = charNum;
		this.input = input;
		this.ownedByLocalPlayer = ownedByLocalPlayer;
		xArmor1v1 = playerData?.armorSet ?? 1;
		if (Global.level.is1v1() && isX)
		{
			bootsArmorNum = xArmor1v1;
			bodyArmorNum = xArmor1v1;
			helmetArmorNum = xArmor1v1;
			armArmorNum = xArmor1v1;
		}
		for (int j = 0; j < 5; j++)
		{
			charScrap[j] = getStartScrap();
		}
		for (int j = 105; j < 106; j++)
		{
			charScrap[j] = getStartScrap();
		}
		foreach (int key2 in charHeartTanks.Keys) {
			int htCountBase = getStartHeartTanks();
			int htCount = getStartHeartTanksForChar();

			if (htCountBase > htCount) {
				htCount = htCountBase;
			}
			charHeartTanks[key2] = htCount;
		}
		foreach (int key in charSubTanks.Keys) {
			int stCountBase = getStartSubTanks();
			int stCount = getStartSubTanksForChar();

			if (stCountBase > stCount) {
				stCount = stCountBase;
			}
			for (int i = 0; i < stCount; i++)
			{
				charSubTanks[key].Add(new SubTank());
			}
		}
		maxHealth = getMaxHealth();
		health = maxHealth;
		shieldHealth = getShieldlMaxHealth();
		if (isVile && isPilotVile() && !Global.level.isHyperMatch() && disguise == null) {
			shieldHealth = MathF.Floor(shieldHealth/2);
		}
		aiArmorPath = new List<int> { 0, 1, 2, 3, 4, 14 }.GetRandomItem();
		aiArmorUpgradeOrder = new List<int> { 0, 1, 2, 3 }.Shuffle();
		this.serverPlayer = serverPlayer;
		if (ownedByLocalPlayer && !isAI)
		{
			loadout = LoadoutData.createFromOptions(id);
		}
		else
		{
			loadout = LoadoutData.createRandom(id);
		}
		configureWeapons();
		is1v1Combatant = !isSpectator;

		if (Global.level.isRaidBossMode() && alliance > 1) {
			Global.serverClient?.rpc(RPC.switchTeam, RPCSwitchTeam.getSendMessage(id, 0));
			alliance = 0;
			newAlliance = 0;
		}
	}

	public int getHeartTankModifier()
	{
		if (Global.level?.gameMode == null)
		{
			return 1;
		}
		if (Global.level.is1v1())
		{
			return 2;
		}
		if (Global.level.isElimination() && Global.level.gameMode.playingTo <= 3)
		{
			return 2;
		}
		return Helpers.clamp(Global.level.server?.customMatchSettings?.heartTankHp ?? 1, 1, 2);
	}

	public float getMaverickMaxHp(int commandMode) {
		if (Global.level.is1v1()) {
			return 24f * getHealthModifier();
		}
		if (commandMode == (int)MaverickModeId.Puppeteer) {
			return 18f * getHealthModifier();
		}
		if (commandMode == (int)MaverickModeId.Summoner) {
			return 12f * getHealthModifier();
		}
		if (commandMode == (int)MaverickModeId.Striker) {
			return 4f * getHealthModifier();
		}
		return 16f * getHealthModifier();
	}

	public float getMaverickMaxHp() {
		if (Global.level.is1v1()) {
			return 24f * getHealthModifier();
		}
		if (isPuppeteer()) {
			return getMaverickMaxHp((int)MaverickModeId.Puppeteer);
		}
		if (isSummoner()) {
			return getMaverickMaxHp((int)MaverickModeId.Summoner);
		}
		if (isStriker()) {
			return getMaverickMaxHp((int)MaverickModeId.Striker);
		}
		return getMaverickMaxHp((int)MaverickModeId.TagTeam);
	}

	public bool hasAllItems()
	{
		if (subtanks.Count >= 4)
		{
			return heartTanks >= 8;
		}
		return false;
	}

	public float getHealthModifier()
	{
		Level level = Global.level;
		float modifier = 1f;
		if (level.is1v1())
		{
			if (Global.level.server.playTo == 1)
			{
				modifier = 4f;
			}
			if (Global.level.server.playTo == 2)
			{
				modifier = 2f;
			}
		}
		if (level.server.customMatchSettings != null)
		{
			modifier = level.server.customMatchSettings.healthModifier;
			if (level.gameMode.isTeamMode && alliance == 1)
			{
				modifier = level.server.customMatchSettings.redHealthModifier;
			}
		}
		return modifier;
	}

	public float getDamageModifier()
	{
		if (Global.level.server.customMatchSettings != null)
		{
			if (Global.level.gameMode.isTeamMode && alliance == 1)
			{
				return Global.level.server.customMatchSettings.redDamageModifier;
			}
			return Global.level.server.customMatchSettings.damageModifier;
		}
		return 1f;
	}

	public float getMaxHealth()
	{
		if (isAxl && disguise == null) {
			return 14 * getHealthModifier();
		}

		if (isRaidBoss) {
			return 32 * getHealthModifier();
		}
		if (Global.level.isNon1v1Elimination() && Global.level.gameMode.playingTo <= 1) {
			return 32 * getHealthModifier();
		} else if (Global.level.is1v1()) {
			return 32 * getHealthModifier();
		}
		if (isVile && disguise == null) {
			bool isVileMK2 = loadout?.vileLoadout?.body == 1;
			bool isVileMK5 = loadout?.vileLoadout?.body == 2;
			bool isVileMK1 = !isVileMK2 && !isVileMK5;
			decimal vileHP = 16;
	
			if (isPilotVile()) {
				vileHP -= 4;
				if (isVileMK1) {
					vileHP -= 2;
				}
			}
			else if (isGrapplerVile()) {
				if (isVileMK2) {
					vileHP -= 8;
				} else if (isVileMK5) {
					vileHP -= 6;
				} else {
					vileHP -= 4;
				}
			}
			else {
				if (isVileMK5) { vileHP -= 2; }
				if (isVileMK2) { vileHP += 2; }
			}

			return (float)Math.Ceiling(vileHP * (decimal)getHealthModifier());
		}
		if (isSigma && isPuppeteer()) {
			/*
			float mavericksSummoned = 0;
			var weaponsTemp = weapons;
			foreach (Weapon weapon in weapons) {
				if (weapon is MaverickWeapon tempMaverickWeapon
				&& tempMaverickWeapon.summonedOnce == true
				) {
					mavericksSummoned += 2;
				}
			}
			return MathF.Ceiling((18f + mavericksSummoned) * getHealthModifier());
			*/
			return MathF.Ceiling(18 * getHealthModifier());
		}
		if (isSigma && isTagTeam()) {
			return MathF.Ceiling((16 + heartTanks * getHeartTankModifier()) * getHealthModifier());
		}
		return MathF.Ceiling(16 * getHealthModifier());
	}

	public float getShieldlMaxHealth() {
		if (isRaidBoss) {
			if (isX) {
				return MathF.Ceiling(getMaxHealth() * 2  * getHealthModifier());
			}
			return MathF.Ceiling(getMaxHealth() * 5  * getHealthModifier());
		}
		if (isSigma && isTagTeam()) {
			return 0;
		}
		float shieldHP = heartTanks;

		if (isVile && isGrapplerVile()) {
			if (loadout?.vileLoadout?.body == 2) {
				shieldHP += 2;
			}
		}
		return MathF.Ceiling(shieldHP * getHeartTankModifier() * getHealthModifier());
	}

	public float getShieldlHealth() {
		return  getHeartTankModifier() * getHealthModifier();
	}

	public void creditHealing(float healAmount)
	{
		teamHealAmount += healAmount;
		if (teamHealAmount >= 20f)
		{
			teamHealAmount = 0f;
			scrap++;
		}
	}

	public void applyLoadoutChange()
	{
		loadout = LoadoutData.createFromOptions(id);
		if (Global.level.is1v1() && isSigma)
		{
			if (maverick1v1.HasValue)
			{
				loadout.sigmaLoadout.commandMode = 3;
			}
			else
			{
				loadout.sigmaLoadout.commandMode = 2;
			}
		}
		if (isVile) {
			loadout.vileLoadout.ex1 = (byte)vileModulesIds[0];
			loadout.vileLoadout.ex2 = (byte)vileModulesIds[1];
			loadout.vileLoadout.ex3 = (byte)vileModulesIds[2];
		}
		syncLoadout();
	}

	public void syncLoadout()
	{
		RPC.broadcastLoadout.sendRpc(this);
	}

	public int getHudLifeSpriteIndex()
	{
		return charNum + (maverick1v1 ?? (-1)) + 1;
	}

	public ushort getStartNetId()
	{
		return (ushort)(50 + (ushort)(id * 5000));
	}

	public ushort getCharActorNetId()
	{
		if (isLocalAI)
		{
			return Global.level.mainPlayer.getStartNetId();
		}
		return getStartNetId();
	}

	public static int? getPlayerIdFromCharNetId(ushort charNetId)
	{
		int netIdInt = charNetId;
		int maxIdInt = 50;
		int diff = netIdInt - maxIdInt;
		if (diff < 0)
		{
			return null;
		}
		if (diff % 5000 != 0)
		{
			return null;
		}
		netIdInt -= maxIdInt;
		return netIdInt / 5000;
	}

	public ushort getFirstAvailableNetId()
	{
		return (ushort)(getStartNetId() + 2);
	}

	public ushort getNextActorNetId(bool allowNonMainPlayer = false)
	{
		if (isLocalAI)
		{
			return Global.level.mainPlayer.getStartNetId();
		}
		ushort result = curMaxNetId;
		curMaxNetId++;
		if (curMaxNetId >= getStartNetId() + 5000)
		{
			curMaxNetId = getFirstAvailableNetId();
		}
		return result;
	}

	public void setNextActorNetId(ushort curMaxNetId)
	{
		this.curMaxNetId = curMaxNetId;
	}

	public bool isCrouchHeld()
	{
		string crouchKey = "down";
		if (character != null && character.reversedGravity) {
			crouchKey = "up";
		}
		if (isControllingPuppet())
		{
			return true;
		}
		if (character.mk5RideArmorPlatform != null) {
			return true;
		}
		if (character != null && !character.canCrouch())
		{
			return false;
		}
		if (!isAxl || Options.main.axlAimMode == 2) {
			return input.isHeld(crouchKey, this);
		}
		if (input.isHeld("axlcrouch2", this))
		{
			return true;
		}
		if (Options.main.axlAimMode == 1) {
			if (input.isHeld(crouchKey, this)) {
				return !input.isHeld("aimangledown", this);
			}
			return false;
		} else if (!Options.main.axlSeparateAimDownAndCrouch) {
			return (
				input.isHeld(crouchKey, this) &&
				!input.isHeld(Control.AimLeft, this) &&
				!input.isHeld(Control.AimRight, this)
			);
		}
		if (input.isHeld(crouchKey, this))
		{
			return !input.isHeld("aimdown", this);
		}
		return false;
	}

	public void update() {
		hyperMaverickCount = 0;
		Helpers.decrementTime(ref disguiseRevealTime);
		if (Global.level.isRaidBossMode() == true && !isRaidBoss) {
			autoScrapTimer += 1;
			if (autoScrapTimer > 240) {
				scrap++;
				autoScrapTimer = 0;
			}
		}
		if (character != null) {
			character.fgMotion = false;
		}
		for (int i = copyShotDamageEvents.Count - 1; i >= 0; i--) {
			if (Global.time - copyShotDamageEvents[i].time > 2f) {
				copyShotDamageEvents.RemoveAt(i);
			}
		}
		for (int j = grenades.Count - 1; j >= 0; j--) {
			if (grenades[j].destroyed || grenades[j] == null) {
				grenades.RemoveAt(j);
			}
		}
		readyTime += Global.spf;
		if (readyTime >= 1.75f) {
			readyTextOver = true;
		}
		if (Global.level.gameMode.isOver && aiTakeover) {
			aiTakeover = false;
			isAI = false;
			if (character != null) {
				character.ai = null;
			}
		}
		if (!Global.level.gameMode.isOver) {
			respawnTime -= Global.spf;
		}
		if (ownedByLocalPlayer && Global.isOnFrame(30)) {
			RPC.updatePlayer.sendRpc(id, kills, deaths);
			RPC.updateHdmPlayer.sendRpc(id, assists, isNonSpectatorOverride);
		}
		if (character == null && respawnTime <= 0f && eliminated()) {
			if (Global.serverClient != null && isMainPlayer) {
				RPC.makeSpectator.sendRpc(id, makeSpectator: true);
			} else {
				isSpectator = true;
			}
			return;
		}
		vileFormToRespawnAs = 0;
		hyperSigmaRespawn = false;
		hyperXRespawn = false;
		if (isVile) {
			int maxRAIndex = 4;
			if (character?.isVileMK2 == true || character?.isVileMK5 == true) {
				maxRAIndex = 4;
			}
			if (isSelectingRA()) {
				if (input.isPressedMenu("menudown")) {
					selectedRAIndex--;
					if (selectedRAIndex < 0) {
						selectedRAIndex = maxRAIndex;
					}
				} else if (input.isPressedMenu("menuup")) {
					selectedRAIndex++;
					if (selectedRAIndex > maxRAIndex) {
						selectedRAIndex = 0;
					}
				}
			}
			if (canReviveVile()) {
				if (input.isPressed("special1", this) || Global.shouldAiAutoRevive) {
					reviveVile(toMK5: false);
				} else if (input.isPressed("shoot", this) && !lastDeathWasVileMK2) {
					reviveVile(toMK5: true);
				}
			}
			if (canEnterLastStand() && input.isPressed("special2", this)) {
				resistDeathVile();
			}
		}
		if (isSigma) {
			if (isSelectingCommand()) {
				if (maverickWeapon.selCommandIndexX == 1) {
					if (input.isPressedMenu("menudown")) {
						maverickWeapon.selCommandIndex--;
						if (maverickWeapon.selCommandIndex < 1) {
							maverickWeapon.selCommandIndex = 4;
						}
					} else if (input.isPressedMenu("menuup")) {
						maverickWeapon.selCommandIndex++;
						if (maverickWeapon.selCommandIndex > 4) {
							maverickWeapon.selCommandIndex = 1;
						}
					}
				} else if (input.isPressedMenu("left") && maverickWeapon.selCommandIndexX == 2) {
					maverickWeapon.selCommandIndexX = 1;
				} else if (input.isPressedMenu("right") && maverickWeapon.selCommandIndexX == 0) {
					maverickWeapon.selCommandIndexX = 1;
				}
			}
			if (canReviveSigma(out var spawnPoint2) && (input.isPressed("special1", this) || Global.level.isHyper1v1() || Global.shouldAiAutoRevive)) {
				reviveSigma(spawnPoint2);
			}
		} else if (isX && canReviveX() && (input.isPressed("special2", this) || Global.shouldAiAutoRevive)) {
			reviveX();
		}
		if (character == null) {
			bool sendRpc = ownedByLocalPlayer;
			ushort charNetId = getCharActorNetId();
			if (shouldRespawn()) {
				SpawnPoint spawnPoint = Global.level.getSpawnPoint(this, !warpedInOnce);
				if (spawnPoint == null) {
					return;
				}
				int spawnPointIndex = Global.level.spawnPoints.IndexOf(spawnPoint);
				spawnCharAtSpawnIndex(spawnPointIndex, charNetId, sendRpc);
			}
		}
		updateWeapons();
	}

	public bool eliminated()
	{
		if ((Global.level.gameMode is Elimination || Global.level.gameMode is TeamElimination) && !isSpectator)
		{
			if (deaths >= Global.level.gameMode.playingTo)
			{
				return true;
			}
			if (Global.level.isNon1v1Elimination())
			{
				ServerPlayer obj = serverPlayer;
				if (obj != null && obj.joinedLate)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool shouldRespawn()
	{
		if (character != null)
		{
			return false;
		}
		if (respawnTime > 0f)
		{
			return false;
		}
		if (!ownedByLocalPlayer)
		{
			return false;
		}
		if (isSpectator)
		{
			return false;
		}
		if (eliminated())
		{
			return false;
		}
		if (isAI)
		{
			return true;
		}
		if (Global.level.is1v1())
		{
			return true;
		}
		if (!spawnedOnce)
		{
			spawnedOnce = true;
			return true;
		}
		if (!Menu.inMenu && input.isPressedMenu("menuselectprimary"))
		{
			return true;
		}
		if (respawnTime < -10f)
		{
			return true;
		}
		return false;
	}

	public void spawnCharAtSpawnIndex(int spawnPointIndex, ushort charNetId, bool sendRpc)
	{
		if (Global.level.spawnPoints != null && spawnPointIndex < Global.level.spawnPoints.Count)
		{
			SpawnPoint spawnPoint = Global.level.spawnPoints[spawnPointIndex];
			spawnCharAtPoint(new Point(spawnPoint.pos.x, spawnPoint.getGroundY()), spawnPoint.xDir, charNetId, sendRpc);
		}
	}

	public void spawnCharAtPoint(Point pos, int xDir, ushort charNetId, bool sendRpc)
	{
		if (sendRpc)
		{
			RPC.spawnCharacter.sendRpc(pos, xDir, id, charNetId);
		}
		if (Global.level.gameMode.isTeamMode)
		{
			alliance = newAlliance;
		}
		charNum = newCharNum;

		if (isRaidBoss && charNum > 1) {
			charNum = 1;
		}
		if (isMainPlayer)
		{
			previousLoadout = loadout;
			applyLoadoutChange();
			hyperChargeSlot = ((!Global.level.is1v1()) ? Options.main.hyperChargeSlot : 0);

			if (isSummoner()) {
				currentMaverickCommand = MaverickAIBehavior.Defend;
				if (Options.main.maverickStartFollowSummon) {
					currentMaverickCommand = MaverickAIBehavior.Follow;
				}
			} else if (isPuppeteer()) {
				currentMaverickCommand = MaverickAIBehavior.Defend;
				if (Options.main.maverickStartFollow) {
					currentMaverickCommand = MaverickAIBehavior.Follow;
				}
			}

			if (Global.level.isHyperDM() && isSigma) {
				if (hyperSigmaManager == null) { hyperSigmaManager = new HyperSigmaManager(this); }
			}
			else if (hyperSigmaManager != null) {
				hyperSigmaManager.RemoveAll();
				hyperSigmaManager = null;
			}
		}
		else if (isAI && Global.level.isTraining())
		{
			previousLoadout = loadout;
			applyLoadoutChange();
			hyperChargeSlot = ((!Global.level.is1v1()) ? Options.main.hyperChargeSlot : 0);

			if (isSummoner()) {
				currentMaverickCommand = MaverickAIBehavior.Defend;
				if (Options.main.maverickStartFollowSummon) {
					currentMaverickCommand = MaverickAIBehavior.Follow;
				}
			} else if (isPuppeteer()) {
				currentMaverickCommand = MaverickAIBehavior.Defend;
				if (Options.main.maverickStartFollow) {
					currentMaverickCommand = MaverickAIBehavior.Follow;
				}
			}
		}
		configureWeapons();
		maxHealth = getMaxHealth();
		if (isSigma)
		{
			sigmaMaxAmmo = 32;
			if (isSigma1())
			{
				sigmaAmmo = 32;
				sigmaMaxAmmo = 32;
			}
			else if (isSigma2())
			{
				sigmaAmmo = 0f;
			}
		}
		health = maxHealth;
		shieldHealth = getShieldlMaxHealth();
		if (isVile && isPilotVile() && !Global.level.isHyperMatch() && disguise == null && character?.isVileMK2 != true) {
			shieldHealth = MathF.Floor(shieldHealth/2);
		}
		assassinHitPos = null;
		if (character == null)
		{
			bool mk2VileOverride = false;
			if (isVile && Global.level.isHyperMatch()) {
				mk2VileOverride = true;
			}
			character = new Character(this, pos.x, pos.y, xDir, isVisible: false, charNetId, ownedByLocalPlayer, isWarpIn: true, mk2VileOverride);
			if ((Global.level.isHyperMatch() || isRaidBoss) && ownedByLocalPlayer)
			{
				if (Global.level.isHyper1v1()) {
					scrap = Global.maxScrap;
				}
				if (isX) {
					setUltimateArmor(addOrRemove: true);
				}
				if (isZero) {
					if (isZBusterZero()) {
						loadout.zeroLoadout.hyperMode = 0;
					}
					if (loadout.zeroLoadout.hyperMode == 0 || isRaidBoss) {
						character.blackZeroTime = character.maxHyperZeroTime + 1f;
						character.hyperZeroUsed = true;
						RPC.setHyperZeroTime.sendRpc(character.player.id, character.blackZeroTime, 0);
					}
					if (loadout.zeroLoadout.hyperMode == 2 || isRaidBoss) {
						character.isNightmareZero = true;
						character.hyperZeroUsed = true;
					}
					if (loadout.zeroLoadout.hyperMode == 1 || isRaidBoss) {
						character.awakenedZeroTime = Global.spf;
						character.hyperZeroUsed = true;
						RPC.setHyperZeroTime.sendRpc(character.player.id, character.awakenedZeroTime, 2);
					}
				}
				if (isAxl) {
					if (loadout.axlLoadout.hyperMode == 0) {
						character.whiteAxlTime = character.maxHyperAxlTime;
						character.hyperAxlUsed = true;
						if (Global.level.is1v1()) {
							DoubleBullet db = new DoubleBullet();
							weapons[0] = db;
						}
						RPC.setHyperZeroTime.sendRpc(character.player.id, character.whiteAxlTime, 1);
					} else {
						character.stealthAxlTime = character.maxStealthAxlTime;
						character.hyperAxlUsed = true;
						RPC.setHyperZeroTime.sendRpc(character.player.id, character.stealthAxlTime, 3);
					}
				}
			}
			lastCharacter = character;
		}
		if (isAI)
		{
			character.addAI();
		}
		if (character.rideArmor != null)
		{
			character.rideArmor.xDir = xDir;
		}
		if (isCamPlayer)
		{
			Global.level.snapCamPos(character.getCamCenterPos(), null);
		}
		warpedIn = true;
	}

	public void startPossess(Player possesser, bool sendRpc = false)
	{
		possessedTime = 6f;
		this.possesser = possesser;
		if (sendRpc)
		{
			RPC.possess.sendRpc(possesser.id, id, isUnpossess: false);
		}
	}

	public void possesseeUpdate()
	{
		if (Global.isOnFrameCycle(60) && character != null)
		{
			character.damageHistory.Add(new DamageEvent(possesser, 136, 288, envKillOnly: true, Global.time));
		}
		float myMashValue = mashValue();
		possessedTime -= myMashValue;
		if (possessedTime < 0f)
		{
			possessedTime = 0f;
			RPC.possess.sendRpc(0, id, isUnpossess: true);
		}
	}

	public void possesserUpdate()
	{
		if (character != null && !character.destroyed)
		{
			input.possessedControlHeld["left"] = Global.input.isHeld("left", Global.level.mainPlayer);
			input.possessedControlHeld["right"] = Global.input.isHeld("right", Global.level.mainPlayer);
			input.possessedControlHeld["up"] = Global.input.isHeld("up", Global.level.mainPlayer);
			input.possessedControlHeld["down"] = Global.input.isHeld("down", Global.level.mainPlayer);
			input.possessedControlHeld["jump"] = Global.input.isHeld("jump", Global.level.mainPlayer);
			input.possessedControlHeld["dash"] = Global.input.isHeld("dash", Global.level.mainPlayer);
			input.possessedControlHeld["taunt"] = Global.input.isHeld("taunt", Global.level.mainPlayer);
			byte inputHeldByte = Helpers.boolArrayToByte(new bool[8]
			{
				input.possessedControlHeld["left"],
				input.possessedControlHeld["right"],
				input.possessedControlHeld["up"],
				input.possessedControlHeld["down"],
				input.possessedControlHeld["jump"],
				input.possessedControlHeld["dash"],
				input.possessedControlHeld["taunt"],
				false
			});
			input.possessedControlPressed["left"] = Global.input.isPressed("left", Global.level.mainPlayer);
			input.possessedControlPressed["right"] = Global.input.isPressed("right", Global.level.mainPlayer);
			input.possessedControlPressed["up"] = Global.input.isPressed("up", Global.level.mainPlayer);
			input.possessedControlPressed["down"] = Global.input.isPressed("down", Global.level.mainPlayer);
			input.possessedControlPressed["jump"] = Global.input.isPressed("jump", Global.level.mainPlayer);
			input.possessedControlPressed["dash"] = Global.input.isPressed("dash", Global.level.mainPlayer);
			input.possessedControlPressed["taunt"] = Global.input.isPressed("taunt", Global.level.mainPlayer);
			byte inputPressedByte = Helpers.boolArrayToByte(new bool[8]
			{
				input.possessedControlPressed["left"],
				input.possessedControlPressed["right"],
				input.possessedControlPressed["up"],
				input.possessedControlPressed["down"],
				input.possessedControlPressed["jump"],
				input.possessedControlPressed["dash"],
				input.possessedControlPressed["taunt"],
				false
			});
			RPC.syncPossessInput.sendRpc(id, inputHeldByte, inputPressedByte);
		}
	}

	public void unpossess(bool sendRpc = false)
	{
		possessedTime = 0f;
		possesser = null;
		input.possessedControlHeld.Clear();
		input.possessedControlPressed.Clear();
		if (sendRpc)
		{
			RPC.possess.sendRpc(0, id, isUnpossess: true);
		}
	}

	public bool isPossessed()
	{
		return possessedTime > 0f;
	}

	public bool canBePossessed()
	{
		if (character == null || character.destroyed)
		{
			return false;
		}
		if (character.isCCImmune())
		{
			return false;
		}
		if (character.ctfFlag != null)
		{
			return false;
		}
		if (possessedTime > 0f)
		{
			return false;
		}
		if (character.isVaccinated())
		{
			return false;
		}
		return true;
	}

	public void transformAxl(DNACore dnaCore, bool firstTransform)
	{
		character.undisguiseTime = 0.33f;
		float whiteAxlTime = character.whiteAxlTime;
		MusicWrapper tempMusicSource = null;
		if (character.charMusicSource != null) {
			tempMusicSource = character.charMusicSource;
			tempMusicSource.pause();
			character.charMusicSource = null;
		}
		RideArmor tempRide = null;
		if (ownedByLocalPlayer && character.vileStartRideArmor != null) {
			if (dnaCore.charNum == 2 && dnaCore.loadout.vileLoadout.core == 1 && firstTransform) {
				character.vileStartRideArmor.selfDestructTime = Global.spf;
				RPC.actorToggle.sendRpc(character.vileStartRideArmor.netId, RPCActorToggleType.StartMechSelfDestruct);
				character.vileStartRideArmor = null;
			} else {
				tempRide = character.vileStartRideArmor;
			}
		}
		disguise = new Disguise(dnaCore.name);
		currentDnaCore = dnaCore;
		charNum = dnaCore.charNum;
		oldArmorFlag = armorFlag;
		//oldFrozenCastle = frozenCastle;
		//oldSpeedDevil = speedDevil;
		oldUltimateArmor = ultimateArmor;
		armorFlag = dnaCore.armorFlag;
		//frozenCastle = dnaCore.frozenCastle;
		//speedDevil = dnaCore.speedDevil;
		ultimateArmor = dnaCore.ultimateArmor;
		if (ownedByLocalPlayer)
		{
			string json = JsonConvert.SerializeObject(new RPCAxlDisguiseJson(id, disguise.targetName));
			Global.serverClient?.rpc(RPC.axlDisguise, json);
		}
		//float targetHealth = dnaCore.maxHealth;
		//if (targetHealth < 16) targetHealth = 16;
		//maxHealth = targetHealth + (float)(heartTanks * getHeartTankModifier() * getHealthModifier());
		oldAxlLoadout = loadout;
		loadout = dnaCore.loadout;
		oldWeapons = weapons;
		weapons = new List<Weapon>(dnaCore.weapons);
		configureStaticWeapons();
		if (charNum == 1)
		{
			if (loadout.zeroLoadout.melee == 0)
			{
				weapons.Add(new ZSaber(this));
			}
			else if (loadout.zeroLoadout.melee == 1)
			{
				weapons.Add(new KKnuckleWeapon(this));
			}
			else
			{
				weapons.Add(new ZeroBuster());
			}
		}
		if (charNum == 4)
		{
			weapons.Add(new SigmaMenuWeapon());
		}
		if (character.vileStartRideArmor != null) {
			weapons.Add(new MechMenuWeapon(VileMechMenuType.All));
		}
		if (whiteAxlTime > 0) {
			weapons.Add(new AssassinBullet());
		}
		weapons.Add(new UndisguiseWeapon());
		weaponSlot = 0;
		zeroGigaAttackWeapon.ammo = dnaCore.rakuhouhaAmmo;
		zeroDarkHoldWeapon.ammo = dnaCore.rakuhouhaAmmo;
		sigmaAmmo = dnaCore.rakuhouhaAmmo;
		vileRideWeapon = dnaCore.rideWeapons;
		bool isVileMK2 = charNum == 2 && dnaCore.hyperMode == DNACoreHyperMode.VileMK2;
		bool isVileMK3 = charNum == 2 && dnaCore.hyperMode == DNACoreHyperMode.VileMK5;
		Character retChar = new Character(this, character.pos.x, character.pos.y, character.xDir, isVisible: true, character.netId, ownedByLocalPlayer: true, isWarpIn: false, isVileMK2, isVileMK3);
		retChar.undisguiseTime = 0.33f;
		if (isVileMK3)
		{
			retChar.vileForm = 2;
		}
		else if (isVileMK2)
		{
			retChar.vileForm = 1;
		}
		retChar.addTransformAnim();
		if (isAI)
		{
			retChar.addAI();
		}
		retChar.xDir = character.xDir;
		character.changeState(new Idle(), forceChange: true);
		character = retChar;
		if (charNum == 3)
		{
			character.axlSwapTime = 0.25f;
		}
		else
		{
			weapon.shootTime = 0.25f;
		}
		/*
		if (charNum == 1 && dnaCore.hyperMode == DNACoreHyperMode.BlackZero)
		{
			character.blackZeroTime = character.maxHyperZeroTime;
			RPC.playerToggle.sendRpc(id, RPCToggleType.SetBlackZero);
		}
		else if (charNum == 3 && dnaCore.hyperMode == DNACoreHyperMode.WhiteAxl)
		{
			character.whiteAxlTime = character.maxHyperAxlTime;
			RPC.playerToggle.sendRpc(id, RPCToggleType.SetWhiteAxl);
		}
		else if (charNum == 1 && dnaCore.hyperMode == DNACoreHyperMode.AwakenedZero)
		{
			character.awakenedZeroTime = Global.spf;
		}
		else if (charNum == 1 && dnaCore.hyperMode == DNACoreHyperMode.NightmareZero)
		{
			character.isNightmareZero = true;
		}
		*/
		if (whiteAxlTime > 0) {
			character.whiteAxlTime = whiteAxlTime;
			if (isZero) {
				if (loadout.zeroLoadout.hyperMode == 0) {
					character.blackZeroTime = whiteAxlTime;
				}
				if (loadout.zeroLoadout.hyperMode == 2) {
					character.isNightmareZero = true;
				}
				if (loadout.zeroLoadout.hyperMode == 1) {
					character.awakenedZeroTime = Global.spf;
				}
				character.hyperZeroUsed = true;
			} else if (isAxl) {
				character.whiteAxlTime = whiteAxlTime;
			} else if (isX) {
				if (hasAnyArmor()) {
					setChipNum(0, remove: false);
					setChipNum(1, remove: false);
					setChipNum(2, remove: false);
					setChipNum(3, remove: false);
					character.enableOverclock(0);
					character.enableOverclock(1);
					character.enableOverclock(2);
					character.enableOverclock(3);
				} else if (hasBodyArmor((int)ArmorId.Force)) {
					addForceNovaStrike();
				} else {
					ultimateArmor = true;
					addNovaStrike();
				}
			} else if (isVile) {
				character.isLastStand = true;
			}
		}
		// Make pilot have Gunner stats.
		if (dnaCore.loadout.vileLoadout.core == 1) {
			dnaCore.loadout.vileLoadout.core = 0;
			dnaCore.weapons.RemoveAll((Weapon w) => w is MechMenuWeapon);
		}
		if (ownedByLocalPlayer && tempRide != null) {
			character.vileStartRideArmor = tempRide;
		}
		// This one prevents spawning 2 rides at the same time.
		character.alreadySummonedNewMech = true;
		if (tempMusicSource != null) {
			character.charMusicSource = tempMusicSource;
			tempMusicSource.moveWithActor = true;
			tempMusicSource.musicSourceActor = character;
			tempMusicSource.moveSnap = true;
			tempMusicSource.musicSourcePos = character.getCenterPos();
			tempMusicSource.play();
		}
	}

	public void revertToAxl()
	{
		character.undisguiseTime = 0.33f;
		preTransformedAxl.undisguiseTime = 0.33f;
		float whiteAxlTime = character.whiteAxlTime;
		MusicWrapper tempMusicSource = null;
		if (character.charMusicSource != null) {
			tempMusicSource = character.charMusicSource;
			character.charMusicSource = null;
		}
		disguise = null;
		RideArmor tempRide = null;
		if (ownedByLocalPlayer)
		{
			string json = JsonConvert.SerializeObject(new RPCAxlDisguiseJson(id, ""));
			Global.serverClient?.rpc(RPC.axlDisguise, json);
			if (character.vileStartRideArmor != null) {
				tempRide = character.vileStartRideArmor;
			}
		}
		Point oldPos = character.pos;
		int oldDir = character.xDir;

		if (isZero) {
			currentDnaCore.rakuhouhaAmmo = zeroGigaAttackWeapon.ammo;
			if (character.isNightmareZeroBS.getValue()) {
				currentDnaCore.rakuhouhaAmmo = zeroDarkHoldWeapon.ammo;
			}
		}
		currentDnaCore = null;

		character.destroySelf();
		Global.level.gameObjects.Add(preTransformedAxl);
		character = preTransformedAxl;
		character.addTransformAnim();
		preTransformedAxl = null;
		charNum = 3;
		character.pos = oldPos;
		character.xDir = oldDir;
		maxHealth = getMaxHealth();
		health = Math.Min(health, maxHealth);
		loadout = oldAxlLoadout;
		weapons = oldWeapons;
		oldWeapons = null;
		oldAxlLoadout = null;
		configureStaticWeapons();
		weaponSlot = 0;
		armorFlag = oldArmorFlag;
		//speedDevil = oldSpeedDevil;
		//frozenCastle = oldFrozenCastle;
		ultimateArmor = oldUltimateArmor;
		/*
		if (weapons != null)
		{
			foreach (Weapon weapon in weapons)
			{
				if (!weapon.isCmWeapon())
				{
					weapon.ammo = weapon.maxAmmo;
				}
			}
		}
		*/
		character.changeSpriteFromName("idle", resetFrame: true);

		if (ownedByLocalPlayer) {
			weapons.RemoveAll((Weapon w) => w is MechMenuWeapon);
		}
		if (ownedByLocalPlayer && tempRide != null) {
			character.vileStartRideArmor = tempRide;
			weapons.Insert(3, new MechMenuWeapon(VileMechMenuType.All));
		}
		character.alreadySummonedNewMech = true;
		if (tempMusicSource != null) {
			character.charMusicSource = tempMusicSource;
			character.charMusicSource.moveWithActor = true;
			character.charMusicSource.moveSnap = true;
			character.charMusicSource.musicSourceActor = character;
			character.charMusicSource.musicSourcePos = character.getCenterPos();
		}
		character.whiteAxlTime = whiteAxlTime;
	}

	public void revertToAxlDeath()
	{
		if (character.charMusicSource != null) {
			character.removeCharMusicSource();
		}
		disguise = null;
		if (ownedByLocalPlayer)
		{
			string json = JsonConvert.SerializeObject(new RPCAxlDisguiseJson(id, ""));
			Global.serverClient?.rpc(RPC.axlDisguise, json);
			if (character.vileStartRideArmor != null) {
				character.vileStartRideArmor.selfDestructTime = Global.spf;
				RPC.actorToggle.sendRpc(character.vileStartRideArmor.netId, RPCActorToggleType.StartMechSelfDestruct);
			}
		}
		preTransformedAxl = null;
		charNum = 3;
		maxHealth = 16f;
		health = Math.Min(health, maxHealth);
		loadout = oldAxlLoadout;
		configureWeapons();
		weaponSlot = 0;
		armorFlag = oldArmorFlag;
		//speedDevil = oldSpeedDevil;
		//frozenCastle = oldFrozenCastle;
		ultimateArmor = oldUltimateArmor;
		character.addTransformAnim();
	}

	public bool hasArmor()
	{
		if (isRaidBoss) {
			return true;
		}
		if (bodyArmorNum <= 0 && bootsArmorNum <= 0 && armArmorNum <= 0)
		{
			return helmetArmorNum > 0;
		}
		return true;
	}

	public bool hasArmor(int version)
	{
		if (isRaidBoss) {
			return true;
		}
		if (bodyArmorNum != version && bootsArmorNum != version && armArmorNum != version)
		{
			return helmetArmorNum == version;
		}
		return true;
	}

	public bool hasAllArmor()
	{
		if (isRaidBoss) {
			return true;
		}
		if (bodyArmorNum > 0 && bootsArmorNum > 0 && armArmorNum > 0)
		{
			return helmetArmorNum > 0;
		}
		return false;
	}

	public bool hasAllArmor(ArmorId armor) {
		if (isRaidBoss) {
			return true;
		}
		if (bodyArmorNum == (int)armor && bootsArmorNum == (int)armor
		&& armArmorNum == (int)armor && helmetArmorNum == (int)armor
		) {
			return true;
		}
		return false;
	}

	public bool hasAllX3Armor()
	{
		if (isRaidBoss) {
			return true;
		}
		if (bodyArmorNum == 3 && bootsArmorNum == 3 && armArmorNum == 3)
		{
			return helmetArmorNum == 3;
		}
		return false;
	}

	public bool canUpgradeGoldenX()
	{
		if (character != null && isX && !isDisguisedAxl && !(character.charState is Die) && !Global.level.is1v1() && hasAllX3Armor() && !hasAnyChip() && !hasUltimateArmor() && !hasGoldenArmor() && scrap >= 5)
		{
			return !usedChipOnce;
		}
		return false;
	}

	public bool canUpgradeX3Chip() {
		if (character != null && isX && !isDisguisedAxl && !(character.charState is Die) && !Global.level.is1v1() && hasAllX3Armor() && !hasUltimateArmor() && !hasGoldenArmor()) {
			return true;
		}
		return false;
	}

	public bool canUpgradeUltimateX()
	{
		if (character != null && isX && !isDisguisedAxl && !(character.charState is Die) && !Global.level.is1v1() && !hasUltimateArmor() && !hasAnyArmorEquipped()) {
			return scrap >= ultimateArmorCost;
		}
		return false;
	}

	public bool canOverclock(ArmorP arg) {
		if (character != null && isX && !isDisguisedAxl
			&& !(character.charState is Die) && !Global.level.is1v1() && !hasUltimateArmor()
			&& Player.getArmorNum(armorFlag, (int)arg) == (int)ArmorId.Xtreme
			&& character.overclockTime[(int)arg] <= 0
		) {
			return (scrap >= overclockPrice());
		}
		return false;
	}

	public int overclockPrice() {
		if (Global.level.isHyperDM()) { return 0; }
		/*
		int hyperCount = 0;
		if (character != null) {
			for (int i = 0; i < 4; i++) {
				if (character.hasOverclock((ArmorP)i)) hyperCount++;
			}
		}
		if (hyperCount >= 3 && chipPrice() < 2) {
			return 2;
		}
		*/
		return chipPrice();
	}

	public int chipPrice() {
		if (Global.level.isHyperDM()) { return 0; }
		int chipCount = 0;
		if (character != null) {
			for (int i = 0; i < 4; i++) {
				if (character.chipPucrashed[i]) chipCount++;
			}
		}
		if (chipCount == 0) return 2;
		return 1;
	}

	public bool hasAnyXtremeArmorPieces() {
		if (hasHelmetArmor(ArmorId.Xtreme)
		|| hasBodyArmor(ArmorId.Xtreme)
		|| hasArmArmor(ArmorId.Xtreme)
		|| hasBootsArmor(ArmorId.Xtreme)){
			return true;
		}
		return false;
	}

	public void destroy()
	{
		character?.destroySelf();
		character = null;
		removeOwnedActors();
		foreach (MusicWrapper musicWrapper in musicWrappers.Values) {
			musicWrapper.destroy();
		}
	}

	public void removeOwnedActors()
	{
		foreach (GameObject gameObject in Global.level.gameObjects)
		{
			if (gameObject is Actor actor && actor.netOwner == this && actor.cleanUpOnPlayerLeave())
			{
				actor.destroySelf();
			}
		}
	}

	public void removeOwnedMines()
	{
		for (int i = magnetMines.Count - 1; i >= 0; i--)
		{
			magnetMines[i].destroySelf();
		}
	}

	public void removeOwnedTurrets()
	{
		for (int i = turrets.Count - 1; i >= 0; i--)
		{
			turrets[i].destroySelf();
		}
	}

	public void removeOwnedGrenades()
	{
		for (int i = grenades.Count - 1; i >= 0; i--)
		{
			grenades[i].destroySelf();
		}
		grenades.Clear();
	}

	public void removeOwnedIceStatues()
	{
		for (int i = iceStatues.Count - 1; i >= 0; i--)
		{
			iceStatues[i].destroySelf();
		}
		iceStatues.Clear();
	}

	public void removeOwnedSeeds()
	{
		for (int i = seeds.Count - 1; i >= 0; i--)
		{
			seeds[i].destroySelf();
		}
		seeds.Clear();
	}

	public void removeOwnedMechaniloids()
	{
		for (int i = mechaniloids.Count - 1; i >= 0; i--)
		{
			mechaniloids[i].destroySelf();
		}
	}

	public int tankMechaniloidCount()
	{
		return mechaniloids.Count((Actor m) => m is Mechaniloid mechaniloid && mechaniloid.type == MechaniloidType.Tank);
	}

	public int hopperMechaniloidCount()
	{
		return mechaniloids.Count((Actor m) => m is Mechaniloid mechaniloid && mechaniloid.type == MechaniloidType.Hopper);
	}

	public int birdMechaniloidCount()
	{
		return mechaniloids.Count((Actor m) => m is BirdMechaniloidProj);
	}

	public int fishMechaniloidCount()
	{
		return mechaniloids.Count((Actor m) => m is Mechaniloid mechaniloid && mechaniloid.type == MechaniloidType.Fish);
	}

	public void awardScrap() {
		/*if (axlBulletType == 6 && isAxl) {
			return;
		}*/
		Character obj = character;
		if (!Global.level.isHyperDM() && !isRaidBoss) {
			if (character?.isCCImmuneHyperMode() == true) {
				return;
			}
		}
		if (isHunters) {
			fillSubtank(6);
		} else if (isX && hasUltimateArmor() && character != null && health > 0) {
			fillSubtank(3);
		} else {
			fillSubtank(4);
		}
		if (isRaidBoss && shieldHealth < maxHealth * 4) {
			shieldHealth += 6;
		}
		scrap++;
	}

	// For On-Kill mechanics.
	public void onKillEffects() {
		if (!ownedByLocalPlayer) {
			return; 
		}
		if (isX && character != null) {
			if (hasHelmetArmor(ArmorId.Force)) {
				foreach (Weapon weapon in weapons) {
					if (weapon is HyperBuster || weapon is GigaCrush ||
						weapon is MegaCrush || weapon is ForceNovaStrike ||
						weapon is NovaStrikeSeraph
					) {
						continue;
					}
					weapon.addPercentAmmo(25);
				}
			}
			if (hasUltimateArmor() && character != null && health > 0) {
				if (shieldHealth < maxHealth) { shieldHealth++; }
				foreach (Weapon weapon in weapons) {
					weapon.addPercentAmmo(25);
				}
			}
		}
		if (isVile && character != null) {
			if (hasModule(VileModuleIds.SpeedDevil)) {
				character.speedDevilTimer = 2.25f;
			}
			if (hasModule(VileModuleIds.PhoenixFlame)) {
				VileWeaponSystem vws = weapons.First((Weapon wp) => wp is VileWeaponSystem) as VileWeaponSystem;
				if (vws != null) {
					vws.reduceAllWeaponsCooldown(100);
					vileAmmo += PhoenixFlame.ammoRefill;
					if (vileAmmo > vileMaxAmmo) {
						vileAmmo = vileMaxAmmo;
					}
					character.longshotGizmoCount = 0;
					character.isShootingLongshotGizmo = false;
				}
				Anim tempAnim = new Anim(
					character.getCenterPos().addxy(0, -8),
					"circleblaze_fade",
					character.xDir,
					null, true, sendRpc: false,
					zIndex: character.zIndex - 1L,
					host: character
				);
				tempAnim.sprite.frameIndex = 5;
				tempAnim.sprite.frameSpeed = 1f;
				tempAnim.xScale = 0.8f;
				tempAnim.yScale = 0.8f;
				tempAnim.zIndex = character.zIndex + 1L;
			}
			if (hasModule(VileModuleIds.FrozenCastle)) {
				if (character.frozenCastlePending + character.frozenCastleStacks < 2) {
					character.frozenCastlePending++;
				}
				character.frozenCastleCooldown = 1.5f;
			}
		}
		if (isAxl && character != null) {
			int weaponCount = 0;
			// Calculate the ammount of Primary weapons.
			// Does not count for sidearms/secondaries.
			// Sidearms are Axl bullets sand CM weapons.
			// In other ones, the ones with infinite ammo.
			foreach (Weapon weapon in weapons) {
				if (weapon is not AxlWeapon axlWeapon) {
					continue;
				}
				// Check if it's sidearm and a real weapon.
				// Things like DNA and Assasination are not considered real weapons.
				if (!axlWeapon.isSideArm && axlWeapon.isRealWeapon) {
					weaponCount++;
				}
			}
			// Calculate the ammount of reload based on main weapon count.
			float ammoReloadCount = 12.5f / weaponCount;

			foreach (Weapon weapon in weapons) {
				if (weapon is not AxlWeapon axlWeapon) {
					continue;
				}
				if (axlWeapon.isSideArm) {
					// Sidearm reload is a fixed number.
					weapon.addPercentAmmo(12.5f);
				}
				else if (ammoReloadCount > 0) {
					// Normal weapons reload.
					weapon.addPercentAmmo(ammoReloadCount);
				}
			}
		}
		
	}

	public int getStartScrap()
	{
		if (Global.level.levelData.isTraining() || Global.anyQuickStart)
		{
			return Global.maxScrap;
		}
		if (Global.level?.server?.customMatchSettings != null)
		{
			return Global.level.server.customMatchSettings.startScrap;
		}
		return 3;
	}

	public int getRespawnTime()
	{
		if (Global.level.isTraining() || Global.level.isRace())
		{
			return 2;
		}
		if (Global.level.gameMode is ControlPoints && alliance == 1)
		{
			return 8;
		}
		if (Global.level.gameMode is KingOfTheHill)
		{
			return 7;
		}
		if (Global.level.isHyperDM())
			return 3;
		return 5;
	}

	public bool canReviveVile()
	{
		return false;
		if (!Global.level.isElimination() &&
			limboChar != null &&
			lastDeathCanRevive &&
			isVile && newCharNum == 2 &&
			scrap >= 5 && !lastDeathWasVileMK5
		) {
			return true;
		}
		return false;
	}

	public bool canEnterLastStand()
	{
		if (!Global.level.isElimination() && limboChar != null && lastDeathCanRevive && isVile && newCharNum == 2 && scrap >= Character.lastStandCost)
		{
			return !lastDeathWasLastStand;
		}
		return false;
	}

	public bool canReviveSigma(out Point spawnPoint)
	{
		spawnPoint = Point.zero;
		if (Global.level.isHyper1v1() && !lastDeathWasSigmaHyper && limboChar != null && isSigma && newCharNum == 4)
		{
			return true;
		}
		int sigmaCost = reviveSigmaScrapCost;
		if (Global.level.isElimination()
			|| limboChar == null
			|| !lastDeathCanRevive
			|| !isSigma
			|| newCharNum != 4
			|| scrap < sigmaCost
			|| lastDeathWasSigmaHyper
		) {
			return false;
		}
		if (isSigma1())
		{
			Point deathPos = limboChar.pos;
			Rect rect = new Rect(deathPos.addxy(-7f, 0f), deathPos.addxy(7f, 112f));
			Point? closestHitPoint = Helpers.getClosestHitPoint(Global.level.checkCollisionsShape(rect.getShape(), null), deathPos, typeof(Wall));
			if (closestHitPoint.HasValue)
			{
				deathPos = new Point(deathPos.x, closestHitPoint.Value.y);
			}
			else if (isSigma1())
			{
				return false;
			}
			int w = 10;
			int h2 = 120;
			rect = new Rect(new Point(deathPos.x - (float)(w / 2), deathPos.y - (float)h2), new Point(deathPos.x + (float)(w / 2), deathPos.y - 25f));
			if (Global.level.checkCollisionsShape(rect.getShape(), null).Any((CollideData h) => h.gameObject is Wall))
			{
				return false;
			}
			if (deathPos.x - 100f < 0f || deathPos.x + 100f > (float)Global.level.width)
			{
				return false;
			}
			foreach (Player player in Global.level.players)
			{
				Character obj = player.character;
				if (obj != null && obj.isHyperSigmaBS.getValue() && player.isSigma1Or3() && player.character.pos.distanceTo(deathPos) < 298f)
				{
					return false;
				}
			}
		}
		else
		{
			if (isSigma2())
			{
				return true;
			}
			if (isSigma3())
			{
				if (limboChar != null)
				{
					return limboChar.canKaiserSpawn(out spawnPoint);
				}
				return false;
			}
		}
		return true;
	}

	public bool canReviveX()
	{
		if (!Global.level.isElimination()
			&& armorFlag == 0 && character?.charState is Die
			&& lastDeathCanRevive && isX && newCharNum == 0
			&& (scrap >= reviveXScrapCost)
		) {
			return !lastDeathWasXHyper;
		}
		return false;
	}

	public void reviveVile(bool toMK5)
	{
		scrap -= 5;
		if (toMK5)
		{
			vileFormToRespawnAs = 2;
		}
		else if (limboChar.vileForm == 0)
		{
			vileFormToRespawnAs = 1;
		}
		else if (limboChar.vileForm == 1)
		{
			vileFormToRespawnAs = 2;
		}
		respawnTime = 0f;
		character = limboChar;
		character.alreadySummonedNewMech = false;
		character.visible = true;
		maxHealth = 16f * getHealthModifier();
		if (explodeDieEffect != null)
		{
			explodeDieEffect.destroySelf();
			explodeDieEffect = null;
		}
		limboChar = null;
		if (!weapons.Any((Weapon w) => w is MechMenuWeapon))
		{
			weapons.Add(new MechMenuWeapon(VileMechMenuType.All));
		}
		if (isPilotVile() && character.vileStartRideArmor != null) {
			character.vileStartRideArmor.isPilotRide = false;
			character.vileStartRideArmor.setMaxHealth();
			character.vileStartRideArmor.health += RideArmor.scrapRideExtraHP; 
			character.vileStartRideArmor.goliathHealth += 4 + getHealthModifier();
		}
		character.changeState(new VileRevive(vileFormToRespawnAs == 2), forceChange: true);
		RPC.playerToggle.sendRpc(id, (vileFormToRespawnAs == 2) ? RPCToggleType.ReviveVileTo5 : RPCToggleType.ReviveVileTo2);
	}

	public void reviveVileNonOwner(bool toMK5)
	{
		if (toMK5)
		{
			vileFormToRespawnAs = 2;
		}
		else
		{
			vileFormToRespawnAs = 1;
		}
		respawnTime = 0f;
		character.alreadySummonedNewMech = false;
		character.visible = true;
		maxHealth = 16f * getHealthModifier();
		if (explodeDieEffect != null)
		{
			explodeDieEffect.destroySelf();
			explodeDieEffect = null;
		}
		character.changeState(new VileRevive(toMK5), forceChange: true);
	}

	public void resistDeathVile()
	{
		scrap -= Character.lastStandCost;
		respawnTime = 0f;
		character = limboChar;
		character.alreadySummonedNewMech = true;
		character.visible = true;
		maxHealth = (getMaxHealth() + getShieldlMaxHealth()) * getHealthModifier();
		if (explodeDieEffect != null)
		{
			explodeDieEffect.destroySelf();
			explodeDieEffect = null;
		}
		if (isPilotVile() && character.vileStartRideArmor != null) {
			character.vileStartRideArmor.isPilotRide = false;
			character.vileStartRideArmor.setMaxHealth();
			character.vileStartRideArmor.health = character.vileStartRideArmor.maxHealth; 
			character.vileStartRideArmor.goliathHealth += 4 * getHealthModifier();
		}
		limboChar = null;
		character.changeState(new ResistDeathVile(), forceChange: true);
		RPC.playerToggle.sendRpc(id, RPCToggleType.ResistDeathVile);
	}

	public void resistDeathVileNonOwner()
	{
		respawnTime = 0f;
		character.alreadySummonedNewMech = true;
		character.visible = true;
		maxHealth = (getMaxHealth() + 2 + getShieldlMaxHealth()) * getHealthModifier();
		if (explodeDieEffect != null)
		{
			explodeDieEffect.destroySelf();
			explodeDieEffect = null;
		}
		character.changeState(new ResistDeathVile(), forceChange: true);
	}

	public void reviveSigma(Point spawnPoint)
	{
		scrap -= reviveSigmaScrapCost;
		hyperSigmaRespawn = true;
		respawnTime = 0f;
		character = limboChar;
		limboChar = null;
		clearSigmaWeapons();
		maxHealth = 32f * getHealthModifier();
		if (isSigma1())
		{
			if (Global.level.is1v1())
			{
				character.changePos(new Point(Global.level.width / 2, character.pos.y));
			}
			character.changeState(new WolfSigmaRevive(explodeDieEffect), forceChange: true);
		}
		else if (isSigma2())
		{
			explodeDieEffect.changeSprite("sigma2_revive");
			character.changeState(new ViralSigmaRevive(explodeDieEffect), forceChange: true);
		}
		else
		{
			if (!isSigma3())
			{
				return;
			}
			explodeDieEffect.changeSprite("sigma3_revive");
			if (Global.level.is1v1() && spawnPoint.isZero())
			{
				spawnPoint = Global.level.spawnPoints.OrderBy((SpawnPoint s) => s.pos.distanceTo(character.pos)).FirstOrDefault()?.pos ?? new Point(Global.level.width / 2, character.pos.y);
			}
			character.changeState(new KaiserSigmaRevive(explodeDieEffect, spawnPoint), forceChange: true);
		}
	}

	public void reviveX()
	{
		scrap -= reviveXScrapCost;
		hyperXRespawn = true;
		respawnTime = 0f;
		character.changeState(new XReviveStart(), forceChange: true);
	}

	public void reviveXNonOwner()
	{
	}

	public void explodeDieStart()
	{
		respawnTime = getRespawnTime();
		randomTip = Tips.getRandomTip(charNum);
		explodeDieEffect = ExplodeDieEffect.createFromActor(character.player, character, 20, 1.5f, isMaverick: false);
		Global.level.addEffect(explodeDieEffect);
		limboChar = character;
		character = null;
	}

	public void explodeDieEnd()
	{
		if (limboChar != null)
		{
			limboChar.destroySelf();
			limboChar = null;
		}
		explodeDieEffect = null;
		Global.serverClient?.rpc(RPC.destroyCharacter, (byte)id);
	}

	public void destroySigmaEffect()
	{
		ExplodeDieEffect.createFromActor(this, character, 25, 2f, isMaverick: false);
	}

	public void destroySigma()
	{
		respawnTime = getRespawnTime();
		randomTip = Tips.getRandomTip(charNum);
		if (character != null)
		{
			character.destroySelf();
			character = null;
			Global.serverClient?.rpc(RPC.destroyCharacter, (byte)id);
			onCharacterDeath();
		}
	}

	public void destroyCharacter()
	{
		respawnTime = getRespawnTime();
		randomTip = Tips.getRandomTip(charNum);
		if (character != null)
		{
			/*
			if (isZero && awakenedScrapEnd.HasValue && scrap >= awakenedScrapEnd)
			{
				scrap = awakenedScrapEnd.Value;
				awakenedScrapEnd = null;
			}
			*/
			if (!character.player.isVile && !character.player.isSigma)
			{
				character.playSound("die");
				new DieEffect(character.getCenterPos(), charNum);
			}
			character.destroySelf();
			character = null;
			onCharacterDeath();
		}
	}

	public void onCharacterDeath()
	{
		if (delayedNewCharNum.HasValue && Global.level.mainPlayer.charNum != delayedNewCharNum.Value)
		{
			Global.level.mainPlayer.newCharNum = delayedNewCharNum.Value;
			Global.serverClient?.rpc(RPC.switchCharacter, (byte)Global.level.mainPlayer.id, (byte)delayedNewCharNum.Value);
		}
		delayedNewCharNum = null;
		suicided = false;
		unpossess();
	}

	public void maverick1v1Kill()
	{
		if (health > 0) {
			character?.applyDamage(null, null, 1000f, null);
		}
		character?.destroySelf();
		character = null;
		respawnTime = getRespawnTime() * ((!suicided) ? 1 : 2);
		suicided = false;
		randomTip = Tips.getRandomTip(charNum);
		maverick1v1Spawned = false;
	}

	public void forceKill()
	{
		if (maverick1v1.HasValue && Global.level.is1v1())
		{
			currentMaverick?.applyDamage(null, null, 1000f, null);
			return;
		}
		if (currentMaverick != null && isTagTeam())
		{
			destroyCharacter();
		}
		else
		{
			character?.applyDamage(null, null, 1000f, null);
		}
		foreach (Maverick maverick in mavericks)
		{
			maverick.applyDamage(null, null, 1000f, null);
		}
	}

	public bool isGridModeEnabled()
	{
		if (isAxl || isDisguisedAxl)
		{
			if (Options.main.useMouseAim)
			{
				return false;
			}
			if (Global.level.is1v1())
			{
				return Options.main.gridModeAxl > 0;
			}
			return Options.main.gridModeAxl > 1;
		}
		if (isX)
		{
			if (Global.level.is1v1())
			{
				return Options.main.gridModeX > 0;
			}
			return Options.main.gridModeX > 1;
		}
		return false;
	}

	public Point[] gridModePoints()
	{
		if (weapons.Count < 2)
		{
			return null;
		}
		if (weapons.Count == 2)
		{
			return new Point[2]
			{
				new Point(0f, 0f),
				new Point(-1f, 0f)
			};
		}
		if (weapons.Count == 3)
		{
			return new Point[3]
			{
				new Point(0f, 0f),
				new Point(-1f, 0f),
				new Point(1f, 0f)
			};
		}
		if (weapons.Count == 4)
		{
			return new Point[4]
			{
				new Point(0f, 0f),
				new Point(-1f, 0f),
				new Point(1f, 0f),
				new Point(0f, -1f)
			};
		}
		if (weapons.Count == 5)
		{
			return new Point[5]
			{
				new Point(0f, 0f),
				new Point(-1f, 0f),
				new Point(1f, 0f),
				new Point(0f, -1f),
				new Point(0f, 1f)
			};
		}
		if (weapons.Count == 6)
		{
			return new Point[6]
			{
				new Point(0f, 0f),
				new Point(-1f, 0f),
				new Point(1f, 0f),
				new Point(0f, -1f),
				new Point(0f, 1f),
				new Point(-1f, -1f)
			};
		}
		if (weapons.Count == 7)
		{
			return new Point[7]
			{
				new Point(0f, 0f),
				new Point(-1f, 0f),
				new Point(1f, 0f),
				new Point(0f, -1f),
				new Point(0f, 1f),
				new Point(-1f, -1f),
				new Point(1f, -1f)
			};
		}
		if (weapons.Count == 8)
		{
			return new Point[8]
			{
				new Point(0f, 0f),
				new Point(-1f, 0f),
				new Point(1f, 0f),
				new Point(0f, -1f),
				new Point(0f, 1f),
				new Point(-1f, -1f),
				new Point(1f, -1f),
				new Point(-1f, 1f)
			};
		}
		if (weapons.Count == 9)
		{
			return new Point[9]
			{
				new Point(0f, 0f),
				new Point(-1f, -1f),
				new Point(0f, -1f),
				new Point(1f, -1f),
				new Point(-1f, 0f),
				new Point(1f, 0f),
				new Point(-1f, 1f),
				new Point(0f, 1f),
				new Point(1f, 1f)
			};
		}
		if (weapons.Count >= 10)
		{
			return new Point[10]
			{
				new Point(0f, 0f),
				new Point(-1f, -1f),
				new Point(0f, -1f),
				new Point(1f, -1f),
				new Point(-1f, 0f),
				new Point(1f, 0f),
				new Point(-1f, 1f),
				new Point(0f, 1f),
				new Point(1f, 1f),
				new Point(2f, 1f)
			};
		}
		return null;
	}

	public static int getArmorNum(int armorFlag, int armorIndex, bool isChipCheck = false)
	{
		List<string> bits = (from s in Convert.ToString(armorFlag, 2)
			select s.ToString()).ToList();
		while (bits.Count < 16)
		{
			bits.Insert(0, "0");
		}
		string bitStr = "";
		if (armorIndex == 0)
		{
			bitStr = bits[0] + bits[1] + bits[2] + bits[3];
		}
		if (armorIndex == 1)
		{
			bitStr = bits[4] + bits[5] + bits[6] + bits[7];
		}
		if (armorIndex == 2)
		{
			bitStr = bits[8] + bits[9] + bits[10] + bits[11];
		}
		if (armorIndex == 3)
		{
			bitStr = bits[12] + bits[13] + bits[14] + bits[15];
		}
		int retVal = Convert.ToInt32(bitStr, 2);
		if (retVal == 15 && !isChipCheck)
		{
			retVal = 3;
		}
		return retVal;
	}

	public void setArmorNum(int armorIndex, int val)
	{
		List<string> bits = (from s in Convert.ToString(armorFlag, 2)
			select s.ToString()).ToList();
		while (bits.Count < 16)
		{
			bits.Insert(0, "0");
		}
		List<string> valBits = (from s in Convert.ToString(val, 2)
			select s.ToString()).ToList();
		while (valBits.Count < 4)
		{
			valBits.Insert(0, "0");
		}
		int i = armorIndex * 4;
		bits[i] = valBits[0];
		bits[i + 1] = valBits[1];
		bits[i + 2] = valBits[2];
		bits[i + 3] = valBits[3];
		armorFlag = Convert.ToUInt16(string.Join("", bits), 2);
	}

	public void removeArmorNum(int armorIndex)
	{
		setArmorNum(armorIndex, 0);
	}

	public bool hasAnyChip()
	{
		if (!hasChip(0) && !hasChip(1) && !hasChip(2) && !hasChip(3))
		{
			return false;
		}
		return true;
	}

	public bool hasChip(int armorIndex) {
		if (isRaidBoss) { return true; }
		if (getArmorNum(armorFlag, armorIndex) != 3)
		{
			return false;
		}
		if (Global.level.isHyperDM()) { return true; }
		return getArmorNum(armorFlag, armorIndex, isChipCheck: true) == 15;
	}

	public bool hasChip(ArmorP armorIndex) {
		if (isRaidBoss) { return true; }
		if (getArmorNum(armorFlag, (int)armorIndex) != 3)
		{
			return false;
		}
		if (Global.level.isHyperDM()) { return true; }
		return getArmorNum(armorFlag, (int)armorIndex, isChipCheck: true) == 15;
	}

	public void setChipNum(int armorIndex, bool remove) {
		if (armorIndex == 3) {
			if (remove) {
				removeHyperCharge();
			} else {
				addHyperCharge();
			}
		}
		setArmorNum(armorIndex, remove ? 3 : 15);
	}

	public void setGoldenArmor(bool addOrRemove)
	{
		if (addOrRemove)
		{
			savedArmorFlag = armorFlag;
			armorFlag = ushort.MaxValue;
		}
		else
		{
			armorFlag = savedArmorFlag;
		}
	}

	public bool hasGoldenArmor()
	{
		if (hasChip(0) && hasChip(1) && hasChip(2) && hasChip(3))
		{
			return true;
		}
		return false;
	}

	public void setUltimateArmor(bool addOrRemove)
	{
		if (addOrRemove)
		{
			ultimateArmor = true;
			//addNovaStrike();
			if (!Global.level.isHyperDM()) addNovaStrike();
		}
		else
		{
			ultimateArmor = false;
			removeNovaStrike();
		}
	}

	public bool hasUltimateArmor() {
		if (isRaidBoss) {
			return true;
		}
		if (Global.level.isHyperMatch()) {
			if (bodyArmorNum != 14 && helmetArmorNum != 14 && bootsArmorNum != 14 && armArmorNum != 14
				&& !hasChip(0) && !hasChip(1) && !hasChip(2) && !hasChip(3)
			) {
				return true;
			}
			return false;
		}
		return ultimateArmor;
	}

	public bool hasBootsArmor(int xGame) {
		if (isRaidBoss) { return true; }
		return bootsArmorNum == xGame;
	}

	public bool hasBodyArmor(int xGame) {
		if (isRaidBoss) { return true; }
		return bodyArmorNum == xGame;
	}

	public bool hasHelmetArmor(int xGame) {
		if (isRaidBoss) { return true; }
		return helmetArmorNum == xGame;
	}

	public bool hasArmArmor(int xGame) {
		if (isRaidBoss) { return true; }
		return armArmorNum == xGame;
	}

	public bool hasPlasma() {
		if (isRaidBoss) { return true; }
		return armArmorNum == (int)ArmorId.Force && !altArmor[(int)ArmorP.Arm];
	}

	public bool hasAltArmor(ArmorP armorP) {
		return altArmor[(int)armorP];
	}

	public bool hasArmArmor(ArmorId xGame) {
		if (isRaidBoss) { return true; }
		return armArmorNum == (int)xGame;
	}
	
	public bool hasBootsArmor(ArmorId xGame) {
		if (isRaidBoss) { return true; }
		return bootsArmorNum == (int)xGame;
	}

	public bool hasBodyArmor(ArmorId xGame) {
		if (isRaidBoss) { return true; }
		return bodyArmorNum == (int)xGame;
	}

	public bool hasHelmetArmor(ArmorId xGame) {
		if (isRaidBoss) { return true; }
		return helmetArmorNum == (int)xGame;
	}


	public bool isHeadArmorPurchased(int xGame) {
		return headArmorsPurchased[xGame - 1];
	}

	public bool isBodyArmorPurchased(int xGame)
	{
		return bodyArmorsPurchased[xGame - 1];
	}

	public bool isArmArmorPurchased(int xGame)
	{
		return armArmorsPurchased[xGame - 1];
	}

	public bool isBootsArmorPurchased(int xGame)
	{
		return bootsArmorsPurchased[xGame - 1];
	}

	public void setHeadArmorPurchased(int xGame)
	{
		headArmorsPurchased[xGame - 1] = true;
	}

	public void setBodyArmorPurchased(int xGame)
	{
		bodyArmorsPurchased[xGame - 1] = true;
	}

	public void setArmArmorPurchased(int xGame)
	{
		armArmorsPurchased[xGame - 1] = true;
	}

	public void setBootsArmorPurchased(int xGame)
	{
		bootsArmorsPurchased[xGame - 1] = true;
	}

	public bool hasAllArmorsPurchased()
	{
		if (isRaidBoss) {
			return true;
		}
		for (int i = 0; i < 3; i++)
		{
			if (!headArmorsPurchased[i])
			{
				return false;
			}
			if (!bodyArmorsPurchased[i])
			{
				return false;
			}
			if (!armArmorsPurchased[i])
			{
				return false;
			}
			if (!bootsArmorsPurchased[i])
			{
				return false;
			}
		}
		return true;
	}

	public bool hasAnyArmorEquipped()
	{
		if (isRaidBoss) {
			return true;
		}
		if (helmetArmorNum == 0 && bodyArmorNum == 0
			&& armArmorNum == 0 && bootsArmorNum == 0
		) {
			return false;
		}
		return true;
	}

	public bool hasAnyArmorEquipped(ArmorId armor)
	{
		if (isRaidBoss) {
			return true;
		}
		if (helmetArmorNum == (int)armor || bodyArmorNum == (int)armor
			|| armArmorNum == (int)armor || bootsArmorNum == (int)armor
		) {
			return true;
		}
		return false;
	}

	public bool hasAnyArmor()
	{
		if (bootsArmorNum <= 0 && armArmorNum <= 0 && bodyArmorNum <= 0)
		{
			return helmetArmorNum > 0;
		}
		return true;
	}

	public void press(string inputMapping)
	{
		string keyboard = "keyboard";
		int? control = Control.controllerNameToMapping[keyboard].GetValueOrDefault(inputMapping);
		if (control.HasValue)
		{
			Keyboard.Key key = (Keyboard.Key)control.Value;
			input.keyPressed[key] = !input.keyHeld.ContainsKey(key) || !input.keyHeld[key];
			input.keyHeld[key] = true;
		}
	}

	public void release(string inputMapping)
	{
		string keyboard = "keyboard";
		int? control = Control.controllerNameToMapping[keyboard].GetValueOrDefault(inputMapping);
		if (control.HasValue)
		{
			Keyboard.Key key = (Keyboard.Key)control.Value;
			input.keyHeld[key] = false;
			input.keyPressed[key] = false;
		}
	}

	public void clearAiInput()
	{
		input.keyHeld.Clear();
		input.keyPressed.Clear();
		if (character != null && character.ai.framesChargeHeld > 0)
		{
			press("shoot");
		}
		if (character != null)
		{
			if (character.ai.jumpTime > 0f)
			{
				press("jump");
			}
			else
			{
				release("jump");
			}
		}
	}

	public bool dashPressed(out string dashControl)
	{
		if (isVile && !loadout.vileLoadout.hasDash) {
			dashControl = "";
			return false;
		}
		dashControl = "";
		if (!isVile && input.isPressed("dash", this))
		{
			dashControl = "dash";
			return true;
		}
		if (isVile && input.isPressed(loadout.vileLoadout.dashInput, this)) {
			dashControl = loadout.vileLoadout.dashInput;
			return true;
		}
		if (!Options.main.disableDoubleDash)
		{
			if (input.isPressed("left", this) && input.checkDoubleTap("left"))
			{
				dashControl = "left";
				return true;
			}
			if (input.isPressed("right", this) && input.checkDoubleTap("right"))
			{
				dashControl = "right";
				return true;
			}
		}
		return false;
	}

	public bool isSpecialBuster() {
		if (hasAllArmor(ArmorId.Force)) {
			return true;
		}
		if (armorFlag == 0 && loadout.xLoadout.melee == 0) {
			if (character != null) {
				return !character.isHyperX;
			}
			return true;
		}
		return false;
	}

	public bool isSpecialSaber()
	{
		Character obj = character;
		if (obj == null || !obj.isHyperX)
		{
			return loadout.xLoadout.melee == 1;
		}
		return true;
	}

	public bool chargeButtonHeld() {
		if (isX) {
			if (isSpecialBuster() && input.isHeld("special1", this)) {
				return true;
			}
			return input.isHeld("shoot", this);
		}
		if (isZero) {
			return input.isHeld("shoot", this);
		}
		if (isAxl) {
			return input.isHeld("special1", this);
		}
		return false;
	}

	public void promoteToHost()
	{
		if (this == Global.level.mainPlayer)
		{
			Global.serverClient.isHost = true;
			if (Global.level?.gameMode != null)
			{
				Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry("You were promoted to host.", null, null, alwaysShow: true));
			}
			if (Global.level?.redFlag != null)
			{
				Global.level.redFlag.takeOwnership();
				Global.level.redFlag.pedestal?.takeOwnership();
			}
			if (Global.level?.blueFlag != null)
			{
				Global.level.blueFlag.takeOwnership();
				Global.level.blueFlag.pedestal?.takeOwnership();
			}
			foreach (ControlPoint controlPoint in Global.level.controlPoints)
			{
				controlPoint.takeOwnership();
			}
			Global.level?.hill?.takeOwnership();
			{
				foreach (Player player in Global.level.players)
				{
					if (player.serverPlayer.isBot)
					{
						player.ownedByLocalPlayer = true;
						player.isAI = true;
						player.character?.addAI();
						player.character?.takeOwnership();
					}
				}
				return;
			}
		}
		Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry(name + " promoted to host.", null, null, alwaysShow: true));
	}

	public void addKill()
	{
		if (Global.serverClient == null)
		{
			kills++;
		}
		else if (ownedByLocalPlayer)
		{
			kills++;
			charNumToKills[realCharNum]++;
			RPC.updatePlayer.sendRpc(id, kills, deaths);
		}
	}

	public void addAssist()
	{
		assists++;
		if (Global.level.gameMode is FFADeathMatch) {
			//assistKills++;
			addKill();
		}
	}

	public void addDeath(bool isSuicide)
	{
		if (isSigma && !maverick1v1.HasValue && Global.level.isHyper1v1() && !lastDeathWasSigmaHyper)
		{
			return;
		}
		suicided = isSuicide;
		if (Global.serverClient == null)
		{
			deaths++;
			if (isSuicide)
			{
				kills = Helpers.clamp(kills - 1, 0, int.MaxValue);
				scrap = Helpers.clamp(scrap - 1, 0, int.MaxValue);
			}
		}
		else if (ownedByLocalPlayer)
		{
			deaths++;
			if (isSuicide)
			{
				kills = Helpers.clamp(kills - 1, 0, int.MaxValue);
				scrap = Helpers.clamp(scrap - 1, 0, int.MaxValue);
			}
			RPC.updatePlayer.sendRpc(id, kills, deaths);
		}
	}

	private static string[] mashKeys = {
		"up",
		"down",
		"left",
		"right",
		"jump",
		"shoot",
		"dash",
		"special1",
		"weaponleft",
		"weaponright",
		"taunt",
		"special2",
	};

	private int mashFrameWindow = 0;

	public float mashValue() {
		int mashCount = input.mashCount;

		if (mashCount > 0) {
			if (mashCount >= 2) {
				mashFrameWindow = 5;
			} else {
				mashFrameWindow = 4;
			}
		} else {
			mashFrameWindow--;
		}
		if (mashFrameWindow > 0) {
			mashCount = 1;
		} else {
			mashCount = 0;
		}

		if (isAI && character?.ai != null) {
			if (character.ai.mashType == 1) {
				mashCount = ((Helpers.randomRange(0, 6) == 0) ? 1 : 0);
			} else if (character.ai.mashType == 2) {
				mashCount = ((Helpers.randomRange(0, 3) == 0) ? 1 : 0);
			}
		}
		float mashAmount = ((Global.spf * mashCount) * 1.25f);
		/*
		if (Global.frameCount - lastMashAmountSetFrame > 10) {
			lastMashAmount = 0f;
		}
		float prevLastMashAmount = lastMashAmount;
		*/
		lastMashAmount += mashAmount * 2;
		/*
		if (mashAmount > 0f && prevLastMashAmount == 0f) {
			lastMashAmountSetFrame = Global.frameCount;
		}
		*/
		return Global.spf + mashAmount;
	}

	public bool showHyperBusterCharge()
	{
		if (character?.ctfFlag != null)
		{
			return false;
		}
		if (weapon is HyperBuster hb)
		{
			return hb.canShootIncludeCooldown(this, 0);
		}
		return false;
	}

	public bool isSaberZero()
	{
		if (!isZero) {
			return false;
		}
		LoadoutData loadoutData = loadout;
		if (loadoutData == null)
		{
			return false;
		}
		return loadoutData.zeroLoadout?.melee == 0;
	}

	public bool hasKnuckle()
	{
		if (!isZero) {
			return false;
		}
		LoadoutData loadoutData = loadout;
		if (loadoutData == null)
		{
			return false;
		}
		return loadoutData.zeroLoadout?.melee == 1;
	}

	public bool isZBusterZero()
	{
		if (isZero)
		{
			return loadout.zeroLoadout.melee == 2;
		}
		return false;
	}

	public bool isSigma1AndSigma()
	{
		if (isSigma1())
		{
			return isSigma;
		}
		return false;
	}

	public bool isSigma2AndSigma()
	{
		if (isSigma2())
		{
			return isSigma;
		}
		return false;
	}

	public bool isSigma3AndSigma()
	{
		if (isSigma3())
		{
			return isSigma;
		}
		return false;
	}

	public bool isSigma1()
	{
		LoadoutData loadoutData = loadout;
		if (loadoutData == null)
		{
			return false;
		}
		return loadoutData.sigmaLoadout?.sigmaForm == 0;
	}

	public bool isSigma2()
	{
		LoadoutData loadoutData = loadout;
		if (loadoutData == null)
		{
			return false;
		}
		return loadoutData.sigmaLoadout?.sigmaForm == 1;
	}

	public bool isSigma3()
	{
		LoadoutData loadoutData = loadout;
		if (loadoutData == null)
		{
			return false;
		}
		return loadoutData.sigmaLoadout?.sigmaForm == 2;
	}

	public bool isSigma1Or3()
	{
		if (!isSigma1())
		{
			return isSigma3();
		}
		return true;
	}

	public bool isWolfSigma()
	{
		if (isSigma && isSigma1())
		{
			return character?.isHyperSigmaBS.getValue() ?? false;
		}
		return false;
	}

	public bool isViralSigma()
	{
		if (isSigma && isSigma2())
		{
			return character?.isHyperSigmaBS.getValue() ?? false;
		}
		return false;
	}

	public bool isKaiserSigma()
	{
		if (isSigma && isSigma3())
		{
			return character?.isHyperSigmaBS.getValue() ?? false;
		}
		return false;
	}

	public bool isKaiserViralSigma()
	{
		if (character != null)
		{
			return character.sprite.name.StartsWith("sigma3_kaiser_virus");
		}
		return false;
	}

	public bool isKaiserNonViralSigma()
	{
		if (isKaiserSigma())
		{
			return !isKaiserViralSigma();
		}
		return false;
	}

	public bool isSummoner()
	{
		if (loadout?.sigmaLoadout != null)
		{
			return loadout.sigmaLoadout.commandMode == 0;
		}
		return false;
	}

	public bool isPuppeteer()
	{
		if (loadout?.sigmaLoadout != null)
		{
			return loadout.sigmaLoadout.commandMode == 1;
		}
		return false;
	}

	public bool isStriker()
	{
		if (loadout?.sigmaLoadout != null)
		{
			return loadout.sigmaLoadout.commandMode == 2;
		}
		return false;
	}

	public bool isTagTeam()
	{
		if (loadout?.sigmaLoadout != null)
		{
			return loadout.sigmaLoadout.commandMode == 3;
		}
		return false;
	}

	public bool isRefundableMode()
	{
		if (isSummoner() || isPuppeteer())
		{
			return true;
		}
		return false;
	}

	public bool isAlivePuppeteer()
	{
		if (isPuppeteer())
		{
			return health > 0f;
		}
		return false;
	}

	public bool isControllingPuppet()
	{
		if (isSigma && isPuppeteer() && currentMaverick != null)
		{
			return weapon is MaverickWeapon;
		}
		return false;
	}

	public bool isPilotVile() {
		if (isVile && loadout?.vileLoadout != null)
		{
			return loadout.vileLoadout.core == 1;
		}
		return false;
	}

	public bool isGunner() {
		if (isVile && loadout?.vileLoadout != null)
		{
			return loadout.vileLoadout.core == 0;
		}
		return false;
	}

	public bool isGrapplerVile() {
		if (isVile && loadout?.vileLoadout != null)
		{
			return loadout.vileLoadout.core == 2;
		}
		return false;
	}

	public bool hasSubtankCapacity()
	{
		List<SubTank> subtanks = this.subtanks;
		for (int i = 0; i < subtanks.Count; i++)
		{
			if (subtanks[i].health < 16f)
			{
				return true;
			}
		}
		return false;
	}

	public bool canUseSubtank(SubTank subtank)
	{
		if (character == null) {
			return false;
		}
		if (isDead)
		{
			return false;
		}
		if (character.healAmount > 0f)
		{
			return false;
		}
		if (health <= 0f || health >= maxHealth)
		{
			return false;
		}
		if (subtank.health <= 0f)
		{
			return false;
		}
		if (character.charState != null && character.charState is WarpOut)
		{
			return false;
		}
		if (character.charState != null && character.charState.invincible)
		{
			return false;
		}
		if (character.isCStingInvisible())
		{
			return false;
		}
		if (character.isLastStand)
			return false;
		if (character.subTankCooldown > 0)
			return false;
		/*
		if (character.isHyperSigmaBS.getValue()) {
			return false;
		}
		*/
		return true;
	}

	public void fillSubtank(float amount)
	{
		Character obj = character;
		if (obj != null && obj.healAmount > 0f)
		{
			return;
		}
		List<SubTank> subtanks = this.subtanks;
		for (int i = 0; i < subtanks.Count; i++)
		{
			if (!(subtanks[i].health < 16f))
			{
				continue;
			}
			subtanks[i].health += amount;
			if (subtanks[i].health >= 16f)
			{
				subtanks[i].health = 16f;
				if (isMainPlayer)
				{
					Global.playSound("subtankFull");
				}
			}
			else if (isMainPlayer)
			{
				Global.playSound("subtankFill");
			}
			break;
		}
	}

	public bool isUsingSubTank()
	{
		return character?.usedSubtank != null;
	}

	public int getSpawnIndex(int spawnPointCount)
	{
		int index = (from p in Global.level.nonSpecPlayers()
			orderby p.id
			select p).ToList().IndexOf(this) % spawnPointCount;
		if (index < 0)
		{
			index = 0;
		}
		return index;
	}

	public void delaySubtank()
	{
		if (isMainPlayer)
		{
			UpgradeMenu.subtankDelay = 2f;
		}
	}

	public bool shouldBlockMechSlotScroll()
	{
		if (character != null && character.vileStartRideArmor != null && character.isVileMK5)
		{
			return false;
		}
		return Options.main.blockMechSlotScroll;
	}

	public void changeWeaponControls()
	{
		if (character == null || !character.canChangeWeapons())
		{
			return;
		}
		if (isGridModeEnabled() && weapons.Count > 1)
		{
			if (input.isHeldMenu("weaponright"))
			{
				gridModeHeld = true;
				if (input.isPressedMenu("up"))
				{
					gridModePos.y -= 1f;
				}
				else if (input.isPressedMenu("down"))
				{
					gridModePos.y += 1f;
				}
				if (input.isPressedMenu("left"))
				{
					gridModePos.x -= 1f;
				}
				else if (input.isPressedMenu("right"))
				{
					gridModePos.x += 1f;
				}
				if (gridModePos.y < -1f)
				{
					gridModePos.y = -1f;
				}
				if (gridModePos.y > 1f)
				{
					gridModePos.y = 1f;
				}
				if (gridModePos.x < -1f)
				{
					gridModePos.y = -1f;
				}
				if (gridModePos.x > 1f)
				{
					gridModePos.x = 1f;
				}
				Point[] gridPoints = gridModePoints();
				for (int i = 0; i < weapons.Count && i < gridPoints.Length; i++)
				{
					Point gridPoint = gridPoints[i];
					if (gridModePos.x == gridPoint.x && gridModePos.y == gridPoint.y && weapons.Count >= i + 1)
					{
						changeWeaponSlot(i);
					}
				}
			}
			else
			{
				gridModeHeld = false;
				gridModePos = default(Point);
			}
			return;
		}
		if ((isAxl || isDisguisedAxl) && isMainPlayer)
		{
			if (Input.mouseScrollUp)
			{
				weaponLeft();
				return;
			}
			if (Input.mouseScrollDown)
			{
				weaponRight();
				return;
			}
		}
		if (input.isPressed("weaponleft", this))
		{
			if (!isDisguisedAxl || !isZero || !input.isHeld("down", this))
			{
				weaponLeft();
			}
		}
		else if (input.isPressed("weaponright", this))
		{
			if (!isDisguisedAxl || !isZero || !input.isHeld("down", this))
			{
				weaponRight();
			}
		}
		else
		{
			if (Control.isNumberBound(realCharNum, Options.main.axlAimMode))
			{
				return;
			}
			if (isVile && weapon is MechMenuWeapon mmw && character?.vileStartRideArmor == null && shouldBlockMechSlotScroll())
			{
				if (input.isPressed(Keyboard.Key.Num1, canControl))
				{
					selectedRAIndex = 0;
					character.onMechSlotSelect(mmw);
				}
				else if (input.isPressed(Keyboard.Key.Num2, canControl))
				{
					selectedRAIndex = 1;
					character.onMechSlotSelect(mmw);
				}
				else if (input.isPressed(Keyboard.Key.Num3, canControl))
				{
					selectedRAIndex = 2;
					character.onMechSlotSelect(mmw);
				}
				else if (input.isPressed(Keyboard.Key.Num4, canControl))
				{
					selectedRAIndex = 3;
					character.onMechSlotSelect(mmw);
				}
				else if (input.isPressed(Keyboard.Key.Num5, canControl))
				{
					selectedRAIndex = 4;
					character.onMechSlotSelect(mmw);
				}
			}
			else if (input.isPressed(Keyboard.Key.Num1, canControl) && weapons.Count >= 1)
			{
				changeWeaponSlot(0);
				if (isVile && weapon is MechMenuWeapon mmw4 && shouldBlockMechSlotScroll())
				{
					character.onMechSlotSelect(mmw4);
				}
			}
			else if (input.isPressed(Keyboard.Key.Num2, canControl) && weapons.Count >= 2)
			{
				changeWeaponSlot(1);
				if (isVile && weapon is MechMenuWeapon mmw3 && shouldBlockMechSlotScroll())
				{
					character.onMechSlotSelect(mmw3);
				}
			}
			else if (input.isPressed(Keyboard.Key.Num3, canControl) && weapons.Count >= 3)
			{
				changeWeaponSlot(2);
				if (isVile && weapon is MechMenuWeapon mmw2 && shouldBlockMechSlotScroll())
				{
					character.onMechSlotSelect(mmw2);
				}
			}
			else if (input.isPressed(Keyboard.Key.Num4, canControl) && weapons.Count >= 4)
			{
				changeWeaponSlot(3);
			}
			else if (input.isPressed(Keyboard.Key.Num5, canControl) && weapons.Count >= 5)
			{
				changeWeaponSlot(4);
			}
			else if (input.isPressed(Keyboard.Key.Num6, canControl) && weapons.Count >= 6)
			{
				changeWeaponSlot(5);
			}
			else if (input.isPressed(Keyboard.Key.Num7, canControl) && weapons.Count >= 7)
			{
				changeWeaponSlot(6);
			}
			else if (input.isPressed(Keyboard.Key.Num8, canControl) && weapons.Count >= 8)
			{
				changeWeaponSlot(7);
			}
			else if (input.isPressed(Keyboard.Key.Num9, canControl) && weapons.Count >= 9)
			{
				changeWeaponSlot(8);
			}
			else if (input.isPressed(Keyboard.Key.Num0, canControl) && weapons.Count >= 10)
			{
				changeWeaponSlot(9);
			}
		}
	}

	public void changeWeaponFromWi(int weaponIndex)
	{
		nonOwnerWeapon = weapons.FirstOrDefault((Weapon w) => w.index == weaponIndex);
	}

	public void changeToSigmaSlot()
	{
		for (int i = 0; i < weapons.Count; i++)
		{
			if (weapons[i] is SigmaMenuWeapon)
			{
				changeWeaponSlot(i);
				break;
			}
		}
	}

	public void removeWeaponSlot(int index)
	{
		if (index < 0 || index >= weapons.Count)
		{
			return;
		}
		if (index < weaponSlot && weaponSlot > 0)
		{
			weaponSlot--;
		}
		for (int i = weapons.Count - 1; i >= 0; i--)
		{
			if (i == index)
			{
				weapons.RemoveAt(i);
				break;
			}
		}
	}

	public void changeWeaponSlot(int newWeaponSlot)
	{
		if (weaponSlot == newWeaponSlot || isDead || !weapons.InRange(newWeaponSlot))
		{
			return;
		}
		if (isAxl && character != null && character.gaeaShield != null) {
			character.gaeaShield.destroySelf();
			character.gaeaShield = null;
		}
		if (weapons[newWeaponSlot].index == 94)
		{
			selectedRAIndex = 0;
		}
		if (isX)
		{
			character.stingChargeTime = 0f;
		}
		Weapon oldWeapon = weapon;
		if (oldWeapon is MechMenuWeapon mmw)
		{
			mmw.isMenuOpened = false;
		}
		weaponSlot = newWeaponSlot;
		Weapon newWeapon = weapon;
		if (newWeapon is MaverickWeapon mw)
		{
			mw.selCommandIndex = 1;
			mw.selCommandIndexX = 1;
			mw.isMenuOpened = false;
		}
		if (isX)
		{
			if (character.getChargeLevel() >= 2)
			{
				newWeapon.shootTime = 0f;
			}
			else if (oldWeapon.switchCooldown.HasValue && oldWeapon.shootTime > 0f)
			{
				newWeapon.shootTime = Math.Max(newWeapon.shootTime, oldWeapon.switchCooldown.Value);
			}
			else
			{
				newWeapon.shootTime = Math.Max(newWeapon.shootTime, oldWeapon.shootTime);
			}
		}
		if (isAxl)
		{
			if (oldWeapon is AxlWeapon)
			{
				character.axlSwapTime = character.switchTime;
				character.axlAltSwapTime = character.altSwitchTime;
			}
			if (character.isZooming())
			{
				character.zoomOut();
			}
		}
	}

	public void weaponLeft()
	{
		int ws = weaponSlot - 1;
		while (true)
		{
			if (ws < 0)
			{
				ws = weapons.Count - 1;
				if (shouldBlockMechSlotScroll() && isVile && weapons.ElementAtOrDefault(ws) is MechMenuWeapon)
				{
					ws--;
					if (ws < 0)
					{
						ws = 0;
					}
				}
			}
			if ((!(weapons.ElementAtOrDefault(ws) is GigaCrush) || !Options.main.gigaCrushSpecial) && 
			(!(weapons.ElementAtOrDefault(ws) is NovaStrikeSeraph) || !Options.main.novaStrikeSpecial) &&
			(!(weapons.ElementAtOrDefault(ws) is ForceNovaStrike) || !Options.main.gigaCrushSpecial) &&
			(!(weapons.ElementAtOrDefault(ws) is MegaCrush) || !Options.main.gigaCrushSpecial) &&
			(!(weapons.ElementAtOrDefault(ws) is UndisguiseWeapon) || !Options.main.blockUndesigueSlot) &&
			(!(weapons.ElementAtOrDefault(ws) is AssassinBullet) || !Options.main.blockAssassinationSlot))
			{
				break;
			}
			ws--;
		}
		changeWeaponSlot(ws);
	}

	public void weaponRight()
	{
		int ws = weaponSlot + 1;
		while (true)
		{
			int max = weapons.Count;
			if (shouldBlockMechSlotScroll() && isVile && weapons.ElementAtOrDefault(max - 1) is MechMenuWeapon)
			{
				max--;
			}
			if (ws >= max)
			{
				ws = 0;
			}
			if ((!(weapons.ElementAtOrDefault(ws) is GigaCrush) || !Options.main.gigaCrushSpecial) && 
			(!(weapons.ElementAtOrDefault(ws) is NovaStrikeSeraph) || !Options.main.novaStrikeSpecial) &&
			(!(weapons.ElementAtOrDefault(ws) is ForceNovaStrike) || !Options.main.gigaCrushSpecial) &&
			(!(weapons.ElementAtOrDefault(ws) is MegaCrush) || !Options.main.gigaCrushSpecial) &&
			(!(weapons.ElementAtOrDefault(ws) is UndisguiseWeapon) || !Options.main.blockUndesigueSlot) &&
			(!(weapons.ElementAtOrDefault(ws) is AssassinBullet) || !Options.main.blockAssassinationSlot))
			{
				break;
			}
			ws++;
		}
		changeWeaponSlot(ws);
	}

	public void clearSigmaWeapons()
	{
		preSigmaReviveWeapons = new List<Weapon>(weapons);
		weapons.Clear();
	}

	public void configureWeapons()
	{
		//weapons?.Find((Weapon w) => w is GigaCrush);
		//weapons?.Find((Weapon w) => w is MegaCrush);
		//weapons?.Find((Weapon w) => w is HyperBuster);
		//weapons?.Find((Weapon w) => w is NovaStrike);
		List<Weapon> oldWeapons = weapons;
		if (preSigmaReviveWeapons != null)
		{
			oldWeapons = preSigmaReviveWeapons;
			preSigmaReviveWeapons = null;
		}
		weapons = new List<Weapon>();
		if (ownedByLocalPlayer)
		{
			if (isX)
			{
				if (isRaidBoss) {
					var buster = new Buster();
					var gigaCrush = new GigaCrush();
					var megaCrush = new MegaCrush();
					var novaStrike = new NovaStrikeSeraph(this); 
					weapons.Add(buster);
					weapons.Add(gigaCrush);
					weapons.Add(megaCrush);
					weapons.Add(novaStrike);
					gigaCrush.ammo = gigaCrush.maxAmmo;
					megaCrush.ammo = megaCrush.maxAmmo;
					buster.weaponSlotIndex = 121;
					megaCrush.weaponSlotIndex = 110;
				}
				else if (Global.level.isTraining() && !Global.level.server.useLoadout)
				{
					weapons = (from w in Weapon.getAllXWeapons()
						select w.clone()).ToList();
					if (hasArmArmor(3)) {
						weapons.Add(new HyperBuster());
					}
					if (hasBodyArmor(2)) {
						weapons.Add(new GigaCrush());
					}
					if (hasBodyArmor((int)ArmorId.Xtreme)) {
						weapons.Add(new MegaCrush());
					}
					if (hasUltimateArmor()) {
						weapons.Add(new NovaStrikeSeraph(this));
					}
					if (hasBodyArmor((int)ArmorId.Force)) {
						weapons.Add(new ForceNovaStrike(this));
					}
				}
				else if (Global.level.is1v1())
				{
					if (xArmor1v1 == 1)
					{
						weapons.Add(new Buster());
						weapons.Add(new Torpedo());
						weapons.Add(new Sting());
						weapons.Add(new RollingShield());
						weapons.Add(new FireWave());
						weapons.Add(new Tornado());
						weapons.Add(new ElectricSpark());
						weapons.Add(new Boomerang());
						weapons.Add(new ShotgunIce());
					}
					else if (xArmor1v1 == 2)
					{
						weapons.Add(new Buster());
						weapons.Add(new CrystalHunter());
						weapons.Add(new BubbleSplash());
						weapons.Add(new SilkShot());
						weapons.Add(new SpinWheel());
						weapons.Add(new SonicSlicer());
						weapons.Add(new StrikeChain());
						weapons.Add(new MagnetMine());
						weapons.Add(new SpeedBurner(this));
						weapons.Add(new GigaCrush());
					}
					else if (xArmor1v1 == 3)
					{
						weapons.Add(new Buster());
						weapons.Add(new AcidBurst());
						weapons.Add(new ParasiticBomb());
						weapons.Add(new TriadThunder());
						weapons.Add(new SpinningBlade());
						weapons.Add(new RaySplasher());
						weapons.Add(new GravityWell());
						weapons.Add(new FrostShield());
						weapons.Add(new TunnelFang());
						//weapons.Add(new HyperBuster());
					}
					foreach (Player enemyPlayer in Global.level.players)
					{
						if (!enemyPlayer.maverick1v1.HasValue || enemyPlayer.alliance == alliance)
						{
							continue;
						}
						Weapon weaponToDeplete = null;
						if (enemyPlayer.maverick1v1 == 0)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is FireWave);
						}
						if (enemyPlayer.maverick1v1 == 1)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is ShotgunIce);
						}
						if (enemyPlayer.maverick1v1 == 2)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is ElectricSpark);
						}
						if (enemyPlayer.maverick1v1 == 3)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is RollingShield);
						}
						if (enemyPlayer.maverick1v1 == 4)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is Torpedo);
						}
						if (enemyPlayer.maverick1v1 == 5)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is Boomerang);
						}
						if (enemyPlayer.maverick1v1 == 6)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is Sting);
						}
						if (enemyPlayer.maverick1v1 == 7)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is Tornado);
						}
						if (enemyPlayer.maverick1v1 == 8)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is ShotgunIce);
						}
						if (enemyPlayer.maverick1v1 == 9)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is SonicSlicer);
						}
						if (enemyPlayer.maverick1v1 == 10)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is StrikeChain);
						}
						if (enemyPlayer.maverick1v1 == 11)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is SpinWheel);
						}
						if (enemyPlayer.maverick1v1 == 12)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is BubbleSplash);
						}
						if (enemyPlayer.maverick1v1 == 13)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is SpeedBurner);
						}
						if (enemyPlayer.maverick1v1 == 14)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is SilkShot);
						}
						if (enemyPlayer.maverick1v1 == 15)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is MagnetMine);
						}
						if (enemyPlayer.maverick1v1 == 16)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is CrystalHunter);
						}
						if (enemyPlayer.maverick1v1 == 17)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is SpeedBurner);
						}
						if (enemyPlayer.maverick1v1 == 18)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is ParasiticBomb);
						}
						if (enemyPlayer.maverick1v1 == 19)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is FrostShield);
						}
						if (enemyPlayer.maverick1v1 == 20)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is AcidBurst);
						}
						if (enemyPlayer.maverick1v1 == 21)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is TunnelFang);
						}
						if (enemyPlayer.maverick1v1 == 22)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is TriadThunder);
						}
						if (enemyPlayer.maverick1v1 == 23)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is SpinningBlade);
						}
						if (enemyPlayer.maverick1v1 == 24)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is RaySplasher);
						}
						if (enemyPlayer.maverick1v1 == 25)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is GravityWell);
						}
						if (enemyPlayer.maverick1v1 == 26)
						{
							weaponToDeplete = weapons.FirstOrDefault((Weapon w) => w is AcidBurst);
						}
						if (weaponToDeplete != null)
						{
							weaponToDeplete.ammo = 4f;
						}
					}
				}
				else
				{
					weapons = loadout.xLoadout.getWeaponsFromLoadout(this);
				}
			}
			else if (isAxl)
			{
				if (Global.level.isTraining() && !Global.level.server.useLoadout)
				{
					weapons = (from w in Weapon.getAllAxlWeapons(axlLoadout)
						select w.clone()).ToList();
					weapons[0] = getAxlBullet(axlBulletType);
				}
				else if (Global.level.is1v1())
				{
					weapons.Add(new AxlBullet());
					weapons.Add(new RayGun(axlLoadout.rayGunAlt));
					weapons.Add(new GLauncher(axlLoadout.blastLauncherAlt));
					weapons.Add(new BlackArrow(axlLoadout.blackArrowAlt));
					weapons.Add(new SpiralMagnum(axlLoadout.spiralMagnumAlt));
					weapons.Add(new BoundBlaster(axlLoadout.boundBlasterAlt));
					weapons.Add(new PlasmaGun(axlLoadout.plasmaGunAlt));
					weapons.Add(new IceGattling(axlLoadout.iceGattlingAlt));
					weapons.Add(new FlameBurner(axlLoadout.flameBurnerAlt));
				}
				else
				{
					weapons = loadout.axlLoadout.getWeaponsFromLoadout();
					weapons.Insert(0, getAxlBullet(axlBulletType));
				}
				foreach (Weapon dnaCore in savedDNACoreWeapons)
				{
					weapons.Add(dnaCore);
				}
				/*if (weapons[0].type > 0)
				{
					weapons[0].ammo = axlBulletTypeLastAmmo[weapons[0].type];
				}*/
			}
			else if (isVile)
			{
				weapons = loadout.vileLoadout.getWeaponsFromLoadout(includeMech: true);
				loadout.vileLoadout.getRideWeapons(vileRideWeapon);
			}
			else if (isSigma)
			{
				if (Global.level.isTraining() && !Global.level.server.useLoadout)
				{
					weapons = (from w in Weapon.getAllSigmaWeapons(this)
						select w.clone()).ToList();
				}
				else if (Global.level.is1v1())
				{
					if (maverick1v1.HasValue)
					{
						weapons = new List<Weapon> { (from w in Weapon.getAllSigmaWeapons(this)
							select w.clone()).ToList()[maverick1v1.Value + 1] };
					}
					else if (!Global.level.isHyper1v1())
					{
						int sigmaForm = Options.main.sigmaLoadout.sigmaForm;
						weapons = (from w in Weapon.getAllSigmaWeapons(this, sigmaForm)
							select w.clone()).ToList();
					}
				}
				else
				{
					weapons = loadout.sigmaLoadout.getWeaponsFromLoadout(this, Options.main.sigmaWeaponSlot);
				}
				if (oldWeapons != null && isRefundableMode() &&
					previousLoadout?.sigmaLoadout?.commandMode == loadout.sigmaLoadout.commandMode
				) {
					foreach (Weapon weapon2 in weapons) {
						if (weapon2 is MaverickWeapon mw &&
							oldWeapons.FirstOrDefault(
								(Weapon w) => w is MaverickWeapon &&
								w.GetType() == weapon2.GetType()
							) is MaverickWeapon matchingOldWeapon &&
							matchingOldWeapon.lastHealth > 0f &&
							matchingOldWeapon.summonedOnce
						) {
							mw.summonedOnce = true;
							if (isSummoner()) {
								mw.lastHealth = matchingOldWeapon.lastHealth;
								mw.lastShieldHealth = matchingOldWeapon.lastShieldHealth;
							}
							mw.isMoth = matchingOldWeapon.isMoth;
						}
					}
				}
			}
		}
		else
		{
			foreach (Weapon weapon in Weapon.getAllSwitchableWeapons(loadout.axlLoadout))
			{
				weapons.Add(weapon);
			}
		}
		weaponSlot = 0;
		if (isSigma && weapons.Count == 3)
		{
			weaponSlot = Options.main.sigmaWeaponSlot;
		}
		configureStaticWeapons();
	}

	private Weapon getAxlBullet(int axlBulletType)
	{
		if (axlBulletType == 4)
		{
			return new DoubleBullet();
		}
		return new AxlBullet((AxlBulletWeaponType)axlBulletType);
	}

	public void configureStaticWeapons()
	{
		headbuttWeapon = new Headbutt(this);
		zSaberWeapon = new ZSaber(this);
		kKnuckleWeapon = new KKnuckleWeapon(this);
		shippuugaWeapon = new ShippuugaWeapon(this);
		raijingeki2Weapon = new Raijingeki2Weapon(this);
		zeroShinMessenkouWeapon = new ShinMessenkou(this);
		zeroDarkHoldWeapon = new DarkHoldWeapon();
		zeroBusterWeapon = new ZeroBuster();
		zSaberProjSwingWeapon = new ZSaberProjSwing(this);
		awakenedAuraWeapon = new AwakenedAura(this);
		if (!hasKnuckle())
		{
			raijingekiWeapon = RaijingekiWeapon.getWeaponFromIndex(this, loadout.zeroLoadout.groundSpecial);
			zeroAirSpecialWeapon = KuuenbuWeapon.getWeaponFromIndex(this, loadout.zeroLoadout.airSpecial);
			zeroUppercutWeaponA = RyuenjinWeapon.getWeaponFromIndex(this, loadout.zeroLoadout.uppercutA);
			zeroUppercutWeaponS = RyuenjinWeapon.getWeaponFromIndex(this, loadout.zeroLoadout.uppercutS);
			zeroDownThrustWeaponA = HyouretsuzanWeapon.getWeaponFromIndex(this, loadout.zeroLoadout.downThrustA);
			zeroDownThrustWeaponS = HyouretsuzanWeapon.getWeaponFromIndex(this, loadout.zeroLoadout.downThrustS);
		}
		else
		{
			raijingekiWeapon = new MegaPunchWeapon(this);
			zeroAirSpecialWeapon = KuuenbuWeapon.getWeaponFromIndex(this, loadout.zeroLoadout.airSpecial);
			zeroUppercutWeaponA = new ZeroShoryukenWeapon(this);
			zeroUppercutWeaponS = new ZeroShoryukenWeapon(this);
			zeroDownThrustWeaponA = new DropKickWeapon(this);
			zeroDownThrustWeaponS = new DropKickWeapon(this);
		}
		zeroGigaAttackWeapon = RakuhouhaWeapon.getWeaponFromIndex(this, loadout.zeroLoadout.gigaAttack);
		zeroHyperMode = loadout.zeroLoadout.hyperMode;
		hadoukenWeapon = new HadoukenWeapon(this);
		shoryukenWeapon = new ShoryukenWeapon(this);
		/*
		vileStunShotWeapon = new VileMissile((VileMissileType)loadout.vileLoadout.missile);
		vileCannonWeapon = new VileCannon((VileCannonType)loadout.vileLoadout.cannon);
		vileVulcanWeapon = new Vulcan((VulcanType)loadout.vileLoadout.vulcan);
		vileMissileWeapon = new VileMissile((VileMissileType)loadout.vileLoadout.missile);
		vileRocketPunchWeapon = new RocketPunch((RocketPunchType)loadout.vileLoadout.rocketPunch);
		vileNapalmWeapon = new Napalm((NapalmType)loadout.vileLoadout.napalm);
		vileBallWeapon = new VileBall((VileBallType)loadout.vileLoadout.ball);
		vileCutterWeapon = new VileCutter((VileCutterType)loadout.vileLoadout.cutter);
		vileFlamethrowerWeapon = new VileFlamethrower((VileFlamethrowerType)loadout.vileLoadout.flamethrower);
		vileLaserWeapon = new VileLaser((VileLaserType)loadout.vileLoadout.laser);
		*/
		axlHyperMode = loadout.axlLoadout.hyperMode;
		sigmaBallWeapon = new SigmaBallWeapon();
		sigmaSlashWeapon = new SigmaSlashWeapon();
		sigmaClawWeapon = new SigmaClawWeapon();
		sigmaShieldWeapon = new SigmaShieldWeapon();
		sigmaFireWeapon = new Sigma3FireWeapon();
	}

	public Weapon getAxlBulletWeapon()
	{
		return getAxlBulletWeapon(axlBulletType);
	}

	public Weapon getAxlBulletWeapon(int type)
	{
		if (type == 4)
		{
			return new DoubleBullet();
		}
		return new AxlBullet((AxlBulletWeaponType)type);
	}

	public int getLastWeaponIndex(bool isGigaAttack)
	{
		int miscSlots = 0;
		if (weapons.Any((Weapon w) => w is GigaCrush))
		{
			miscSlots++;
		}
		if (!isGigaAttack && weapons.Any((Weapon w) => w is HyperBuster))
		{
			miscSlots++;
		}
		if (weapons.Any((Weapon w) => w is NovaStrikeSeraph))
		{
			miscSlots++;
		}
		if (weapons.Any((Weapon w) => w is ForceNovaStrike))
		{
			miscSlots++;
		}
		if (weapons.Any((Weapon w) => w is MegaCrush)) {
			miscSlots++;
		}
		return weapons.Count - miscSlots;
	}

	public void addGigaCrush()
	{
		if (!weapons.Any((Weapon w) => w is GigaCrush))
		{
			weapons.Add(new GigaCrush());
		}
	}

	public void addMegaCrush()
	{
		if (!weapons.Any((Weapon w) => w is MegaCrush))
		{
			weapons.Add(new MegaCrush());
		}
	}


	public void removeMegaCrush()
	{
		if (weapon is MegaCrush)
		{
			weaponSlot = 0;
		}
		weapons.RemoveAll((Weapon w) => w is MegaCrush);
	}

	public void addHyperCharge()
	{
		if (!weapons.Any((Weapon w) => w is HyperBuster))
		{
			weapons.Insert(getLastWeaponIndex(false), new HyperBuster());
		}
	}

	public void addNovaStrike()
	{
		if (!weapons.Any((Weapon w) => w is NovaStrikeSeraph))
		{
			weapons.Add(new NovaStrikeSeraph(this));
		}
	}

	public void addForceNovaStrike()
	{
		if (!weapons.Any((Weapon w) => w is ForceNovaStrike))
		{
			weapons.Add(new ForceNovaStrike(this));
		}
	}

	public void removeNovaStrike()
	{
		if (weapon is NovaStrikeSeraph)
		{
			weaponSlot = 0;
		}
		weapons.RemoveAll((Weapon w) => w is NovaStrikeSeraph);
	}

	public void removeForceNovaStrike()
	{
		if (weapon is ForceNovaStrike)
		{
			weaponSlot = 0;
		}
		weapons.RemoveAll((Weapon w) => w is ForceNovaStrike);
	}

	public void removeHyperCharge()
	{
		if (weapon is HyperBuster)
		{
			weaponSlot = 0;
		}
		weapons.RemoveAll((Weapon w) => w is HyperBuster);
	}

	public void removeGigaCrush()
	{
		if (weapon is GigaCrush)
		{
			weaponSlot = 0;
		}
		weapons.RemoveAll((Weapon w) => w is GigaCrush);
	}

	public void updateWeapons()
	{
		foreach (Weapon weapon in weapons)
		{
			weapon.update();
			if (health > 0 && character != null) {
				weapon.charLinkedUpdate(character, false);
			}
		}
	}

	public void activateAltStCooldown() {
		if (!ownedByLocalPlayer) {
			return;
		}
		if (character == null) {
			return;
		}
		character.subTankCooldown = 1.75f;
		if (character.player.isSigma) {
			foreach (Weapon wps in weapons) {
				if (wps is MaverickWeapon mkwp) {
					mkwp.subTankCooldown = 1.75f;
					if (mkwp.maverick != null) {
						mkwp.maverick.subTankCooldown = 1.75f;
					}
				}
			}
		}
	}
}
