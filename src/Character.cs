using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SFML.Graphics;
using SFML.Window;

namespace MMXOnline;

public partial class Character : Actor, IDamagable
{
	public static string[] charDisplayNames = new string[5] { "X", "Zero", "Vile", "Axl", "Sigma" };

	public CharState charState;

	public Player player;

	public bool isDashing;

	public bool changedStateInFrame;

	public bool pushedByTornadoInFrame;

	public float chargeTime;

	public float[] chargeTimeEx = { 0, 0, 0 };

	public const float charge1Time = 0.5f;

	public const float charge2Time = 1.75f;

	public const float charge3Time = 3f;

	public const float charge4Time = 4.25f;

	public float fgMoveAmmo = 8f;
	
	public float fgMove2Ammo = 8f;

	public float hyperProgress;

	public Point? sigmaHeadGroundCamCenterPos;

	public float chargeFlashTime;

	public ChargeEffect chargeEffect;

	public Anim zchargeAnim;

	public float shootAnimTime;

	public AI ai;

	public bool slowdown;

	public bool boughtUltimateArmorOnce;

	public bool boughtGoldenArmorOnce;

	public float headbuttAirTime;

	public int dashedInAir;
	
	public bool airNova;

	public bool lastAirDashWasSide;

	public float healAmount;

	public SubTank usedSubtank;

	public float netSubtankHealAmount;

	public float subTankCooldown;

	public const float subTankCooldownMax = 2f;

	public bool playHealSound;

	public float healTime;

	public float weaponHealAmount;

	public float weaponHealTime;

	public float healthBarInnerWidth;

	public float slideVel;

	public float backDashVel;

	public float stingChargeTime;

	public bool isCrystalized;

	public bool insideCharacter;

	public float invulnTime;

	public float parryCooldown;

	public float maxParryCooldown = 0.5f; // 0.5f;

	public int stockedCharge;
	
	public int stockedChargeLv;

	public int stockedXSaber;

	public float xSaberCooldown;

	public float stockedChargeFlashTime;

	public List<Trail> lastFiveTrailDraws = new List<Trail>();

	public LoopingSound chargeSound;

	public bool reverseTriad;

	//public ShaderWrapper possessedShader;

	//public ShaderWrapper acidShader;

	//public ShaderWrapper igShader;

	//public ShaderWrapper oilShader;

	//public ShaderWrapper infectedShader;

	//public ShaderWrapper frozenCastleShader;

	//public ShaderWrapper vaccineShader;

	//public ShaderWrapper darkHoldShader;

	private float damageSavings;

	private float damageDebt;

	public bool stopCamUpdate;

	public Anim warpBeam;

	public float flattenedTime;

	public float wallKickCooldown;

	public float saberCooldown;

	public const float maxLastAttackerTime = 5f;

	public float igFreezeProgress;

	public float igFreezeDecay = 1;

	public float freezeInvulnTime;

	public float stunInvulnTime;

	public float crystalizeInvulnTime;

	//public Dictionary<string, float> grabInvulnTime;

	public float darkHoldInvulnTime;

	public float limboRACheckCooldown;

	public RideArmor rideArmor;

	public RideChaser rideChaser;

	public Player lastGravityWellDamager;

	public float vaccineTime;

	public float vaccineHurtCooldown;

	public float infectedTime;

	public Damager infectedDamager;

	public float acidTime;

	public float acidStackTime = 1.5f;

	public float acidHurtCooldown;

	public Damager acidDamager;

	public float oilTime;

	public Damager oilDamager;

	public float burnTime;

	public float burnEffectTime;

	public float burnHurtCooldown;

	public Damager burnDamager;

	public Weapon burnWeapon;

	private float igFreezeRecoveryCooldown;

	public List<Tuple<string, int>> lastDTInputs = new List<Tuple<string, int>>();

	public string holdingDTDash;

	private const int doubleDashFrames = 20;

	public float slowdownTime;

	public float dropFlagProgress;

	public float dropFlagCooldown;

	public bool dropFlagUnlocked;

	private long originalZIndex;

	private bool viralOnce;

	public float camOffsetX;

	private float hyperChargeAnimTime;

	private float hyperChargeAnimTime2 = 0.125f;

	private const float maxHyperChargeAnimTime = 0.25f;

	public ParasiteAnim parasiteAnim;

	public float parasiteTime;

	public float parasiteMashTime;

	public Damager parasiteDamager;

	public BeeSwarm beeSwarm;

	public bool aiming;

	public IDamagable axlCursorTarget;

	public Character axlCursorTargetDirectional;

	public Character axlHeadshotTarget;

	public Anim muzzleFlash;

	public Anim transformAnim;

	public float recoilTime;

	public float axlSwapTime;

	public float axlAltSwapTime;

	public float switchTime;

	public float altSwitchTime;

	public int lastXDir;

	public float netArmAngle;

	public float assassinTime;

	public bool isQuickAssassinate;

	private float targetSoundCooldown;

	public Point nonOwnerAxlBulletPos;

	public float stealthRevealTime;

	public float stealthRevealTimeMax = 1f;

	private float transformSmokeTime;

	public bool aimBackwardsToggle;

	public bool positionLockToggle;

	public bool cursorLockToggle;

	public bool isNonOwnerZoom;

	public Point nonOwnerScopeStartPos;

	public Point nonOwnerScopeEndPos;

	public Point? netNonOwnerScopeEndPos;

	private bool _zoom;

	public bool isZoomingIn;

	public bool isZoomingOut;

	public bool isZoomOutPhase1Done;

	public float zoomCharge;

	public float savedCamX;

	public float savedCamY;

	public bool hyperAxlStillZoomed;

	public float revTime;

	public float revIndex;

	public bool aimingBackwards;

	public LoopingSound iceGattlingLoop;

	public bool isRevving;

	public bool isNonOwnerRev;

	public SniperMissileProj sniperMissileProj;

	public LoopingSound iceGattlingSound;

	public float whiteAxlTime;
	
	public float stealthAxlTime;
	
	public int hyperAxlCost {
		get {
			return 8;
		}
	}

	public float dodgeRollCooldown;

	public const float maxDodgeRollCooldown = 2f;

	public bool disguiseCoverBlown;

	public bool hyperAxlUsed;

	//public ShaderWrapper axlPaletteShader;

	public float maxHyperAxlTime = 60f;

	public float maxStealthAxlTime = 60f;

	public const float maxStealthRevealTime = 0.6f;

	public List<int> ammoUsages = new List<int>();

	public const float stealthRevealPingDenom = 200f;

	private float assassinSmokeTime;

	public float undisguiseTime;

	private float lastAltShootPressedTime;

	private float voltTornadoTime;

	private Point lastDirToCursor;

	private float axlCursorAngle;

	public float aimIncrement;

	public Point oldDirectionalPos;

	public bool aimingBackwardsLastFrame;
	
	public bool wasUsing2Handed;

	public int lastAimXDir;
	
	public int lastDirYDir;

	public float angularAimCooldown = 0;

	private float mcFrameTime;

	private float mcMaxFrameTime = 0.03f;

	private int mcFrameIndex;

	public ushort netAxlArmSpriteIndex;

	private float stealthScrapTime;

	public const float sigmaHeight = 50f;

	public float sigmaSaberMaxCooldown = 1f;

	public float noBlockTime;

	public bool isHyperSigma;

	public float leapSlashCooldown;

	public const float maxLeapSlashCooldown = 2f;

	public float tagTeamSwapProgress;

	public int tagTeamSwapCase;

	public float sigmaAmmoRechargeCooldown = 0.5f;

	public static float sigma1BallAmmoUse = 7;

	public float sigma1AmmoMaxCooldown = 0.5f;

	public float sigmaAmmoRechargeTime;

	public float sigmaUpSlashCooldown;

	public float sigmaDownSlashCooldown;

	public float sigma3FireballCooldown;

	public float maxSigma3FireballCooldown = 0.39f;

	public float sigma3ShieldCooldown;

	public float maxSigma3ShieldCooldown = 1.125f;

	public float sigmaHeadBeamRechargePeriod = 0.05f;

	public float sigmaHeadBeamTimeBeforeRecharge = 0.33f;

	public float viralSigmaTackleCooldown;

	public float viralSigmaTackleMaxCooldown = 1f;

	public string lastHyperSigmaSprite;

	public int lastHyperSigmaFrameIndex;

	public int lastHyperSigmaXDir;

	public float lastViralSigmaAngle;

	public float viralSigmaAngle;

	//public ShaderWrapper viralSigmaShader;

	//public ShaderWrapper sigmaShieldShader;

	public float viralSigmaBeamLength;

	public int lastViralSigmaXDir = 1;

	public Character possessTarget;

	public float possessEnemyTime;

	public float maxPossessEnemyTime;

	public int numPossesses;

	public float kaiserHoverTime;

	public float kaiserMaxHoverTime = 4f;

	public WolfSigmaHead head;

	public WolfSigmaHand leftHand;

	public WolfSigmaHand rightHand;

	public float vulcanLingerTime;

	public bool vulcanShootThisFrame = false;

	public bool vileShootThisFrame = false;

	public float calldownMechCooldown;

	public float grabCooldown;

	public const float maxCalldownMechCooldown = 2f;

	public const int callNewMechScrapCost = 5;

	public bool alreadySummonedNewMech;

	private float mechBusterCooldown;

	public bool usedAmmoLastFrame;

	public float vileLadderShootCooldown;

	public int buckshotDanceNum;

	public float vileAmmoRechargeCooldown;

	public bool isShootingLongshotGizmo;

	public int longshotGizmoCount;

	public float gizmoCooldown;

	public bool summonedGoliath;
	
	public float sharedNapalmCooldown = 0;

	public float sharedNapalmMaxCooldown {
		get {
			return 1f;
		}
	}

	public RideArmor vileStartRideArmor;

	public RideArmor mk5RideArmorPlatform;

	public int vileForm;

	public float vileHoverTime;

	public float vileMaxHoverTime {
		get {
			if (player?.loadout?.vileLoadout?.core == 1) {
				return 2.5f;
			}
			return 3.5f;
		}
	}

	public static int lastStandCost = 8;

	public bool isLastStand;

	public double lastStandDamageCooldown;

	public int lastStandSharpnelNum = 0;
	
	public float lastStandDamageStacks = 0;

	public float lastStandStacksCooldown = 0;

	public float lastStandStacksMaxCooldown = 6;

	private bool sharpnelSoundPlayedYet = false;

	public const float frozenCastlePercent = 0.125f;

	public const float speedDevilRunSpeed = 110f;

	public const int frozenCastleCost = 3;

	public const int speedDevilCost = 3;

	public float speedDevilTimer = 0;

	public float shiningSparkStacks = 0;

	public float thundergodSharpnelCooldown = 0;

	public float frozenCastleStacks = 0;
	
	public float frozenCastlePending = 1;

	public float frozenCastleDrawStacks = 0;

	public float frozenCastleCooldown = 1.5f;

	public bool lastFrameWeaponLeftHeld;

	public bool lastFrameWeaponRightHeld;

	public int cannonAimNum;

	public float shotgunIceChargeTime;

	public float shotgunIceChargeCooldown;

	public int shotgunIceChargeMod;

	public bool fgMotion;

	public bool isHyperX;

	public float[] overclockTime = new float[4];

	public byte overclockBlink = 0;

	public float darknessDamageCooldown = 0;

	public MusicWrapper charMusicSource = null;

	public Hunter[] maverickHunters;

	public (float left, float rigth) axlReverseDebuffTime = (0, 0);

	public int selectedHunter {
		get;
		private set;
	}

	public void changeHunter(int newLeader) {
		selectedHunter = newLeader;
		int hunterCount = 0;
		for (int i = newLeader; i < maverickHunters.Length+newLeader; i++) {
			if (ownedByLocalPlayer) {
				maverickHunters[i%4].zIndex = -1000001L;
			}
			if (maverickHunters[i%4] != null && maverickHunters[i%4].health > 0 && !maverickHunters[i%4].destroyed) {
				maverickHunters[i%4].currentOffset = hunterCount;
				hunterCount++;
			} else {
				maverickHunters[i%4].currentOffset = 10;
			}
		}
		if (ownedByLocalPlayer) {
			maverickHunters[newLeader].zIndex = -1000000L;
		}
	}

	public bool hasOverclock(ArmorP arg) {
		if (player.isRaidBoss) { return true; }
		if (Global.level.isHyperMatch()) { return true; }
		return overclockTime[(int)arg] > overclockCooldownTime;
	}

	public bool hasOverclock(int arg) {
		if (player.isRaidBoss) { return true; }
		if (Global.level.isHyperMatch()) { return true; }
		return overclockTime[arg] > overclockCooldownTime;
	}

	public bool hasFullOverclock() {
		if (player.isRaidBoss) { return true; }
		if (Global.level.isHyperMatch()) { return true; }
		if (hasOverclock(ArmorP.Boots) && hasOverclock(ArmorP.Body)
			&& hasOverclock(ArmorP.Helm) &&  hasOverclock(ArmorP.Arm)) {
			return true;
		}
		return false;
	}

	public byte overclockByte() {
		byte flag = 0;
		for (int i = 0; i < 4; i++) {
			if (hasOverclock((ArmorP)i)) { flag |= (byte)(1 << i);}
		}
		return flag;
	}

	public void overclockNetUpdate(byte armor, byte blink) {
		bool[] status = new bool[8];
		new BitArray(new byte[] { armor }).CopyTo(status, 0);

		for (int i = 0; i < 4; i++) {
			if (status[i]) { overclockTime[i] = Int32.MaxValue; }
			else { overclockTime[i] = 0; }
		}
		overclockBlink = blink;
	}

	public bool hasAnyOverclock() {
		if (hasOverclock(ArmorP.Boots) || hasOverclock(ArmorP.Body)
		|| hasOverclock(ArmorP.Helm) ||  hasOverclock(ArmorP.Arm)) {
			return true;
		}
		return false;
	}

	public const float overclockActiveTime = 40;

	public const float overclockCooldownTime = 20;

	public void enableOverclock(int arg) {
		overclockTime[arg] = overclockActiveTime + overclockCooldownTime;
	}

	public float xtremeDashCooldown = 0f;

	public float xtremeDashMaxCooldown = 2f;

	public bool isInXtremeDash {
		get {
			return (specialState == (int)SpecialStateIds.XtremeDash);
		}
	}

	public int specialState = 0;

	public int scannerDamageStacks = 0;

	public const int headArmorCost = 1;

	public const int bodyArmorCost = 3;

	public const int armArmorCost = 4;

	public const int bootsArmorCost = 2;

	public RollingShieldProjCharged chargedRollingShieldProj;
	
	public bool isRShieldActive => (
		chargedRollingShieldProj != null &&
		chargedRollingShieldProj.shieldCooldown <= 0
	);

	public ShotgunIceProjSled iceSled;

	public List<BubbleSplashProjCharged> chargedBubbles = new List<BubbleSplashProjCharged>();

	public StrikeChainProj strikeChainProj;

	public GravityWellProjCharged chargedGravityWell;

	public RayGunAltProj rayGunAltProj;

	public PlasmaGunAltProj plasmaGunAltProj;

	public SpinningBladeProjCharged chargedSpinningBlade;

	public FrostShieldProjCharged chargedFrostShield;

	public TunnelFangProjCharged chargedTunnelFang;

	public GaeaShieldProj gaeaShield;
	
	public bool gaeaDestroyedThisFrame;

	public GravityWellProj gravityWell;

	public int totalChipHealAmount;

	public const int maxTotalChipHealAmount = 32;

	public bool[] chipPucrashed = new bool[4];

	public float xSaberCooldownMax = 0.5f;

	public int unpoShotCount;
	public int stockBusterCount;

	public float hadoukenCooldownTime;

	public float maxHadoukenCooldownTime = 1f;

	public float maxGadoukenCooldownTime = 1f;

	public float shoryukenCooldownTime;

	public float maxShoryukenCooldownTime = 1f;

	public float maxKoryukenCooldownTime = 1f;

	//public ShaderWrapper xPaletteShader;

	public float streamCooldown;

	private int lastShootPressed;

	private int lastShootReleased;

	private bool stopChargeRelease;

	private float noDamageTime;

	private float rechargeHealthTime;

	public float scannerCooldown;

	private float UPDamageCooldown;

	public float unpoDamageMaxCooldown = 2f;

	private float unpoTime;

	public int cStingPaletteIndex;

	public float cStingPaletteTime;

	private bool lastFrameSpecialHeld;

	private bool lastShotWasSpecialBuster;

	public float upPunchCooldown;

	public Projectile unpoAbsorbedProj;

	public Anim barrierAnim;

	public float barrierTime;

	public bool barrierFlinch;

	public float barrierCooldown;

	public bool isShootingRaySplasher;

	public float raySplasherCooldown;

	public int raySplasherMod;

	public float raySplasherCooldown2;

	public float dashAttackCooldown;

	public float maxDashAttackCooldown = 0.75f;

	public float airAttackCooldown;

	public float maxAirAttackCooldown = 0.5f;

	public float genmuCooldown;

	public float zSaberShotCooldown;

	public float maxZSaberShotCooldown = 0.33f;

	public float knuckleSoundCooldown;

	public float maxHyperZeroTime = 30;

	public float blackZeroTime;

	public float timeInBlackZero;

	public float awakenedZeroTime;

	public float twinPhantasmTime;
	
	public float timeInTwinPhantasm;

	public float twinPhantasmMaxTime = 30;

	public float maxAwakenedZeroTime = 30;

	public bool hyperZeroUsed;

	public int hyperZeroCost {
		get {
			if (player.isZBusterZero()) {
				return 8;
			}
			if (player.zeroHyperMode == 1) {
				return 6;
			}
			if (player.zeroHyperMode == 0) {
				return 7;
			}
			return 8;
		}
	}

	public bool isNightmareZero;

	//public ShaderWrapper zeroPaletteShader;

	//public ShaderWrapper nightmareZeroShader;

	public int quakeBlazerBounces;

	public float zero3SwingComboStartTime;

	public float zero3SwingComboEndTime;

	public float hyorogaCooldown;

	public const float maxHyorogaCooldown = 0.4f;

	public float zeroLemonCooldown;

	public bool doubleBusterDone;

	public int framesSinceLastAttack {get; private set;} = 1000;

	public List<Projectile> zeroLemonsOnField = new List<Projectile>();

	private float awakenedScrapTime;

	private float awakenedAuraAnimTime;

	private int awakenedAuraFrame;

	private int lastAwakenedAuraFrameUpdate;

	public bool kaiserWinTauntOnce;

	public float kaiserMissileShootTime;

	public Anim kaiserExhaustL;

	public Anim kaiserExhaustR;

	public float kaiserHoverCooldown;

	public float kaiserLeftMineShootTime;

	public float kaiserRightMineShootTime;

	public int leftMineMod;

	public int rightMineMod;

	public byte netCharState1;

	public NetCharBoolState isFrozenCastleActiveBS;

	public NetCharBoolState isStrikeChainHookedBS;

	public NetCharBoolState shouldDrawArmBS;

	public NetCharBoolState isAwakenedZeroBS;

	public NetCharBoolState isAwakenedGenmuZeroBS;

	public NetCharBoolState isInvisibleBS;

	public NetCharBoolState isHyperXBS;

	public NetCharBoolState isHyperSigmaBS;

	public byte netCharState2;

	public NetCharBoolState isHyperChargeActiveBS;

	public NetCharBoolState isSpeedDevilActiveBS;

	public NetCharBoolState isInvulnBS;

	public NetCharBoolState hasUltimateArmorBS;

	public NetCharBoolState isDefenderFavoredBS;

	public NetCharBoolState hasSubtankCapacityBS;

	public NetCharBoolState isNightmareZeroBS;

	public NetCharBoolState isDarkHoldBS;

	public float shootTime
	{
		get
		{
			return player.weapon.shootTime;
		}
		set
		{
			player.weapon.shootTime = value;
		}
	}

	public float headshotRadius => 6f;

	public bool hasParasite => parasiteTime > 0f;

	public int axlXDir
	{
		get
		{
			if (sprite.name.Contains("wall_slide"))
			{
				return -xDir;
			}
			return xDir;
		}
	}

	public bool isVileMK1 => player.isVile && player.loadout?.vileLoadout?.body == 0;

	public bool isVileMK2 => player.isVile && player.loadout?.vileLoadout?.body == 1;

	public bool isVileMK5 => player.isVile && player.loadout?.vileLoadout?.body == 2;

	public float barrierDuration {
		get {
			if (player.hasChip(ArmorP.Body)) {
				if (barrierFlinch) { return 3; }
				return 2;
			} else {
				if (barrierFlinch) { return 1.5f; }
				return 1;
			}
		}
	}

	public float maxBarrierCooldown => 0f;

	public float rakuhouhaCooldown => player.zeroGigaAttackWeapon.shootTime;

	public float ryuenjinCooldown => Math.Max(player.zeroUppercutWeaponA.shootTime, player.zeroUppercutWeaponS.shootTime);

	public float hyouretsuzanCooldown => Math.Max(player.zeroDownThrustWeaponA.shootTime, player.zeroDownThrustWeaponS.shootTime);

	public Character(Player player, float x, float y, int xDir, bool isVisible, ushort? netId, bool ownedByLocalPlayer, bool isWarpIn = true, bool mk2VileOverride = false, bool mk5VileOverride = false)
		: base(null, new Point(x, y), netId, ownedByLocalPlayer, dontAddToLevel: true)
	{
		this.player = player;
		base.xDir = xDir;
		initNetCharState1();
		initNetCharState2();
		isDashing = false;
		splashable = true;
		if (player.isVile && isWarpIn)
		{
			if (mk5VileOverride)
			{
				vileForm = 2;
			}
			else if (mk2VileOverride)
			{
				vileForm = 1;
			}
			if (player.vileFormToRespawnAs == 2 || Global.quickStartVileMK5 == true)
			{
				vileForm = 2;
			}
			else if (player.vileFormToRespawnAs == 1 || Global.quickStartVileMK2 == true)
			{
				vileForm = 1;
			}
		}
		CharState charState = ((!ownedByLocalPlayer) ? new Idle() : (player.maverick1v1.HasValue ? new WarpOut(is1v1MaverickStart: true) : ((!isWarpIn) ? ((CharState)new Idle()) : ((CharState)new WarpIn()))));
		spriteToCollider["roll"] = getDashingCollider();
		spriteToCollider["dash*"] = getDashingCollider();
		spriteToCollider["crouch*"] = getCrouchingCollider();
		spriteToCollider["ra_*"] = getRaCollider();
		spriteToCollider["rc_*"] = getRcCollider();
		spriteToCollider["head*"] = getSigmaHeadCollider();
		spriteToCollider["warp_beam"] = null;
		spriteToCollider["warp_out"] = null;
		spriteToCollider["warp_in"] = null;
		spriteToCollider["revive"] = null;
		spriteToCollider["revive_to5"] = null;
		spriteToCollider["die"] = null;
		spriteToCollider["block"] = getBlockCollider();
		changeState(charState);
		visible = isVisible;
		chargeTime = 0f;
		chargeFlashTime = 0f;
		useFrameProjs = true;
		chargeSound = new LoopingSound("charge_start", "charge_loop", this);
		iceGattlingSound = new LoopingSound("iceGattlingLoopStart", "iceGattlingLoopStop", "iceGattlingLoop", this);
		if (this.player != Global.level.mainPlayer)
		{
			zIndex = ++Global.level.autoIncCharZIndex;
		}
		else
		{
			zIndex = -1000000L;
		}
		Global.level.addGameObject(this);
		chargeEffect = new ChargeEffect();

		// Shader code moved to player;
		/*
		xPaletteShader = Helpers.cloneShaderSafe("palette");
		invisibleShader = Helpers.cloneShaderSafe("invisible");
		zeroPaletteShader = Helpers.cloneShaderSafe("hyperzero");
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
		*/
		muzzleFlash = new Anim(default(Point), "axl_pistol_flash", xDir, null, destroyOnEnd: false);
		muzzleFlash.visible = false;
		// Vile Ride code.
		if (player.isVile && ownedByLocalPlayer && player.isPilotVile() && vileStartRideArmor == null) {
			vileStartRideArmor = new RideArmor(
				player, pos, player.loadout.vileLoadout.ride,
				0, player.getNextActorNetId(),
				sendRpc: true, ownedByLocalPlayer: true, isPilotRide: true
			);
			if (!isVileMK5) {
				rideArmor = vileStartRideArmor;
				vileStartRideArmor.character = null;
				rideArmor = null;
			} else {
				vileStartRideArmor.character = this;
				vileStartRideArmor.ownedByMK5 = true;
			}
			vileStartRideArmor.changeState(new RADropIn(), true);
		}
		if (player.isHunters && ownedByLocalPlayer) {
			maverickHunters = new Hunter[4];
			maverickHunters[0] = new Hoganmer(player, new Point(pos.x+6, pos.y), player.getNextActorNetId(), true, true);
			maverickHunters[1] = new SnowRider(player, new Point(pos.x+2, pos.y), player.getNextActorNetId(), true, true);
			maverickHunters[2] = new HeadGunner(player, new Point(pos.x-2, pos.y), player.getNextActorNetId(), true, true);
			maverickHunters[3] = new HangedReploid(player, new Point(pos.x-6, pos.y), player.getNextActorNetId(), true, true);
			maverickHunters[0].slotNumber = 0;
			maverickHunters[1].slotNumber = 1;
			maverickHunters[2].slotNumber = 2;
			maverickHunters[3].slotNumber = 3;

			maverickHunters[2].destroySelf();
			maverickHunters[3].destroySelf();

			changeHunter(1);

			changeState(new PlayerLimboState(), true);
		}
		if (player.isHunters && !ownedByLocalPlayer) {
			changeState(new PlayerLimboState(), true);
		}
	}

	public override void onStart()
	{
		base.onStart();
	}

	public void addVaccineTime(float time)
	{
		if (ownedByLocalPlayer)
		{
			vaccineTime += time;
			if (vaccineTime > 8f)
			{
				vaccineTime = 8f;
			}
			if (charState is Frozen || charState is Crystalized || charState is Stunned)
			{
				changeToIdleOrFall();
			}
			burnTime = 0f;
			acidTime = 0f;
			oilTime = 0f;
			player.possessedTime = 0f;
		}
	}

	public bool isVaccinated()
	{
		return vaccineTime > 0f;
	}

	public void addInfectedTime(Player attacker, float time)
	{
		if (ownedByLocalPlayer && !isInvulnerable() && !isVaccinated())
		{
			Damager damager = new Damager(attacker, 0f, 0, 0f);
			if (infectedTime == 0f || infectedDamager == null)
			{
				infectedDamager = damager;
			}
			else if (infectedDamager.owner != damager.owner)
			{
				return;
			}
			infectedTime += time;
			if (infectedTime > 8f)
			{
				infectedTime = 8f;
			}
		}
	}

	public void addDarkHoldTime(Player attacker, float time)
	{
		if (ownedByLocalPlayer && !isInvulnerable() && !isVaccinated())
		{
			changeState(new DarkHoldState(this), forceChange: true);
		}
	}

	public void addAcidTime(Player attacker, float time)
	{
		if (ownedByLocalPlayer && !isRShieldActive && !isInvulnerable() && !isVaccinated())
		{
			Damager damager = new Damager(attacker, 0f, 0, 0f);
			if (acidTime == 0f || acidDamager == null) {
				acidDamager = damager;
			}
			else if (acidDamager.owner != damager.owner) {
				return;
			}
			acidTime += time;
			//oilTime = 0f;
			if (acidHurtCooldown > 0 && acidTime + acidHurtCooldown < 6) {
				acidHurtCooldown = 0f;
				acidTime += acidHurtCooldown;
			}
			if (acidTime > acidStackTime * 6) {
				acidTime = acidStackTime * 6;
			}
		}
	}

	public void addOilTime(Player attacker, float time)
	{
		if (ownedByLocalPlayer && !isRShieldActive && !isInvulnerable() && !isVaccinated())
		{
			Damager damager = new Damager(attacker, 0f, 0, 0f);
			if (oilTime == 0f || oilDamager == null)
			{
				oilDamager = damager;
			}
			else if (oilDamager.owner != damager.owner)
			{
				return;
			}
			oilTime += time;
			//acidTime = 0f;
			if (oilTime > 8f)
			{
				oilTime = 8f;
			}
			if (burnTime > 0f)
			{
				float oldBurnTime = burnTime;
				burnTime = 0f;
				addBurnTime(attacker, new FlameMOilWeapon(), oldBurnTime + 2f);
			}
		}
	}

	public void addBurnTime(Player attacker, Weapon weapon, float time, float maxBurn = 8) {
		if (ownedByLocalPlayer && !isInvulnerable() && !isVaccinated()) {
			Damager damager = new Damager(attacker, 0f, 0, 0f);
			if (burnTime == 0f || burnDamager == null) {
				burnDamager = damager;
				burnWeapon = weapon;
			} else if (burnDamager.owner != damager.owner) {
				return;
			}
			burnHurtCooldown = 0.5f;
			if (burnTime < maxBurn) {
				burnTime += time;
				if (burnTime > maxBurn) {
					burnTime = maxBurn;
				}
			}
			if (oilTime > 0f) {
				playSound("flamemOilBurn", forcePlay: false, sendRpc: true);
				damager.applyDamage(this, weakness: false, weapon, this, 394, 1f, 26);
				burnTime += oilTime;
				oilTime = 0f;
			}
			if (burnTime > 8f) {
				burnTime = 3f;
			}
		}
	}

	public void addIgFreezeProgress(float amount, float freezeTime, float freezeDecay = 1)
	{
		if (!(freezeInvulnTime > 0f) && !(charState is Frozen) && !isCCImmune() && !isInvulnerable() && !isVaccinated())
		{
			igFreezeProgress += amount;
			igFreezeRecoveryCooldown = 0f;
			if (freezeDecay < igFreezeDecay) {
				igFreezeDecay = freezeDecay;
			}

			if (igFreezeProgress >= 4f)
			{
				igFreezeProgress = 0f;
				igFreezeDecay = freezeDecay;
				freeze(freezeTime);
			}
		}
	}

	public bool isCStingInvisible()
	{
		if (!player.isX)
		{
			return false;
		}
		if (!isInvisibleBS.getValue())
		{
			return false;
		}
		return true;
	}

	public bool isCStingInvisibleGraphics()
	{
		if (!player.isX)
		{
			return false;
		}
		if (hasUltimateArmorBS.getValue())
		{
			return false;
		}
		if (!isInvisibleBS.getValue())
		{
			return false;
		}
		return true;
	}

	public override List<ShaderWrapper> getShaders() {
		return getShaders(-1);
	}

	public override List<ShaderWrapper>[] getShadersArmor() {
		if (!player.isX) {
			return null;
		}
		List<ShaderWrapper>[] shaders = new List<ShaderWrapper>[4];
		for (int i = 0; i < 4; i++) {
			shaders[i] = getShaders(i);
		}
		return shaders;
	}

	public List<ShaderWrapper> getShaders(int armorPiece) {
		List<ShaderWrapper> shaders = new List<ShaderWrapper>();
		ShaderWrapper palette = null;
		if (player.isX)
		{
			int index = player.weapon.index;
			palette = player.xPaletteShader;
			if (armorPiece >= 0) palette = player.xPaletteShaderSub[armorPiece];;

			if (index == 28 && ownedByLocalPlayer)
			{
				index = player.weapons[player.hyperChargeSlot].index;
			}
			if (index >= 25) {
				index = 0;
			}
			if (player.hasAnyChip() && !player.hasGoldenArmor()) {
				if (armorPiece >= 0 && player.hasChip(armorPiece)) {
					index = 27;
				} else if (armorPiece == -1 && (index >= 25 || index == 0)) {
					index = 26;
				}
			}
			if (hasAnyOverclock() && player.hasAnyArmorEquipped(ArmorId.Xtreme)) {
				int ogColor = index;
				int targetColor = 28;
				float blinkRate =  MathF.Ceiling(overclockBlink / 30f);

				if (blinkRate > 0) {
					targetColor =  ((Global.frameCount % (blinkRate * 2) >= blinkRate) ? 28 : ogColor);
				}
				if (targetColor == 28
					&& armorPiece >= 0 && hasOverclock((ArmorP)armorPiece)
					&& Player.getArmorNum(player.armorFlag, armorPiece) == 14
				) {
					index = targetColor+1;
				}
				else if (armorPiece == -1 && (index == 0 || index >= 25)) {
					index = targetColor;
				}
			}
			if (player.hasGoldenArmor()) {
				if (armorPiece >= 0 || (armorPiece == -1 && (index >= 25 || index == 0))) {
					index = 25;
				}
			}
			if (hasUltimateArmorBS.getValue() && (index == 0 || index >= 25))
			{
				index = 30;
			}
			if (!isCStingInvisibleGraphics())
			{
				palette?.SetUniform("palette", index);
				palette?.SetUniform("paletteTexture", Global.textures["paletteTexture"]);
			}
			else
			{
				palette?.SetUniform("palette", cStingPaletteIndex % 9);
				palette?.SetUniform("paletteTexture", Global.textures["cStingPalette"]);
			}
		}
		else if (player.isZero)
		{
			int paletteNum3 = 0;
			if (blackZeroTime > 3f)
			{
				paletteNum3 = 1;
			}
			else if (blackZeroTime > 0f)
			{
				int mod2 = MathF.Ceiling(blackZeroTime) * 2;
				paletteNum3 = ((Global.frameCount % (mod2 * 2) >= mod2) ? 1 : 0);
			}
			palette = player.zeroPaletteShader;
			palette?.SetUniform("palette", paletteNum3);
			if (!player.isZBusterZero())
			{
				palette?.SetUniform("paletteTexture", Global.textures["hyperZeroPalette"]);
			}
			else
			{
				palette?.SetUniform("paletteTexture", Global.textures["hyperBusterZeroPalette"]);
			}
			if (isNightmareZeroBS.getValue())
			{
				palette = player.nightmareZeroShader;
			}
		}
		else if (player.isAxl)
		{
			int paletteNum2 = 0;
			if (whiteAxlTime > 3f)
			{
				paletteNum2 = 1;
			}
			else if (whiteAxlTime > 0f)
			{
				int mod = MathF.Ceiling(whiteAxlTime) * 2;
				paletteNum2 = ((Global.frameCount % (mod * 2) >= mod) ? 1 : 0);
			}
			palette = player.axlPaletteShader;
			palette?.SetUniform("palette", paletteNum2);
			palette?.SetUniform("paletteTexture", Global.textures["hyperAxlPalette"]);
		}
		else if (player.isViralSigma())
		{
			int paletteNum = 6 - MathF.Ceiling(player.health / player.maxHealth * 6f);
			if (sprite.name.Contains("_enter"))
			{
				paletteNum = 0;
			}
			palette = player.viralSigmaShader;
			palette?.SetUniform("palette", paletteNum);
			palette?.SetUniform("paletteTexture", Global.textures["paletteViralSigma"]);
		}
		else if (player.isSigma3() && Global.isOnFrameCycle(8))
		{
			palette = player.sigmaShieldShader;
		}
		if (palette != null)
		{
			shaders.Add(palette);
		}
		if (player.isPossessed())
		{
			player.possessedShader?.SetUniform("palette", 1);
			player.possessedShader?.SetUniform("paletteTexture", Global.textures["palettePossessed"]);
			shaders.Add(player.possessedShader);
		}
		if (isDarkHoldBS.getValue() && player.darkHoldShader != null && !Global.level.darkHoldProjs.Any((DarkHoldProj dhp) => dhp.screenShader != null && dhp.inRange(this)))
		{
			shaders.Add(player.darkHoldShader);
		}
		if (player.darkHoldShader != null)
		{
			DarkHoldProj myDarkHold = Global.level.darkHoldProjs.FirstOrDefault((DarkHoldProj dhp) => dhp.owner == player);
			if (myDarkHold != null && myDarkHold.inRange(this))
			{
				shaders.Add(player.darkHoldShader);
			}
		}
		if (acidTime > 0f && player.acidShader != null)
		{
			player.acidShader?.SetUniform("acidFactor", 0.25f + acidTime / 8f * 0.75f);
			shaders.Add(player.acidShader);
		}
		if (oilTime > 0f && player.oilShader != null)
		{
			player.oilShader?.SetUniform("oilFactor", 0.25f + oilTime / 8f * 0.75f);
			shaders.Add(player.oilShader);
		}
		if (vaccineTime > 0f && player.vaccineShader != null)
		{
			player.vaccineShader?.SetUniform("vaccineFactor", vaccineTime / 8f);
			shaders.Add(player.vaccineShader);
		}
		if (igFreezeProgress > 0f && !sprite.name.Contains("frozen") && player.igShader != null)
		{
			player.igShader?.SetUniform("igFreezeProgress", igFreezeProgress / 4f);
			shaders.Add(player.igShader);
		}
		if (infectedTime > 0f && player.infectedShader != null)
		{
			player.infectedShader?.SetUniform("infectedFactor", infectedTime / 8f);
			shaders.Add(player.infectedShader);
		}
		else if (player.isVile && isFrozenCastleActiveBS.getValue())
		{
			shaders.Add(player.frozenCastleShader);
		}
		if (!isCStingInvisibleGraphics())
		{
			if (renderEffects.ContainsKey(RenderEffectType.Invisible) && alpha == 1f)
			{
				player.invisibleShader?.SetUniform("alpha", 0.33f);
				shaders.Add(player.invisibleShader);
			}
			else if (alpha < 1f && shaders.Count > 0)
			{
				player.invisibleShader?.SetUniform("alpha", alpha);
				shaders.Add(player.invisibleShader);
			}
		}
		return shaders;
	}

	public bool isInvisibleEnemy()
	{
		return player.alliance != Global.level.mainPlayer.alliance;
	}

	public void splashLaserKnockback(Point splashDeltaPos)
	{
		if (ctfFlag != null) {
			return;
		}
		if (charState.invincible || isImmuneToKnockback())
		{
			return;
		}
		if (isClimbingLadder())
		{
			setFall();
			return;
		}
		float modifier = 1f;
		if (grounded)
		{
			modifier = 0.5f;
		}
		if (charState is Crouch)
		{
			modifier = 0.25f;
		}
		Point pushVel = splashDeltaPos.normalize().times(200f * modifier);
		xPushVel = pushVel.x;
		vel.y = pushVel.y;
	}

	public bool isSoftLocked()
	{
		if (isAnyZoom() || sniperMissileProj != null)
		{
			return true;
		}
		/*if (isShootingLongshotGizmo)
		{
			return true;
		}*/
		if (charState is WarpOut)
		{
			return true;
		}
		if (player.currentMaverick != null)
		{
			return true;
		}
		/*
		if (isVileMK5 && player.weapon is MechMenuWeapon && vileStartRideArmor != null)
		{
			return true;
		}
		if (player.isVile && sprite.name.EndsWith("_idle_shoot") && sprite.frameTime < 0.1f)
		{
			return true;
		}
		*/
		return false;
	}

	public bool canTurn()
	{
		if (mk5RideArmorPlatform != null || MathF.Abs(backDashVel) > 100)
		{
			return false;
		}
		return !isShootingLongshotGizmo;
	}

	public bool canMove()
	{
		if (iceSled != null)
		{
			return false;
		}
		if (mk5RideArmorPlatform != null)
		{
			return false;
		}
		if (isAimLocked())
		{
			return false;
		}
		if (isSoftLocked())
		{
			return false;
		}
		if (player.weapon is MechMenuWeapon && isVileMK5Linked()) {
			return false;
		}
		return true;
	}

	public bool canDash()
	{
		if (ctfFlag != null) {
			return false;
		}
		if (player.isVile && player.loadout?.vileLoadout?.hasDash != true) {
			return false;
		}
		if (player.isVile && mk5RideArmorPlatform != null)
		{
			return false;
		}
		if (charState is WallKick wallKick && wallKick.stateTime < 0.25f)
		{
			return false;
		}
		if (isAnyZoom() || sniperMissileProj != null)
		{
			return false;
		}
		if (isSoftLocked())
		{
			return false;
		}
		if (player.weapon is MechMenuWeapon && isVileMK5Linked()) {
			return false;
		}
		if (!isAttacking() && ctfFlag == null)
		{
			if (player.isAxl)
			{
				return gaeaShield == null && revTime <= 0.8f;
			}
			return true;
		}
		return false;
	}

	public bool canJump()
	{
		if (mk5RideArmorPlatform != null)
		{
			return false;
		}
		if (isSoftLocked())
		{
			return false;
		}
		if (player.weapon is MechMenuWeapon && isVileMK5Linked()) {
			return false;
		}
		return true;
	}

	public bool canCrouch()
	{
		if (isSoftLocked())
		{
			return false;
		}
		return true;
	}

	public bool canAirDash()
	{
		if (ctfFlag != null) {
			return false;
		}
		if (player.isVile && player.loadout?.vileLoadout?.hasDash != true) {
			return false;
		}
		if (player.weapon is MechMenuWeapon && isVileMK5Linked()) {
			return false;
		}
		if (isVileMK5) {
			return vileHoverTime < vileMaxHoverTime;
		}
		else if (dashedInAir != 0) {
			if (dashedInAir == 1 && player.isX && player.hasChip(0)) {
				return true;
			}
		    if (player.isZero && isBlackZero2()) {
				if (dashedInAir <= 1) {
					return true;
				} else if (isNightshadeZero()) {
					return true;
				} else if (player.isRaidBoss) {
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public bool canAirJump()
	{
		if (!player.isZero && !isVileMK1) {
			return false;
		}
		if (dashedInAir != 0 || isDashing) {
			if (player.isZero && isBlackZero2()) {
				if (dashedInAir <= 1) {
					return true;
				} else if (isNightshadeZero()) {
					return true;
				} else if (player.isRaidBoss) {
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public bool canXHover()
	{
		if (!player.isX || !player.hasBootsArmor(ArmorId.Force)) {
			return false;
		}
		if (airNova)
		{
			return false;
		}
		return true;
	}

	public bool canClimb()
	{
		if (charState is ZSaberProjSwingState || charState is ZeroDoubleBuster)
		{
			return false;
		}
		if (mk5RideArmorPlatform != null)
		{
			return false;
		}
		if (isSoftLocked())
		{
			return false;
		}
		if (charState is VileHover)
		{
			return !player.input.isHeld("jump", player);
		}
		return true;
	}

	public bool canStartClimbLadder()
	{
		if (charState is ZSaberProjSwingState || charState is ZeroDoubleBuster)
		{
			return false;
		}
		return true;
	}

	public bool canClimbLadder()
	{
		if (mk5RideArmorPlatform != null)
		{
			return false;
		}
		if (vileLadderShootCooldown == 0f && shootAnimTime == 0f && !isAttacking() && recoilTime == 0f && !hasBusterProj() && !isShootingRaySplasher && !isSoftLocked())
		{
			return !isSigmaShooting();
		}
		return false;
	}

	public bool canCharge()
	{
		if((player.isZero) && player.isAI)
		{
			return true;
		}
		if (beeSwarm != null)
		{
			return false;
		}
		Weapon weapon = player.weapon;
		if (isInvisibleBS.getValue())
		{
			return false;
		}
		if (ctfFlag != null)
		{
			return false;
		}
		if (player.weapons.Count == 0)
		{
			return false;
		}
		if (weapon is AbsorbWeapon)
		{
			return false;
		}
		return true;
	}

	public bool canShoot() {
		if (isInvulnerableAttack()) {
			return false;
		}
		if (chargedSpinningBlade != null) {
			return false;
		}
		if (isShootingRaySplasher) {
			return false;
		}
		if (chargedFrostShield != null) {
			return false;
		}
		if (chargedTunnelFang != null) {
			return false;
		}
		if (sniperMissileProj != null) {
			return false;
		}
		return true;
	}

	public bool canChangeWeapons()
	{
		if (strikeChainProj != null)
		{
			return false;
		}
		if (isShootingRaySplasher)
		{
			return false;
		}
		if (chargedSpinningBlade != null)
		{
			return false;
		}
		if (chargedFrostShield != null)
		{
			return false;
		}
		/*if (gaeaShield != null)
		{
			return false;
		}*/
		if (sniperMissileProj != null)
		{
			return false;
		}
		if (charState is GravityWellChargedState)
		{
			return false;
		}
		if (player.weapon is TriadThunder triadThunder && triadThunder.triadLock) {
			return false;
		}
		if (player.weapon is AssassinBullet && chargeTime > 0f)
		{
			return false;
		}
		if (revTime > 0.5f)
		{
			return false;
		}
		if (isShootingLongshotGizmo)
		{
			return false;
		}
		if (charState is XRevive || charState is XReviveStart)
		{
			return false;
		}
		if (charState is ViralSigmaPossess)
		{
			return false;
		}
		if (charState is InRideChaser)
		{
			return false;
		}
		return true;
	}

	public bool canPickupFlag()
	{
		if (player.isZero && reversedGravity && grounded) {
			return false;
		}
		if (player.isPossessed())
		{
			return false;
		}
		if (dropFlagCooldown > 0f)
		{
			return false;
		}
		if (isInvulnerable())
		{
			return false;
		}
		if (player.isDisguisedAxl)
		{
			return false;
		}
		if (!canHyperPickUpFlag())
		{
			return false;
		}
		if (charState is Die || charState is VileRevive || charState is XReviveStart || charState is XRevive)
		{
			return false;
		}
		if (charState is WolfSigmaRevive || charState is WolfSigma || sprite.name.StartsWith("sigma_head"))
		{
			return false;
		}
		if (charState is ViralSigmaRevive || charState is ViralSigmaIdle || sprite.name.StartsWith("sigma2_viral"))
		{
			return false;
		}
		if (charState is KaiserSigmaRevive || Helpers.isOfClass(charState, typeof(KaiserSigmaBaseState)) || sprite.name.StartsWith("sigma3_kaiser"))
		{
			return false;
		}
		if (player.currentMaverick != null && player.isTagTeam())
		{
			return false;
		}
		if (isWarpOut())
		{
			return false;
		}
		return true;
	}

	public bool isSoundCentered()
	{
		if (charState is WarpOut)
		{
			return false;
		}
		if (isHyperSigma)
		{
			return false;
		}
		return true;
	}

	public bool isAimLocked()
	{
		if (!player.isAxl)
		{
			return false;
		}
		if (player.input.isPositionLocked(player) && Options.main.axlAimMode == 0)
		{
			return true;
		}
		if (Options.main.axlAimMode == 0 && !Options.main.moveInDiagAim && !isDashing && (grounded || charState is Hover || player.input.isHeld("shoot", player) || player.input.isHeld("special1", player)) && (player.input.isHeld("up", player) || player.input.isHeld("down", player)))
		{
			return true;
		}
		return false;
	}

	public float getRunSpeed(bool isAirDash = false)
	{
		float runSpeed = 100;

		if (player.isVile) {
			if (isVileMK5 && !player.isPilotVile()) {
				runSpeed = 110f;
			} else if (isVileMK2) {
				if (player.isGrapplerVile()) {
					runSpeed = 81f;
				} else {
					runSpeed = 81f;
				}
			}
			if (speedDevilTimer > 0) {
				runSpeed += 50;
			}
			if (shiningSparkStacks > 0) {
				if (!isDashing) {
					runSpeed += 10 * shiningSparkStacks;
				} else {
					runSpeed += 5 * shiningSparkStacks;
				}
			}
		}
		if (player.isZero) {
			if (player.hasKnuckle()) {
				runSpeed = 90;
			}
			if (isNightshadeZero()) { runSpeed += 50; }
			else if (isBlackZero() || isBlackZero2()) { runSpeed += 14; }
		}
		if (player.isAxl) {
			if (!isDashing) {
				runSpeed = 120;
			}
			if (player.darknessTriggerDebuff) {
				runSpeed = 75f;
			}
			else if (stealthAxlTime > 0) {
				runSpeed *= 0.85f;
			}
		}

		if (ctfFlag != null) {
			runSpeed = 100;
		}

		if (player.isX) {
			if (charState is XHover) {
				runSpeed = 125f;
			}
		}

		if (slowdownTime > 0f)
		{
			runSpeed *= 0.75f;
		}
		if (igFreezeProgress == 1f)
		{
			runSpeed *= 0.75f;
		}
		if (igFreezeProgress == 2f)
		{
			runSpeed *= 0.5f;
		}
		if (igFreezeProgress == 3f)
		{
			runSpeed *= 0.25f;
		}
		if (flattenedTime > 0) {
			runSpeed *= 0.5f;
		}
		return runSpeed;
	}

	public float getDashSpeed() {
		if (ctfFlag != null) {
			return 1f;
		}
		if (player.isAxl && charState is not DodgeRoll) {
			if (!isDashing) {
				return 1;
			}
			if (xDir == 1 && axlReverseDebuffTime.rigth > 0) {
				if (charState is Dash || charState is AirDash) {
					return 1.375f;
				}
				return 1;
			}
			if (xDir == -1 && axlReverseDebuffTime.left > 0) {
				if (charState is Dash || charState is AirDash) {
					return 1.375f;
				}
				return 1;
			}
			return 2;
		}
		if (isDashing) {
			return 2;
		}
		return 1f;
	}

	public float getJumpPower()
	{
		float jp = Physics.JumpPower;
		int bubbleCount = chargedBubbles.Count;
		if (bubbleCount > 4) {
			bubbleCount = 4;
		}
		jp += (float)chargedBubbles.Count / 4f * 50f;
		if (slowdownTime > 0f)
		{
			jp *= 0.75f;
		}
		if (igFreezeProgress == 1f)
		{
			jp *= 0.75f;
		}
		if (igFreezeProgress == 2f)
		{
			jp *= 0.5f;
		}
		if (igFreezeProgress == 3f)
		{
			jp *= 0.25f;
		}
		if (flattenedTime > 0) {
			jp *= 0.5f;
		}
		return jp * getYMod();
	}

	public void hook(Projectile strikeChainProj)
	{
		bool flinch = (strikeChainProj is StrikeChainProj scp && scp.isCharged) || strikeChainProj is WSpongeSideChainProj || (player.isX && player.weapon is SpinWheel);
		changeState(new StrikeChainHooked(strikeChainProj, flinch), forceChange: true);
	}

	public override Collider getTerrainCollider() {
		if (physicsCollider == null || isHyperSigma) {
			return null;
		}
		float hSize = 30;
		if (sprite.name.Contains("crouch")) {
			hSize = 22;
		}
		if (sprite.name.Contains("dash")) {
			hSize = 22;
		}
		if (player.isSigma) {
			hSize += 10;
		}
		if (sprite.name.Contains("_ra_")) {
			hSize = 20;
		}
		if (player.isZero) {
			if (specialState == (int)SpecialStateIds.ZeroGravityRoll) {
				return new Collider(
					new Rect(0f, 0f, 18, 40).getPoints(),
					false, this, false, false,
					HitboxFlag.Hurtbox, new Point(0, 0)
				);
			} else if (sprite.name == "zero_hyoroga_attack") {
				return new Collider(
					new Rect(0f, 0f, 18, 26).getPoints(),
					false, this, false, false,
					HitboxFlag.Hurtbox, new Point(0, -13)
				);
			} else if (reversedGravity) {
				return new Collider(
					new Rect(0f, 0f, 18, hSize).getPoints(),
					false, this, false, false,
					HitboxFlag.Hurtbox, new Point(0, 40 - hSize)
				);
			}
		}
		return new Collider(
			new Rect(0f, 0f, 18, hSize).getPoints(),
			false, this, false, false,
			HitboxFlag.Hurtbox, new Point(0, 0)
		);
	}

	public override Collider getGlobalCollider()
	{
		if (player.isKaiserSigma())
		{
			return getKaiserSigmaGlobalCollider();
		}
		Rect rect = new Rect(0f, 0f, 18f, 34f);
		if (player.isZero)
		{
			rect.y2 = 40f;
		}
		if (player.isVile)
		{
			rect.y2 = 43f;
		}
		if (player.isSigma)
		{
			rect.y2 = 50f;
		}
		if (sprite.name.Contains("_ra_"))
		{
			rect.y2 = 20f;
		}
		return new Collider(rect.getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public Collider getDashingCollider()
	{
		Rect rect = new Rect(0f, 0f, 18f, 22f);
		if (player.isZero)
		{
			rect.y2 = 27f;
		}
		if (player.isVile)
		{
			rect.y2 = 30f;
		}
		if (player.isSigma)
		{
			rect.y2 = 40f;
		}
		if (reversedGravity && player.isZero) {
			rect.y2 = 40f;
		}
		return new Collider(rect.getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public Collider getCrouchingCollider()
	{
		Rect rect = new Rect(0f, 0f, 18f, 22f);
		if (player.isZero)
		{
			rect.y2 = 27f;
		}
		if (player.isVile)
		{
			rect.y2 = 30f;
		}
		if (reversedGravity && player.isZero) {
			rect.y2 = 40f;
		}
		return new Collider(rect.getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public Collider getRaCollider()
	{
		Rect rect = new Rect(0f, 0f, 18f, 15f);
		if (player.isZero)
		{
			rect.y2 = 20f;
		}
		if (player.isVile)
		{
			rect.y2 = 23f;
		}
		if (player.isSigma)
		{
			rect.y2 = 30f;
		}
		return new Collider(rect.getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public Collider getRcCollider()
	{
		Rect rect = new Rect(0f, -20f, 18f, 0f);
		if (player.isZero)
		{
			rect.y1 = -21f;
		}
		if (player.isVile)
		{
			rect.y1 = -21f;
		}
		if (player.isSigma)
		{
			rect.y1 = -24f;
		}
		return new Collider(rect.getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public Collider getSigmaHeadCollider()
	{
		return new Collider(new Rect(0f, 0f, 14f, 20f).getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public Collider getBlockCollider()
	{
		Rect rect = new Rect(0f, 0f, 18f, 34f);
		if (player.isZero) {
			rect = Rect.createFromWH(0f, 0f, 16f, 16f);
		}
		if (player.isSigma)
		{
			if (player.isSigma1())
			{
				rect = Rect.createFromWH(0f, 0f, 16f, 35f);
			}
			if (player.isSigma2())
			{
				rect = Rect.createFromWH(0f, 0f, 18f, 50f);
			}
			if (player.isSigma3())
			{
				rect = Rect.createFromWH(0f, 0f, 23f, 55f);
			}
		}
		return new Collider(rect.getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
	}

	public override void preUpdate()
	{
		base.preUpdate();
		if (player.isSigma)
		{
			preUpdateSigma();
		}
		insideCharacter = false;
		changedStateInFrame = false;
		pushedByTornadoInFrame = false;
		sharpnelSoundPlayedYet = false;
		lastXDir = xDir;
	}

	public override void onCollision(CollideData other)
	{
		if (player.isHunters) return;
		base.onCollision(other);
		if (player.isZero && reversedGravity) {
			if (other.gameObject is Wall wall && wall.topWall && reversedGravity) {
				HyorogaWeapon.enterReversal(this);
			}
		}
		Collider myCollider = other.myCollider;
		if (myCollider != null && myCollider.flag == 0)
		{
			return;
		}
		Collider myCollider2 = other.myCollider;
		if (myCollider2 != null && myCollider2.flag == 3)
		{
			return;
		}
		if (other.gameObject is KillZone killZone && !player.isRaidBoss)
		{
			if (charState is WolfSigmaRevive wsr)
			{
				stopMoving();
				useGravity = false;
				wsr.groundStart = true;
				return;
			}
			if ((!killZone.killInvuln && player.isKaiserSigma()) || (!killZone.killInvuln && isInvisibleBS.getValue()) || (rideArmor != null && rideArmor.rideArmorState is RADropIn))
			{
				return;
			}
			killZone.applyDamage(this);
		}
		Character character = other.gameObject as Character;
		if ((charState is Dash || charState is AirDash) && character != null && character.isCrystalized && character.player.alliance != player.alliance)
		{
			Damager.applyDamage(player, 1f, 1f, 13, character, weakness: false, 9, 20, player.character, 28);
			//new Anim(getCenterPos(), "explosion", 1, player.getNextActorNetId(), destroyOnEnd: true, sendRpc: false, ownedByLocalPlayer);
			//playSound("CrystalizeDashingX2");
			
		}
		if (other.gameObject is MoveZone moveZone)
		{
			xPushVel = moveZone.moveVel.x;
			yPushVel = moveZone.moveVel.y;
		}
		if (ownedByLocalPlayer)
		{
			GameObject gameObject = other.gameObject;
			Flag flag = gameObject as Flag;
			if (flag != null && flag.alliance != player.alliance && !Global.level.players.Any((Player p) => p != player && p.character?.ctfFlag == flag) && (charState is SpeedBurnerCharState || charState is SigmaWallDashState || charState is FSplasherState))
			{
				changeState(new Fall(), forceChange: true);
			}
		}
	}

	public override void update()
	{
		if (grounded) {
			lastGroundedPos = prevPos;
			dashedInAir = 0;
		}
		if (!(charState is InRideChaser))
		{
			camOffsetX = Helpers.lerp(camOffsetX, 0f, Global.spf * 10f);
			camOffsetX = MathF.Round(camOffsetX);
		}
		Helpers.decrementTime(ref limboRACheckCooldown);
		Helpers.decrementTime(ref dropFlagCooldown);
		Helpers.decrementTime(ref parryCooldown);
		Helpers.decrementTime(ref speedDevilTimer);
		if (ownedByLocalPlayer && player.possessedTime > 0f)
		{
			player.possesseeUpdate();
		}

		Helpers.decrementTime(ref subTankCooldown);
		if (isCStingInvisible()) {
			subTankCooldown = subTankCooldownMax;
		}

		if (ctfFlag != null)
		{
			if (MathF.Abs(xPushVel) > 75f)
			{
				xPushVel = 75 * MathF.Sign(xPushVel);
			}
			if (MathF.Abs(xSwingVel) > 75f)
			{
				xSwingVel = 75 * MathF.Sign(xSwingVel);
			}
			if (vel.y < -350f)
			{
				vel.y = -350f;
			}
			if (!player.input.isHeld("dash", player))
			{
				dropFlagUnlocked = true;
			}
			if (!canPickupFlag())
			{
				if (Global.isHost || Global.serverClient == null)
				{
					dropFlag();
				}
			}
			else if (dropFlagUnlocked && dropFlagCooldown == 0f && player.input.isHeld("dash", player))
			{
				dropFlagProgress += Global.spf;
				if (dropFlagProgress > 1f)
				{
					dropFlagProgress = 0f;
					dropFlagCooldown = 1f;
					if (Global.isHost || Global.serverClient == null)
					{
						dropFlag();
					}
					RPC.actorToggle.sendRpc(netId, RPCActorToggleType.DropFlagManual);
				}
			}
			else
			{
				dropFlagProgress = 0f;
			}
		}
		else
		{
			dropFlagProgress = 0f;
			dropFlagUnlocked = false;
		}
		if (Global.level.gameMode.isTeamMode && !Global.level.isRaidBossMode()) {
			int alliance = player.alliance;
			if (player.alliance != Global.level.mainPlayer.alliance && 
				player.isDisguisedAxl &&
				player.disguiseRevealTime <= 0
			) {
				alliance = Global.level.mainPlayer.alliance;
			}
			removeRenderEffect(RenderEffectType.BlueShadow);
			removeRenderEffect(RenderEffectType.RedShadow);
			removeRenderEffect(RenderEffectType.GreenShadow);
			if (alliance == 0) {
				addRenderEffect(RenderEffectType.BlueShadow);
			} else if (alliance == 1) {
				addRenderEffect(RenderEffectType.RedShadow);
			} else if (alliance == 2) {
				addRenderEffect(RenderEffectType.GreenShadow);
			}
		}
		if (isInvisibleBS.getValue())
		{
			if (player.isAxl && Global.shaderWrappers.ContainsKey("stealthmode_blue") && Global.shaderWrappers.ContainsKey("stealthmode_red"))
			{
				if (Global.level.gameMode.isTeamMode && player.alliance == 1)
				{
					addRenderEffect(RenderEffectType.StealthModeRed);
				}
				else
				{
					addRenderEffect(RenderEffectType.StealthModeBlue);
				}
				removeRenderEffect(RenderEffectType.BlueShadow);
				removeRenderEffect(RenderEffectType.RedShadow);
			}
			else
			{
				addRenderEffect(RenderEffectType.Invisible);
			}
		}
		else if (player.isAxl && Global.shaderWrappers.ContainsKey("stealthmode_blue") && Global.shaderWrappers.ContainsKey("stealthmode_red"))
		{
			if (Global.level.gameMode.isTeamMode && player.alliance == 1)
			{
				removeRenderEffect(RenderEffectType.StealthModeRed);
			}
			else
			{
				removeRenderEffect(RenderEffectType.StealthModeBlue);
			}
		}
		else
		{
			removeRenderEffect(RenderEffectType.Invisible);
		}
		if (Global.level.mainPlayer.readyTextOver)
		{
			Helpers.decrementTime(ref invulnTime);
		}
		if (vaccineTime > 0f)
		{
			oilTime = 0f;
			burnTime = 0f;
			acidTime = 0f;
			infectedTime = 0f;
			vaccineTime -= Global.spf;
			if (vaccineTime <= 0f)
			{
				vaccineTime = 0f;
			}
		}
		if (infectedTime > 0f)
		{
			infectedTime -= Global.spf;
			if (infectedTime <= 0f)
			{
				infectedTime = 0f;
			}
		}
		if (oilTime > 0f)
		{
			oilTime -= Global.spf;
			if (isUnderwater() || charState.invincible || isCCImmune())
			{
				oilTime = 0f;
			}
			if (oilTime <= 0f)
			{
				oilTime = 0f;
			}
		}
		if (acidTime > 0f)
		{
			acidTime -= Global.spf;
			acidHurtCooldown += Global.spf;
			if (acidHurtCooldown > acidStackTime)
			{
				acidHurtCooldown = 0f;
				/*acidDamager?.applyDamage(
					this, player.weapon is TunnelFang, new AcidBurst(),
					this, (int)ProjIds.AcidBurstPoison, 1f
				);
				new Anim(getCenterPos().addxy(0f, -20f), "torpedo_smoke", 1, null, destroyOnEnd: true).vel = new Point(0f, -50f); */
			}
			/*
			if (isUnderwater() || charState.invincible || isCCImmune())
			{
				acidTime = 0f;
			}
			*/
			if (acidTime <= 0f)
			{
				removeAcid();
			}
		}
		if (burnTime > 0f) {
			burnTime -= Global.spf;
			burnHurtCooldown += Global.spf;
			burnEffectTime += Global.spf;
			if (burnEffectTime > 0.1f) {
				burnEffectTime = 0f;
				Point burnPos = pos.addxy(0f, -10f);
				bool hiding = false;
				if (charState is InRideArmor inRideArmor && inRideArmor.isHiding) {
					burnPos = pos.addxy(0f, 0f);
					hiding = true;
				}
				Anim f1 = new Anim(burnPos.addRand(5, 10), "burn_flame", 1, null, destroyOnEnd: true, sendRpc: false, ownedByLocalPlayer: true, this);
				if (hiding) {
					f1.setzIndex(zIndex - 100);
				}
				if (burnTime > 2f) {
					Anim f2 = new Anim(burnPos.addRand(5, 10), "burn_flame", 1, null, destroyOnEnd: true, sendRpc: false, ownedByLocalPlayer: true, this);
					if (hiding) {
						f2.setzIndex(zIndex - 100);
					}
				}
				if (burnTime > 4f) {
					Anim f3 = new Anim(burnPos.addRand(5, 10), "burn_flame", 1, null, destroyOnEnd: true, sendRpc: false, ownedByLocalPlayer: true, this);
					if (hiding) {
						f3.setzIndex(zIndex - 100);
					}
				}
				if (burnTime > 6f) {
					Anim f4 = new Anim(burnPos.addRand(5, 10), "burn_flame", 1, null, destroyOnEnd: true, sendRpc: false, ownedByLocalPlayer: true, this);
					if (hiding) {
						f4.setzIndex(zIndex - 100);
					}
				}
			}
			if (burnHurtCooldown > 1f) {
				burnHurtCooldown = 0f;
				burnDamager?.applyDamage(this, weakness: false, burnWeapon, this, 394, 1f);
			}
			if (isUnderwater() || isCCImmune()) {
				burnTime = 0f;
			}
			if (charState is Frozen) {
				burnTime = 0f;
			}
			if (burnTime <= 0f) {
				removeBurn();
			}
		}
		if (flattenedTime > 0f && !(charState is Die))
		{
			flattenedTime -= Global.spf;
			if (flattenedTime < 0f)
			{
				flattenedTime = 0f;
			}
		}
		if (isHyperSigmaBS.getValue())// || isHyperXBS.getValue())
		{
			flattenedTime = 0f;
		}
		if (awakenedZeroTime > 0f) {
			updateAwakenedZero();
		}
		if (blackZeroTime > 0f) {
			timeInBlackZero += Global.spf;
		} else {
			timeInBlackZero = 0;
		}
		Helpers.decrementTime(ref slowdownTime);

		if (!Global.level.isHyperMatch() && !player.isRaidBoss) {
			Helpers.decrementTime(ref blackZeroTime);
		}
		if (stealthAxlTime > 0) {
			updateStealthMode();
		}

		if (!ownedByLocalPlayer && (charState is VileRevive || charState is ResistDeathVile))
		{
			charState.update();
		}
		if (!ownedByLocalPlayer)
		{
			if (isCharging())
			{
				chargeSound.play();
				addRenderEffect(RenderEffectType.Flash, 0.05f, 0.1f);
				chargeEffect.update(getChargeLevel());
			}
			else
			{
				stopCharge();
			}
		}
		updateProjectileCooldown();
		igFreezeRecoveryCooldown += Global.spf;
		if (igFreezeRecoveryCooldown > 0.2f)
		{
			igFreezeRecoveryCooldown = 0f;
			igFreezeProgress -= 1f * igFreezeDecay;
			if (igFreezeProgress <= 0f)
			{
				igFreezeDecay = 1;
				igFreezeProgress = 0f;
			}
		}
		Helpers.decrementTime(ref freezeInvulnTime);
		Helpers.decrementTime(ref stunInvulnTime);
		Helpers.decrementTime(ref crystalizeInvulnTime);
		//Helpers.decrementTime(ref grabInvulnTime);
		Helpers.decrementTime(ref darkHoldInvulnTime);
		Helpers.decrementTime(ref barrierCooldown);
		if (ctfFlag != null && ctfFlag.ownedByLocalPlayer)
		{
			ctfFlag.changePos(getCenterPos());
		}
		if (!Global.level.hasGameObject(vileStartRideArmor))
		{
			vileStartRideArmor = null;
		}
		if (transformAnim != null)
		{
			transformSmokeTime += Global.spf;
			if (transformSmokeTime > 0f)
			{
				int width = 15;
				int height = 25;
				transformSmokeTime = 0f;
				new Anim(getCenterPos().addxy(Helpers.randomRange(-width, width), Helpers.randomRange(-height, height)), "torpedo_smoke", xDir, null, destroyOnEnd: true);
				new Anim(getCenterPos().addxy(Helpers.randomRange(-width, width), Helpers.randomRange(-height, height)), "torpedo_smoke", xDir, null, destroyOnEnd: true);
				new Anim(getCenterPos().addxy(Helpers.randomRange(-width, width), Helpers.randomRange(-height, height)), "torpedo_smoke", xDir, null, destroyOnEnd: true);
				new Anim(getCenterPos().addxy(Helpers.randomRange(-width, width), Helpers.randomRange(-height, height)), "torpedo_smoke", xDir, null, destroyOnEnd: true);
			}
			transformAnim.changePos(pos);
			if (transformAnim.destroyed)
			{
				transformAnim = null;
			}
		}
		if (stockedCharge >= 1 && stockedXSaber <= 0) {
			if (stockedChargeLv == 0) {
				addRenderEffect(RenderEffectType.StockedCharge, 0.05f, 0.1f);
			} else {
				addRenderEffect(RenderEffectType.StockedChargeLv2, 0.05f, 0.1f);
			}
		}
		if (stockedXSaber >= 1)
		{
			addRenderEffect(RenderEffectType.StockedSaber, 0.05f, 0.1f);
		}
		if (player.isZero && (!player.isDisguisedAxl || player.useDisguiseId) && !Global.level.is1v1() &&
			!Global.level.isHyperDM() &&
			Global.level.gameMode is not RaidBoss
		) {
			if (isBlackZero()) {
				if (charMusicSource == null) {
					addCharMusicSource("theme_of_zero", getCenterPos(), moveWithActor: true);
				}
			}
			else if (isAwakenedZeroBS.getValue()) {
				if (charMusicSource == null) {
					addCharMusicSource("x_vs_zero_x5", getCenterPos(), moveWithActor: true);
				}
			} else {
				removeCharMusicSource();
			}
		}
		/*
		if (player.isX && !Global.level.isHyperDM()) {
			if (hasUltimateArmorBS.getValue()) {
				if (musicSource == null) {
					addMusicSource("musictest_nltsdppc", getCenterPos(), moveWithActor: true);
				}
			} else {
				destroyMusicSource();
			}
		}
		*/
		/*
		if (player.isVile && !player.isDisguisedAxl && charState is not VileRevive) {
			if (isLastStand) {
				if (musicSource == null) addMusicSource("vile", getCenterPos(), moveWithActor: true);
			} else {
				destroyMusicSource();
			}
		}
		*/
		if (cStingPaletteTime > 5f)
		{
			cStingPaletteTime = 0f;
			cStingPaletteIndex++;
		}
		cStingPaletteTime += 1f;
		if (headbuttAirTime > 0f)
		{
			headbuttAirTime += Global.spf;
		}
		if (!ownedByLocalPlayer)
		{
			base.update();
			Helpers.decrementTime(ref barrierTime);
			if (isNonOwnerRev)
			{
				iceGattlingSound.play();
				revTime += Global.spf;
				if (revTime > 1f)
				{
					revTime = 1f;
				}
			}
			else
			{
				if (!iceGattlingSound.destroyed)
				{
					iceGattlingSound.stopRev(revTime);
				}
				revTime = Helpers.clampMin0(revTime - Global.spf);
			}
			if (netNonOwnerScopeEndPos.HasValue)
			{
				Point incPos = netNonOwnerScopeEndPos.Value.subtract(nonOwnerScopeEndPos).times(0.5f);
				Point framePos = nonOwnerScopeEndPos.add(incPos);
				if (nonOwnerScopeEndPos.distanceTo(framePos) > 0.001f)
				{
					nonOwnerScopeEndPos = framePos;
				}
			}
			if (isAwakenedZeroBS.getValue())
			{
				updateAwakenedAura();
			}
			if (sprite.name.Contains("sigma2_viral"))
			{
				if (!viralOnce)
				{
					viralOnce = true;
					xScale = 0f;
					yScale = 0f;
					originalZIndex = zIndex;
				}
				if (sprite.name.Contains("sigma2_viral_possess"))
				{
					setzIndex(-500000L);
				}
				else
				{
					setzIndex(originalZIndex);
				}
			}
			return;
		}
		updateParasite();
		updateBarrier();
		if (beeSwarm != null)
		{
			beeSwarm.update();
		}
		if (stingChargeTime > 0f)
		{
			hadoukenCooldownTime = maxHadoukenCooldownTime;
			shoryukenCooldownTime = maxShoryukenCooldownTime;
			if (player.isX)
			{
				stingChargeTime -= Global.spf;
				subTankCooldown = subTankCooldownMax;
			}
			else
			{
				stingChargeTime -= Global.spf;
			}
			if (stingChargeTime <= 0f)
			{
				player.delaySubtank();
				stingChargeTime = 0f;
			}
		}
		if (pos.y > Global.level.killY && !isWarpIn() && !(charState is WarpOut) && !player.isHunters)
		{
			if (charState is WolfSigmaRevive wsr)
			{
				stopMoving();
				useGravity = false;
				wsr.groundStart = true;
			}
			else if (player.isRaidBoss) {
				if (pos.y > Global.level.killY + 40) {
					pos = lastGroundedPos;
				}
			}
			else
			{
				if (!(charState is Die))
				{
					base.incPos(new Point(0f, 25f));
				}
				applyDamage(null, null, 2000f, null);
			}
		}
		if (player.health >= player.maxHealth)
		{
			healAmount = 0f;
			usedSubtank = null;
		}
		if (healAmount > 0f && player.health > 0f)
		{
			healTime += Global.spf;
			if (isHyperSigma)
			{
				healTime += Global.spf;
			}
			if (usedSubtank == null && healTime > 0.05 || usedSubtank != null && healTime > 0.075)
			{
				healTime = 0f;
				healAmount -= 1f;
				if (usedSubtank != null)
				{
					usedSubtank.health -= 1f;
				}
				player.health = Helpers.clampMax(player.health + player.getHealthModifier(), player.maxHealth);
				if (acidTime > 0f)
				{
					acidTime -= 1f;
					if (acidTime < 0f)
					{
						removeAcid();
					}
				}
				if (player == Global.level.mainPlayer || playHealSound)
				{
					playSound("heal", forcePlay: true, sendRpc: true);
				}
			}
		}
		else
		{
			playHealSound = false;
		}
		if (usedSubtank != null && usedSubtank.health <= 0f)
		{
			usedSubtank = null;
		}
		if (!player.isVile && ownedByLocalPlayer) {
			if (calldownMechCooldown > 0) {
				calldownMechCooldown -= Global.spf;
				if (calldownMechCooldown < 0) { calldownMechCooldown = 0; }
			}
			if (player.input.isPressed("shoot", player)
				&& player.weapon is MechMenuWeapon mmw
				&& calldownMechCooldown == 0f)
			{
				onMechSlotSelect(mmw);
			}
		}
		if (ai != null)
		{
			ai.update();
		}
		if (player.isZero)
		{
			updateZero();
		}
		if (player.isSigma)
		{
			updateSigma();
		}
		if (slideVel != 0f)
		{
			slideVel = Helpers.toZero(slideVel, Global.spf * 350f, Math.Sign(slideVel));
			move(new Point(slideVel, 0f));
		}
		if (backDashVel != 0f) {
			if (player.input.isPressed("left", player) || player.input.isPressed("right", player)
				|| charState is Run || charState is Dash || charState is AirDash
			) {
				backDashVel = 0;
			} else {
				xDir = -Math.Sign(backDashVel);
				move(new Point(backDashVel, 0f));
				backDashVel = Helpers.toZero(backDashVel, Global.spf * 350f, Math.Sign(backDashVel));
			}
		}
		charState.update();
		base.update();
		foreach (Weapon weapon in player.vileRideWeapon) {
			weapon?.update();
		}
		if (player.isDisguisedAxl)
		{
			updateDisguisedAxl();
		}
		if (player.isX)
		{
			updateX();
		}
		else if (player.isVile)
		{
			updateVile();
		}
		else if (player.isAxl)
		{
			updateAxl();
		}

		if (player.isAxl || player.isDisguisedAxl) {
			updateAllModesAxl();
		}
	}

	public void removeAcid()
	{
		acidTime = 0f;
		acidHurtCooldown = 0f;
	}

	public void removeBurn()
	{
		burnTime = 0f;
		burnHurtCooldown = 0f;
	}

	public bool canEnterRideArmor()
	{
		if (charState is Fall fall && rideArmor == null && rideChaser == null)
		{
			return fall.limboVehicleCheckTime == 0f;
		}
		return false;
	}

	public bool canEnterRideChaser()
	{
		if (charState is Fall fall && rideArmor == null && rideChaser == null)
		{
			return fall.limboVehicleCheckTime == 0f;
		}
		return false;
	}

	public bool isSpawning()
	{
		if (!sprite.name.Contains("warp_in") && visible)
		{
			if (player.isVile)
			{
				return isInvulnBS.getValue();
			}
			return false;
		}
		return true;
	}

	public Point getCharRideArmorPos()
	{
		if (rideArmor == null) {
			return pos;
		}
		if (rideArmor.currentFrame.POIs.Count == 0)
		{
			return default(Point);
		}
		Point charPos = rideArmor.currentFrame.POIs[0];
		charPos.x *= xDir;
		return charPos;
	}

	public Point getMK5RideArmorPos()
	{
		if (mk5RideArmorPlatform.currentFrame.POIs.Count == 0)
		{
			return default(Point);
		}
		Point charPos = mk5RideArmorPlatform.currentFrame.POIs[0];
		charPos.x *= xDir;
		return charPos.addxy(0, 1);
	}

	public bool isSpriteDash(string spriteName)
	{
		if (spriteName.Contains("dash"))
		{
			return !spriteName.Contains("up_dash");
		}
		return false;
	}

	public override void changeSprite(string spriteName, bool resetFrame)
	{
		cannonAimNum = 0;
		if (sprite != null && sprite.name != "zero_attack" && spriteName == "zero_attack")
		{
			zero3SwingComboStartTime = Global.time;
		}
		if (sprite != null && sprite.name != "zero_attack3" && spriteName == "zero_attack3")
		{
			zero3SwingComboEndTime = Global.time;
		}
		if (!isHeadbuttSprite(sprite?.name) && isHeadbuttSprite(spriteName))
		{
			headbuttAirTime = Global.spf;
		}
		if (isHeadbuttSprite(sprite?.name) && !isHeadbuttSprite(spriteName))
		{
			headbuttAirTime = 0f;
		}
		base.changeSprite(spriteName, resetFrame);
	}

	public bool isHeadbuttSprite(string sprite)
	{
		if (sprite == null)
		{
			return false;
		}
		if (!sprite.EndsWith("jump") && !sprite.EndsWith("up_dash"))
		{
			return sprite.EndsWith("wall_kick");
		}
		return true;
	}

	public void unfreezeIfFrozen()
	{
		if (charState is Frozen)
		{
			changeState(new Idle(), forceChange: true);
		}
	}

	public void freeze(float timeToFreeze)
	{
		if (!isRShieldActive && !(charState is SwordBlock) && !(charState is Frozen)) {
			changeState(new Frozen(timeToFreeze), forceChange: true);
		}
	}

	public bool canCrystalize()
	{
		if (isRShieldActive)
		{
			return false;
		}
		if (charState is SwordBlock)
		{
			return false;
		}
		if (isCrystalized)
		{
			return false;
		}
		return true;
	}

	public void chargeLogic()
	{
		chargeEffect.stop();
		/*
		bool isPunchyZero = false;
		if (player.isZero && player.hasKnuckle()) {
			isPunchyZero = true;
			if (zchargeAnim == null) {
				zchargeAnim = new Anim(pos, "mzero_charge3", xDir, null, false, zIndex: zIndex, host: this);
			}
			zchargeAnim.visible = false;
			if (isCharging()) {
				Point? busterPos = getFirstPOI();
				if (!isAttacking() && !sprite.name.EndsWith("shoot")) {
					string zeroShootSprite = getSprite(charState.shootSprite);
					if (!string.IsNullOrEmpty(charState.shootSprite)) {
						changeSprite(zeroShootSprite, resetFrame: false);
						if (zeroShootSprite == "zero_shoot") {
							sprite.frameIndex = 1;
						}
					}
				}
				if (busterPos != null) {
					zchargeAnim.pos = busterPos.Value.addxy(2 * xDir, 0);
					zchargeAnim.visible = true;
					zchargeAnim.xDir = xDir;

					if (chargeTime >= charge3Time && zchargeAnim.sprite.name != "mzero_charge3") {
						zchargeAnim.changeSprite("mzero_charge3", false);
					} else if (chargeTime >= charge2Time && zchargeAnim.sprite.name != "mzero_charge2") {
						zchargeAnim.changeSprite("mzero_charge2", false);
					} else if (zchargeAnim.sprite.name != "mzero_charge1") {
						zchargeAnim.changeSprite("mzero_charge1", false);
					}
				}
			}
		}
		*/
		if (isCharging()) {
			chargeSound.play();
			bool useGreenCharge = (player.hasAllArmor(ArmorId.Max) ||
				player.isZBusterZero()
			);
			if (!sprite.name.Contains("ra_hide")) {
				int level = getChargeLevel();
				var renderGfx = RenderEffectType.BlueCharge;

				renderGfx = level switch {
					1 => RenderEffectType.BlueCharge,
					2 => RenderEffectType.YellowCharge,
					3 => RenderEffectType.StockedCharge,
					_ when (useGreenCharge) => RenderEffectType.StockedSaber,
					_ => RenderEffectType.StockedChargeLv2
				};
				addRenderEffect(renderGfx, 0.05f, 0.1f);
			}
			chargeEffect.update(getChargeLevel(), useGreenCharge);
		}
	}

	public bool isCCImmune()
	{
		return isCCImmuneHyperMode();
	}

	public bool isCCImmuneHyperMode()
	{
		if (isHyperSigmaBS.getValue()) { //!isInvisibleBS.getValue() || !player.isAxl
			return true;
		}
		return false;
	}

	public bool canHyperPickUpFlag()
	{
		// Wolf Sigma can't never pick up flags.
		if (isHyperSigmaBS.getValue()) {
			return false;
		}
		// UPX can in HyperDM.
		// Outside of it cannnot.
		if (Global.level.isHyperMatch() || !isCCImmuneHyperMode()) {
			return true;
		}
		return false;
	}

	public bool isToughGuyHyperMode()
	{
		return false;
		/*
		if (!isBlackZero() || isWhiteAxl()) {
			return ;
		}
		return true;
		*/
	}

	public bool isImmuneToKnockback()
	{
		CharState obj = charState;
		if ((obj == null || !obj.immuneToWind) && !immuneToKnockback)
		{
			return isCCImmune();
		}
		return true;
	}

	public bool isNonCCImmuneHyperMode()
	{
		if (player.hasGoldenArmor() || hasFullOverclock() || hasUltimateArmorBS.getValue()
		|| isBlackZero() || isWhiteAxl() || isAwakenedZeroBS.getValue() || isStealthMode()
		|| isHyperXBS.getValue()
		) {
			return true;
		}
		return false;
	}

	public bool isInvulnerable(bool ignoreRideArmorHide = false, bool factorHyperMode = false) {
		if (isWarpIn()) {
			return true;
		}
		if (!factorHyperMode && isInvulnBS.getValue()) {
			return true;
		}
		if (factorHyperMode && isInvulnBS.getValue() && !isCCImmuneHyperMode()) {
			return true;
		}
		if (!ignoreRideArmorHide && charState is InRideArmor && (charState as InRideArmor).isHiding) {
			return true;
		}
		if (!ignoreRideArmorHide && !string.IsNullOrEmpty(sprite?.name) && sprite.name.Contains("ra_hide")) {
			return true;
		}
		if (specialState == (int)SpecialStateIds.AxlRoll) {
			return true;
		}
		if (sprite.name.Contains("viral_exit")) {
			return true;
		}
		if (charState is WarpOut) {
			return true;
		}
		if (charState is WolfSigmaRevive || charState is ViralSigmaRevive || charState is KaiserSigmaRevive) {
			return true;
		}
		if (charState is PlayerLimboState || player.isHunters) {
			return true;
		}
		if (specialState == (int)SpecialStateIds.VileDodge) {
			return true;
		}
		return false;
	}

	public bool affectedByHpLoss() {
		if (isWarpIn()) {
			return false;
		}
		if (isInvulnBS.getValue()) {
			return false;
		}
		if (isDeathOrReviveSprite()) {
			return false;
		}
		if (Global.level.gameMode.setupTime > 0f) {
			return false;
		}
		if (sprite.name.Contains("viral_exit")) {
			return false;
		}
		if (charState is WarpOut) {
			return false;
		}
		if (charState is WolfSigmaRevive || charState is ViralSigmaRevive || charState is KaiserSigmaRevive) {
			return false;
		}
		if (charState is PlayerLimboState || player.isHunters) {
			return false;
		}
		return true;
	}

	public bool isWarpIn()
	{
		if (!(charState is WarpIn))
		{
			return sprite.name.EndsWith("warp_in");
		}
		return true;
	}

	public bool isWarpOut()
	{
		if (!(charState is WarpOut))
		{
			return sprite.name.EndsWith("warp_beam");
		}
		return true;
	}

	public bool isInvulnerableAttack()
	{
		return isInvulnerable(ignoreRideArmorHide: false, factorHyperMode: true);
	}

	public bool isSpriteInvulnerable()
	{
		if (!(sprite.name == "mmx_gigacrush") && !(sprite.name == "zero_hyper_start") && !(sprite.name == "axl_hyper_start") && !(sprite.name == "zero_rakuhouha") && !(sprite.name == "zero_rekkoha") && !(sprite.name == "zero_cflasher") && !sprite.name.Contains("vile_revive") && !sprite.name.Contains("warp_out"))
		{
			return sprite.name.Contains("nova_strike");
		}
		return true;
	}

	public bool isCStingVulnerable(int projId)
	{
		if (isInvisibleBS.getValue() && player.isX)
		{
			return Damager.isBoomerang(projId);
		}
		return false;
	}
 
	public bool canBeGrabbed(int enemyId, int grabId) {
		if (grabHitCooldown.GetValueOrDefault(enemyId + "_" + grabId) > 0f ||
            charState?.invincible == true ||
            isInvulnerable() ||
			sprite.name.Contains("_ra_") && grabId != (int)ProjIds.StrikeChain ||
            isDeathOrReviveSprite() ||
            Global.level.gameMode.setupTime > 0f ||
            isInvisibleBS.getValue() ||
            isCCImmune()
		) {
			return false;
		}
		return true;
	}

	public bool canBeDamaged(int damagerAlliance, int? damagerPlayerId, int? projId)
	{
		if (isInvulnerable())
		{
			return false;
		}
		if (isDeathOrReviveSprite())
		{
			return false;
		}
		if (Global.level.gameMode.setupTime > 0f)
		{
			return false;
		}
		if (Global.level.isRace() && (!player.isAxl || damagerAlliance != player.alliance))
		{
			return false;
		}
		if (player.alliance != damagerAlliance && projId.HasValue && isCStingVulnerable(projId.Value))
		{
			return true;
		}
		if (isInvisibleBS.getValue())
		{
			return false;
		}
		if (damagerPlayerId == player.id && (
			//projId == (int)ProjIds.GLauncherSplash ||
			projId == (int)ProjIds.ExplosionSplash ||
			//projId == (int)ProjIds.NecroBurst ||
			//projId == (int)ProjIds.SniperMissileBlast ||
			projId == (int)ProjIds.SpeedBurnerRecoil
		)) {
			return true;
		}
		if (player.alliance == damagerAlliance)
		{
			return false;
		}
		return true;
	}

	public bool isDeathOrReviveSprite()
	{
		if (sprite.name == "sigma_head_intro")
		{
			return true;
		}
		if (sprite.name.EndsWith("die"))
		{
			return true;
		}
		if (sprite.name.Contains("revive"))
		{
			return true;
		}
		return false;
	}

	public bool isInvincible(Player attacker, int? projId) {
		if (ownedByLocalPlayer) {
			if (!charState.invincible) {
				return genmuImmune(attacker);
			}
			return true;
		}
		if (!isSpriteInvulnerable()) {
			return genmuImmune(attacker);
		}
		return true;
	}

	public bool isSemiInvincible(Player attacker, int? projId) {
		if (ownedByLocalPlayer) {
			return charState.invincible;
		}
		return false;
	}

	public int getShootXDirSynced()
	{
		int xDir = base.xDir;
		if (sprite.name.Contains("_wall_slide"))
		{
			xDir *= -1;
		}
		return xDir;
	}

	public int getShootXDir()
	{
		int xDir = base.xDir;
		if (charState is WallSlide)
		{
			xDir *= -1;
		}
		return xDir;
	}

	public bool isStealthy(int alliance) {
		if (player.alliance == alliance) {
			return false;
		}
		if (isInvisibleBS.getValue()) {
			return true;
		}
		if (player.isDisguisedAxl && player.useDisguiseId) {
			return true;
		}
		return false;
	}

	public Point getDashSparkEffectPos(int xDir)
	{
		return getDashDustEffectPos(xDir).addxy(6 * xDir, 4f);
	}

	public Point getDashDustEffectPos(int xDir)
	{
		float dashXPos = -24f;
		if (player.isVile)
		{
			dashXPos = -30f;
		}
		if (player.isSigma1AndSigma())
		{
			dashXPos = -35f;
		}
		if (player.isSigma2AndSigma())
		{
			dashXPos = -35f;
		}
		if (player.isSigma3AndSigma())
		{
			dashXPos = -35f;
		}
		return pos.addxy(dashXPos * (float)xDir, -4f);
	}

	public override Point getCenterPos()
	{
		if (player.isSigma)
		{
			if (player.isWolfSigma())
			{
				return pos.addxy(0f, -7f);
			}
			if (player.isViralSigma())
			{
				return pos.addxy(0f, 0f);
			}
			if (player.isKaiserSigma())
			{
				if (sprite.name.StartsWith("sigma3_kaiser_virus"))
				{
					return pos.addxy(0f, -16f);
				}
				return pos.addxy(0f, -60f);
			}
			return pos.addxy(0f, -32f);
		}
		return pos.addxy(0f, -18f);
	}

	public Point getAimCenterPos()
	{
		if (sprite.name.Contains("_ra_"))
		{
			return pos.addxy(0f, -10f);
		}
		if (player.isZero)
		{
			return pos.addxy(0f, -21f);
		}
		if (player.isVile)
		{
			return pos.addxy(0f, -24f);
		}
		if (player.isSigma)
		{
			if (player.isKaiserSigma() && !player.isKaiserViralSigma())
			{
				return pos.addxy(13 * xDir, -95f);
			}
			return getCenterPos();
		}
		return pos.addxy(0f, -18f);
	}

	public Point getParasitePos()
	{
		float yOff = -18f;
		if (sprite.name.Contains("_ra_"))
		{
			float hideY = 0f;
			if (sprite.name.Contains("_ra_hide"))
			{
				hideY = 22f * ((float)sprite.frameIndex / (float)sprite.frames.Count);
			}
			yOff = -6f + hideY;
		}
		else if (player.isZero)
		{
			yOff = -20f;
		}
		else if (player.isVile)
		{
			yOff = -24f;
		}
		if (player.isSigma)
		{
			return getCenterPos();
		}
		if (player.isAxl)
		{
			yOff = -18f;
		}
		return pos.addxy(0f, yOff);
	}

	public Point getCamCenterPos(bool ignoreZoom = false)
	{
		if (player.isVile && mk5RideArmorPlatform != null)
		{
			return mk5RideArmorPlatform.pos.addxy(0f, -70f);
		}
		if (player.isSigma) {
			Maverick maverick = player.currentMaverick;
			if (maverick != null && player.isTagTeam()) {
				if (maverick.state is MEnter me) {
					return me.getDestPos().addxy(camOffsetX, -24f);
				}
				if (maverick.state is MorphMCHangState) {
					return maverick.pos.addxy(camOffsetX, -7f);
				}
				return maverick.pos.addxy(camOffsetX, -24f);
			}
			if (player.isViralSigma()) {
				return pos.addxy(camOffsetX, 25f);
			}
			if (player.isKaiserSigma()) {
				if (sprite.name.StartsWith("sigma3_kaiser_virus")) {
					return pos.addxy(camOffsetX, -12f);
				}
				return pos.addxy(camOffsetX, -55f);
			}
			if (player.weapon is WolfSigmaHandWeapon handWeapon && handWeapon.hand.isControlling) {
				WolfSigmaHand hand = handWeapon.hand;
				Point camCenter = sigmaHeadGroundCamCenterPos.Value;
				if (hand.pos.x > camCenter.x + (float)Global.halfScreenW || hand.pos.x < camCenter.x - (float)Global.halfScreenW || hand.pos.y > camCenter.y + (float)Global.halfScreenH || hand.pos.y < camCenter.y - (float)Global.halfScreenH) {
					float overFactorX = MathF.Abs(hand.pos.x - camCenter.x) - (float)Global.halfScreenW;
					if (overFactorX > 0f) {
						float remainder2 = overFactorX - (float)Global.halfScreenW;
						int sign2 = MathF.Sign(hand.pos.x - camCenter.x);
						camCenter.x += Math.Min(overFactorX, Global.halfScreenW) * (float)sign2 * 2f;
						camCenter.x += Math.Max(remainder2, 0f) * (float)sign2;
					}
					float overFactorY = MathF.Abs(hand.pos.y - camCenter.y) - (float)Global.halfScreenH;
					if (overFactorY > 0f) {
						float remainder = overFactorY - (float)Global.halfScreenH;
						int sign = MathF.Sign(hand.pos.y - camCenter.y);
						camCenter.y += Math.Min(overFactorY, Global.halfScreenH) * (float)sign * 2f;
						camCenter.y += Math.Max(remainder, 0f) * (float)sign;
					}
					return camCenter;
				}
			}
			if (sigmaHeadGroundCamCenterPos.HasValue) {
				return sigmaHeadGroundCamCenterPos.Value;
			}
		}
		if (sniperMissileProj != null)
		{
			return sniperMissileProj.getCenterPos();
		}
		if (rideArmor != null)
		{
			if (ownedByLocalPlayer && rideArmor.rideArmorState is RADropIn)
			{
				return (rideArmor.rideArmorState as RADropIn).spawnPos.addxy(0f, -24f);
			}
			return rideArmor.pos.addxy(camOffsetX, -24f);
		}
		if (isZooming() && !ignoreZoom)
		{
			return player.axlScopeCursorWorldPos;
		}
		return pos.addxy(camOffsetX, -24f);
	}

	public Point? getHeadPos()
	{
		Frame frame = base.currentFrame;
		if (frame == null || !frame.headPos.HasValue)
		{
			return null;
		}
		if (reversedGravity) {
			return pos.addxy(
				currentFrame.headPos.Value.x * xDir,
				-36 - currentFrame.headPos.Value.y
			);
		}
		return pos.addxy(base.currentFrame.headPos.Value.x * (float)xDir, base.currentFrame.headPos.Value.y - 2f);
	}

	public Rect getHeadRect()
	{
		Point headPos = getHeadPos().Value;
		float topY = float.MaxValue;
		float rightX = float.MinValue;
		if (base.standartCollider != null)
		{
			topY = base.standartCollider.shape.getRect().y1 - 1f;
		}
		if (reversedGravity) {
			return new Rect(
				Math.Min(float.MaxValue, headPos.x - headshotRadius),
				headPos.y - headshotRadius,
				Math.Max(rightX, headPos.x + headshotRadius),
				Math.Max(pos.y + 1, headPos.y + headshotRadius)
			);
		}
		return new Rect(Math.Min(float.MaxValue, headPos.x - headshotRadius), Math.Min(topY, headPos.y - headshotRadius), Math.Max(rightX, headPos.x + headshotRadius), headPos.y + headshotRadius);
	}

	public Actor abstractedActor()
	{
		if (rideArmor != null)
		{
			return rideArmor;
		}
		return this;
	}

	public void setFall()
	{
		changeState(new Fall());
	}

	public bool isClimbingLadder()
	{
		return charState is LadderClimb;
	}

	public void addAI()
	{
		ai = new AI(this);
	}

	public void drawCharge()
	{
	}

	public bool isCharging()
	{
		return chargeTime >= 0.75f;
	}

	public Point getShootPos()
	{
		Point? busterOffsetPos = base.currentFrame.getBusterOffset();
		if (!busterOffsetPos.HasValue)
		{
			return getCenterPos();
		}
		Point busterOffset = busterOffsetPos.Value;
		if (player.isX && player.armArmorNum == 3 && sprite.needsX3BusterCorrection())
		{
			if (busterOffset.x > 0f)
			{
				busterOffset.x += 4f;
			}
			else if (busterOffset.x < 0f)
			{
				busterOffset.x -= 4f;
			}
		}
		busterOffset.x *= xDir;
		if (player.weapon is RollingShield && charState is Dash)
		{
			busterOffset.y -= 2f;
		}
		return pos.add(busterOffset);
	}

	public void stopCharge()
	{
		if (chargeEffect != null)
		{
			chargeEffect.reset();
			chargeTime = 0f;
			chargeFlashTime = 0f;
			chargeSound.stop();
			chargeSound.reset();
			chargeEffect.stop();
		}
	}

	public string getSprite(string spriteName)
	{
		if (player.isAxl)
		{
			switch (spriteName)
			{
			case "crystalized":
			case "die":
			case "hurt":
			case "hyper_start":
			case "hyper_start_air":
			case "knocked_down":
			case "roll":
			case "warp_in":
			case "win":
				if (player.axlBulletType == 1)
				{
					spriteName += "_mc";
				}
				if (player.axlBulletType == 2)
				{
					spriteName += "_bk";
				}
				if (player.axlBulletType == 3)
				{
					spriteName += "_mb";
				}
				if (player.axlBulletType == 5)
				{
					spriteName += "_rb";
				}
				if (player.axlBulletType == 6)
				{
					spriteName += "_ag";
				}
				break;
			}
			return "axl_" + spriteName;
		}
		if (player.isVile)
		{
			if (isVileMK5)
			{
				return "vilemk5_" + spriteName;
			}
			if (isVileMK2)
			{
				return "vilemk2_" + spriteName;
			}
			return "vile_" + spriteName;
		}
		if (player.isZero)
		{
			return "zero_" + spriteName;
		}
		if (player.isSigma)
		{
			if (player.loadout.sigmaLoadout.sigmaForm == 0)
			{
				return "sigma_" + spriteName;
			}
			if (player.loadout.sigmaLoadout.sigmaForm == 1)
			{
				return "sigma2_" + spriteName;
			}
			return "sigma3_" + spriteName;
		}
		return "mmx_" + spriteName;
	}

	public void changeSpriteFromName(string spriteName, bool resetFrame)
	{
		changeSprite(getSprite(spriteName), resetFrame);
	}

	public void changeSpriteFromNameIfDifferent(string spriteName, bool resetFrame)
	{
		string realSpriteName = getSprite(spriteName);
		if (sprite?.name != realSpriteName)
		{
			changeSprite(realSpriteName, resetFrame);
		}
	}

	public int getChargeLevel()
	{
		bool clampTo3 = true;
		if (player.isZero)
		{
			clampTo3 = !canUseDoubleBusterCombo();
		}
		if (player.isVile)
		{
			clampTo3 = false;
		}
		if (player.isX && (player.hasArmArmor(2) || player.hasArmArmor(3) || isHyperX))
		{
			clampTo3 = false;
		}
		if (chargeTime < charge1Time)
		{
			return 0;
		}
		if (chargeTime >= charge1Time && chargeTime < charge2Time) {
			return 1;
		}
		if (chargeTime >= charge2Time && chargeTime < charge3Time) {
			return 2;
		}
		if (chargeTime >= charge3Time && chargeTime < charge4Time) {
			return 3;
		}
		if (chargeTime >= charge4Time) {
			if (!clampTo3) {
				return 4;
			}
			return 3;
		}
		return -1;
	}

	public void changeToIdleOrFall()
	{
		if (grounded)
		{
			changeState(new Idle(), forceChange: true);
		}
		else if (charState.wasVileHovering && canVileHover())
		{
			changeState(new VileHover(), forceChange: true);
		}
		else
		{
			changeState(new Fall(), forceChange: true);
		}
	}

	public void changeToCrouchOrFall() {
		if (grounded) {
			changeState(new Crouch(null), forceChange: true);
		} else if (charState.wasVileHovering && canVileHover()) {
			changeState(new VileHover(), forceChange: true);
		} else {
			changeState(new Fall(), forceChange: true);
		}
	}

	public void changeState(CharState newState, bool forceChange = false, bool overrideSafetly = false)
	{
		if ((charState != null && newState != null && charState.GetType() == newState.GetType()) ||
			(changedStateInFrame && !forceChange)
			|| overrideSafetly
		) {
			return;
		}
		if (charState is InRideArmor && newState is Frozen)
		{
			(charState as InRideArmor).freeze((newState as Frozen).freezeTime);
		}
		else if (charState is InRideArmor && newState is Stunned)
		{
			(charState as InRideArmor).stun((newState as Stunned).stunTime);
		}
		else if (charState is InRideArmor && newState is Crystalized)
		{
			(charState as InRideArmor).crystalize((newState as Crystalized).crystalizedTime);
		}
		else if ((charState == null || charState.canExit(this, newState)) && (newState == null || newState.canEnter(this)))
		{
			changedStateInFrame = true;
			newState.character = this;
			if (hasBusterProj() && string.IsNullOrEmpty(newState.shootSprite) && !(newState is Hurt))
			{
				destroyBusterProjs();
			}
			if (shootAnimTime == 0f || !newState.canShoot())
			{
				changeSprite(getSprite(newState.sprite), resetFrame: true);
			}
			else
			{
				changeSprite(getSprite(newState.shootSprite), resetFrame: true);
			}
			CharState oldState = charState;
			oldState?.onExit(newState);
			charState = newState;
			newState.onEnter(oldState);
			if (gaeaShield != null && !shouldDrawArm())
			{
				gaeaShield.destroySelf();
				gaeaShield = null;
			}
			newState.canShoot();
		}
	}

	(float twitch, float grow, int time) omegaAura = new(0.015f, 0, 0);
    private object isThundergodRageActiveBS;

    void updateOmegaAura() {
		omegaAura.twitch -= 0.05f;
		if (omegaAura.twitch < 0.05)
			omegaAura.twitch = 0.15f;

		if (omegaAura.time >= 0 && omegaAura.time < 50)
			omegaAura.grow += 0.0025f;
		else if (omegaAura.time >= 55 && omegaAura.time < 105)	
			omegaAura.grow -= 0.0025f;

		omegaAura.time++;
		if (omegaAura.time > 110) {
			omegaAura.time = 0;
		}
	}

	public float getLabelOffY()
	{
		float offY = 42f;
		if (player.isZero)
		{
			offY = 45f;
		}
		if (player.isVile)
		{
			offY = 50f;
		}
		if (player.isSigma)
		{
			offY = 62f;
		}
		if (sprite.name.Contains("_ra_"))
		{
			offY = 25f;
		}
		if (player.isMainPlayer && player.isTagTeam() && player.currentMaverick != null)
		{
			offY = player.currentMaverick.getLabelOffY();
		}
		if (player.isWolfSigma())
		{
			offY = 25f;
		}
		if (player.isViralSigma())
		{
			offY = 43f;
		}
		if (player.isKaiserSigma())
		{
			offY = 125f;
		}
		if (player.isKaiserViralSigma())
		{
			offY = 60f;
		}
		return offY;
	}

	public override void render(float x, float y)
	{
		// Skip
		if (sprite?.frames == null || sprite.frameIndex >= sprite.frames.Count) {
			return;
		}
		if (player.isZero && isAwakenedZeroBS.getValue() && visible) {
			float xOff = 0f;
			int auraXDir = 1;
			float yOff = 5f;
			string auraSprite = "zero_awakened_aura";
			if (sprite.name.Contains("dash")) {
				auraSprite = "zero_awakened_aura2";
				auraXDir = xDir;
				yOff = 8f;
			}
			List<ShaderWrapper> shaders = new List<ShaderWrapper>();
			if (isAwakenedGenmuZeroBS.getValue() && Global.frameCount % Global.normalizeFrames(6) > Global.normalizeFrames(3) && Global.shaderWrappers.ContainsKey("awakened")) {
				shaders.Add(Global.shaderWrappers["awakened"]);
			}
			Global.sprites[auraSprite].draw(awakenedAuraFrame, pos.x + x + xOff * (float)auraXDir, pos.y + y + yOff, auraXDir, 1, null, 1f, 1f, 1f, zIndex - 1, shaders);
		}
		Point alignOffset = sprite.getAlignOffset(frameIndex, xDir, yDir);
		float rx = pos.x + ((float)xDir * currentFrame.offset.x) + alignOffset.x;
		float ry = pos.y + ((float)yDir * currentFrame.offset.y) + alignOffset.y;
		Rect rect = new Rect(rx, ry, rx + currentFrame.rect.w(), ry + currentFrame.rect.h());
		Rect camRect = new Rect(
			Global.level.camX - 50f,
			Global.level.camY - 50f,
			Global.level.camX + (float)Global.viewScreenW + 50f,
			Global.level.camY + (float)Global.viewScreenH + 50f
		);
		if (!rect.overlaps(camRect)) {
			if (player.isAxl) {
				renderAxl();
			}
			return;
		}

		// For drawing the growing aura that LastStand and Eigengrau Zero uses.
		if (visible && (
			(player.isZero && isNightshadeZero())
			|| (player.isVile && isLastStand && !(charState is ResistDeathVile))
		)) {
			// Position to draw the sprite to.
			float auraSize = 1 + omegaAura.twitch + omegaAura.grow;
			float drawX = pos.x + x + (float)xDir * currentFrame.offset.x * auraSize;
			float drawY = pos.y + y + (float)yDir * currentFrame.offset.y * auraSize + 1;

			float auraAlpha = 0.75f;
			if (player.isVile) {
				auraAlpha = 0.4f;
			}

			if (yDir == -1 && player.isZero) {
				drawY -= reversedGravityOffset+2;
			}

			// Draw aura.
			Global.sprites[sprite.name].draw(
				sprite.frameIndex, 
				drawX, drawY,
				xDir, yDir,
				null, auraAlpha,
				auraSize,
				auraSize,
				zIndex -1,
				player.isVile ? player.lastStandShader : player.omegaAuraShader
			);
			updateOmegaAura();
		}

		if (visible && player.isVile && isLastStand) {
			float auraSize = 1 + ((omegaAura.twitch - 0.05f) * 0.77f) + (omegaAura.grow * 0.025f);
			float drawX = pos.x + x + (float)xDir * currentFrame.offset.x * auraSize;
			float drawY = pos.y + y + (float)yDir * currentFrame.offset.y * auraSize + 1;

			Global.sprites[sprite.name].draw(
				sprite.frameIndex, 
				drawX, drawY,
				xDir, 1,
				null, 0.7f,
				auraSize,
				auraSize,
				zIndex + 1
			);
			updateOmegaAura();
		}

		if (visible && player.isAxl && player.darknessTrigger) {
			float auraSize = 1 + ((omegaAura.twitch - 0.05f) * 0.5f) + (omegaAura.grow * 0.25f);
			float drawX = pos.x + x + (float)xDir * currentFrame.offset.x * auraSize;
			float drawY = pos.y + y + (float)yDir * currentFrame.offset.y * auraSize + 1;

			float auraSize2 = 1 + omegaAura.twitch + omegaAura.grow;
			float drawX2 = pos.x + x + (float)xDir * currentFrame.offset.x * auraSize2;
			float drawY2 = pos.y + y + (float)yDir * currentFrame.offset.y * auraSize2 + 1;

			var shaders = new List<ShaderWrapper> { Global.shaderWrappers["darknessmode"] };

			Global.sprites[sprite.name].draw(
				sprite.frameIndex, 
				drawX, drawY,
				xDir, 1,
				null, 1,
				auraSize,
				auraSize,
				zIndex + 1,
				shaders
			);

			Global.sprites[sprite.name].draw(
				sprite.frameIndex, 
				drawX, drawY,
				xDir, 1,
				null, 1,
				auraSize2,
				auraSize2,
				zIndex - 1,
				shaders
			);
			if (shouldDrawArm()) {
				drawArm(netArmAngle, shaders, true);
			}

			updateOmegaAura();
		}

		if (stealthAxlTime > 0 && stealthRevealTime > 0) {
			float transparecy = Global.level.time % 4f / 2;
			if (transparecy > 1) {
				transparecy = 2 - transparecy;
			}
			Global.sprites["hud_stealth_frame"].draw(
				0, 
				pos.x, pos.y-20,
				1, 1,
				null, 0.15f + 0.6f * transparecy,
				1, 1,
				zIndex + 1,
				useFrameOffsets: true
			);
		}

		currentLabelY = 0f - getLabelOffY();

		if (player.isVile && (
			specialState == (int)SpecialStateIds.VileDodge ||
			isSpeedDevilActiveBS.getValue() ||
			isLastStand
		) &&
			Global.shaderWrappers.ContainsKey("speedDevilTrail")
		) {
			//addRenderEffect(RenderEffectType.SpeedDevilTrail);
			if (afterImageRenderer == null) {
				afterImageRenderer = new(
					(int)AfterImageRenderer.IDs.SpeedDevil,
					1, 4, Global.shaderWrappers["stealthmode_red"]
				);
			}
			if (afterImageRenderer.id != (int)AfterImageRenderer.IDs.SpeedDevil) {
				afterImageRenderer.updateParams(
					(int)AfterImageRenderer.IDs.SpeedDevil,
					1, 4, Global.shaderWrappers["stealthmode_red"]
				);
			}
			afterImageRenderer.drawAfterImage(this, x, y);
		}
		else if (player.isVile && shiningSparkStacks >= 0.25) {
			if (afterImageRenderer == null) {
				afterImageRenderer = new(
					(int)AfterImageRenderer.IDs.ShiningSpark,
					4, 1, null
				);
				afterImageRenderer.alpha = 0.4f;
			}
			if (afterImageRenderer.id != (int)AfterImageRenderer.IDs.ShiningSpark) {
				afterImageRenderer.updateParams(
					(int)AfterImageRenderer.IDs.ShiningSpark,
					4, 1, null
				);
				afterImageRenderer.alpha = 0.4f;
			}
			if (Global.level.mainPlayer.character == this) {
				afterImageRenderer.maxImages = 1 + MathF.Floor(shiningSparkStacks - 0.25f);
			}
			if (afterImageRenderer.maxImages > 3) {
				afterImageRenderer.maxImages = 3;
			}
			afterImageRenderer.drawAfterImage(this, x, y);
			if (shiningSparkStacks >= 6) {
				addRenderEffect(RenderEffectType.Flash, 0.05f, 0.1f);
			}
		}
		else if (isTwinPhantasm()) {
			/*
			if (afterImageRenderer == null) {
				afterImageRenderer = new(20, 2, player.twinPhantasmShader );
			}
			afterImageRenderer.drawAfterImage(this, x, y);
			*/
		}
		else if ((
				blackZeroTime > 0f || 
				isInXtremeDash || 
				isNightmareZeroBS.getValue() ||
				specialState == (int)SpecialStateIds.FullPowerNova
			) &&
				Global.shaderWrappers.ContainsKey("trail")
		) {
			if (afterImageRenderer == null) {
				afterImageRenderer = new(
					(int)AfterImageRenderer.IDs.BlackZero,
					3, 5, Global.shaderWrappers["trail"]
				);
			}
			if (afterImageRenderer.id != (int)AfterImageRenderer.IDs.BlackZero) {
				afterImageRenderer.updateParams(
					(int)AfterImageRenderer.IDs.BlackZero,
					3, 5, Global.shaderWrappers["trail"]
				);
			}
			afterImageRenderer.drawAfterImage(this, x, y);
			//addRenderEffect(RenderEffectType.Trail);
		}
		else if (afterImageRenderer != null) {
			if (afterImageRenderer.afterImageList.Count > 0) {
				afterImageRenderer.removeAfterImage(this, x, y);
			} else {
				afterImageRenderer = null;
			}
		}

		if (player.isX && isHyperChargeActiveBS.getValue() && visible)
		{
			addRenderEffect(RenderEffectType.StockedChargeLv2, 0.05f, 0.1f);
			hyperChargeAnimTime += Global.spf;
			if (hyperChargeAnimTime >= 0.25f)
			{
				hyperChargeAnimTime = 0f;
			}
			float sx3 = pos.x + x;
			float sy3 = pos.y + y - 18f;
			Sprite sprite1 = Global.sprites["hypercharge_part_1"];
			float distFromCenter = 12f;
			float posOffset = hyperChargeAnimTime * 50f;
			int hyperChargeAnimFrame = MathF.Floor(hyperChargeAnimTime / 0.25f * (float)sprite1.frames.Count);
			sprite1.draw(hyperChargeAnimFrame, sx3 + distFromCenter + posOffset, sy3, 1, 1, null, 1f, 1f, 1f, zIndex + 1);
			sprite1.draw(hyperChargeAnimFrame, sx3 - distFromCenter - posOffset, sy3, 1, 1, null, 1f, 1f, 1f, zIndex + 1);
			sprite1.draw(hyperChargeAnimFrame, sx3, sy3 + distFromCenter + posOffset, 1, 1, null, 1f, 1f, 1f, zIndex + 1);
			sprite1.draw(hyperChargeAnimFrame, sx3, sy3 - distFromCenter - posOffset, 1, 1, null, 1f, 1f, 1f, zIndex + 1);
			hyperChargeAnimTime2 += Global.spf;
			if (hyperChargeAnimTime2 >= 0.25f)
			{
				hyperChargeAnimTime2 = 0f;
			}
			Sprite sprite2 = Global.sprites["hypercharge_part_2"];
			float distFromCenter2 = 12f;
			float posOffset2 = hyperChargeAnimTime2 * 50f;
			int hyperChargeAnimFrame2 = MathF.Floor(hyperChargeAnimTime2 / 0.25f * (float)sprite2.frames.Count);
			float xOff2 = Helpers.cosd(45f) * (distFromCenter2 + posOffset2);
			float yOff3 = Helpers.sind(45f) * (distFromCenter2 + posOffset2);
			sprite2.draw(hyperChargeAnimFrame2, sx3 - xOff2, sy3 + yOff3, 1, 1, null, 1f, 1f, 1f, zIndex + 1);
			sprite2.draw(hyperChargeAnimFrame2, sx3 + xOff2, sy3 - yOff3, 1, 1, null, 1f, 1f, 1f, zIndex + 1);
			sprite2.draw(hyperChargeAnimFrame2, sx3 + xOff2, sy3 - yOff3, 1, 1, null, 1f, 1f, 1f, zIndex + 1);
			sprite2.draw(hyperChargeAnimFrame2, sx3 - xOff2, sy3 - yOff3, 1, 1, null, 1f, 1f, 1f, zIndex + 1);
		}
		if (player.isVile)
		{
			Frame frame = base.currentFrame;
			if (frame != null && frame.POIs?.Count > 0)
			{
				getCannonSprite(out var poiPos, out var zIndexDir)?.draw(cannonAimNum, poiPos.x, poiPos.y, getShootXDirSynced(), 1, getRenderEffectSet(), alpha, 1f, 1f, zIndex + zIndexDir, getShaders(), 0f, this);
			}

			if (isFrozenCastleActiveBS.getValue() &&
				frozenCastleDrawStacks > 0 &&
				!sprite.name.Contains("_ra_")
			) {
				Point shieldPos = pos;
				if (sprite.name.Contains("_ra_")) {
					shieldPos = shieldPos.addxy(-2 * xDir, 24);
				}
				var shieldSpr = Global.sprites["vmod_frozencastle"];
				shieldSpr.draw(
					0,
					shieldPos.x + shieldSpr.frames[0].offset.x,
					shieldPos.y + shieldSpr.frames[0].offset.y,
					1 , 1,
					null, 0.15f * frozenCastleDrawStacks,
					1, 1,
					zIndex + 1
				);
			}
		}
		if (player.isSigma && visible)
		{
			string kaiserBodySprite = "";
			if (sprite.name.EndsWith("kaiser_idle"))
			{
				kaiserBodySprite = sprite.name + "_body";
			}
			if (sprite.name.EndsWith("kaiser_hover"))
			{
				kaiserBodySprite = sprite.name + "_body";
			}
			if (sprite.name.EndsWith("kaiser_fall"))
			{
				kaiserBodySprite = sprite.name + "_body";
			}
			if (sprite.name.EndsWith("kaiser_shoot"))
			{
				kaiserBodySprite = sprite.name + "_body";
			}
			if (sprite.name.EndsWith("kaiser_shoot2"))
			{
				kaiserBodySprite = sprite.name + "_body";
			}
			if (sprite.name.EndsWith("kaiser_taunt"))
			{
				kaiserBodySprite = sprite.name + "_body";
			}
			if (kaiserBodySprite != "")
			{
				Global.sprites[kaiserBodySprite].draw(0, pos.x + x, pos.y + y, xDir, 1, null, 1f, 1f, 1f, zIndex - 10);
			}
		}
		if (rideArmor == null && rideChaser == null && mk5RideArmorPlatform == null)
		{
			base.render(x, y);
		}
		else if (mk5RideArmorPlatform != null)
		{
			Point rideArmorPos2 = mk5RideArmorPlatform.pos;
			Point charPos2 = getMK5RideArmorPos();
			base.render(rideArmorPos2.x + charPos2.x - pos.x, rideArmorPos2.y + charPos2.y - pos.y);
		}
		else if (rideArmor != null)
		{
			Point rideArmorPos = rideArmor.pos;
			Point charPos = getCharRideArmorPos();
			base.render(rideArmorPos.x + charPos.x - pos.x, rideArmorPos.y + charPos.y - pos.y);
		}
		else if (rideChaser != null)
		{
			Point rideChaserPos = rideChaser.pos;
			base.render(rideChaserPos.x - pos.x, rideChaserPos.y - pos.y);
		}
		if (charState != null)
		{
			charState.render(x, y);
			if (!ownedByLocalPlayer && isInXtremeDash) {
				XtremeDash.renderOverlay(this);
			}
		}
		if (chargeEffect != null)
		{
			chargeEffect.render(getParasitePos().add(new Point(x, y)));
		}
		if (player.isX && sprite.name.Contains("frozen"))
		{
			Global.sprites["frozen_block"].draw(0, pos.x + x - (float)(xDir * 2), pos.y + y + 1f, xDir, 1, null, 1f, 1f, 1f, zIndex + 1);
		}
		if (isCrystalized)
		{
			float yOff2 = 0f;
			if (sprite.name.Contains("ra_idle"))
			{
				yOff2 = 12f;
			}
			if (player.isSigma)
			{
				yOff2 = -7f;
			}
			Global.sprites["crystalhunter_crystal"].draw(0, pos.x + x, pos.y + y + yOff2, xDir, 1, null, 1f, 1f, 1f, zIndex + 1);
		}
		if (isShootingRaySplasher)
		{
			Point shootPos = getShootPos();
			int muzzleFrameCount = Global.sprites["raysplasher_muzzle"].frames.Count;
			Global.sprites["raysplasher_muzzle"].draw(Global.frameCount % muzzleFrameCount, shootPos.x + x + (float)(3 * xDir), shootPos.y + y, 1, 1, null, 1f, 1f, 1f, zIndex);
		}
		Global.level.nonSpecPlayers();
		bool drawCursorChar = player.isMainPlayer && (Global.level.is1v1() || Global.level.server.fixedCamera) && !isHyperSigmaBS.getValue();
		if (Global.level.mainPlayer.isSpectator && player == Global.level.specPlayer)
		{
			drawCursorChar = true;
		}
		if (Global.overrideDrawCursorChar)
		{
			drawCursorChar = true;
		}
		if (!isWarpIn() && drawCursorChar && player.currentMaverick == null)
		{
			Global.sprites["cursorchar"].draw(0, pos.x + x, pos.y + y + currentLabelY, 1, 1, null, 1f, 1f, 1f, zIndex + 1);
			deductLabelY(5f);
		}
		bool shouldDrawName = false;
		bool shouldDrawHealthBar = false;
		string overrideName = null;
		Color? overrideColor = null;
		Color? overrideTextColor = null;
		if (!hideHealthAndName())
		{
			if (Global.level.mainPlayer.isSpectator)
			{
				shouldDrawName = true;
				shouldDrawHealthBar = true;
			}
			else if (Global.level.is1v1())
			{
				if (!player.isMainPlayer && player.alliance == Global.level.mainPlayer.alliance)
				{
					shouldDrawName = true;
				}
			}
			/*else if (player.isMainPlayer && player.isSigma && player.isPuppeteer() && player.currentMaverick != null)
			{
				shouldDrawHealthBar = true;
			}*/
			else if (player.isMainPlayer &&
				player.isDisguisedAxl &&
				Global.level.gameMode.isTeamMode &&
				player.useDisguiseId
			) {
				overrideName = player.disguise.targetName;
				overrideColor = ((player.alliance == 0) ? Helpers.DarkRed : Helpers.DarkBlue);
				shouldDrawName = true;
			}
			else if (!player.isMainPlayer &&
				player.isDisguisedAxl &&
				Global.level.gameMode.isTeamMode &&
				player.alliance != Global.level.mainPlayer.alliance &&
				player.useDisguiseId
			) {
				overrideName = player.disguise.targetName;
				overrideColor = ((player.alliance == 0) ? Helpers.DarkRed : Helpers.DarkBlue);
				shouldDrawName = true;
				shouldDrawHealthBar = true;
			}
			else if (!player.isMainPlayer &&
				Global.level.mainPlayer.isDisguisedAxl &&
				Global.level.gameMode.isTeamMode &&
				player.alliance != Global.level.mainPlayer.alliance &&
				player.useDisguiseId &&
				!isStealthy(Global.level.mainPlayer.alliance)
			) {
				shouldDrawName = true;
				shouldDrawHealthBar = true;
			}
			else if (!player.isMainPlayer && player.alliance == Global.level.mainPlayer.alliance && Global.level.gameMode.isTeamMode)
			{
				shouldDrawName = true;
				shouldDrawHealthBar = true;
			}
			else if (!player.isMainPlayer && Global.level.mainPlayer.isX
				&& (Global.level.mainPlayer.hasHelmetArmor(2)
				|| Global.level.mainPlayer.hasHelmetArmor((int)ArmorId.Xtreme)
				) && player.scanned && !isStealthy(Global.level.mainPlayer.alliance)
			) {
				overrideTextColor = Color.Red;
				overrideColor = Helpers.DarkBlue;
				shouldDrawName = true;
				shouldDrawHealthBar = true;
			}
			else if (!player.isMainPlayer && Global.level.mainPlayer.isAxl
				&& (Global.level.mainPlayer.character?.axlCursorTarget == this 
					|| Global.level.mainPlayer.character?.axlCursorTargetDirectional == this 
				)
				&& !isStealthy(Global.level.mainPlayer.alliance))
			{
				shouldDrawHealthBar = true;
			}
		}
		if (shouldDrawHealthBar || Global.overrideDrawHealth)
		{
			drawHealthBar();
		}
		if (shouldDrawName || Global.overrideDrawName)
		{
			drawName(overrideName, overrideColor, overrideTextColor);
		}
		if (!hideNoShaderIcon())
		{
			float dummy = 0f;
			getHealthNameOffsets(out var _, ref dummy);
			if (player.isX && !Global.shaderWrappers.ContainsKey("palette") && player != Global.level.mainPlayer && !isWarpIn() && !(charState is Die) && player.weapon.index != 0)
			{
				int overrideIndex = player.weapon.index;
				if (player.weapon is NovaStrikeSeraph || player.weapon is ForceNovaStrike)
				{
					overrideIndex = 95;
				}
				Global.sprites["hud_weapon_icon"].draw(overrideIndex, pos.x, pos.y - 8f + currentLabelY, 1, 1, null, 1f, 1f, 1f, 1000000L);
				deductLabelY(18f);
			}
			else if (player.isZero && isBlackZero() && !Global.shaderWrappers.ContainsKey("hyperzero"))
			{
				Global.sprites["hud_killfeed_weapon"].draw(125, pos.x, pos.y - 6f + currentLabelY, 1, 1, null, 1f, 1f, 1f, 1000000L);
				deductLabelY(9f);
			}
			else if (player.isZero && isNightmareZeroBS.getValue() && player.nightmareZeroShader == null)
			{
				Global.sprites["hud_killfeed_weapon"].draw(174, pos.x, pos.y - 6f + currentLabelY, 1, 1, null, 1f, 1f, 1f, 1000000L);
				deductLabelY(9f);
			}
			else if (player.isAxl && isWhiteAxl() && !Global.shaderWrappers.ContainsKey("hyperaxl"))
			{
				Global.sprites["hud_killfeed_weapon"].draw(123, pos.x, pos.y - 4f + currentLabelY, 1, 1, null, 1f, 1f, 1f, 1000000L);
				deductLabelY(9f);
			}
		}
		bool drewSubtankHealing = drawSubtankHealing();
		if (player.isMainPlayer && !player.isDead)
		{
			bool num = drawStatusProgress();
			if (!num && !drewSubtankHealing && player.isAxl)
			{
				if (Options.main.aimKeyToggle)
				{
					if (player.input.isAimingBackwards(player))
					{
						Global.sprites["hud_axl_aim"].draw(
							0, pos.x, pos.y + currentLabelY,
							xDir * (player.axlWeapon.isTwoHanded(false) ? 1 : -1), 1,
							null, 1f, 1f, 1f, 1000000L
						);
						deductLabelY(15f);
					}
					else if (player.input.isPositionLocked(player))
					{
						Global.sprites["hud_axl_aim"].draw(1, pos.x, pos.y + currentLabelY, 1, 1, null, 1f, 1f, 1f, 1000000L);
						deductLabelY(15f);
					}
				}
				else if (Options.main.showRollCooldown && dodgeRollCooldown > 0f)
				{
					drawSpinner(Helpers.progress(dodgeRollCooldown, 2f));
				}
			}
			if (!num && !drewSubtankHealing && player.isZero && Options.main.showGigaAttackCooldown && player.zeroGigaAttackWeapon.shootTime > 0f)
			{
				drawSpinner(Helpers.progress(player.zeroGigaAttackWeapon.shootTime, player.zeroGigaAttackWeapon.rateOfFire));
			}
			/*
			if (!num && !drewSubtankHealing && player.isSigma && tagTeamSwapProgress > 0f)
			{
				float healthBarInnerWidth4 = 30f;
				float progress4 = 1f - tagTeamSwapProgress / 1f;
				float width4 = progress4 * healthBarInnerWidth4;
				getHealthNameOffsets(out var _, ref progress4);
				Point topLeft4 = new Point(pos.x - 16f, pos.y - 5f + currentLabelY);
				Point botRight4 = new Point(pos.x + 16f, pos.y + currentLabelY);
				DrawWrappers.DrawRect(topLeft4.x, topLeft4.y, botRight4.x, botRight4.y, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
				DrawWrappers.DrawRect(topLeft4.x + 1f, topLeft4.y + 1f, topLeft4.x + 1f + width4, botRight4.y - 1f, filled: true, Color.Yellow, 0f, 999999L);
				DrawWrappers.DrawText("Swapping...", pos.x, pos.y - 15f + currentLabelY, Alignment.Center, outline: true, 0.75f, Color.White, Helpers.getAllianceColor(), Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
				deductLabelY(15f);
			}
			*/
			if (!num && !drewSubtankHealing && player.isViralSigma() && charState is ViralSigmaPossessStart)
			{
				float healthBarInnerWidth3 = 30f;
				float progress3 = possessEnemyTime / maxPossessEnemyTime;
				float width3 = progress3 * healthBarInnerWidth3;
				getHealthNameOffsets(out var _, ref progress3);
				Point topLeft3 = new Point(pos.x - 16f, pos.y - 5f + currentLabelY);
				Point botRight3 = new Point(pos.x + 16f, pos.y + currentLabelY);
				DrawWrappers.DrawRect(topLeft3.x, topLeft3.y, botRight3.x, botRight3.y, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
				DrawWrappers.DrawRect(topLeft3.x + 1f, topLeft3.y + 1f, topLeft3.x + 1f + width3, botRight3.y - 1f, filled: true, Color.Yellow, 0f, 999999L);
				DrawWrappers.DrawText("Possessing...", pos.x, pos.y - 15f + currentLabelY, Alignment.Center, outline: true, 0.75f, Color.White, Helpers.getAllianceColor(), Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
				deductLabelY(15f);
			}
			if (!num && !drewSubtankHealing && dropFlagProgress > 0f)
			{
				float healthBarInnerWidth2 = 30f;
				float progress2 = dropFlagProgress;
				float width2 = progress2 * healthBarInnerWidth2;
				getHealthNameOffsets(out var _, ref progress2);
				Point topLeft2 = new Point(pos.x - 16f, pos.y - 5f + currentLabelY);
				Point botRight2 = new Point(pos.x + 16f, pos.y + currentLabelY);
				DrawWrappers.DrawRect(topLeft2.x, topLeft2.y, botRight2.x, botRight2.y, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
				DrawWrappers.DrawRect(topLeft2.x + 1f, topLeft2.y + 1f, topLeft2.x + 1f + width2, botRight2.y - 1f, filled: true, Color.Yellow, 0f, 999999L);
				DrawWrappers.DrawText("Dropping...", pos.x + 5f, pos.y - 15f + currentLabelY, Alignment.Center, outline: true, 0.75f, Color.White, Helpers.getAllianceColor(), Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
				deductLabelY(15f);
			}
			if (!num && !drewSubtankHealing && hyperProgress > 0f)
			{
				float healthBarInnerWidth = 30f;
				float progress = hyperProgress;
				float width = progress * healthBarInnerWidth;
				getHealthNameOffsets(out var _, ref progress);
				Point topLeft = new Point(pos.x - 16f, pos.y - 5f + currentLabelY - 2.5f);
				Point botRight = new Point(pos.x + 16f, pos.y + currentLabelY - 2.5f);
				DrawWrappers.DrawRect(topLeft.x, topLeft.y, botRight.x, botRight.y, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
				DrawWrappers.DrawRect(topLeft.x + 1f, topLeft.y + 1f, topLeft.x + 1f + width, botRight.y - 1f, filled: true, Color.Yellow, 0f, 999999L);
				Global.sprites["hud_killfeed_weapon"].draw(125, pos.x, pos.y - 6f + currentLabelY, 1, 1, null, 1f, 1f, 1f, 1000000L);
				deductLabelY(15f);
			}
		}
		if (player.isAxl)
		{
			renderAxl();
		}
		else if (player.isDisguisedAxl)
		{
			drawAxlCursor();
		}
		if (player.isKaiserSigma() && !player.isKaiserViralSigma())
		{
			renderDamageText(100f);
		}
		else
		{
			renderDamageText(35f);
		}
		if (player.isMainPlayer && isVileMK5 && vileHoverTime > 0f && !(charState is HexaInvoluteState))
		{
			float healthPct2 = Helpers.clamp01((vileMaxHoverTime - vileHoverTime) / vileMaxHoverTime);
			float sy2 = -27f;
			float sx2 = 20f;
			if (charState is InRideArmor) {
				sy2 += 15;
			}
			if (xDir == -1)
			{
				sx2 = 70f;
			}
			drawFuelMeter(healthPct2, sx2, sy2);
		}
		if (player.isMainPlayer && player.isKaiserNonViralSigma() && kaiserHoverTime > 0f)
		{
			float healthPct = Helpers.clamp01((kaiserMaxHoverTime - kaiserHoverTime) / kaiserMaxHoverTime);
			float sy = -70f;
			float sx = 0f;
			if (xDir == -1)
			{
				sx = 90f - sx;
			}
			drawFuelMeter(healthPct, sx, sy);
		}
		if (Global.showAIDebug)
		{
			float textPosX = pos.x;
			float textPosY = pos.y - 50f;
			float fontSize = 0.75f;
			Color outlineColor = ((player.alliance == 0) ? Helpers.DarkBlue : Helpers.DarkRed);
			DrawWrappers.DrawText(player.name, textPosX, textPosY, Alignment.Center, outline: true, fontSize, Color.White, outlineColor, Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
			if (ai != null)
			{
				Character charTarget = ai.target as Character;
				DrawWrappers.DrawText("dest:" + ai.aiState.getDestNodeName(), textPosX, textPosY -= 10f, Alignment.Center, outline: true, fontSize, Color.White, outlineColor, Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
				DrawWrappers.DrawText("next:" + ai.aiState.getNextNodeName(), textPosX, textPosY -= 10f, Alignment.Center, outline: true, fontSize, Color.White, outlineColor, Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
				DrawWrappers.DrawText("prev:" + ai.aiState.getPrevNodeName(), textPosX, textPosY -= 10f, Alignment.Center, outline: true, fontSize, Color.White, outlineColor, Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
				if (charTarget != null)
				{
					DrawWrappers.DrawText("target:" + charTarget?.name, textPosX, textPosY -= 10f, Alignment.Center, outline: true, fontSize, Color.White, outlineColor, Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
				}
				if (ai.aiState is FindPlayer fp)
				{
					DrawWrappers.DrawText("stuck:" + fp.stuckTime, textPosX, textPosY -= 10f, Alignment.Center, outline: true, fontSize, Color.White, outlineColor, Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
				}
			}
		}
		if (Global.showHitboxes && getHeadPos().HasValue)
		{
			Rect headRect = getHeadRect();
			DrawWrappers.DrawRect(headRect.x1, headRect.y1, headRect.x2, headRect.y2, filled: true, new Color(byte.MaxValue, 0, 0, 128), 1f, 1000000L);
		}
	}

	public void drawSpinner(float progress)
	{
		float cx = pos.x;
		float cy = pos.y - 50f;
		float ang = -90f;
		float radius = 4f;
		float thickness = 1.5f;
		int count = (Options.main.lowQualityParticles() ? 8 : 40);
		for (int j = 0; j < count; j++)
		{
			float angCopy2 = ang;
			DrawWrappers.deferredTextDraws.Add(delegate
			{
				DrawWrappers.DrawCircle((0f - Global.level.camX + cx + Helpers.cosd(angCopy2) * radius) / (float)Global.viewSize, (0f - Global.level.camY + cy + Helpers.sind(angCopy2) * radius) / (float)Global.viewSize, thickness / (float)Global.viewSize, filled: true, Color.Black, 1f, 1000000L, isWorldPos: false);
			});
			ang += 360f / (float)count;
		}
		for (int i = 0; (float)i < (float)count * progress; i++)
		{
			float angCopy = ang;
			DrawWrappers.deferredTextDraws.Add(delegate
			{
				DrawWrappers.DrawCircle((0f - Global.level.camX + cx + Helpers.cosd(angCopy) * radius) / (float)Global.viewSize, (0f - Global.level.camY + cy + Helpers.sind(angCopy) * radius) / (float)Global.viewSize, (thickness - 0.5f) / (float)Global.viewSize, filled: true, Color.Yellow, 1f, 1000000L, isWorldPos: false);
			});
			ang += 360f / (float)count;
		}
	}

	public bool drawSubtankHealing()
	{
		if (ownedByLocalPlayer)
		{
			if (usedSubtank != null)
			{
				drawSubtankHealingInner(usedSubtank.health);
				return true;
			}
		}
		else if (netSubtankHealAmount > 0f)
		{
			drawSubtankHealingInner(netSubtankHealAmount);
			netSubtankHealAmount -= Global.spf * 20f;
			if (netSubtankHealAmount <= 0f)
			{
				netSubtankHealAmount = 0f;
			}
			return true;
		}
		return false;
	}

	public void drawSubtankHealingInner(float health)
	{
		Point topLeft = new Point(pos.x - 8f, pos.y - 15f + currentLabelY);
		Point topLeftBar = new Point(pos.x - 2f, topLeft.y + 1f);
		Point botRightBar = new Point(pos.x + 2f, topLeft.y + 15f);
		Global.sprites["menu_subtank"].draw(1, topLeft.x, topLeft.y, 1, 1, null, 1f, 1f, 1f, 1000000L);
		Global.sprites["menu_subtank_bar"].draw(0, topLeftBar.x, topLeftBar.y, 1, 1, null, 1f, 1f, 1f, 1000000L);
		float yPos = 14f * (health / 16f);
		DrawWrappers.DrawRect(topLeftBar.x, topLeftBar.y, botRightBar.x, botRightBar.y - yPos, filled: true, Color.Black, 1f, 1000000L);
		deductLabelY(17f);
	}

	public bool drawStatusProgress()
	{
		if (!Options.main.showMashProgress) {
			player.lastMashAmount = 0f;
			return false;
		}
		int statusIndex = 0;
		float statusProgress = 0f;
		float totalMashTime = 1f;
		if (charState is Frozen frozen)
		{
			statusIndex = 0;
			totalMashTime = frozen.startFreezeTime;
			statusProgress = frozen.freezeTime / totalMashTime;
		}
		else if (charState is Crystalized crystalized)
		{
			statusIndex = 1;
			totalMashTime = crystalized.maxTime;
			statusProgress = crystalized.crystalizedTime / totalMashTime;
		}
		else if (charState is Stunned stunned)
		{
			statusIndex = 2;
			totalMashTime = stunned.maxStunTime;
			statusProgress = stunned.stunTime / totalMashTime;
		}
		else if (charState is VileMK2Grabbed grabbed)
		{
			statusIndex = 3;
			totalMashTime = VileMK2Grabbed.maxGrabTime;
			statusProgress = grabbed.grabTime / totalMashTime;
		}
		else if (parasiteTime > 0f)
		{
			statusIndex = 4;
			totalMashTime = 1.5f;
			statusProgress = 1f - parasiteMashTime / 1.5f;
		}
		else if (charState is UPGrabbed upGrabbed)
		{
			statusIndex = 5;
			totalMashTime = UPGrabbed.maxGrabTime;
			statusProgress = upGrabbed.grabTime / totalMashTime;
		}
		else if (charState is WhirlpoolGrabbed drained)
		{
			statusIndex = 6;
			totalMashTime = WhirlpoolGrabbed.maxGrabTime;
			statusProgress = drained.grabTime / totalMashTime;
		}
		else if (player.isPossessed())
		{
			statusIndex = 7;
			totalMashTime = 6f;
			statusProgress = player.possessedTime / totalMashTime;
		}
		else if (charState is WheelGGrabbed wheelgGrabbed)
		{
			statusIndex = 8;
			totalMashTime = WheelGGrabbed.maxGrabTime;
			statusProgress = wheelgGrabbed.grabTime / totalMashTime;
		}
		else if (charState is FStagGrabbed fstagGrabbed)
		{
			statusIndex = 9;
			totalMashTime = FStagGrabbed.maxGrabTime;
			statusProgress = fstagGrabbed.grabTime / totalMashTime;
		}
		else if (charState is MagnaCDrainGrabbed magnacGrabbed)
		{
			statusIndex = 10;
			totalMashTime = MagnaCDrainGrabbed.maxGrabTime;
			statusProgress = magnacGrabbed.grabTime / totalMashTime;
		}
		else if (charState is CrushCGrabbed crushcGrabbed)
		{
			statusIndex = 11;
			totalMashTime = CrushCGrabbed.maxGrabTime;
			statusProgress = crushcGrabbed.grabTime / totalMashTime;
		}
		else if (charState is BBuffaloDragged bbuffaloDragged)
		{
			statusIndex = 12;
			totalMashTime = BBuffaloDragged.maxGrabTime;
			statusProgress = bbuffaloDragged.grabTime / totalMashTime;
		}
		else if (charState is DarkHoldState darkHoldState) {
			statusIndex = 13;
			totalMashTime = DarkHoldState.totalStunTime;
			statusProgress = darkHoldState.stunTime / totalMashTime;
		} else {
			player.lastMashAmount = 0f;
			return false;
		}
		float healthBarInnerWidth = 30f;
		float width = healthBarInnerWidth * statusProgress;
		float mashWidth = healthBarInnerWidth * (player.lastMashAmount / totalMashTime);

		width = Helpers.clampMax(MathF.Round(width), healthBarInnerWidth);
		mashWidth = Helpers.clampMax(MathF.Round(mashWidth), healthBarInnerWidth);

		getHealthNameOffsets(out var _, ref statusProgress);
		Point topLeft = new Point(pos.x - 16f, pos.y - 5f + currentLabelY);
		Point botRight = new Point(pos.x + 16f, pos.y + currentLabelY);
		Global.sprites["hud_status_icon"].draw(statusIndex, pos.x, topLeft.y - 7f, 1, 1, null, 1f, 1f, 1f, 1000000L);

		DrawWrappers.DrawRect(
			topLeft.x, topLeft.y, botRight.x, botRight.y,
			filled: true, Color.Black, 1, 999999L,
			isWorldPos: true, Color.White
		);
		DrawWrappers.DrawRect(
			topLeft.x + 1f, topLeft.y + 1f,
			topLeft.x + 1f + mashWidth + width, botRight.y - 1f,
			filled: true, Color.Red, 0f, 999999L
		);
		DrawWrappers.DrawRect(
			topLeft.x + 1f, topLeft.y + 1f,
			topLeft.x + 1f + width, botRight.y - 1f,
			filled: true, Color.Yellow, 0f, 999999L
		);
		deductLabelY(20f);
		return true;
	}

	public bool hideHealthAndName()
	{
		if (isWarpIn())
		{
			return true;
		}
		if (sprite.name.EndsWith("warp_beam"))
		{
			return true;
		}
		if (!player.readyTextOver)
		{
			return true;
		}
		if (isDeathOrReviveSprite())
		{
			return true;
		}
		if (Global.level.is1v1() && !Global.level.gameMode.isTeamMode && !Global.level.mainPlayer.isSpectator)
		{
			return true;
		}
		if (Global.showAIDebug)
		{
			return true;
		}
		return false;
	}

	public bool hideNoShaderIcon()
	{
		if (isWarpIn())
		{
			return true;
		}
		if (!player.readyTextOver)
		{
			return true;
		}
		if (isDeathOrReviveSprite())
		{
			return true;
		}
		if (Global.showAIDebug)
		{
			return true;
		}
		if (isInvisibleBS.getValue())
		{
			return true;
		}
		return false;
	}

	public void getHealthNameOffsets(out bool shieldDrawn, ref float healthPct)
	{
		shieldDrawn = false;
		if (player.character != null && player.character.rideArmor != null)
		{
			shieldDrawn = true;
			healthPct = player.character.rideArmor.health / player.character.rideArmor.maxHealth;
		}
		else if (player.isX && chargedRollingShieldProj != null)
		{
			shieldDrawn = true;
			healthPct = player.weapon.ammo / player.weapon.maxAmmo;
		}
	}

	public void drawHealthBar()
	{
		float healthBarInnerWidth = 30f;
		Color color = default(Color);
		float healthPct = player.health / player.maxHealth;
		float width = Helpers.clampMax(MathF.Ceiling(healthBarInnerWidth * healthPct), healthBarInnerWidth);
		float shieldWidth = ((player.shieldHealth / player.maxHealth) * healthBarInnerWidth);
		if (player.isRaidBoss) {
			shieldWidth = ((player.shieldHealth / (player.maxHealth * 5)) * healthBarInnerWidth);
		}
		if ((double)healthPct > 0.66)
		{
			color = new Color(64, 255, 64);
		}
		else if ((double)healthPct <= 0.66 && (double)healthPct >= 0.33)
		{
			color = new Color(255, 216, 64);
		}
		else if ((double)healthPct < 0.33)
		{
			color = new Color(255, 64, 64);
		}
		getHealthNameOffsets(out var shieldDrawn, ref healthPct);
		float botY = pos.y + currentLabelY;
		DrawWrappers.DrawRect(pos.x - 16f, botY - 5f, pos.x + 16f, botY, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
		DrawWrappers.DrawRect(pos.x - 15f, botY - 4f, pos.x - 15f + width, botY - 1f, filled: true, color, 0f, 999999L);
		if (player.shieldHealth > 0) {
			var shieldColor = new Color(128, 128, 255);
			DrawWrappers.DrawRect(pos.x - 15f, botY - 4f, pos.x - 15f + shieldWidth, botY - 1f, filled: true, shieldColor, 0f, 999999L);
		}
		if (shieldDrawn)
		{
			var rideColor = new Color(64, 64, 255);
			width = Helpers.clampMax(MathF.Ceiling(healthBarInnerWidth * healthPct), healthBarInnerWidth);
			float shieldOffY = 4f;
			DrawWrappers.DrawRect(pos.x - 16f, botY - 5f - shieldOffY, pos.x + 16f, botY - shieldOffY, filled: true, Color.Black, 0f, 999999L, isWorldPos: true, Color.White);
			DrawWrappers.DrawRect(pos.x - 15f, botY - 4f - shieldOffY, pos.x - 15f + width, botY - 1f - shieldOffY, filled: true, rideColor, 0f, 999999L);
			if (rideArmor != null && rideArmor.goliathHealth > 0) {
				shieldWidth = ((player.character.rideArmor.goliathHealth / player.character.rideArmor.maxHealth) * healthBarInnerWidth);
				var shieldColor = new Color(150, 64, 255);
				DrawWrappers.DrawRect(pos.x - 15f, botY - 4f - shieldOffY, pos.x - 15f + shieldWidth, botY - 1f - shieldOffY, filled: true, shieldColor, 0f, 999999L);
			}
			deductLabelY(6f + shieldOffY);
		}
		else
		{
			deductLabelY(6f);
		}
	}

	public void drawName(string overrideName = "", Color? overrideColor = null, Color? overrideTextColor = null)
	{
		float healthPct = 0f;
		getHealthNameOffsets(out var _, ref healthPct);
		string playerName = player.name;
		Color playerColor = Helpers.DarkBlue;
		if (Global.level.gameMode.isTeamMode)
		{
			playerColor = ((player.alliance == 0) ? Helpers.DarkBlue : Helpers.DarkRed);
		}
		if (!string.IsNullOrEmpty(overrideName))
		{
			playerName = overrideName;
		}
		if (overrideColor.HasValue)
		{
			playerColor = overrideColor.Value;
		}
		float textPosX = pos.x;
		float textPosY = pos.y + currentLabelY - 8f;
		DrawWrappers.DrawText(playerName, textPosX, textPosY, Alignment.Center, outline: true, 0.75f, overrideTextColor ?? Color.White, playerColor, overrideTextColor.HasValue ? Text.Styles.Italic : Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
		deductLabelY(10f);
	}

	public void applyDamage(Player attacker, int? weaponIndex, float damage, int? projId)
	{

		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (attacker == player && isWhiteAxl())
		{
			damage /= 2;
		}
		if (Global.level.isRace() && damage != 2000f && damage != 1000f && attacker != player)
		{
			damage = 0f;
		}
		bool num = Damager.isArmorPiercing(projId);
		if (projId == 28 && charState is Crystalized crystalizedState && damage > 0f)
		{
			crystalizedState.crystalizedTime = 0f;
		}
		if (charState is InRideArmor inRideArmor && inRideArmor.crystalizeTime > 0f)
		{
			if (weaponIndex == 20 && damage > 0f)
			{
				inRideArmor.crystalizeTime = 0f;
			}
			inRideArmor.checkCrystalizeTime();
		}
		if (acidTime > 0 && damage > 0 &&
			projId != (int)ProjIds.AcidBurst &&
			projId != (int)ProjIds.AcidBurstSmall &&
			projId != (int)ProjIds.AcidBurstCharged &&
			projId != (int)ProjIds.TSeahorseAcid1 &&
			projId != (int)ProjIds.QuickHomesick &&
			projId != (int)ProjIds.AcidBurstPoison &&
			projId != (int)ProjIds.Burn &&
			projId != (int)NewProjIds.SelfDmg
		) {
			damage += damage / 2;
			acidTime -= acidStackTime;
			if (acidTime <= 0) {
				removeAcid();
			}
		}
		if (!num)
		{
			if (charState is SwordBlock)
			{
				if (player.isSigma) {
					damageSavings += damage * 0.5f;
				}/*else {
					damageSavings += damage * 0.25f;
				}*/
			}
			if (hasBarrier(isOrange: false)) {
				damageSavings += damage * 0.375f;
			} else if (hasBarrier(isOrange: true)) {
				damageSavings += damage * 0.25f;
			}
			if (player.isX && player.hasBodyArmor(1))
			{
				damageSavings += damage / 8f;
			}
			if (player.isX && player.hasBodyArmor(2))
			{
				damageSavings += damage / 8f;
			}
			if (player.isX && (player.hasBodyArmor((int)ArmorId.Xtreme)
				|| (player.hasUltimateArmor() && player.hasBodyArmor(0))
			)) {
				damageSavings += damage / 8f;
			}
			if (player.isX && player.hasBodyArmor((int)ArmorId.Force)) 
			{
				damageSavings += damage / 8f;
			}
			if (player.isVile && hasFrozenCastleBarrier() && frozenCastleActive() && frozenCastleStacks > 0) {
				if (damage >= 1) {
					damageSavings += 1;
				}
				if (ownedByLocalPlayer) {
					frozenCastleStacks--;
					breakFreeze(player, getCenterPos(), sendRpc: true);
					if (frozenCastleStacks <= 0) {
						frozenCastleStacks = 0;
					} else {
						frozenCastleCooldown = 1.5f;
						frozenCastlePending++;
						if (frozenCastlePending > 2) { frozenCastlePending = 2; }
						frozenCastleStacks = 0;
					}
				} 
			}
			while (damageSavings >= 1f) {
				damageSavings -= 1f;
				damage -= 1f;
			}
			while (damageDebt >= 1f)
			{
				damageDebt -= 1f;
				damage += 1f;
			}
		}
		if (damage < 0f)
		{
			damage = 0f;
		}

		// Damage happens here.
		if (player.shieldHealth > 0) {
			player.shieldHealth -= damage;
			if (player.shieldHealth < 0) {
				player.health += player.shieldHealth;
				player.shieldHealth = 0;
			}
		} else {
			player.health -= damage;
		}

		if (player.showTrainingDps && player.health > 0f && damage > 0f)
		{
			if (player.trainingDpsStartTime == 0f)
			{
				player.trainingDpsStartTime = Global.time;
				Global.level.gameMode.dpsString = "";
			}
			player.trainingDpsTotalDamage += damage;
		}
		if (damage > 0f)
		{
			noDamageTime = 0f;
			rechargeHealthTime = 0f;
		}
		if (damage > 0f && attacker != null)
		{
			if (projId != 394 && projId != 51)
			{
				player.delaySubtank();
			}
			addDamageTextHelper(attacker, damage, player.maxHealth, sendRpc: true);
		}
		if (player.health > 0f && damage > 0f)
		{
			float gigaAmmoToAdd = damage * 2;
			if (player.isZero && ownedByLocalPlayer) {
				player.zeroGigaAttackWeapon.addAmmo(gigaAmmoToAdd);
			}
			if (player.isX && ownedByLocalPlayer) {
				player.weapons.FirstOrDefault((Weapon w) => w is GigaCrush)?.addAmmo(gigaAmmoToAdd);
				player.weapons.FirstOrDefault((Weapon w) => w is MegaCrush)?.addAmmo(gigaAmmoToAdd);
				player.weapons.FirstOrDefault((Weapon w) => w is HyperBuster)?.addAmmo(gigaAmmoToAdd);
				player.weapons.FirstOrDefault((Weapon w) => w is NovaStrikeSeraph)?.addAmmo(gigaAmmoToAdd);
				player.weapons.FirstOrDefault((Weapon w) => w is ForceNovaStrike)?.addAmmo(gigaAmmoToAdd);
			}
			if (player.isSigma && player.isSigma2() && !player.isViralSigma() && ownedByLocalPlayer) {
				player.sigmaAmmo = Helpers.clampMax(player.sigmaAmmo + gigaAmmoToAdd, player.sigmaMaxAmmo);
			}
		}
		if (attacker != null && attacker != player && weaponIndex.HasValue && damage > 0)
		{
			damageHistory.Add(new DamageEvent(attacker, weaponIndex.Value, projId, envKillOnly: false, Global.time));
		}

		// Release Red Sharpnel on LastStand damage.
		if ((player.isVile && isLastStand || player.isRaidBoss) && ownedByLocalPlayer
			&& attacker != player && attacker != null
		) {
			lastStandDamageStacks += damage; 
			if (lastStandDamageStacks > 30) { lastStandDamageStacks = 30; }
		}

		if (player.health <= 0f)
		{
			if (player.showTrainingDps && player.trainingDpsStartTime > 0f)
			{
				float timeToKill = Global.time - player.trainingDpsStartTime;
				float dps = player.trainingDpsTotalDamage / timeToKill;
				Global.level.gameMode.dpsString = "DPS: " + dps.ToString("0.0");
				player.trainingDpsTotalDamage = 0f;
				player.trainingDpsStartTime = 0f;
			}
			if (player.isX && player.isRaidBoss && !isHyperX) {
				player.hyperXRespawn = true;
				player.respawnTime = 0f;
				player.character.changeState(new XReviveStart(), forceChange: true);
			} else {
				killPlayer(attacker, null, weaponIndex, projId);
			}
		}
		else if (player.isX && player.hasBodyArmor(3) && projId != (int)NewProjIds.SelfDmg && damage > 0f)
		{
			addBarrier(charState is Hurt);
		}
	}

	public void killPlayer(Player killer, Player assister, int? weaponIndex, int? projId)
	{
		player.health = 0f;
		int? assisterProjId = null;
		int? assisterWeaponId = null;
		if (charState is Die && ownedByLocalPlayer)
		{
			return;
		}
		if (ownedByLocalPlayer && player.isX && player.isRaidBoss && !isHyperX) {
			player.hyperXRespawn = true;
			player.respawnTime = 0f;
			player.character.changeState(new XReviveStart(), forceChange: true);
			return;
		}
		player.lastDeathCanRevive = Global.anyQuickStart || Global.debug || Global.level.isTraining() || killer != null;
		changeState(new Die(), forceChange: true);
		if (ownedByLocalPlayer)
		{
			getKillerAndAssister(player, ref killer, ref assister, ref weaponIndex, ref assisterProjId, ref assisterWeaponId);
		}
		if (killer != null && killer != player)
		{
			killer.addKill();
			if (Global.isHost && (
				Global.level.gameMode is TeamDeathMatch ||
				Global.level.isRaidBossMode() ||
				Global.level.isTripleTeamMode()
			)) {
				if (killer.alliance == 0) {
					Global.level.gameMode.bluePoints++;
				} else if (killer.alliance == 1) {
					Global.level.gameMode.redPoints++;
				} else if (killer.alliance == 2) {
					Global.level.gameMode.team3Points++;
				} else if (killer.alliance == 3) {
					Global.level.gameMode.team4Points++;
				}
				Global.level.gameMode.syncTeamScores();
			}
			killer.awardScrap();
			killer.onKillEffects();
		}
		else if (Global.level.gameMode.level.is1v1())
		{
			Global.level.nonSpecPlayers().Find((Player p) => p.id != player.id)?.addKill();
		}
		if (assister != null && assister != player)
		{
			assister.addAssist();
			assister.awardScrap();
			assister.onKillEffects();
		}
		player.addDeath(isSuicide: false);
		Global.level.gameMode.addKillFeedEntry(new KillFeedEntry(killer, assister, player, weaponIndex));
		if (ownedByLocalPlayer && Global.level.isNon1v1Elimination() && player.deaths >= Global.level.gameMode.playingTo)
		{
			Global.level.gameMode.addKillFeedEntry(new KillFeedEntry(player.name + " was eliminated.", 0), sendRpc: true);
		}
		if (killer != null && killer.ownedByLocalPlayer && killer.copyShotDamageEvents.Any((CopyShotDamageEvent c) => c.character == this))
		{
			killer.character?.addDNACore(this);
		}
		else if (assister != null && assister.ownedByLocalPlayer && assister.copyShotDamageEvents.Any((CopyShotDamageEvent c) => c.character == this))
		{
			assister.character?.addDNACore(this);
		}
		if (!ownedByLocalPlayer)
		{
			return;
		}
		byte[] victimPlayerIdBytes = BitConverter.GetBytes((ushort)player.id);
		if (weaponIndex.HasValue && killer != null)
		{
			List<byte> bytes = new List<byte>
			{
				1,
				(byte)killer.id,
				(assister == null) ? ((byte)killer.id) : ((byte)assister.id),
				victimPlayerIdBytes[0],
				victimPlayerIdBytes[1],
				(byte)weaponIndex.Value
			};
			if (projId.HasValue)
			{
				byte[] projIdBytes = BitConverter.GetBytes((ushort)projId.Value);
				bytes.Add(projIdBytes[0]);
				bytes.Add(projIdBytes[1]);
			}
			Global.serverClient?.rpc(RPC.killPlayer, bytes.ToArray());
		}
		else
		{
			Global.serverClient?.rpc(RPC.killPlayer, 0, 0, 0, victimPlayerIdBytes[0], victimPlayerIdBytes[1]);
		}
	}

	public void addHealth(float amount, bool fillSubtank = true)
	{
		if (player.health >= player.maxHealth && fillSubtank)
		{
			player.fillSubtank(amount);
		}
		healAmount += amount;
	}

	public void addShield(float amount, bool fillSubtank = true, bool playHealSound = true) {
		if (player.shieldHealth >= player.maxHealth && fillSubtank) {
			player.fillSubtank(amount);
			return;
		}
		player.shieldHealth += amount;
		if (playHealSound) {
			playSound("heal", forcePlay: true);
		}
	}

	public void fillHealthToMax()
	{
		healAmount += player.maxHealth;
	}

	public void addPercentAmmo(float amount) {
		if (player.isSigma || player.isVile) {
			weaponHealAmount += MathF.Ceiling(amount * 0.32f);
			return;
		}
		if (player.isZero) {
			player.zeroGigaAttackWeapon.addAmmoHeal(amount);
			return;
		}
		if (player.weapon.ammo >= player.weapon.maxAmmo || player.weapon.cannotHealAmmo) {
			Weapon targetWeapon = null;
			float targetAmmo = Int32.MaxValue;
			foreach (Weapon weapon in player.weapons) {
				if (weapon.cannotHealAmmo) {
					continue;
				}
				if (weapon != player.weapon &&
					weapon.ammo < weapon.maxAmmo &&
					weapon.ammo < targetAmmo
				) {
					targetWeapon = weapon;
					targetAmmo = targetWeapon.ammo;
				}
			}
			if (targetWeapon != null) {
				playSound("subtankFill");
				targetWeapon.ammo = MathF.Clamp(
					targetWeapon.ammo + (targetWeapon.maxAmmo * amount  / 100),
					0,
					targetWeapon.maxAmmo
				);
				return;
			}
		}
		if (player.weapon.ammo >= player.weapon.maxAmmo) {
			return;
		}
		player.weapon.addAmmoHeal(amount);
	}

	public void increaseCharge()
	{
		float factor = 1f;
		if (player.isX && player.hasUltimateArmor()) {
			factor = 1.25f;
		}
		if (player.isX && player.hasArmArmor((int)ArmorId.Light)) {
			factor = 1.375f;
		}
		if (player.isX && player.hasArmArmor((int)ArmorId.Xtreme)) {
			factor = 1.1875f;
		}
		if (player.isVile && isLastStand) {
			factor = 2f;
		}
		if (player.isX && isHyperX) {
			factor = 2f;
		}
		if (player.hasKnuckle() && !isAwakenedZero()) {
			factor = 1.5f;
		}
		if (player.isZero && isBlackZero2()) {
			factor = 1.5f;
		}
		if (player.isZero && player.isRaidBoss) {
			factor = 2;
		}
		if (player.isX && player.isRaidBoss) {
			factor = 2;
		}
		chargeTime += Global.spf * factor;
	}

	public void dropFlag()
	{
		if (ctfFlag != null)
		{
			ctfFlag.dropFlag();
			ctfFlag = null;
		}
	}

	public void onFlagPickup(Flag flag) {
		if (isCharging())
		{
			stopCharge();
		}
		dropFlagProgress = 0f;
		if (!player.hasArmArmor(ArmorId.Xtreme)) {
			stockedCharge = 0;
		}
		this.ctfFlag = flag;
		stingChargeTime = 0f;
		if (beeSwarm != null)
		{
			beeSwarm.destroy();
		}
		if (chargedRollingShieldProj != null)
		{
			chargedRollingShieldProj.destroySelf();
		}
		popNonGreenBubbles();
		if (player.isDisguisedAxl && player.ownedByLocalPlayer)
		{
			player.revertToAxl();
		}
	}

	public void popAllBubbles() {
		for (int i = chargedBubbles.Count - 1; i >= 0; i--) {
			chargedBubbles[i].destroySelf();
		}
	}

	public void popNonGreenBubbles() {
		for (int i = chargedBubbles.Count - 1; i >= 0; i--) {
			if (chargedBubbles[i].type != 0) {
				chargedBubbles[i].destroySelf();
			}
		}
	}

	public void setHurt(int dir, int flinchFrames, float miniFlinchTime, bool spiked, Point? spikeSpeed = null)
	{
		if ((player.isSigma && player.isPuppeteer()) && !player.isSigma3())
		{
			if (miniFlinchTime > 0f || flinchFrames <= 4) {
				return;
			}
			flinchFrames = 0;
			miniFlinchTime = 0.1f;
			flinchFrames = Damager.reduceFlinch(flinchFrames);
		}
		else if (
			player.isSigma && (!player.isSigma3() || player.isPuppeteer()) ||
			isToughGuyHyperMode()
		) {
			if (miniFlinchTime > 0f || flinchFrames <= 4) {
				return;
			}
			miniFlinchTime = 0;
			flinchFrames = Damager.reduceFlinch(flinchFrames);
			if (flinchFrames == 0) { return; }
		}
		if (!(charState is Die) && !(charState is InRideArmor) && !(charState is InRideChaser))
		{
			changeState(new Hurt(dir, flinchFrames, miniFlinchTime, spiked, spikeSpeed), forceChange: true);
		}
	}

	public override void destroySelf(string spriteName = null, string fadeSound = null, bool rpc = false, bool doRpcEvenIfNotOwned = false, bool favorDefenderProjDestroy = false, Point? spriteOffset = null)
	{
		base.destroySelf(spriteName, fadeSound, rpc, doRpcEvenIfNotOwned);
		player.removeOwnedMines();
		player.removeOwnedTurrets();
		player.removeOwnedGrenades();
		player.removeOwnedIceStatues();
		player.removeOwnedMechaniloids();
		player.removeOwnedSeeds();
		chargeEffect?.destroy();
		chargeSound?.destroy();
		iceGattlingSound?.destroy();
		chargedRollingShieldProj?.destroySelfNoEffect();
		gaeaShield?.destroySelf();
		muzzleFlash?.destroySelf();
		strikeChainProj?.destroySelf();
		beeSwarm?.destroy();
		parasiteAnim?.destroySelf();
		barrierAnim?.destroySelf();
		sniperMissileProj?.destroySelf();
		kaiserExhaustL?.destroySelf();
		kaiserExhaustR?.destroySelf();
		destroyBusterProjs();
		setShootRaySplasher(isShooting: false);
		if (player.isX && player.hasUltimateArmor())
		{
			player.setUltimateArmor(addOrRemove: false);
		}
		if (player.isX && !Global.level.isHyperMatch()) {
			for (int i = 0; i < 4; i++) {
				if (player.hasChip(i)) {
					player.setChipNum(i, remove: true);
				}
			}
		}
		head?.explode();
		leftHand?.destroySelf();
		rightHand?.destroySelf();
		charState?.onExit(null);
		if (zchargeAnim != null && !zchargeAnim.destroyed) {
			zchargeAnim.destroySelf(disableRpc: true);
			zchargeAnim = null;
		}
		removeCharMusicSource();
	}

	public void cleanupBeforeTransform()
	{
		parasiteAnim?.destroySelf();
		parasiteTime = 0f;
		parasiteMashTime = 0f;
		parasiteDamager = null;
		//removeAcid();
		//removeBurn();
		//removeCharMusicSource();
	}

	public bool canBeHealed(int healerAlliance) {
		if (player.alliance == healerAlliance && player.health > 0f) {
			return player.health < player.maxHealth;
		}
		return false;
	}

	public void heal(Player healer, float healAmount, bool allowStacking = true, bool drawHealText = false)
	{
		if (allowStacking || !(this.healAmount > 0f))
		{
			if (player.health < player.maxHealth)
			{
				playHealSound = true;
			}
			commonHealLogic(healer, healAmount, player.health, player.maxHealth, drawHealText);
			addHealth(healAmount, fillSubtank: false);
		}
	}

	public void crystalizeStart()
	{
		isCrystalized = true;
		if (base.globalCollider != null)
		{
			base.globalCollider.isClimbable = true;
		}
		new Anim(getCenterPos(), "crystalhunter_activate", 1, null, destroyOnEnd: true);
		playSound("crystalize");
	}

	public void crystalizeEnd()
	{
		isCrystalized = false;
		playSound("freezebreak2");
		for (int i = 0; i < 8; i++)
		{
			new Anim(getCenterPos().addxy(Helpers.randomRange(-20, 20), Helpers.randomRange(-20, 20)), "crystalhunter_piece", (Helpers.randomRange(0, 1) != 0) ? 1 : (-1), null, destroyOnEnd: false)
			{
				frameIndex = Helpers.randomRange(0, 1),
				frameSpeed = 0f,
				useGravity = true,
				vel = new Point(Helpers.randomRange(-150, 150), Helpers.randomRange(-300, 25))
			};
		}
	}

	public void addParasite(Player attacker)
	{
		if (ownedByLocalPlayer)
		{
			Damager damager = new Damager(attacker, 4f, 26, 0f);
			parasiteTime = Global.spf;
			parasiteDamager = damager;
			parasiteAnim = new ParasiteAnim(getCenterPos(), "parasitebomb_latch_start", player.getNextActorNetId(), sendRpc: true);
		}
	}

	public void updateParasite()
	{
		if (parasiteTime <= 0f)
		{
			return;
		}
		if (!(charState is ParasiteCarry) && parasiteTime > 1.5f)
		{
			foreach (Player otherPlayer in Global.level.players)
			{
				if (otherPlayer.character != null && otherPlayer != player && otherPlayer != parasiteDamager.owner && !otherPlayer.character.isInvulnerable() && (!Global.level.gameMode.isTeamMode || otherPlayer.alliance == player.alliance) && !(otherPlayer.character.getCenterPos().distanceTo(getCenterPos()) > ParasiticBomb.carryRange))
				{
					Character target = otherPlayer.character;
					changeState(new ParasiteCarry(target, flinch: true));
					break;
				}
			}
		}
		if (parasiteAnim != null)
		{
			if (parasiteAnim.sprite.name == "parasitebomb_latch_start" && parasiteAnim.isAnimOver())
			{
				parasiteAnim.changeSprite("parasitebomb_latch", resetFrame: true);
			}
			parasiteAnim.changePos(getParasitePos());
		}
		parasiteTime += Global.spf;
		float mashValue = player.mashValue();
		if (mashValue > Global.spf)
		{
			parasiteMashTime += mashValue;
		}
		if (parasiteMashTime > 1.5f)
		{
			removeParasite(ejected: true, carried: false);
		}
		else if (parasiteTime > 2f && !(charState is ParasiteCarry))
		{
			removeParasite(ejected: false, carried: false);
		}
	}

	public void removeParasite(bool ejected, bool carried)
	{
		if (!ownedByLocalPlayer || parasiteDamager == null)
		{
			return;
		}
		parasiteAnim?.destroySelf();
		if (ejected)
		{
			new Anim(getCenterPos(), "parasitebomb_latch", 1, player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer)
			{
				vel = new Point(50 * xDir, -50f),
				useGravity = true
			};
		}
		else
		{
			new Anim(getCenterPos(), "explosion", 1, player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true, ownedByLocalPlayer);
			playSound("detonate", forcePlay: false, sendRpc: true);
			playSound("explosion", forcePlay: false, sendRpc: true);
			if (!carried)
			{
				parasiteDamager.applyDamage(this, player.weapon is FrostShield, new ParasiticBomb(), this, 53, 3f, 4);
			}
		}
		parasiteTime = 0f;
		parasiteMashTime = 0f;
		parasiteDamager = null;
	}

	public bool isInvisible()
	{
		if (stingChargeTime > 0f)
		{
			if (!player.isX)
			{
				return stealthRevealTime == 0f;
			}
			return true;
		}
		return false;
	}

	public bool genmuImmune(Player owner)
	{
		return false;
	}

	public override Dictionary<int, Func<Projectile>> getGlobalProjs()
	{
		Dictionary<int, Func<Projectile>> retProjs = new Dictionary<int, Func<Projectile>>();
		if (player.isZero && isAwakenedGenmuZeroBS.getValue() && base.globalCollider != null)
		{
			retProjs[127] = delegate
			{
				playSound("Aura", forcePlay: false, sendRpc: true);
				Point auraPos = base.globalCollider.shape.getRect().center();
				float auraDamage = 1;
				int auraFlinch = 0;
				return new GenericMeleeProj(player.awakenedAuraWeapon,
					auraPos, ProjIds.AwakenedAura,
					player, auraDamage, auraFlinch, 0.5f
				) {
					globalCollider = base.globalCollider.clone()
				};
			};
		}
		else if (canHeadbutt() && getHeadPos().HasValue)
		{
			retProjs[83] = delegate
			{
				Point point2 = getHeadPos().Value.addxy(0f, -6f);
				float damage2 = 2f;
				int flinch2 = 13;
				if (sprite.name.Contains("up_dash"))
				{
					damage2 = 4f;
					flinch2 = 26;
				}
				if (player.hasHelmetArmor((int)ArmorId.Xtreme)) {
					if (!hasOverclock(ArmorP.Helm) && player.hasHelmetArmor(ArmorId.Xtreme)) damage2 /= 2f;
					flinch2 = 0;
				}
				Projectile projectile = new GenericMeleeProj(player.headbuttWeapon, point2, ProjIds.Headbutt, player, damage2, flinch2, 0.5f);
				projectile.globalCollider = new Collider(new Rect(0f, 0f, 14f, 4f).getPoints(), isTrigger: false, projectile, isClimbable: false, isStatic: false, HitboxFlag.Hitbox, Point.zero);
				return projectile;
			};
		}
		else if (sprite.name.Contains("viral_tackle") && sprite.time > 0.15f)
		{
			retProjs[282] = delegate
			{
				Collider collider = getAllColliders().FirstOrDefault((Collider c) => c.isAttack());
				Point point = collider.shape.getRect().center();
				return new GenericMeleeProj(new ViralSigmaTackleWeapon(player), point, ProjIds.Sigma2ViralTackle, player)
				{
					globalCollider = collider.clone()
				};
			};
		}
		return retProjs;
	}

	public override void updateProjFromHitbox(Projectile proj)
	{
		if (proj.projId == 391)
		{
			float damagePercent = getKaiserStompDamage();
			if (damagePercent > 0f)
			{
				proj.damager.damage = 12f * damagePercent;
			}
		}
		else if (proj.projId == 127 && isAwakenedGenmuZeroBS.getValue())
		{
			proj.damager.damage = 1f;
			proj.damager.flinch = 12;
			proj.damager.hitCooldown = 1;
		}
	}

	public float getKaiserStompDamage()
	{
		float damagePercent = 0.25f;
		if (deltaPos.y > 150f * Global.spf)
		{
			damagePercent = 0.5f;
		}
		if (deltaPos.y > 210f * Global.spf)
		{
			damagePercent = 0.75f;
		}
		if (deltaPos.y > 300f * Global.spf)
		{
			damagePercent = 1f;
		}
		return damagePercent;
	}

	public bool canHeadbutt()
	{
		if (!player.isX)
		{
			return false;
		}
		if (!player.hasHelmetArmor(1) && !player.hasHelmetArmor((int)ArmorId.Xtreme))
		{
			return false;
		}
		if (isInvisibleBS.getValue())
		{
			return false;
		}
		if (isInvulnerableAttack())
		{
			return false;
		}
		if (headbuttAirTime < 0.04f)
		{
			return false;
		}
		if (sprite.name.Contains("jump") && deltaPos.y < -100f * Global.spf)
		{
			return true;
		}
		if (sprite.name.Contains("up_dash") || sprite.name.Contains("wall_kick"))
		{
			return true;
		}
		if (charState is StrikeChainPullToWall scptw && scptw.isUp)
		{
			return true;
		}
		return false;
	}

	public bool hasHadoukenEquipped()
	{
		if (!Global.level.is1v1() && 
		player.hasArmArmor(1) && 
		player.hasBootsArmor(1) && 
		player.hasHelmetArmor(1) && 
		player.hasBodyArmor(1) &&
		player.isX)
		{
			//return player.weapons.Any((Weapon w) => w is Buster);
			return player.weapons.Any();
		}
		return false;
	}

	public bool hasShoryukenEquipped()
	{
		if (!Global.level.is1v1() && 
			player.hasArmArmor(2) && 
			player.hasBootsArmor(2) && 
			player.hasHelmetArmor(2) && 
			player.hasBodyArmor(2) &&
			player.isX)
		{
			return player.weapons.Any();
		}
		return false;
	}

	public bool hasFgMoveEquipped()
	{
		if (!hasHadoukenEquipped())
		{
			return hasShoryukenEquipped();
		}
		return true;
	}

	public bool canAffordFgMove() {

		/*if (player.scrap < 1) {
			return false;
		}*/

		return true;
	}

	public bool canUseFgMove(bool isHadoken)
	{
		if (!isInvulnerableAttack() && !isInvisibleBS.getValue() && canAffordFgMove()) {
			if (!isHadoken) {
				return fgMove2Ammo >= 8;
			}
			return fgMoveAmmo >= 8;
		}
		return false;
	}

	public bool shouldDrawFgCooldown()
	{
		if (!isInvulnerableAttack() && !isInvisibleBS.getValue() && canAffordFgMove())
		{
			return hadoukenCooldownTime == 0f && shoryukenCooldownTime == 0f ;
		}
		return false;
	}

	public override Projectile getProjFromHitbox(Collider hitbox, Point centerPoint)
	{
		if (player.isX)
		{
			return getXProjFromHitbox(centerPoint);
		}
		if (player.isZero)
		{
			return getZeroProjFromHitbox(hitbox, centerPoint);
		}
		if (player.isVile)
		{
			return getVileProjFromHitbox(centerPoint);
		}
		if (player.isSigma)
		{
			return getSigmaProjFromHitbox(hitbox, centerPoint);
		}
		return null;
	}

	public override void releaseGrab(Actor grabber)
	{
		charState?.releaseGrab();
		if (!ownedByLocalPlayer)
		{
			RPC.commandGrabPlayer.sendRpc(
				grabber.netId, netId, CommandGrabScenario.Release,
				grabber.isDefenderFavored(), 0
			);
		}
	}

	public bool isAlwaysHeadshot()
	{
		Sprite obj = sprite;
		if (obj == null || obj.name?.Contains("_ra_") != true)
		{
			Sprite obj2 = sprite;
			if (obj2 == null)
			{
				return false;
			}
			return obj2.name?.Contains("_rc_") == true;
		}
		return true;
	}

	public bool canEjectFromRideArmor()
	{
		Shape shape = base.globalCollider.shape;
		if (shape.minY < 0f && shape.maxY < 0f)
		{
			shape = shape.clone(0f, MathF.Abs(shape.maxY) + 1f);
		}
		if (!(Global.level.checkCollisionShape(shape, new List<GameObject> { rideArmor })?.gameObject is Wall))
		{
			return true;
		}
		return false;
	}

	public void resetToggle()
	{
		aimBackwardsToggle = false;
		positionLockToggle = false;
		cursorLockToggle = false;
	}

	public void zoomIn()
	{
		if (!isZoomingIn && !_zoom)
		{
			_zoom = true;
			if (isWhiteAxl())
			{
				hyperAxlStillZoomed = true;
			}
			player.axlCursorPos.x = Helpers.clamp(player.axlCursorPos.x, 0f, Global.viewScreenW);
			player.axlCursorPos.y = Helpers.clamp(player.axlCursorPos.y, 0f, Global.viewScreenH);
			savedCamX = Global.level.camX;
			savedCamY = Global.level.camY;
			player.axlScopeCursorWorldPos = player.character.getCamCenterPos(ignoreZoom: true);
			player.axlScopeCursorWorldLerpPos = player.axlCursorWorldPos;
			isZoomingIn = true;
			isZoomingOut = false;
		}
	}

	public void zoomOut()
	{
		if (!isZoomingOut && _zoom)
		{
			zoomCharge = 0f;
			player.axlZoomOutCursorDestPos = player.character.getCamCenterPos(ignoreZoom: true);
			player.axlCursorPos = getAxlBulletPos().add(getAxlBulletDir().times(50f)).addxy(0f - savedCamX, 0f - savedCamY);
			isZoomingOut = true;
			isZoomingIn = false;
		}
	}

	public bool isZooming()
	{
		if (_zoom)
		{
			return player.isAxl;
		}
		return false;
	}

	public bool isAnyZoom()
	{
		if (!isZooming() && !isZoomingOut)
		{
			return isZoomingIn;
		}
		return true;
	}

	public bool hasScopedTarget()
	{
		if (isZoomingOut || isZoomingIn)
		{
			return false;
		}
		if (axlCursorTarget == null && axlHeadshotTarget == null)
		{
			return false;
		}
		RaycastHitData hitData = getFirstHitPos(player.adjustedZoomRange, 0f, ignoreDamagables: true);
		if (hitData.hitGos.Contains(axlCursorTarget) || hitData.hitGos.Contains(axlHeadshotTarget))
		{
			return true;
		}
		return false;
	}

	public RaycastHitData getFirstHitPos(float range, float backOffDist = 0f, bool ignoreDamagables = false)
	{
		RaycastHitData retData = new RaycastHitData();
		Point bulletPos = getAxlBulletPos();
		Point bulletDir = getAxlBulletDir();
		Point maxPos = bulletPos.add(bulletDir.times(range));
		List<CollideData> hits = Global.level.raycastAll(bulletPos, maxPos, new List<Type>
		{
			typeof(Actor),
			typeof(Wall)
		});
		CollideData hit = null;
		foreach (Player p in Global.level.players)
		{
			if (p.character != null && p.character.getHeadPos().HasValue)
			{
				Rect headRect2 = p.character.getHeadRect();
				Point startTestPoint2 = bulletPos.add(bulletDir.times((0f - range) * 2f));
				Point endTestPoint2 = bulletPos.add(bulletDir.times(range * 2f));
				Line testLine2 = new Line(startTestPoint2, endTestPoint2);
				List<CollideData> lineIntersections = headRect2.getShape().getLineIntersectCollisions(testLine2);
				if (lineIntersections.Count > 0)
				{
					hits.Add(new CollideData(null, p.character.globalCollider, bulletDir, isTrigger: false, p.character, new HitData(null, new List<Point> { lineIntersections[0].getHitPointSafe() })));
				}
			}
		}
		hits.Sort(delegate(CollideData cd1, CollideData cd2)
		{
			float num = bulletPos.distanceTo(cd1.getHitPointSafe());
			float num2 = bulletPos.distanceTo(cd2.getHitPointSafe());
			if (num < num2)
			{
				return -1;
			}
			return (num > num2) ? 1 : 0;
		});
		foreach (CollideData h in hits)
		{
			if (h.gameObject is Wall)
			{
				hit = h;
				break;
			}
			if (!(h.gameObject is IDamagable damagable) || !damagable.canBeDamaged(player.alliance, player.id, null))
			{
				continue;
			}
			retData.hitGos.Add(damagable);
			if (h.gameObject is Character c)
			{
				if (c.isAlwaysHeadshot())
				{
					retData.isHeadshot = true;
				}
				else if (h != null)
				{
					HitData hitData = h.hitData;
					if (hitData != null && hitData.hitPoint.HasValue && c.getHeadPos().HasValue)
					{
						Point headPos = c.getHeadPos().Value;
						Rect headRect = c.getHeadRect();
						Point hitPoint = h.hitData.hitPoint.Value;
						if (headRect.containsPoint(bulletPos))
						{
							hitPoint = bulletPos;
						}
						float xLeeway = c.headshotRadius * 5f;
						float yLeeway = c.headshotRadius * 2.5f;
						float xDist = MathF.Abs(hitPoint.x - headPos.x);
						float yDist = MathF.Abs(hitPoint.y - headPos.y);
						if (xDist < xLeeway && yDist < yLeeway)
						{
							Point startTestPoint = bulletPos.add(bulletDir.times((0f - range) * 2f));
							Point endTestPoint = bulletPos.add(bulletDir.times(range * 2f));
							Line testLine = new Line(startTestPoint, endTestPoint);
							if (headRect.getShape().getLineIntersectCollisions(testLine).Count > 0)
							{
								retData.isHeadshot = true;
							}
						}
					}
				}
			}
			if (!ignoreDamagables)
			{
				hit = h;
				break;
			}
		}
		Point targetPos = hit?.hitData?.hitPoint ?? maxPos;
		if (backOffDist > 0f)
		{
			retData.hitPos = bulletPos.add(bulletPos.directionTo(targetPos).unitInc(0f - backOffDist));
		}
		else
		{
			retData.hitPos = targetPos;
		}
		return retData;
	}

	public Point getDoubleBulletArmPos()
	{
		if (sprite.name == "axl_dash")
		{
			return new Point(-7f, -2f);
		}
		if (sprite.name == "axl_run")
		{
			return new Point(-7f, 1f);
		}
		if (sprite.name == "axl_jump" || sprite.name == "axl_fall_start" || sprite.name == "axl_fall" || sprite.name == "axl_hover")
		{
			return new Point(-7f, 0f);
		}
		return new Point(-5f, 2f);
	}

	public bool canChangeDir()
	{
		if (!(charState is InRideArmor) && !(charState is Die) && !(charState is Frozen))
		{
			return !(charState is Stunned);
		}
		return false;
	}

	public void updateDisguisedAxl()
	{
		if (player.weapon is AssassinBullet)
		{
			player.assassinHitPos = player.character.getFirstHitPos(150f);
		}
		if (!player.isAxl)
		{
			if (Options.main.axlAimMode == 2)
			{
				updateAxlCursorPos();
			}
			else
			{
				updateAxlDirectionalAim();
			}
		}
		if (player.isZero)
		{
			player.changeWeaponControls();
		}
		if (player.weapon is UndisguiseWeapon)
		{
			bool num = player.input.isPressed("shoot", player);
			bool altShootPressed = player.input.isPressed("special1", player);
			if ((num || altShootPressed) && !isCCImmuneHyperMode())
			{
				undisguiseTime = 0.33f;
				player.revertToAxl();
				player.character.undisguiseTime = 0.33f;
				/*
				if (altShootPressed && player.scrap >= 2)
				{
					player.scrap -= 2;
					player.lastDNACore.hyperMode = DNACoreHyperMode.None;
					if (player.lastDNACore.armorFlag >= 254)
					{
						player.lastDNACore.armorFlag = 0;
					}
					if (player.lastDNACore.weapons.Count > 0 && player.lastDNACore.weapons[0] is AxlBullet ab && ab.type == 6)
					{
						player.lastDNACore.weapons[0] = player.getAxlBulletWeapon(0);
					}
					player.weapons.Insert(player.lastDNACoreIndex, player.lastDNACore);
				}
				*/
				return;
			}
		}
		if (player.weapon is AssassinBullet && player.input.isPressed("special1", player) && !isCharging())
		{
			if (player.scrap >= 1)
			{
				player.scrap -= 1;
				shootAssassinShot(isAltFire: true);
				return;
			}
			Global.level.gameMode.setHUDErrorMessage(player, "Quick assassinate requires 1 metal");
		}
		if (!(player.weapon is AssassinBullet) || (!player.isVile && !player.isSigma))
		{
			return;
		}
		if (player.input.isHeld("shoot", player))
		{
			increaseCharge();
		}
		else
		{
			if (isCharging())
			{
				shootAssassinShot();
			}
			stopCharge();
		}
		chargeLogic();
	}

	public void updateAllModesAxl() {
		Helpers.decrementTime(ref undisguiseTime);
		if (whiteAxlTime > 0) {
			updateWhiteAxlMode();
		}

		// Hyper Mode Music.
		if (undisguiseTime <= 0 &&
			!Global.level.is1v1() &&
			!Global.level.isHyperDM() &&
			Global.level.gameMode is not RaidBoss
		) {
			if (whiteAxlTime > 0) {
				if (charMusicSource == null) {
					addCharMusicSource("wild_fang", getCenterPos(), moveWithActor: true);
				}
			} else {
				if (charMusicSource != null) {
					removeCharMusicSource();
				}
			}
		}

		if (player.darknessTrigger && ownedByLocalPlayer) {
			float multiplier = 1f + ((player.darknessTriggerStacks - 1f) / 2f);
			float damageTimer = 10f / (20f * multiplier);

			darknessDamageCooldown += Global.spf;
			if (player.health <= 1 || !affectedByHpLoss()) {
				darknessDamageCooldown = 0;
			} else {
				foreach (Weapon weapon in player.weapons) {
					if (weapon is not AxlWeapon axlWp) {
						continue;
					}
					if (weapon is AxlBullet ||
						weapon is DoubleBullet
					) {
						continue;
					}
					bool canRecharge = false;
					if (weapon.shootTime <= 0 &&
						weapon.altShootTime <= 0
					) {
						canRecharge = true;
						axlWp.darknessRecharge = false;
					}
					else if (axlWp.darknessRecharge) {
						canRecharge = true;
					}
					if (canRecharge) {
						if (weapon.ammo == 0) {
							weapon.shootTime = weapon.rateOfFire * 1.5f;
							weapon.altShootTime = weapon.rateOfFire * 1.5f;
							axlWp.darknessRecharge = true;
						}
						weapon.addAmmo((weapon.maxAmmo/32f) * 0.15f);
					}
				}
			}
			if (darknessDamageCooldown > damageTimer) {
				darknessDamageCooldown = -damageTimer;
				applyDamage(null, null, 1f, (int)NewProjIds.SelfDmg);
				// To prevent the HP begin 0.5 or some other float number.
				if (player.health < 1) {
					player.health = 1;
				}
			}
		}
	}

	public void shootAssassinShot(bool isAltFire = false)
	{
		if (getChargeLevel() >= 3 || isAltFire)
		{
			player.revertToAxl();
			assassinTime = 0.5f;
			player.character.assassinTime = 0.5f;
			player.character.useGravity = false;
			player.character.vel = default(Point);
			player.character.isQuickAssassinate = isAltFire;
			player.character.changeState(new Assassinate(grounded), forceChange: true);
		}
		else
		{
			stopCharge();
		}
	}

	public void updateAxl()
	{
		isRevving = false;
		bool altRayGunHeld = false;
		bool altPlasmaGunHeld = false;
		if (isZooming() && deltaPos.magnitude > 1f)
		{
			zoomOut();
		}
		if (isZooming() && !isZoomingIn && !isZoomingOut)
		{
			zoomCharge += Global.spf * 0.5f;
			if (isWhiteAxl())
			{
				zoomCharge += Global.spf * 0.6f;;
			}
			if (zoomCharge > 1f)
			{
				zoomCharge = 1f;
			}
		}
		if (assassinTime > 0f)
		{
			assassinSmokeTime += Global.spf;
			if (assassinSmokeTime > 0.06f)
			{
				assassinSmokeTime = 0f;
			}
			assassinTime -= Global.spf;
			if (assassinTime < 0f)
			{
				assassinTime = 0f;
				useGravity = true;
			}
			return;
		}
		if (targetSoundCooldown > 0f)
		{
			targetSoundCooldown += Global.spf;
		}
		if (targetSoundCooldown >= 1f)
		{
			targetSoundCooldown = 0f;
		}
		Helpers.decrementTime(ref dodgeRollCooldown);
		Helpers.decrementTime(ref axlSwapTime);
		Helpers.decrementTime(ref axlAltSwapTime);
		Helpers.decrementTime(ref switchTime);
		Helpers.decrementTime(ref altSwitchTime);
		Helpers.decrementTime(ref revTime);
		Helpers.decrementTime(ref voltTornadoTime);
		Helpers.decrementTime(ref stealthRevealTime);
		Helpers.decrementTime(ref axlReverseDebuffTime.left);
		Helpers.decrementTime(ref axlReverseDebuffTime.rigth);

		if (stingChargeTime > 0f && (player.isUsingSubTank() || ctfFlag != null)) {
			stealthRevealTime = stealthRevealTimeMax;
		}

		if (player.weapon.ammo >= player.weapon.maxAmmo)
		{
			weaponHealAmount = 0f;
		}
		if (weaponHealAmount > 0f && player.health > 0f)
		{
			weaponHealTime += Global.spf;
			if ((double)weaponHealTime > 0.05)
			{
				weaponHealTime = 0f;
				weaponHealAmount -= 1f;
				player.weapon.ammo = Helpers.clampMax(player.weapon.ammo + 1f, player.weapon.maxAmmo);
				playSound("heal", forcePlay: true);
			}
		}
		player.changeWeaponControls();
		updateAxlAim();
		sprite.reversed = false;
		if (player.axlWeapon != null && (player.axlWeapon.isTwoHanded(includeDoubleBullet: false) || isZooming()) && canChangeDir() && !(charState is WallSlide))
		{
			int newXDir = ((!(pos.x > player.axlGenericCursorWorldPos.x)) ? 1 : (-1));
			if (charState is Run && xDir != newXDir)
			{
				sprite.reversed = true;
			}
			xDir = newXDir;
		}
		player.weapons.FirstOrDefault((Weapon w) => w is AxlBullet);
		bool shootPressed = player.input.isPressed("shoot", player);
		bool shootHeld = player.input.isHeld("shoot", player);
		bool altShootPressed = player.input.isPressed("special1", player);
		bool altShootHeld = player.input.isHeld("special1", player);
		bool altShootRecentlyPressed = false;
		if (!player.isAI)
		{
			shootPressed = shootPressed || Input.isMousePressed(Mouse.Button.Left, player.canControl);
			shootHeld = shootHeld || Input.isMouseHeld(Mouse.Button.Left, player.canControl);
			altShootPressed = altShootPressed || Input.isMousePressed(Mouse.Button.Right, player.canControl);
			altShootHeld = altShootHeld || Input.isMouseHeld(Mouse.Button.Right, player.canControl);
		}
		if (altShootPressed)
		{
			lastAltShootPressedTime = Global.time;
		}
		else
		{
			altShootRecentlyPressed = Global.time - lastAltShootPressedTime < 0.1f;
		}
		if ((isInvulnerableAttack() || isWarpIn()) && !(charState is DodgeRoll))
		{
			shootPressed = false;
			shootHeld = false;
			altShootPressed = false;
			altShootHeld = false;
			altShootRecentlyPressed = false;
		}
		if (axlSwapTime > 0f)
		{
			shootPressed = false;
			shootHeld = false;
		}
		if (axlAltSwapTime > 0f)
		{
			altShootPressed = false;
			altShootHeld = false;
			altShootRecentlyPressed = false;
		}
		bool bothHeld = shootHeld && altShootHeld;
		if (player.weapon is AxlBullet || player.weapon is DoubleBullet)
		{
			(player.weapon as AxlWeapon)?.rechargeAxlBulletAmmo(player, this, shootHeld, 1f);
		}
		else
		{
			foreach (Weapon weapon in player.weapons)
			{
				if (weapon is AxlBullet) {
					(weapon as AxlWeapon)?.rechargeAxlBulletAmmo(player, this, shootHeld, 2f);
				}
				if (weapon is DoubleBullet) {
					(weapon as AxlWeapon)?.rechargeAxlBulletAmmo(player, this, shootHeld, 1.5f);
				}
			}
		}
		/*if (player.weapons.Count > 0 && player.weapons[0].type > 0)
		{
			player.axlBulletTypeLastAmmo[player.weapons[0].type] = player.weapons[0].ammo;
		}*/
		if (!(player.weapon is AssassinBullet))
		{
			if (altShootHeld && !bothHeld && (player.weapon is AxlBullet || player.weapon is DoubleBullet) && invulnTime == 0f && ctfFlag == null)
			{
				increaseCharge();
			}
			else
			{
				if (isCharging() && (player.weapon is AxlBullet || player.weapon is DoubleBullet))
				{
					recoilTime = 0.2f;
					//if (!isWhiteAxl())
					//{
						player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
					/*}
					else
					{
						player.axlWeapon.axlShoot(player, AxlBulletType.WhiteAxlCopyShot2);
						player.axlWeapon.axlShoot(player, AxlBulletType.WhiteAxlCopyShot2);
					}
					*/
				}
				stopCharge();
			}

			if (player.input.isPressed("special2", player) &&
				whiteAxlTime <= 0 && stealthAxlTime <= 0 && (!(charState is WarpIn))
			) {
				if (player.scrap >= hyperAxlCost) {
					if (player.axlHyperMode == 0) {
						changeState(new HyperAxlStart(grounded), forceChange: true);
					} else {
						hyperAxlUsed = true;
						foreach (Weapon weapon2 in player.weapons) {
							weapon2.ammo = weapon2.maxAmmo;
						}
						stealthAxlTime = maxStealthAxlTime;
						RPC.setHyperZeroTime.sendRpc(player.id, stealthAxlTime, 3); ;
						player.scrap -= hyperAxlCost;
						playSound("stingCharge", forcePlay: false, sendRpc: true);
					}
				} else {
					Global.level.gameMode.setHUDErrorMessage(
						player, hyperAxlCost + " metal needed to enter hypermode.",
						playSound: false, resetCooldown: true
					);
				}
			}
		}
		else if (shootHeld)
		{
			increaseCharge();
		}
		else
		{
			if (isCharging())
			{
				shootAssassinShot();
			}
			stopCharge();
		}
		chargeLogic();
		if (undisguiseTime == 0f && assassinTime == 0f && !isCharging()) {
			if (player.weapon is AxlBullet axlBllt && charState.canShoot() && !axlBllt.noAmmo())
			{
				if (shootHeld &&
					shootTime == 0f &&
					axlBllt.altShootTime == 0f &&
					axlBllt.ammo >= axlBllt.getMainAmmoUsage(0)
				) {
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player);
				}
				else if (
					(altShootPressed || altShootRecentlyPressed) &&
					shootTime == 0f &&
					axlBllt.altShootTime == 0f &&
					axlBllt.ammo >= axlBllt.getMainAmmoUsage(getChargeLevel() + 1))
				{
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
				}
			}
			if (player.weapon is DoubleBullet &&
				charState.canShoot() && !(charState is LadderClimb) &&
				!player.weapon.noAmmo()
			) {
				if (shootHeld && shootTime == 0f &&
					shootTime == 0f &&
					player.weapon.altShootTime == 0f &&
					player.weapon.ammo >= player.weapon.getAmmoUsage(0) * 2
				) {
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player);
					if (bothHeld)
					{
						player.axlWeapon.shootTime *= 2f;
					}
				}
				else if ((altShootPressed || altShootRecentlyPressed) &&
					shootTime == 0f &&
					player.weapon.altShootTime == 0f &&
					player.weapon.ammo >= player.weapon.getAmmoUsage(getChargeLevel() + 1) * 2
				) {
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
				}
			}
			if (player.weapon is GLauncher && charState.canShoot() && !(charState is LadderClimb))
			{
				if (shootHeld && shootTime == 0f && player.weapon.ammo >= 1f)
				{
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player);
				}
				if (player.axlLoadout.blastLauncherAlt == 0)
				{
					if (altShootPressed && shootTime == 0f && player.weapon.altShootTime == 0f && player.weapon.ammo >= 1f)
					{
						recoilTime = 0.2f;
						player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
					}
				}
				else if (altShootPressed && player.grenades.Count > 0)
				{
					foreach (GrenadeProj grenade in player.grenades)
					{
						grenade.detonate();
					}
					player.grenades.Clear();
				}
			}
			if (player.weapon is RayGun && charState.canShoot() && !player.weapon.noAmmo())
			{
				if (shootHeld && shootTime == 0f)
				{
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player);
				}
				else if (altShootHeld)
				{
					if (shootTime == 0f)
					{
						recoilTime = 0.2f;
						player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
					}
					altRayGunHeld = player.axlWeapon.ammo > 0f;
					if (player.axlLoadout.rayGunAlt == 0)
					{
						Point bulletDir = getAxlBulletDir();
						float whiteAxlMod = ((!isWhiteAxl()) ? 1 : 1.25f);
						player.character.move(bulletDir.times(-90f * whiteAxlMod));
					}
				}
			}
			if (player.weapon is BlackArrow && charState.canShoot() && !player.weapon.noAmmo())
			{
				if (shootHeld && shootTime == 0f && player.weapon.altShootTime == 0f) {
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player);
					player.weapon.altShootTime = player.axlWeapon.rateOfFire;
					player.axlWeapon.shootTime = player.axlWeapon.rateOfFire;
				}
				else if (altShootHeld && shootTime == 0f && player.weapon.altShootTime == 0f) {
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
					player.axlWeapon.shootTime = player.axlWeapon.altFireCooldown;
					player.weapon.altShootTime = player.axlWeapon.altFireCooldown;
				}
			}
			if (player.weapon is SpiralMagnum && charState.canShoot())
			{
				if (shootHeld && shootTime == 0f)
				{
					if (!player.weapon.noAmmo())
					{
						recoilTime = 0.2f;
						if (!isZooming()) {
							player.axlWeapon.axlShoot(player);
						} else {
							player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
						}
					}
				}
				else if (player.axlLoadout.spiralMagnumAlt == 0)
				{
					if (altShootPressed && player.axlWeapon.ammo > 0f && shootTime == 0f && player.weapon.altShootTime == 0f)
					{
						recoilTime = 0.2f;
						player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
					}
				}
				else if (altShootPressed && (charState is Idle || charState is Crouch))
				{
					if (!_zoom)
					{
						zoomIn();
					}
					else if (!isZoomingIn && !isZoomingOut)
					{
						zoomOut();
					}
				}
			}
			if (player.weapon is BoundBlaster bblaster && charState.canShoot() && !player.weapon.noAmmo())
			{
				if (shootHeld && shootTime == 0f && bblaster.projNumCheck(player.darknessTriggerBuffs))
				{
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player);
				}
				else if (altShootHeld && shootTime == 0f && player.weapon.altShootTime == 0f)
				{
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
				}
			}
			if (player.weapon is PlasmaGun && charState.canShoot() && !player.weapon.noAmmo())
			{
				if (shootHeld && shootTime == 0f)
				{
					recoilTime = 0.2f;
					if (player.axlLoadout.plasmaGunAlt != 0) {
						player.axlWeapon.altShootTime = player.axlWeapon.altFireCooldown;
					}
					player.axlWeapon.axlShoot(player);
				}
				else if (altShootHeld)
				{
					if (player.axlLoadout.plasmaGunAlt == 0)
					{
						if (player.axlWeapon.altShootTime == 0f)
						{
							recoilTime = 0.2f;
							voltTornadoTime = 0.2f;
							player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
						}
					}
					else
					{
						if (player.axlWeapon.altShootTime == 0f)
						{
							recoilTime = 0.2f;
							player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
						}
						altPlasmaGunHeld = player.axlWeapon.ammo > 0f;
					}
				}
			}
			if (player.weapon is IceGattling && charState.canShoot() && !(charState is LadderClimb) && player.weapon.ammo > 0f)
			{
				if (altShootPressed && player.axlWeapon.altShootTime <= 0 &&
					player.axlLoadout.iceGattlingAlt == 0 && gaeaShield == null &&
					!gaeaDestroyedThisFrame
				) {
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
					player.axlWeapon.shootTime = 0;
					player.axlWeapon.altShootTime = 0.1f;
					shootHeld = false;
				}
				bool isAltRev = altShootHeld && player.axlLoadout.iceGattlingAlt == 1;
				if (gaeaShield == null && (shootHeld || isAltRev))
				{
					isRevving = true;
					revTime += Global.spf * (!isAltRev ? 2 : 3);
					if (revTime > 1f)
					{
						revTime = 1f;
					}
					/*
					if (shootHeld && player.axlWeapon.shootTime <= 0 && revTime < 1) {
						player.axlWeapon.axlShoot(player);
						player.axlWeapon.shootTime = player.axlWeapon.rateOfFire / (revTime * 0.75f + 0.25f);
					}
					*/
				}
				if (shootHeld && shootTime == 0f && revTime >= 1f)
				{
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player);
				}
			}
			if (player.weapon is FlameBurner && charState.canShoot() && !(charState is LadderClimb) && player.weapon.ammo > 0f)
			{
				if (shootHeld && shootTime == 0f)
				{
					recoilTime = 0.05f;
					player.axlWeapon.axlShoot(player);
				}
				if (player.axlLoadout.flameBurnerAlt == 0)
				{
					if (altShootHeld && shootTime == 0f && player.weapon.altShootTime == 0f)
					{
						recoilTime = 0.2f;
						player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
						player.axlWeapon.shootTime = 0.5f;
					}
				}
				else if (altShootHeld && shootTime == 0f && player.weapon.altShootTime == 0f)
				{
					recoilTime = 0.2f;
					player.axlWeapon.axlShoot(player, AxlBulletType.AltFire);
				}
			}
			if (player.weapon is DNACore &&
				charState.canShoot() && player.weapons[player.weaponSlot] is AxlWeapon realWeapon
				&& shootPressed && shootTime == 0f
			) {
				if (ctfFlag != null) {
					Global.level.gameMode.setHUDErrorMessage(player, "Cannot transform with flag");
				}
				/*else if (player.scrap < 1) {
					Global.level.gameMode.setHUDErrorMessage(player, "Transformation requires 1 metal");
				} else if (isStealthMode() && !Global.level.isHyperDM()) {
					Global.level.gameMode.setHUDErrorMessage(player, "Cannot transform as Hyper Axl");
				}*/
				else {
					//player.scrap--;
					realWeapon.axlShoot(player);
				}
			}
		}
		Helpers.decrementTime(ref recoilTime);
		gaeaDestroyedThisFrame = false;
		if (!isRevving && !iceGattlingSound.destroyed)
		{
			iceGattlingSound.stopRev(revTime);
		}
		else
		{
			iceGattlingSound.play();
		}
		if (player.axlWeapon is IceGattling)
		{
			if (isRevving)
			{
				RPC.playerToggle.sendRpc(player.id, RPCToggleType.StartRev);
			}
			else
			{
				RPC.playerToggle.sendRpc(player.id, RPCToggleType.StopRev);
			}
		}
		else if (revTime > 0f)
		{
			RPC.playerToggle.sendRpc(player.id, RPCToggleType.StopRev);
		}
		if (!altRayGunHeld)
		{
			rayGunAltProj?.destroySelf();
			rayGunAltProj = null;
		}
		if (!altPlasmaGunHeld)
		{
			plasmaGunAltProj?.destroySelf();
			plasmaGunAltProj = null;
		}
	}

	public float getAimBackwardsAmount()
	{
		Point bulletDir = getAxlBulletDir();
		float num = ((getShootXDir() != 1) ? 180 : 0);
		float bulletAngle = bulletDir.angle;
		if (bulletAngle > 180f)
		{
			bulletAngle = 360f - bulletAngle;
		}
		return Helpers.clamp01(Helpers.clampMin0(MathF.Abs(num - bulletAngle) - 90f) / 90f);
	}

	public void updateAxlAim() {
		if (Global.level.gameMode.isOver || isAnyZoom() || sniperMissileProj != null) {
			resetToggle();
		}
		if (Global.level.gameMode.isOver) {
			return;
		}
		if (isZooming()) {
			if (!isZoomingIn && !isZoomingOut) {
				updateAxlScopePos();
			} else if (isZoomingIn) {
				player.axlScopeCursorWorldPos = Point.lerp(player.axlScopeCursorWorldPos, player.axlScopeCursorWorldLerpPos, Global.spf * 15f);
				if (player.axlScopeCursorWorldPos.distanceTo(player.axlScopeCursorWorldLerpPos) < 1f) {
					player.axlScopeCursorWorldPos = player.axlScopeCursorWorldLerpPos;
					isZoomingIn = false;
				}
			} else if (isZoomingOut) {
				Point destPos = player.axlZoomOutCursorDestPos;
				player.axlScopeCursorWorldPos = Point.lerp(player.axlScopeCursorWorldPos, destPos, Global.spf * 15f);
				float num = player.axlScopeCursorWorldPos.distanceTo(destPos);
				if (num < 50f && !isZoomOutPhase1Done) {
					isZoomOutPhase1Done = true;
				}
				if (num < 1f) {
					player.axlScopeCursorWorldPos = destPos;
					isZoomingOut = false;
					isZoomOutPhase1Done = false;
					_zoom = false;
					hyperAxlStillZoomed = false;
				}
			}
		} else if (player.isAI) {
			updateAxlCursorPos();
		} else if (Options.main.axlAimMode == 2) {
			updateAxlCursorPos();
			axlCursorTargetDirectional = getLockOnTarget();
		} else if (Options.main.axlAimMode == 1) {
			updateAxlAngularAim();
			axlCursorTargetDirectional = getLockOnTarget();
		} else {
			updateAxlDirectionalAim();
		}
	}

	public void updateAxlAngularAim() {
		Point aimDir = new Point(0f, 0f);
		bool aimUp = player.input.isHeld("aimangleup", player);
		bool aimDown = player.input.isHeld("aimangledown", player);
		bool pressUp = player.input.isPressed("aimangleup", player);
		bool pressDown = player.input.isPressed("aimangledown", player);
		if (aimUp && aimDown) {
			aimUp = false;
			aimDown = false;
		}
		if (pressUp && pressDown) {
			pressUp = false;
			pressDown = false;
		}
		if (angularAimCooldown > 0) {
			angularAimCooldown -= 1;
			if (!pressUp && !pressDown) {
				aimUp = false;
				aimDown = false;
			}
		}
		if ((aimUp || aimDown) && canUpdateAimAngle()) {
			angularAimCooldown = Options.main.angularSensitivity;
		}
		if (player.input.isPressed("aimanglereset", player)) {
			aimIncrement = 0;
		}
		else if (canUpdateAimAngle()) {
			if (aimUp) {
				aimIncrement -= 1;
				if (aimIncrement <= -4) {
					aimIncrement = -4;
				}
			} else if (aimDown) {
				aimIncrement += 1;
				if (aimIncrement > 4) {
					aimIncrement = 4;
				}
			}
		}
		if (aimDir.magnitude < 10f) {
			float aimAngle = aimIncrement * 22.5f;
			if (aimAngle > 89.5) {
				aimAngle = 89.5f;
			} else if (aimAngle < -89.5) {
				aimAngle = -89.5f;
			}

			Point dir = new Point(Helpers.cosd(aimAngle), Helpers.sind(aimAngle));
			aimDir = new Point(dir.x * (float)xDir * 100f, dir.y * 100f);
		}
		if (charState is WallSlide) {
			if (xDir == -1 && aimDir.x < 0f) {
				aimDir.x *= -1f;
			}
			if (xDir == 1 && aimDir.x > 0f) {
				aimDir.x *= -1f;
			}
			wasUsing2Handed = false;
			aimingBackwardsLastFrame = false;
		} else if (player.input.isAimingBackwards(player)) {
			AxlWeapon axlWeapon = player.axlWeapon;
			if (axlWeapon == null || !axlWeapon.isTwoHanded(includeDoubleBullet: false)) {
				if (wasUsing2Handed) {
					xDir *= -1;
				}
				if (Math.Sign(aimDir.x) == Math.Sign(xDir)) {
					aimDir.x *= -1f;
				}
				wasUsing2Handed = false;
			} else {
				if (!aimingBackwardsLastFrame || !wasUsing2Handed) {
					xDir *= -1;
				}
				int inputDir = (int)player.input.checkXDir(player);
				if (inputDir != 0) {
					xDir = -inputDir;
				}
				if (Math.Sign(aimDir.x) != Math.Sign(xDir)) {
					aimDir.x *= -1;
				}
				wasUsing2Handed = true;
			}
			aimingBackwardsLastFrame = true;
		} else {
			if (aimingBackwardsLastFrame && wasUsing2Handed) {
				xDir *= -1;
				if (Math.Sign(aimDir.x) != Math.Sign(xDir)) {
					aimDir.x *= -1;
				}
			}
			aimingBackwardsLastFrame = false;
			wasUsing2Handed = false;
		}
		float yOff = -24f;
		float xOff = 0;
		if (charState is Crouch) {
			yOff = -16f;
		}
		player.axlCursorPos = new Point(
			pos.x + xOff + aimDir.x - Global.level.camX,
			pos.y + yOff + aimDir.y - Global.level.camY
		);
	}

	public void updateAxlDirectionalAim() {
		if (player.input.isCursorLocked(player)) {
			Point worldCursorPos = pos.add(lastDirToCursor);
			player.axlCursorPos = worldCursorPos.addxy(0f - Global.level.camX, 0f - Global.level.camY);
			lockOn();
			lastAimXDir = xDir;
		} else {
			if (charState is Assassinate) {
				return;
			}
			Point aimDir = new Point(0f, 0f);
			if (Options.main.aimAnalog) {
				aimDir.x = Input.aimX;
				aimDir.y = Input.aimY;
			}
			bool aimLeft = player.input.isHeld("aimleft", player);
			bool aimRight = player.input.isHeld("aimright", player);
			bool aimUp = player.input.isHeld("aimup", player);
			bool aimDown = player.input.isHeld("aimdown", player);

			if (!aimLeft && !aimRight &&
				!Options.main.axlSeparateAimDownAndCrouch &&
				aimDown &&
				(charState is Crouch || charState is Idle) &&
				!player.input.isHeld("axlcrouch2", player)
			) {
				aimDown = false;
			}
			if (aimDir.magnitude < 10f) {
				if (aimLeft && aimRight) {
					aimDir.x = xDir * 100f;
				} else if (aimLeft) {
					aimDir.x = -100f;
				} else if (aimRight) {
					aimDir.x = 100f;
				}
				if (aimUp) {
					aimDir.y = -100f;
				}
				if (aimDown) {
					aimDir.y = 100f;
				}
			}
			if (aimDir.magnitude < 10f) {
				aimDir = new Point(xDir * 100, 0f);
			}
			//aimingBackwards = player.input.isAimingBackwards(player);
			//int aimBackwardsMod = 1;
			bool aimSnap = xDir != lastAimXDir && aimDir.y == 0 && lastDirYDir == 0;
			lastDirYDir = (int)aimDir.y;
			// ------------------
			// Backwards Aim
			if (charState is WallSlide) {
				if (xDir == -1 && aimDir.x < 0f) {
					aimDir.x *= -1f;
				}
				if (xDir == 1 && aimDir.x > 0f) {
					aimDir.x *= -1f;
				}
				wasUsing2Handed = false;
				aimingBackwardsLastFrame = false;
			} else if (player.input.isAimingBackwards(player)) {
				AxlWeapon axlWeapon = player.axlWeapon;
				if (axlWeapon == null || !axlWeapon.isTwoHanded(includeDoubleBullet: false)) {
					if (wasUsing2Handed) {
						xDir *= -1;
					}
					if (Math.Sign(aimDir.x) == Math.Sign(xDir)) {
						aimDir.x *= -1f;
					}
					wasUsing2Handed = false;
				} else {
					if (!aimingBackwardsLastFrame || !wasUsing2Handed) {
						xDir *= -1;
						aimSnap = true;
					}
					int inputDir = (int)player.input.checkXDir(player);
					if (inputDir != 0) {
						xDir = -inputDir;
					}
					if (Math.Sign(aimDir.x) != Math.Sign(xDir)) {
						aimDir.x *= -1;
					}
					wasUsing2Handed = true;
				}
				aimingBackwardsLastFrame = true;
			} else {
				if (aimingBackwardsLastFrame && wasUsing2Handed) {
					xDir *= -1;
					if (Math.Sign(aimDir.x) != Math.Sign(xDir)) {
						aimDir.x *= -1;
					}
					aimSnap = true;
				}
				aimingBackwardsLastFrame = false;
				wasUsing2Handed = false;
			}
			// ------------------
			float xOff = 0f;
			float yOff = -24f;
			if (charState is Crouch) {
				yOff = -16f;
			}
			if (charState is Dash || charState is AirDash) {
				xOff = 15 * xDir;
			}
			// Normalize cursor pos.
			Point dir = new Point(Helpers.cosd(aimDir.angle), Helpers.sind(aimDir.angle));
			aimDir = new Point(dir.x * 100f, dir.y * 100f);
			float angleDir = aimDir.angle;

			// For Auto Aim.
			if (lockOn()) {
				Point tempAimDir = (player.axlLockOnCursorPos - getCenterPos());
				float currentAngle = angleDir;

				float newAutoAimAngle = tempAimDir.angle;
				player.axlCursorPos = new Point(
					pos.x + tempAimDir.x - Global.level.camX,
					pos.y + tempAimDir.y - Global.level.camY
				);

				float anglediff = (currentAngle - newAutoAimAngle + 180) % 360 - 180;

				if (anglediff > 22.5) {
					newAutoAimAngle = (currentAngle - 22.5f) % 360f;
				} else if (anglediff < -22.5) {
					newAutoAimAngle = (currentAngle + 22.5f) % 360f;
				}

				Point angledir = new Point(Helpers.cosd(newAutoAimAngle), Helpers.sind(newAutoAimAngle));
				aimDir = new Point(angledir.x * 100f, angledir.y * 100f);
				axlCursorTarget = null;
			}

			if (aimDir.angle > 268 && aimDir.angle < 272) {
				if (axlXDir == 1) {
					aimDir = new Point(Helpers.cosd(272), Helpers.sind(272));
					aimDir = new Point(aimDir.x * 100f, aimDir.y * 100f);
				}
				if (axlXDir == -1) {
					aimDir = new Point(Helpers.cosd(268), Helpers.sind(268));
					aimDir = new Point(aimDir.x * 100f, aimDir.y * 100f);
				}
			}
			if (aimDir.angle > 88 &&  aimDir.angle < 92) {
				if (axlXDir == 1) {
					aimDir = new Point(Helpers.cosd(92), Helpers.sind(92));
					aimDir = new Point(aimDir.x * 100f, aimDir.y * 100f);
				}
				if (axlXDir == -1) {
					aimDir = new Point(Helpers.cosd(88), Helpers.sind(88));
					aimDir = new Point(aimDir.x * 100f, aimDir.y * 100f);
				}
			}

			// Aim smoothing.
			if (!Options.main.aimAnalog && !aimSnap) {
				aimDir = Point.lerp(oldDirectionalPos, aimDir, Global.spf * 15f);
			}
			// Assign Axl cursor pos.
			player.axlCursorPos = new Point(
				pos.x + xOff * (float)xDir + aimDir.x - Global.level.camX,
				pos.y + yOff + aimDir.y - Global.level.camY
			);

			oldDirectionalPos = aimDir;
			lastDirToCursor = pos.directionTo(player.axlCursorWorldPos);
			lastAimXDir = xDir;
		}
	}

	public bool canUpdateAimAngle()
	{
		if (shootTime > 0f)
		{
			return true;
		}
		if (!(charState is LadderClimb) && !(charState is LadderEnd))
		{
			return canChangeDir();
		}
		return false;
	}

	public Character getLockOnTarget(bool isAutoAim = false)
	{
		Character newTarget = null;
		foreach (Player enemy in Global.level.players)
		{
			if (enemy.character != null && enemy.character.canBeDamaged(player.alliance, player.id, null) && enemy.character.pos.distanceTo(pos) < 150f && !enemy.character.isStealthy(player.alliance))
			{
				float distPercent = 1f - enemy.character.pos.distanceTo(pos) / 150f;
				Point dirToEnemy = getAxlBulletPos().directionTo(enemy.character.getAimCenterPos());
				Point dirToCursor = getAxlBulletPos().directionTo(player.axlGenericCursorWorldPos);
				float angleToEnemy = dirToEnemy.angleWith(dirToCursor);
				float farAngle = 33.75f;
				float closeAngle = 90;
				float maxAngle = farAngle + distPercent * (closeAngle - farAngle);
				if (isAutoAim) {
					farAngle = 22.5f;
					closeAngle = 67.5f;
					maxAngle = farAngle + distPercent * (closeAngle - farAngle);
				}
				if (angleToEnemy <= maxAngle) {
					return enemy.character;
				}
			}
		}
		return newTarget;
	}

	public bool lockOn()
	{
		Point? lockOnPoint = null;
		IDamagable prevTarget = axlCursorTarget;
		axlCursorTarget = null;
		axlHeadshotTarget = null;
		player.assassinCursorPos = null;
		axlCursorTargetDirectional = getLockOnTarget();

		if (charState is InRideArmor) {
			return false;
		}
		if (!Options.main.lockOnSound ||
			Options.main.axlAimMode != 0 ||
			isZooming() ||
			(player.isDisguisedAxl && !player.isAxl && !(player.axlWeapon is AssassinBullet)) ||
			(player.isDisguisedAxl && player.axlWeapon is UndisguiseWeapon) || player.input.isCursorLocked(player))
		{
			return false;
		}
		axlCursorTarget = axlCursorTargetDirectional;
		//axlCursorTargetDirectional = null;

		/*if (axlCursorTarget != null && prevTarget == null && player.isMainPlayer && targetSoundCooldown == 0f) {
			Global.playSound("axlTarget", playIfExists: false);
			targetSoundCooldown = Global.spf;
		}*/
		if (axlCursorTarget != null) {
			player.axlLockOnCursorPos = (axlCursorTarget as Character).getAimCenterPos();
			lockOnPoint = player.axlLockOnCursorPos.addxy(0f - Global.level.camX, 0f - Global.level.camY);
			if (player.axlWeapon is AssassinBullet) {
				player.assassinCursorPos = lockOnPoint;
			}
			return true;
		}
		return false;;
	}

	public void updateAxlScopePos()
	{
		float aimThreshold = 5f;
		bool axisXMoved = false;
		bool axisYMoved = false;
		float distFromNormal = Options.main.aimSensitivity - 0.5f;
		float sensitivity = 1f;
		sensitivity = ((!(distFromNormal > 0f)) ? (sensitivity + distFromNormal * 1.75f) : (sensitivity + distFromNormal * 7.5f));
		if (Input.aimX > aimThreshold && Input.aimX >= Input.lastAimX)
		{
			player.axlScopeCursorWorldPos.x += Global.spf * 298f * (Input.aimX / 100f) * sensitivity;
			axisXMoved = true;
		}
		else if (Input.aimX < 0f - aimThreshold && Input.aimX <= Input.lastAimX)
		{
			player.axlScopeCursorWorldPos.x -= Global.spf * 298f * (MathF.Abs(Input.aimX) / 100f) * sensitivity;
			axisXMoved = true;
		}
		if (Input.aimY > aimThreshold && Input.aimY >= Input.lastAimY)
		{
			player.axlScopeCursorWorldPos.y += Global.spf * 298f * (Input.aimY / 100f) * sensitivity;
			axisYMoved = true;
		}
		else if (Input.aimY < 0f - aimThreshold && Input.aimY <= Input.lastAimY)
		{
			player.axlScopeCursorWorldPos.y -= Global.spf * 298f * (MathF.Abs(Input.aimY) / 100f) * sensitivity;
			axisYMoved = true;
		}
		string aimUpControl = "aimup";
		string aimDownControl = "aimdown";
		string aimLeftControl = "aimleft";
		string aimRightControl = "aimright";

		if (Options.main.axlAimMode == 1) {
			aimUpControl = "up";
			aimDownControl = "down";
			aimLeftControl = "left";
			aimRightControl = "right";

		}
		if (!axisXMoved)
		{
			if (player.input.isHeld(aimLeftControl, player))
			{
				player.axlScopeCursorWorldPos.x -= Global.spf * 200f * sensitivity;
				axisXMoved = true;
			}
			else if (player.input.isHeld(aimRightControl, player))
			{
				player.axlScopeCursorWorldPos.x += Global.spf * 200f * sensitivity;
				axisXMoved = true;
			}
		}
		if (!axisYMoved)
		{
			if (player.input.isHeld(aimUpControl, player))
			{
				player.axlScopeCursorWorldPos.y -= Global.spf * 200f * sensitivity;
				axisYMoved = true;
			}
			else if (player.input.isHeld(aimDownControl, player))
			{
				player.axlScopeCursorWorldPos.y += Global.spf * 200f * sensitivity;
				axisYMoved = true;
			}
		}
		if (!Menu.inMenu && !player.isAI && Options.main.useMouseAim)
		{
			player.axlScopeCursorWorldPos.x += Input.mouseDeltaX * 0.125f * sensitivity;
			player.axlScopeCursorWorldPos.y += Input.mouseDeltaY * 0.125f * sensitivity;
		}
		if (!Options.main.useMouseAim && Options.main.lockOnSound)
		{
			Character target = null;
			float bestDist = float.MaxValue;
			foreach (Player enemy in Global.level.players)
			{
				if (enemy.character != null && enemy.character.canBeDamaged(player.alliance, player.id, null) && !enemy.character.isStealthy(player.alliance))
				{
					float cursorDist = enemy.character.getAimCenterPos().distanceTo(player.axlScopeCursorWorldPos);
					if (cursorDist < bestDist)
					{
						bestDist = cursorDist;
						target = enemy.character;
					}
				}
			}
			if (target != null && bestDist < 25f)
			{
				player.axlScopeCursorWorldPos = Point.lerp(player.axlScopeCursorWorldPos, target.getAimCenterPos(), Global.spf * 5f);
			}
		}
		_ = player.isAI;
		Point centerPos = getAimCenterPos();
		if (player.axlScopeCursorWorldPos.distanceTo(centerPos) > player.zoomRange)
		{
			player.axlScopeCursorWorldPos = centerPos.add(centerPos.directionTo(player.axlScopeCursorWorldPos).normalize().times(player.zoomRange));
		}
		getMouseTargets();
	}

	public void getMouseTargets()
	{
		axlCursorTarget = null;
		axlHeadshotTarget = null;
		int cursorSize = 1;
		Shape shape = new Rect(player.axlGenericCursorWorldPos.x - (float)cursorSize, player.axlGenericCursorWorldPos.y - (float)cursorSize, player.axlGenericCursorWorldPos.x + (float)cursorSize, player.axlGenericCursorWorldPos.y + (float)cursorSize).getShape();
		CollideData hit = Global.level.checkCollisionsShape(shape, new List<GameObject> { this }).FirstOrDefault((CollideData c) => c.gameObject is IDamagable);
		if (hit != null)
		{
			IDamagable target = hit.gameObject as IDamagable;
			if (target.canBeDamaged(player.alliance, player.id, null))
			{
				axlCursorTarget = target;
			}
		}
		foreach (Player enemy in Global.level.players)
		{
			if (enemy.character != null && enemy.character.canBeDamaged(player.alliance, player.id, null) && enemy.character.getHeadPos().HasValue && player.axlGenericCursorWorldPos.distanceTo(enemy.character.getHeadPos().Value) < headshotRadius)
			{
				axlCursorTarget = enemy.character;
				axlHeadshotTarget = enemy.character;
			}
		}
	}

	public void updateAxlCursorPos() {
		float aimThreshold = 5f;
		bool axisXMoved = false;
		bool axisYMoved = false;
		float distFromNormal = Options.main.aimSensitivity - 0.5f;
		float sensitivity = 1f;
		sensitivity = ((!(distFromNormal > 0f)) ? (sensitivity + distFromNormal * 1.75f) : (sensitivity + distFromNormal * 7.5f));
		if (Input.aimX > aimThreshold && Input.aimX >= Input.lastAimX) {
			player.axlCursorPos.x += Global.spf * 298f * (Input.aimX / 100f) * sensitivity;
			axisXMoved = true;
		} else if (Input.aimX < 0f - aimThreshold && Input.aimX <= Input.lastAimX) {
			player.axlCursorPos.x -= Global.spf * 298f * (MathF.Abs(Input.aimX) / 100f) * sensitivity;
			axisXMoved = true;
		}
		if (Input.aimY > aimThreshold && Input.aimY >= Input.lastAimY) {
			player.axlCursorPos.y += Global.spf * 298f * (Input.aimY / 100f) * sensitivity;
			axisYMoved = true;
		} else if (Input.aimY < 0f - aimThreshold && Input.aimY <= Input.lastAimY) {
			player.axlCursorPos.y -= Global.spf * 298f * (MathF.Abs(Input.aimY) / 100f) * sensitivity;
			axisYMoved = true;
		}
		if (!axisXMoved) {
			if (player.input.isHeld("aimleft", player)) {
				player.axlCursorPos.x -= Global.spf * 200f * sensitivity;
			} else if (player.input.isHeld("aimright", player)) {
				player.axlCursorPos.x += Global.spf * 200f * sensitivity;
			}
		}
		if (!axisYMoved) {
			if (player.input.isHeld("aimup", player)) {
				player.axlCursorPos.y -= Global.spf * 200f * sensitivity;
			} else if (player.input.isHeld("aimdown", player)) {
				player.axlCursorPos.y += Global.spf * 200f * sensitivity;
			}
		}
		if (!Menu.inMenu && !player.isAI) {
			if (Options.main.useMouseAim) {
				player.axlCursorPos.x += Input.mouseDeltaX * 0.125f * sensitivity;
				player.axlCursorPos.y += Input.mouseDeltaY * 0.125f * sensitivity;
			}
			player.axlCursorPos.x = Helpers.clamp(player.axlCursorPos.x, 0f, Global.viewScreenW);
			player.axlCursorPos.y = Helpers.clamp(player.axlCursorPos.y, 0f, Global.viewScreenH);
		}
		if (isWarpIn()) {
			player.axlCursorPos = getCenterPos().addxy(
				0f - Global.level.camX + (float)(50 * xDir), 0f - Global.level.camY
			);
		}
		getMouseTargets();
	}

	public bool isAxlLadderShooting()
	{
		if (player.weapon is AssassinBullet)
		{
			return false;
		}
		if (recoilTime > 0f)
		{
			return true;
		}
		bool canShoot = charState.canShoot() && !player.weapon.noAmmo() && player.axlWeapon != null && !player.axlWeapon.isTwoHanded(includeDoubleBullet: true) && shootTime == 0f;
		if (player.input.isHeld("shoot", player) && canShoot)
		{
			return true;
		}
		return false;
	}

	public void renderAxl()
	{
		if (!ownedByLocalPlayer)
		{
			if (shouldDrawArmBS.getValue())
			{
				drawArm(netArmAngle);
			}
			if (isNonOwnerZoom)
			{
				Color laserColor = new Color(byte.MaxValue, 0, 0, 160);
				DrawWrappers.DrawLine(nonOwnerScopeStartPos.x, nonOwnerScopeStartPos.y, nonOwnerScopeEndPos.x, nonOwnerScopeEndPos.y, laserColor, 2f, 1000000L);
				DrawWrappers.DrawCircle(nonOwnerScopeEndPos.x, nonOwnerScopeEndPos.y, 2f, filled: true, laserColor, 1f, 1000000L);
			}
			return;
		}
		drawAxlCursor();
		if (player.axlWeapon != null)
		{
			netArmAngle = getShootAngle();
		}
		float angleOffset = 0f;
		if (recoilTime > 0.1f)
		{
			angleOffset = (0.2f - recoilTime) * 50f;
		}
		else if (recoilTime < 0.1f && recoilTime > 0f)
		{
			angleOffset = (0.1f - (0.1f - recoilTime)) * 50f;
		}
		angleOffset *= (float)(-axlXDir);
		netArmAngle += angleOffset;
		if (charState is DarkHoldState dhs)
		{
			netArmAngle = dhs.lastArmAngle;
		}
		if (charState is LadderClimb)
		{
			if (isAxlLadderShooting())
			{
				xDir = ((!(pos.x > player.axlGenericCursorWorldPos.x)) ? 1 : (-1));
				changeSprite("axl_ladder_shoot", resetFrame: true);
			}
			else
			{
				changeSprite("axl_ladder_climb", resetFrame: true);
			}
		}
		if (shootTime > 0f && !muzzleFlash.isAnimOver())
		{
			muzzleFlash.xDir = axlXDir;
			muzzleFlash.visible = true;
			muzzleFlash.angle = netArmAngle;
			muzzleFlash.pos = getAxlBulletPos();
			if (muzzleFlash.sprite.name.StartsWith("axl_raygun_flash"))
			{
				muzzleFlash.xScale = 0.75f;
				muzzleFlash.yScale = 0.75f;
				muzzleFlash.setzIndex(zIndex - 2);
			}
			else
			{
				muzzleFlash.xScale = 1f;
				muzzleFlash.yScale = 1f;
				muzzleFlash.setzIndex(zIndex + 200);
			}
		}
		else
		{
			muzzleFlash.visible = false;
		}
		if (shouldDrawArm())
		{
			drawArm(netArmAngle);
		}
		if (Global.showHitboxes)
		{
			Point bulletPos = getAxlBulletPos();
			DrawWrappers.DrawLine(bulletPos.x, bulletPos.y, player.axlGenericCursorWorldPos.x, player.axlGenericCursorWorldPos.y, Color.Magenta, 1f, 1L);
		}
	}

	public void drawAxlCursor()
	{
		if (player.isAI || !ownedByLocalPlayer || Global.level.gameMode.isOver || (isZooming() && !isZoomOutPhase1Done))
		{
			return;
		}
		if (Options.main.useMouseAim || Global.showHitboxes)
		{
			if (Options.main.showAimLaser && shouldDrawArm()) {
				drawAxlAimOutLine();
			}
			drawBloom();
			Global.sprites["axl_cursor"].draw(0, player.axlCursorWorldPos.x, player.axlCursorWorldPos.y, 1, 1, null, 1f, 1f, 1f, 1L);
			RaycastHitData assassinHitPos = player.assassinHitPos;
			if (assassinHitPos != null && assassinHitPos.isHeadshot && player.weapon is AssassinBullet && Global.level.isTraining())
			{
				Global.sprites["hud_kill"].draw(0, player.axlCursorWorldPos.x, player.axlCursorWorldPos.y, 1, 1, null, 1f, 1f, 1f, 1L);
			}
		}
		if (Options.main.useMouseAim)
		{
			return;
		}
		if (player.axlWeapon != null &&
			(player.axlWeapon is AssassinBullet || player.input.isCursorLocked(player))
		) {
			Point bulletPos = getAxlBulletPos();
			float radius = 120f;
			float shootAngle = getShootAngle();
			float x = Helpers.cosd(shootAngle) * radius * (float)getShootXDir();
			float y = Helpers.sind(shootAngle) * radius * (float)getShootXDir();
			DrawWrappers.DrawLine(bulletPos.x, bulletPos.y, bulletPos.x + x, bulletPos.y + y, new Color(byte.MaxValue, 0, 0, 128), 2f, 1000000L);
			if (axlCursorTarget != null)
			{
				RaycastHitData assassinHitPos2 = player.assassinHitPos;
				if (assassinHitPos2 != null && assassinHitPos2.isHeadshot && player.weapon is AssassinBullet && Global.level.isTraining())
				{
					Global.sprites["hud_kill"].draw(0, player.axlLockOnCursorPos.x, player.axlLockOnCursorPos.y, 1, 1, null, 1f, 1f, 1f, 1L);
				}
			}
		}
		if (Options.main.axlAimMode == 0 && axlCursorTarget != null && !isAnyZoom()) {
			axlCursorAngle += Global.spf * 360f;
			if (axlCursorAngle > 360f)
			{
				axlCursorAngle -= 360f;
			}
			Global.sprites["axl_cursor_x7"].draw(0, player.axlLockOnCursorPos.x, player.axlLockOnCursorPos.y, 1, 1, null, 1f, 1f, 1f, 1L, null, axlCursorAngle);
		}
		else if (axlCursorTargetDirectional != null && !isAnyZoom()) {
			axlCursorAngle += Global.spf * 360f;
			if (axlCursorAngle > 360f) { axlCursorAngle -= 360f; }
			Point aimPos = axlCursorTargetDirectional.getAimCenterPos();

			Global.sprites["axl_cursor_x7"].draw(
				0,
				aimPos.x, aimPos.y,
				1, 1, null,
				0.75f, 1f, 1f,
				1L, null,
				axlCursorAngle
			);
		}
	}

	public void drawAxlAimOutLine() {
		Point bulletPos = getAxlBulletPos();
		Point aimPos = Point.createFromAngle(getShootAngle(true, true));
		Point cursorPos = player.axlGenericCursorWorldPos;
		aimPos = bulletPos + (aimPos * (MathF.Ceiling(bulletPos.distanceTo(cursorPos) - 15)));
		aimPos.x = MathF.Ceiling(aimPos.x);
		aimPos.y = MathF.Round(aimPos.y);

		Color laserColor = new Color(byte.MaxValue, 0, 0, 135);
		DrawWrappers.DrawLine(
			bulletPos.x,
			bulletPos.y,
			aimPos.x,
			aimPos.y,
			laserColor, 2f, zIndex - 1
		);
		DrawWrappers.DrawCircle(
			aimPos.x, aimPos.y,
			2, true, laserColor,
			1, zIndex - 1
		);
	}

	public void drawBloom()
	{
		Global.sprites["axl_cursor_top"].draw(0, player.axlCursorWorldPos.x, player.axlCursorWorldPos.y, 1, 1, null, 1f, 1f, 1f, 1L);
		Global.sprites["axl_cursor_bottom"].draw(0, player.axlCursorWorldPos.x, player.axlCursorWorldPos.y + 1f, 1, 1, null, 1f, 1f, 1f, 1L);
		Global.sprites["axl_cursor_left"].draw(0, player.axlCursorWorldPos.x, player.axlCursorWorldPos.y, 1, 1, null, 1f, 1f, 1f, 1L);
		Global.sprites["axl_cursor_right"].draw(0, player.axlCursorWorldPos.x + 1f, player.axlCursorWorldPos.y, 1, 1, null, 1f, 1f, 1f, 1L);
		Global.sprites["axl_cursor_dot"].draw(0, player.axlCursorWorldPos.x, player.axlCursorWorldPos.y, 1, 1, null, 1f, 1f, 1f, 1L);
	}

	public void drawArm(float angle, List<ShaderWrapper> shaders = null, bool drawOver = false)
	{
		long zIndex = base.zIndex - 1;
		bool twoHanded = false;
		Point gunArmOrigin;
		float localAngle;
		if (shaders == null) {
			shaders = getShaders();
		}

		if (charState is Assassinate)
		{
			gunArmOrigin = getAxlGunArmOrigin();
			Sprite axlArmSprite = getAxlArmSprite();
			float x = gunArmOrigin.x;
			float y = gunArmOrigin.y;
			int flipX = axlXDir;
			HashSet<RenderEffectType> renderEffectSet = getRenderEffectSet();
			long zOff = zIndex;
			if (drawOver) {
				zOff += 1;
			}
			localAngle = angle;
			axlArmSprite.draw(0, x, y, flipX, 1, renderEffectSet, 1f, 1f, 1f, zOff, shaders, localAngle);
			return;
		}
		if (player.axlWeapon != null &&
			player.axlWeapon.isTwoHanded(includeDoubleBullet: false)
		) {
			if (!drawOver) {
				zIndex = base.zIndex + 1;
			}
			twoHanded = true;
		}
		gunArmOrigin = getAxlGunArmOrigin();
		if (player.axlWeapon is DoubleBullet)
		{
			Point armPos = getDoubleBulletArmPos();
			if (shouldDraw())
			{
				Sprite obj = Global.sprites["axl_arm_pistol2"];
				float x2 = gunArmOrigin.x + armPos.x * (float)axlXDir;
				float y2 = gunArmOrigin.y + armPos.y;
				int flipX2 = axlXDir;
				HashSet<RenderEffectType> renderEffectSet2 = getRenderEffectSet();
				long zOff = zIndex + 100;
				if (drawOver) {
					zOff += 1;
				}
				localAngle = angle;
				obj.draw(
					0, x2, y2, flipX2, 1, renderEffectSet2,
					1f, 1f, 1f, zOff,
					shaders,
					localAngle, this
				);
			}
		}
		if (!shouldDraw())
		{
			return;
		}
		int frameIndex = 0;
		if (player.axlWeapon is IceGattling)
		{
			revIndex += revTime * Global.spf * 60f;
			if (revIndex >= 4f)
			{
				revIndex = 0f;
			}
			if (revTime > 0f)
			{
				frameIndex = (int)revIndex;
			}
		}
		if (player.axlWeapon is AxlBullet ab && ab.type == 1)
		{
			if (shootTime > 0f)
			{
				mcFrameTime += Global.spf;
				if (mcFrameTime > mcMaxFrameTime)
				{
					mcFrameTime = 0f;
					mcFrameIndex++;
					if (mcFrameIndex > 3)
					{
						mcFrameIndex = 0;
					}
				}
			}
			frameIndex = mcFrameIndex;
		}
		Sprite axlArmSprite2 = getAxlArmSprite();
		int num4 = frameIndex;
		float x3 = gunArmOrigin.x;
		float y3 = gunArmOrigin.y;
		int flipX3 = axlXDir;
		HashSet<RenderEffectType> renderEffectSet3 = getRenderEffectSet();
		long zOff2 = zIndex;
		if (drawOver) {
			zOff2 += 1;
			if (twoHanded) {
				zOff2 += 2;
			}
		}
		localAngle = angle;
		axlArmSprite2.draw(
			num4, x3, y3, flipX3, 1, renderEffectSet3,
			1f, 1f, 1f, zOff2,
			shaders,
			localAngle, this
		);
	}

	public bool shouldDrawArm()
	{
		if (charState is DarkHoldState dhs)
		{
			return dhs.shouldDrawAxlArm;
		}
		bool ladderClimb = false;
		if (charState is LadderClimb)
		{
			if (!isAxlLadderShooting())
			{
				ladderClimb = true;
			}
		}
		else if (charState is LadderEnd)
		{
			ladderClimb = true;
		}
		if (charState is HyperAxlStart ||
			isWarpIn() ||
			charState is Hurt ||
			charState is Die ||
			charState is Frozen ||
			charState is InRideArmor ||
			charState is DodgeRoll ||
			charState is Crystalized ||
			charState is VileMK2Grabbed ||
			charState is KnockedDown ||
			sprite.name.Contains("win") ||
			sprite.name.Contains("lose") ||
			ladderClimb ||
			charState is DeadLiftGrabbed ||
			charState is UPGrabbed ||
			charState is WhirlpoolGrabbed ||
			charState is InRideChaser ||
			charState is TacticalRoll
		) {
			return false;
		}
		return true;
	}

	public Point getAxlBulletDir()
	{
		/*
		Point origin = player.character.getAxlBulletPos();
		Point cursorPos = getCorrectedCursorPos();
		return origin.directionTo(cursorPos).normalize();
		*/
		float angle = getShootAngle(true);
		Point dir = new Point(Helpers.cosd(angle), Helpers.sind(angle));

		return dir.normalize();
	}

	public string getAxlArmSpriteName()
	{
		if (gaeaShield != null)
		{
			return "axl_arm_icegattling2";
		}
		if (!String.IsNullOrEmpty(player.axlWeapon?.sprite)) {
			return player.axlWeapon.sprite;
		} else if (
			player.weapons.Count > 0
			&& player.weapons[0] is AxlWeapon axlWP
			&& !String.IsNullOrEmpty(axlWP.sprite)
		) {
			return (player.weapons[0] as AxlWeapon).sprite;
		}
		return "axl_arm_pistol";
	}

	public Sprite getAxlArmSprite()
	{
		if (!ownedByLocalPlayer)
		{
			return Global.sprites[Global.spriteNames[netAxlArmSpriteIndex]];
		}
		return Global.sprites[getAxlArmSpriteName()];
	}

	public Point getCorrectedCursorPos()
	{
		if (player.axlWeapon == null)
		{
			return default(Point);
		}
		Point cursorPos = player.axlGenericCursorWorldPos;
		Point gunArmOrigin = getAxlGunArmOrigin();
		float minimumAimRange = getAxlArmSprite().frames[0].POIs[0].magnitude + 5f;
		if (gunArmOrigin.distanceTo(cursorPos) < minimumAimRange)
		{
			cursorPos = cursorPos.add(Point.createFromAngle(getShootAngle(ignoreXDir: true)).times(minimumAimRange));
		}
		return cursorPos;
	}

	public Point getAxlHitscanPoint(float maxRange)
	{
		return getAxlBulletPos().add(getAxlBulletDir().times(maxRange));
	}

	public Point getMuzzleOffset(float angle)
	{
		if (player.axlWeapon == null)
		{
			return default(Point);
		}
		Point muzzlePOI = getAxlArmSprite().frames[0].POIs[0];
		float horizontalOffY = 0f;
		float verticalOffX = (float)(-axlXDir) * Helpers.sind(angle) * muzzlePOI.y;
		float verticalOffY = (float)axlXDir * Helpers.cosd(angle) * muzzlePOI.y;
		return new Point(0f + verticalOffX, horizontalOffY + verticalOffY);
	}

	public Point getAxlBulletPos(int poiIndex = 0, bool isSecondShot = false)
	{
		if (player.axlWeapon == null)
		{
			return default(Point);
		}
		Point gunArmOrigin = getAxlGunArmOrigin();
		if (player.weapon is DoubleBullet doubleBullet && isSecondShot) {
			Point dbArmPos = getDoubleBulletArmPos();
			gunArmOrigin = gunArmOrigin.addxy(dbArmPos.x * (float)getAxlXDir(), dbArmPos.y);
		}
		Sprite sprite = getAxlArmSprite();
		Point angleDir = Point.createFromAngle(getShootAngle(ignoreXDir: true) + sprite.frames[0].POIs[poiIndex].angle * (float)axlXDir).times(sprite.frames[0].POIs[poiIndex].magnitude);
		return gunArmOrigin.addxy(angleDir.x, angleDir.y);
	}

	public Point getAxlScopePos()
	{
		if (player.axlWeapon == null)
		{
			return default(Point);
		}
		Point gunArmOrigin = getAxlGunArmOrigin();
		Sprite sprite = getAxlArmSprite();
		if (sprite.frames[0].POIs.Count < 2)
		{
			return default(Point);
		}
		Point angleDir = Point.createFromAngle(getShootAngle(ignoreXDir: true) + sprite.frames[0].POIs[1].angle * (float)axlXDir).times(sprite.frames[0].POIs[1].magnitude);
		return gunArmOrigin.addxy(angleDir.x, angleDir.y);
	}

	public float getShootAngle(bool ignoreXDir = false, bool ignoreRestrictions = false)
	{
		if (voltTornadoTime > 0f) {
			return -90 * getAxlXDir();
		}
		Point gunArmOrigin = getAxlGunArmOrigin();
		Point cursorPos = player.axlGenericCursorWorldPos;
		float angle = gunArmOrigin.directionTo(cursorPos).angle;
		decimal adjustedAngle = (decimal)gunArmOrigin.add(getMuzzleOffset(angle)).directionTo(cursorPos).angle;
		/*
		if (!ignoreRestrictions && isReverseShooting() && charState is Dash) {
			adjustedAngle += 180;
			adjustedAngle *= -1;
			adjustedAngle = adjustedAngle % 360;
		}
		*/
		if (axlXDir == -1 && !ignoreXDir) {
			adjustedAngle += 180;
		}
		decimal finalAngle = 0;
		if (player.weapon is SpiralMagnum && isZooming() && !isZoomOutPhase1Done) {
			finalAngle = adjustedAngle;
		} else {
			finalAngle = Math.Round((decimal)adjustedAngle / 22.5m) * 22.5m;
		}

		return (float)(finalAngle % 360m);
	}

	public bool isReverseShooting() {
		Point cursorPos = player.axlGenericCursorWorldPos;
		Point origin = getCenterPos();
		decimal angle = (decimal)origin.directionTo(cursorPos).angle;
		angle = Math.Round(angle / 22.5m) * 22.5m;

		if (axlXDir == 1 && angle < 260 && angle > 100) {
			return true;
		}
		if (axlXDir == -1 && (angle > 290 || angle < 80)) {
			return true;
		}
		return false;
	}

	public Point getTwoHandedOffset()
	{
		if (player.axlWeapon == null)
		{
			return default(Point);
		}
		if (player.axlWeapon.isTwoHanded(includeDoubleBullet: false))
		{
			if (player.axlWeapon is FlameBurner)
			{
				return new Point(-6f, 1f);
			}
			_ = player.axlWeapon is IceGattling;
			return new Point(-6f, 1f);
		}
		return default(Point);
	}

	public Point getAxlGunArmOrigin()
	{
		List<Point> pois = sprite.getCurrentFrame().POIs;
		Point offset = getTwoHandedOffset();
		if (pois.Count > 0)
		{
			return pos.addxy((offset.x + pois[0].x) * (float)axlXDir, pois[0].y + offset.y);
		}
		return pos.addxy((offset.x + 3f) * (float)axlXDir, -21f + offset.y);
	}

	public void addDNACore(Character hitChar)
	{
		if (player.ownedByLocalPlayer && player.isAxl && (!player.isAxl || !player.isDisguisedAxl) && !Global.level.is1v1() && (player.weapons.Count < 8 || Global.level.isTraining()))
		{
			int loopCount = 1;
			if (Global.debug && Global.debugDNACores && Global.level.isTraining())
			{
				loopCount = 4;
			}
			for (int i = 0; i < loopCount; i++)
			{
				DNACore dnaCoreWeapon = new DNACore(hitChar);
				dnaCoreWeapon.index = 250 - player.weapons.Count;
				player.weapons.Add(dnaCoreWeapon);
				player.savedDNACoreWeapons.Add(dnaCoreWeapon);
			}
		}
	}

	public int getAxlXDir()
	{
		if (player.axlWeapon != null && player.axlWeapon.isTwoHanded(includeDoubleBullet: false))
		{
			if (!(pos.x < player.axlGenericCursorWorldPos.x))
			{
				return -1;
			}
			return 1;
		}
		return xDir;
	}

	public void addTransformAnim()
	{
		transformAnim = new Anim(pos, "axl_transform", xDir, null, destroyOnEnd: true);
		playSound("transform");
		if (ownedByLocalPlayer)
		{
			Global.serverClient?.rpc(RPC.playerToggle, (byte)player.id, 0);
		}
	}

	public bool isWhiteAxl()
	{
		if (player.isAxl)
		{
			return whiteAxlTime > 0f;
		}
		return false;
	}

	public bool isStealthMode()
	{
		if (player.isAxl)
		{
			return isInvisible();
		}
		return false;
	}

	public bool isStealthModeSynced()
	{
		if (player.isAxl)
		{
			return isInvisibleBS.getValue();
		}
		return false;
	}

	public void updateStealthMode() {
		if (!Global.level.isHyperMatch()) {
			stealthAxlTime -= Global.spf;
		}
		stingChargeTime = 8f;
		if (stealthAxlTime <= 0) {
			stingChargeTime = 0;
			stealthAxlTime = 0;
		} else if (ownedByLocalPlayer) {
			Actor closestEnemy = Global.level.getClosestTarget(
				new Point (pos.x, pos.y), player.alliance,
				checkWalls: false, 80
			);
			if (closestEnemy != null) {
				stealthRevealTime = stealthRevealTimeMax;
				if (player.ping.HasValue) {
					int ping = player.ping.Value;
					if (ping > 400) {
						stealthRevealTime *= (float)ping / 400f;
					}
				}
			}
			// If not (still active) reload weapons.
			foreach (Weapon weapon in player.weapons) {
				// We check if ammo is bellow max and if it's not the main weapon.
				if (weapon is not AxlBullet 
					&& weapon is not DoubleBullet
					&& weapon.ammo < weapon.maxAmmo
					&& weapon.shootTime == 0
				) {
					// Reload happens here.
				    //  weapon.ammo += 0.25f * Global.spf;
					// If ammo is over the max by the reload we set it to max.
					if (weapon.ammo > weapon.maxAmmo) { weapon.ammo = weapon.maxAmmo; }
				}
			}
		}
	}

	public void updateWhiteAxlMode() {
		// Reduce time if not on a hypermatch.
		if (!Global.level.isHyperMatch()) {
			whiteAxlTime -= Global.spf;
		}
		// Check if Stealth has run out.
		if (whiteAxlTime <= 0) {
			whiteAxlTime = 0;
			removeAllAxlHypermodes();
			return; // This stops the function.
		}
		if (!player.isAxl && undisguiseTime <= 0) {
			updateAllAxlHypermodesTime();
		}
	}

	public void updateAllAxlHypermodesTime() {
		if (player.isVile) {
			isLastStand = true;
		} else if (player.isZero) {
			blackZeroTime = whiteAxlTime;
		} else if (player.isX) {
			if (!player.hasAnyArmor()) {
				player.setUltimateArmor(true);
				return;
			}
			for (int i = 0; i < 4; i++) {
				overclockTime[i] = overclockCooldownTime + whiteAxlTime;
			}
			if (!player.hasGoldenArmor()) {
				for (int i = 0; i < 4; i++) {
					player.setChipNum(0, remove: false);
				}
			}
		}
	}

	public void removeAllAxlHypermodes() {
		if (player.isVile) {
			isLastStand = false;
		} else if (player.isZero) {
			blackZeroTime = 0;
		} else if (player.isX) {
			if (!player.hasAnyArmor()) {
				player.setUltimateArmor(false);
				return;
			}
			for (int i = 0; i < 4; i++) {
				overclockTime[i] = overclockCooldownTime;
			}
			if (!player.hasGoldenArmor()) {
				for (int i = 0; i < 4; i++) {
					player.setChipNum(0, remove: true);
				}
			}
		}
	}

	public void getViralSigmaPossessTarget()
	{
		foreach (CollideData trigger in Global.level.getTriggerList(this, 0f, 0f, null))
		{
			if (trigger?.gameObject is Character chr && chr.canBeDamaged(player.alliance, player.id, 288) && chr.player.canBePossessed())
			{
				possessTarget = chr;
				maxPossessEnemyTime = 2f + Helpers.clampMax(numPossesses, 4f) * 0.5f;
				break;
			}
		}
	}

	public bool canPossess(Character target)
	{
		if (target == null || target.destroyed)
		{
			return false;
		}
		if (!target.player.canBePossessed())
		{
			return false;
		}
		foreach (CollideData trigger in Global.level.getTriggerList(this, 0f, 0f, null))
		{
			if (trigger.gameObject is Character chr && chr.canBeDamaged(player.alliance, player.id, 288) && target == chr)
			{
				return true;
			}
		}
		return false;
	}

	public void sigmaWeaponToggle() {
		if (!player.input.isPressed("weaponleft", player) && !player.input.isPressed("weaponright", player)) {
			return;
		}
		int sigmaWeaponSlot = 0;
		for (int i = 0; i < player.weapons.Count; i++) {
			if (player.weapons[i] is SigmaMenuWeapon) { sigmaWeaponSlot = i; }
		}
		int leftMaverick = sigmaWeaponSlot - 1;
		int rightMaverick =  sigmaWeaponSlot + 1;
		if (leftMaverick < 0) { leftMaverick = player.weapons.Count - 1; }
		if (rightMaverick >= player.weapons.Count) { rightMaverick = 0; }

		if (sigmaWeaponSlot != 1) {
			(leftMaverick, rightMaverick) = (rightMaverick, leftMaverick);
		}

		if (player.input.isPressed("weaponleft", player)) {
			if (player.weaponSlot != leftMaverick) {
				player.weaponSlot = leftMaverick;
			} else {
				player.weaponSlot = sigmaWeaponSlot;
			}
		}
		if (player.input.isPressed("weaponright", player)) {
			if (player.weaponSlot != rightMaverick) {
				player.weaponSlot = rightMaverick;
			} else {
				player.weaponSlot = sigmaWeaponSlot;
			}
		}
		if (player.isStriker() && player.weaponSlot != sigmaWeaponSlot) {
			if (player.weapons[player.weaponSlot] is MaverickWeapon mvwp && mvwp.cooldown > 0) {
				player.weaponSlot = sigmaWeaponSlot;
			}
		}
		if (player.isSummoner() && player.weaponSlot != sigmaWeaponSlot) {
			if (player.weapons[player.weaponSlot] is MaverickWeapon mvwp && mvwp.shootTime > 0) {
				player.weaponSlot = sigmaWeaponSlot;
			}
		}

		player.changeWeaponSlot(player.weaponSlot);
	}

	public bool isSigmaShooting()
	{
		if (!sprite.name.Contains("_shoot_"))
		{
			return sprite.name.EndsWith("_shoot");
		}
		return true;
	}

	public void preUpdateSigma()
	{
		bool isSummoner = player.isSummoner();
		bool isPuppeteer = player.isPuppeteer();
		bool isStriker = player.isStriker();
		bool isTagTeam = player.isTagTeam();

		if (ownedByLocalPlayer && isPuppeteer && player.weapons.Count >= 1 && player.weapons.Count <= 3) {
			if (Options.main.puppeteerHold == 1) {
				if (!player.input.isHeld("weaponleft", player) && !player.input.isHeld("weaponright", player)) {
					player.changeToSigmaSlot();
				}
				player.changeWeaponControls();
			} else if (Options.main.puppeteerHold == 2 && player.weapons.Count >= 2) {
				sigmaWeaponToggle();
			} else {
				player.changeWeaponControls();
			}
		}
		else if (ownedByLocalPlayer
			&& (isSummoner || isStriker)
			&& player.weapons.Count == 3
			&& Options.main.summonerContolMode == 1
		) {
			sigmaWeaponToggle();
		}
		else {
			player.changeWeaponControls();
		}

		if (invulnTime > 0f)
		{
			return;
		}
		bool shootPressed = player.input.isPressed("shoot", player);
		bool spcPressed = player.input.isPressed("special1", player);
		if (ctfFlag != null)
		{
			shootPressed = false;
			spcPressed = false;
		}
		if (isPuppeteer)
		{
			if (player.weapon is MaverickWeapon mw4 && mw4.maverick != null)
			{
				if (mw4.maverick.aiBehavior != MaverickAIBehavior.Control && !(mw4.maverick.state is MExit))
				{
					becomeMaverick(mw4.maverick);
				}
			}
			else if (player.currentMaverick != null)
			{
				becomeSigma(pos, xDir);
			}
		}

		if (player.mavericks.Count > 0
			&& grounded && player.input.isHeld("down", player)
			&& (isPuppeteer || isSummoner) && !(charState is IssueGlobalCommand)
		) {
			if (player.input.isPressed("special2", player))
			{
				Global.level.gameMode.hudErrorMsgTime = 0f;
				if (player.currentMaverickCommand == MaverickAIBehavior.Defend)
				{
					player.currentMaverickCommand = MaverickAIBehavior.Follow;
					Global.level.gameMode.setHUDErrorMessage(player, "Issued follow command.", playSound: false);
				}
				else
				{
					player.currentMaverickCommand = MaverickAIBehavior.Defend;
					Global.level.gameMode.setHUDErrorMessage(player, "Issued hold position command.", playSound: false);
				}
				foreach (Maverick maverick2 in player.mavericks)
				{
					maverick2.aiBehavior = player.currentMaverickCommand;
				}
				changeState(new IssueGlobalCommand(), forceChange: true);
			}
		}
		else if (player.mavericks.Count > 0 && grounded && player.input.isHeld("up", player)
			&& (isPuppeteer || isSummoner) && !(charState is IssueGlobalCommand)
			&& player.input.isPressed("special2", player)
		) {
			foreach (Maverick maverick3 in player.mavericks)
			{
				maverick3.changeState(new MExit(maverick3.pos, isRecall: true), ignoreCooldown: true);
			}
			changeState(new IssueGlobalCommand(), forceChange: true);
		}
		if (player.mavericks.Count > 0
			&& grounded && (player.input.isHeld("right", player) || player.input.isHeld("left", player))
			&& isSummoner && !(charState is IssueGlobalCommand)
			&& player.input.isPressed("special2", player)
		) {
			Global.level.gameMode.hudErrorMsgTime = 0f;
			player.currentMaverickCommand = MaverickAIBehavior.Attack;
			Global.level.gameMode.setHUDErrorMessage(player, "Issued attack-move command.", playSound: false);
			foreach (Maverick maverick4 in player.mavericks)
			{
				maverick4.aiBehavior = player.currentMaverickCommand;
				maverick4.attackDir = xDir;
			}
			changeState(new IssueGlobalCommand(), forceChange: true);
		}
		if (player.currentMaverick == null && !isTagTeam && player.weapon is MaverickWeapon mw3 && (!isStriker || mw3.cooldown == 0f) && (shootPressed || spcPressed))
		{
			if (mw3.maverick == null)
			{
				if (canAffordMaverick(mw3))
				{
					if ((!(charState is Idle) && !(charState is Run) && !(charState is Crouch)) || (isStriker && player.mavericks.Count > 0))
					{
						return;
					}
					/*
					if (isPuppeteer && !mw3.summonedOnce) {
						player.maxHealth += 2;
						player.health += 2;
					}
					*/
					buyMaverick(mw3);
					Maverick maverick = player.maverickWeapon.summon(player, pos.addxy(0f, -112f), pos, xDir);
					if (isStriker)
					{
						mw3.maverick.health = mw3.lastHealth;
						if (mw3.lastShieldHealth != null) { mw3.maverick.shieldHealth = mw3.lastShieldHealth.Value; }
						if (player.input.isHeld("up", player)) {
							maverick.startMoveControl = "U";
						} else if (player.input.isHeld("down", player)) {
							maverick.startMoveControl = "D";
						} else if (player.input.isHeld("left", player) || player.input.isHeld("right", player)) {
							maverick.startMoveControl = "LR";
						} else {
							maverick.startMoveControl = "S";
						}
					}
					changeState(new CallDownMaverick(maverick, isNew: true, isRecall: false), forceChange: true);
					if (isSummoner && maverick.aiCooldown <= maverick.maxAICooldown)
					{
						maverick.aiCooldown = maverick.maxAICooldown;
					}
					if (!isPuppeteer)
					{
						player.changeToSigmaSlot();
					}
				}
				else
				{
					cantAffordMaverickMessage();
				}
			}
			else if (isSummoner && shootPressed && mw3.shootTime == 0f)
			{
				mw3.shootTime = 2f;
				changeState(new CallDownMaverick(mw3.maverick, isNew: false, isRecall: false), forceChange: true);
				player.changeToSigmaSlot();
			}
			return;
		}

		// Tag team swap
		if (isTagTeam && ownedByLocalPlayer && Global.level.mainPlayer.readyTextOver) {
			if (player.weapon is SigmaMenuWeapon sw
				&& player.currentMaverick != null
				&& !(charState is Die) && tagTeamSwapProgress == 0
			) {
				tagTeamSwapProgress = Global.spf;
				tagTeamSwapCase = 0;
			}
			else if (player.weapon is MaverickWeapon mw2
				&& (mw2.maverick == null || mw2.maverick != player.currentMaverick)
				&& (mw2.maverick == null || mw2.maverick.state is not MDie)
			) {
				tagTeamSwapProgress = Global.spf;
				tagTeamSwapCase = 1;
			}
		}
		if (tagTeamSwapProgress <= 0f || player.health <= 0) {
			return;
		}
		tagTeamSwapProgress = 0f;

		// ----------------------------------------------
		if (tagTeamSwapCase == 0) {
			Weapon weapon = player.weapons.FirstOrDefault((Weapon w) => w is SigmaMenuWeapon);

			Point currentPos = player.currentMaverick.pos;
			if (player.currentMaverick.state is MEnter mEnterState) {
				currentPos.y = mEnterState.destY;
			}
			becomeSigma(currentPos, player.currentMaverick.xDir);

			player.currentMaverickCommand = MaverickAIBehavior.Defend;
			resetMaverickBehavior();
			player.currentTagMaverickId = player.weaponSlot;
		}
		else if (player.weapon is MaverickWeapon mw && mw.maverick == null)	{
			Point currentPos = pos;
			bool wasFlying = false;

			if (player.currentMaverick != null) {
				currentPos = player.currentMaverick.pos;
				if (player.currentMaverick.state is MEnter mEnterState) {
					currentPos.y = mEnterState.destY;
				}
				if (!player.currentMaverick.grounded &&
					(player.currentMaverick.state.wasFlying ||
					player.currentMaverick.state is MFly
				)) {
					wasFlying = true;
				}
			} else if (charState is WarpIn warpInState) {
				currentPos.y = warpInState.destY;
			}
			mw.summon(player, currentPos.addxy(0f, -112f), currentPos, xDir);
			mw.maverick.health = player.health;
			mw.maverick.shieldHealth = player.shieldHealth;

			if (player.currentMaverick != null && mw.maverick != null) {
				mw.maverick.xDir = player.currentMaverick.xDir;
			}
			player.currentTagMaverickId = player.weaponSlot;

			player.currentMaverickCommand = MaverickAIBehavior.Defend;
			resetMaverickBehavior();
			mw.maverick.aiBehavior = MaverickAIBehavior.Control;

			if (player.currentMaverick.canFly && wasFlying) {
				player.currentMaverick.state.wasFlying = true;
			}
		}
		else if (player.weapon is MaverickWeapon mw2 &&
			mw2.maverick != null &&
			mw2.maverick.state is not MExit &&
			mw2.maverick.state is not MDie
		) {
			player.currentTagMaverickId = player.weaponSlot;

			player.currentMaverickCommand = MaverickAIBehavior.Defend;
			resetMaverickBehavior();
			mw2.maverick.aiBehavior = MaverickAIBehavior.Control;
		}
	}

	public void updateSigma() {
		if (player.isTagTeam()) {
			if (player.currentMaverick != null &&
				player.currentMaverick.state is not MEnter && (
					charState is Idle ||
					charState is Run ||
					charState is Dash ||
					charState is Jump ||
					charState is Crouch ||
					charState is Fall ||
					charState is AirDash ||
					charState is VileHover ||
					charState is LadderClimb ||
					charState is WallKick ||
					charState is WallSlide
				)
			) {
				changeState(new WarpOut());
			}
		}
		sigmaSaberMaxCooldown = (player.isSigma1() ? 1f : 0.5f);
		if (dashAttackCooldown > 0f)
		{
			dashAttackCooldown = Helpers.clampMin0(dashAttackCooldown - Global.spf);
		}
		if (airAttackCooldown > 0f)
		{
			airAttackCooldown = Helpers.clampMin0(airAttackCooldown - Global.spf);
		}
		Helpers.decrementTime(ref wallKickCooldown);
		Helpers.decrementTime(ref saberCooldown);
		Helpers.decrementTime(ref xSaberCooldown);
		Helpers.decrementTime(ref genmuCooldown);
		Helpers.decrementTime(ref noBlockTime);
		Helpers.decrementTime(ref leapSlashCooldown);
		Helpers.decrementTime(ref viralSigmaTackleCooldown);
		Helpers.decrementTime(ref sigmaUpSlashCooldown);
		Helpers.decrementTime(ref sigmaDownSlashCooldown);
		Helpers.decrementTime(ref sigma3FireballCooldown);
		Helpers.decrementTime(ref sigma3ShieldCooldown);
		player.sigmaFireWeapon.update();
		if (viralSigmaBeamLength < 1f && !(charState is ViralSigmaBeamState))
		{
			viralSigmaBeamLength += Global.spf * 0.1f;
			if (viralSigmaBeamLength > 1f)
			{
				viralSigmaBeamLength = 1f;
			}
		}
		if (player.sigmaAmmo >= player.sigmaMaxAmmo)
		{
			weaponHealAmount = 0f;
		}
		if (weaponHealAmount > 0f && player.health > 0f)
		{
			weaponHealTime += Global.spf;
			if ((double)weaponHealTime > 0.05)
			{
				weaponHealTime = 0f;
				weaponHealAmount -= 1f;
				player.sigmaAmmo = Helpers.clampMax(player.sigmaAmmo + 1f, player.sigmaMaxAmmo);
				playSound("heal", forcePlay: true);
			}
		}
		if (player.maverick1v1.HasValue && player.readyTextOver
			&& !player.maverick1v1Spawned && player.respawnTime <= 0f
			&& player.weapons.Count > 0
		) {
			var mw = player.weapons[0] as MaverickWeapon;
			if (mw != null) {
				player.maverick1v1Spawned = true;
				mw.summon(player, pos.addxy(0f, -112f), pos, xDir);
				mw.maverick.health = mw.lastHealth;
				if (mw.lastShieldHealth != null) { mw.maverick.shieldHealth = mw.lastShieldHealth.Value; }
				becomeMaverick(mw.maverick);
			}
		}
		if (player.isSigma1())
		{
			Helpers.decrementTime(ref sigmaAmmoRechargeCooldown);
			if (sigmaAmmoRechargeCooldown == 0f)
			{
				Helpers.decrementTime(ref sigmaAmmoRechargeTime);
				if (sigmaAmmoRechargeTime == 0f)
				{
					player.sigmaAmmo = Helpers.clampMax(player.sigmaAmmo + 1f, player.sigmaMaxAmmo);
					sigmaAmmoRechargeTime = sigmaHeadBeamRechargePeriod;
				}
			}
		}
		if (isHyperSigmaBS.getValue() && player.isSigma3() && !(charState is Die))
		{
			lastHyperSigmaSprite = sprite?.name;
			lastHyperSigmaFrameIndex = base.frameIndex;
			lastHyperSigmaXDir = xDir;
		}
		if (isHyperSigmaBS.getValue() && player.isSigma2() && !(charState is Die))
		{
			lastHyperSigmaSprite = sprite?.name;
			lastHyperSigmaFrameIndex = base.frameIndex;
			lastViralSigmaAngle = base.angle.GetValueOrDefault();
			Point inputDir = player.input.getInputDir(player);
			if (inputDir.x != 0f)
			{
				lastViralSigmaXDir = MathF.Sign(inputDir.x);
			}
			possessTarget = null;
			if (charState is ViralSigmaIdle)
			{
				getViralSigmaPossessTarget();
			}
			if (!(charState is ViralSigmaRevive))
			{
				base.angle = Helpers.moveAngle(base.angle.GetValueOrDefault(), viralSigmaAngle, Global.spf * 500f, snap: true);
			}
			if (player.weapons.Count >= 3)
			{
				if (isWading())
				{
					if (player.weapons[2] is MechaniloidWeapon meW && meW.mechaniloidType != MechaniloidType.Fish)
					{
						player.weapons[2] = new MechaniloidWeapon(player, MechaniloidType.Fish);
					}
				}
				else if (player.weapons[2] is MechaniloidWeapon meW2 && meW2.mechaniloidType != MechaniloidType.Bird)
				{
					player.weapons[2] = new MechaniloidWeapon(player, MechaniloidType.Bird);
				}
			}
		}
		if (invulnTime > 0f)
		{
			return;
		}
		if ((charState is Die || charState is WarpOut) && player.currentMaverick != null && !visible)
		{
			changePos(player.currentMaverick.pos);
		}
		if (charState is WarpOut || player.currentMaverick != null || (player.weapon is MaverickWeapon && (player.input.isHeld("shoot", player) || player.input.isHeld("special1", player))))
		{
			return;
		}
		bool attackPressed = false;
		if (!(player.weapon is AssassinBullet))
		{
			if (player.input.isPressed("shoot", player))
			{
				attackPressed = true;
				framesSinceLastAttack = 0;
			}
			else
			{
				framesSinceLastAttack++;
			}
		}
		bool lenientAttackPressed = attackPressed || framesSinceLastAttack < 5;
		if (player.isDisguisedAxl && player.axlWeapon is UndisguiseWeapon)
		{
			lenientAttackPressed = false;
		}
		if (player.isSigma3() && !string.IsNullOrEmpty(charState?.shootSprite))
		{
			Sprite obj = sprite;
			if (obj != null && obj.name?.EndsWith(charState.shootSprite) == true)
			{
				if (isAnimOver() && !(charState is Sigma3Shoot))
				{
					changeSpriteFromName(charState.sprite, resetFrame: true);
				}
				else
				{
					Point? shootPOI = getFirstPOI();
					if (shootPOI.HasValue && player.sigmaFireWeapon.shootTime == 0f)
					{
						player.sigmaFireWeapon.shootTime = 0.15f;
						int upDownDir = MathF.Sign(player.input.getInputDir(player).y);
						float ang = ((getShootXDir() != 1) ? 180 : 0);
						if (charState.shootSprite.EndsWith("jump_shoot_downdiag"))
						{
							ang = ((getShootXDir() == 1) ? 45 : 135);
						}
						if (charState.shootSprite.EndsWith("jump_shoot_down"))
						{
							ang = 90f;
						}
						if (ang != 0f && ang != 180f)
						{
							upDownDir = 0;
						}
						playSound("sigma3shoot", forcePlay: false, sendRpc: true);
						new Sigma3FireProj(player.sigmaFireWeapon, shootPOI.Value, ang, upDownDir, player, player.getNextActorNetId(), sendRpc: true);
					}
				}
			}
		}
		if ((charState?.canAttack() ?? false) && lenientAttackPressed && !(player.weapon is MaverickWeapon))
		{
			if (!isAttacking())
			{
				if (player.isSigma2())
				{
					if (player.input.isHeld("up", player) && ctfFlag == null && grounded)
					{
						if (sigmaUpSlashCooldown == 0f)
						{
							sigmaUpSlashCooldown = 0.75f;
							changeState(new SigmaUpDownSlashState(isUp: true), forceChange: true);
						}
						return;
					}
					if (player.input.isHeld("down", player) && !grounded && getDistFromGround() > 25f)
					{
						if (sigmaDownSlashCooldown == 0f)
						{
							sigmaUpSlashCooldown += 0.5f;
							sigmaDownSlashCooldown = 1f;
							changeState(new SigmaUpDownSlashState(isUp: false), forceChange: true);
						}
						return;
					}
				}
				if (charState is LadderClimb)
				{
					if (player.input.isHeld("left", player))
					{
						xDir = -1;
					}
					else if (player.input.isHeld("right", player))
					{
						xDir = 1;
					}
				}
				if (player.isSigma3() && !string.IsNullOrEmpty(charState.shootSprite) && player.sigmaFireWeapon.shootTime == 0f && !isSigmaShooting() && sigma3FireballCooldown == 0f)
				{
					if (charState is Fall || charState is Jump || charState is WallKick)
					{
						changeState(new Sigma3ShootAir(player.input.getInputDir(player)), forceChange: true);
					}
					else if (charState is Idle || charState is Run || charState is Dash || charState is SwordBlock)
					{
						changeState(new Sigma3Shoot(), forceChange: true);
					}
					sigma3FireballCooldown = maxSigma3FireballCooldown;
					changeSpriteFromName(charState.shootSprite, resetFrame: true);
					return;
				}
				string attackSprite = charState.attackSprite;
				saberCooldown = sigmaSaberMaxCooldown;
				if (charState is Run || charState is Dash || charState is Idle || charState is Jump || charState is Fall || charState is AirDash)
				{
					if (player.loadout.sigmaLoadout.sigmaForm == 0)
					{
						changeState(new SigmaSlashState(charState), forceChange: true);
					}
					else if (player.loadout.sigmaLoadout.sigmaForm == 1)
					{
						changeState(new SigmaClawState(charState, !grounded), forceChange: true);
					}
					return;
				}
				changeSprite(getSprite(attackSprite), resetFrame: true);
				if (player.isSigma1())
				{
					playSound("SigmaSaber", forcePlay: false, sendRpc: true);
				}
				if (player.isSigma2())
				{
					playSound("sigma2slash", forcePlay: false, sendRpc: true);
				}
			}
		}
		else if (!isAttacking() && !isInvulnerableAttack() && (charState is Idle || charState is Run))
		{
			if (player.isSigma1() && player.input.isHeld("special1", player) && player.sigmaAmmo >= sigma1BallAmmoUse)
			{
				sigmaAmmoRechargeCooldown = sigma1AmmoMaxCooldown;
				changeState(new SigmaBallShoot(), forceChange: true);
				return;
			}
			if (player.isSigma2() && player.input.isPressed("special1", player) && player.sigmaAmmo >= 16f && ctfFlag == null)
			{
				if (player.sigmaAmmo < 32f)
				{
					player.sigmaAmmo -= 16f;
					changeState(new SigmaElectricBallState(), forceChange: true);
				}
				else
				{
					player.sigmaAmmo = 0f;
					changeState(new SigmaElectricBall2State(), forceChange: true);
				}
				return;
			}
			if (player.isSigma3() && player.input.isPressed("special1", player) && !(charState is SigmaThrowShieldState) && sigma3ShieldCooldown == 0f)
			{
				sigma3ShieldCooldown = maxSigma3ShieldCooldown;
				changeState(new SigmaThrowShieldState(), forceChange: true);
			}
		}
		if (!isAttacking())
		{
			return;
		}
		if (player.isSigma1())
		{
			if (isAnimOver() && charState != null && !(charState is SigmaSlashState))
			{
				changeSprite(getSprite(charState.defaultSprite), resetFrame: true);
				if (charState is WallSlide && sprite != null)
				{
					base.frameIndex = sprite.frames.Count - 1;
				}
			}
			else if (grounded && sprite?.name != "sigma_attack")
			{
				changeSprite("sigma_attack", resetFrame: false);
			}
		}
		else
		{
			if (!player.isSigma2())
			{
				return;
			}
			if (isAnimOver() && charState != null && !(charState is SigmaClawState))
			{
				changeSprite(getSprite(charState.defaultSprite), resetFrame: true);
				if (charState is WallSlide && sprite != null)
				{
					base.frameIndex = sprite.frames.Count - 1;
				}
			}
			else if (grounded && sprite?.name != "sigma2_attack" && sprite?.name != "sigma2_attack2")
			{
				changeSprite("sigma2_attack", resetFrame: false);
			}
		}
	}

	public Projectile getSigmaProjFromHitbox(Collider collider, Point centerPoint)
	{
		Projectile proj = null;
		if (sprite.name.Contains("sigma3_kaiser_fall") && collider.isAttack())
		{
			return new GenericMeleeProj(new KaiserStompWeapon(player), centerPoint, ProjIds.Sigma3KaiserStomp, player, 12f * getKaiserStompDamage(), 26, 1f);
		}
		if (sprite.name.StartsWith("sigma3_kaiser_") && collider.name == "body")
		{
			return new GenericMeleeProj(new Weapon(), centerPoint, ProjIds.Sigma3KaiserSuit, player, 0f, 0, 1f, null, isShield: true);
		}
		if (sprite.name.StartsWith("sigma3_") && collider.name == "shield")
		{
			return new GenericMeleeProj(
				new Weapon(), centerPoint, ProjIds.Sigma3ShieldBlock,
				player, 0f, 0, 1f, null, isShield: true, isDeflectShield: false
			);
		}
		if (sprite.name == "sigma_ladder_attack")
		{
			proj = new GenericMeleeProj(player.sigmaSlashWeapon, centerPoint, ProjIds.SigmaSlash, player, 3f, 13, 0.25f);
		}
		else if (sprite.name == "sigma_wall_slide_attack")
		{
			proj = new GenericMeleeProj(player.sigmaSlashWeapon, centerPoint, ProjIds.SigmaSlash, player, 3f, 13, 0.25f);
		}
		else if (sprite.name.Contains("sigma_block") && !collider.isHurtBox())
		{
			proj = new GenericMeleeProj(player.sigmaSlashWeapon, centerPoint, ProjIds.SigmaSwordBlock, player, 0f, 0, 0f, null, isShield: false, isDeflectShield: true);
		}
		else if (sprite.name == "sigma2_attack")
		{
			proj = new GenericMeleeProj(player.sigmaClawWeapon, centerPoint, ProjIds.Sigma2Claw, player, 2f, 0, 0.25f);
		}
		else if (sprite.name == "sigma2_attack2")
		{
			proj = new GenericMeleeProj(player.sigmaClawWeapon, centerPoint, ProjIds.Sigma2Claw2, player, 2f, 4, 0.5f);
		}
		else if (sprite.name == "sigma2_attack_air")
		{
			proj = new GenericMeleeProj(player.sigmaClawWeapon, centerPoint, ProjIds.Sigma2Claw, player, 2f, 0, 0.375f);
		}
		else if (sprite.name == "sigma2_attack_dash")
		{
			proj = new GenericMeleeProj(player.sigmaClawWeapon, centerPoint, ProjIds.Sigma2Claw, player, 2f, 0, 0.375f);
		}
		else if (sprite.name == "sigma2_upslash" || sprite.name == "sigma2_downslash")
		{
			proj = new GenericMeleeProj(player.sigmaClawWeapon, centerPoint, ProjIds.Sigma2UpDownClaw, player, 3f, 13, 0.5f);
		}
		else if (sprite.name == "sigma2_ladder_attack")
		{
			proj = new GenericMeleeProj(player.sigmaSlashWeapon, centerPoint, ProjIds.Sigma2Claw, player, 3f, 0, 0.25f);
		}
		else if (sprite.name == "sigma2_wall_slide_attack")
		{
			proj = new GenericMeleeProj(player.sigmaSlashWeapon, centerPoint, ProjIds.Sigma2Claw, player, 3f, 0, 0.25f);
		}
		else if (sprite.name == "sigma2_shoot2")
		{
			proj = new GenericMeleeProj(new SigmaElectricBall2Weapon(), centerPoint, ProjIds.Sigma2Ball2, player, 4f, 13, 1f);
		}
		return proj;
	}

	public void becomeSigma(Point pos, int xDir)
	{
		//Point prevCamPos = getCamCenterPos();
		if (player.isPuppeteer()) {
			resetMaverickBehavior();
			return;
		}
		resetMaverickBehavior();
		/*
		stopCamUpdate = true;
		Point raycastPos = pos.addxy(0f, -1f);
		Point? warpInPos = Global.level.getGroundPosNoKillzone(raycastPos, 224f);
		if (!warpInPos.HasValue) {
			SpawnPoint nearestSpawnPoint = Global.level.getClosestSpawnPoint(pos);
			warpInPos = Global.level.getGroundPos(nearestSpawnPoint.pos);
			Global.level.snapCamPos(getCamCenterPos(), prevCamPos);
		}
		changePos(warpInPos.Value);
		*/
		base.xDir = xDir;
		if (charState is WarpOut) {
			changeState(new WarpIn(addInvulnFrames: false, tagWrap: true), forceChange: true);
		}
	}

	public void becomeMaverick(Maverick maverick)
	{
		resetMaverickBehavior();
		maverick.aiBehavior = MaverickAIBehavior.Control;
		if (Options.main.puppeteerCancel &&
			maverick.cancelCooldown <= 0 &&
			maverick.state is not MEnter &&
			maverick.state is not MorphMHatchState &&
			(maverick.canBeDamaged(-100, null, null) || sprite.name == "drdoppler_uncoat") &&
			maverick.state is not MIdle &&
			maverick.state is not MJump &&
			maverick.state is not MFly &&
			maverick.state is not MFall &&
			maverick.state is not MLand &&
			maverick.state is not MRun
		) {
			maverick.changeToIdleFallOrFly();
			maverick.cancelCooldown = 0.75f;
		}
	}

	public void resetMaverickBehavior()
	{
		foreach (Weapon weapon in player.weapons)
		{
			if (weapon is MaverickWeapon mw)
			{
				if (mw.maverick != null && mw.maverick.aiBehavior == MaverickAIBehavior.Control)
				{
					mw.maverick.aiBehavior = player.currentMaverickCommand;
				}
				if (mw.isMenuOpened)
				{
					mw.isMenuOpened = false;
				}
			}
		}
	}

	private void buyMaverick(MaverickWeapon mw)
	{
		if (!player.isStriker() && (!player.isRefundableMode() || !mw.summonedOnce))
		{
			if (!Global.level.isHyperMatch())
				player.scrap -= getMaverickCost();
		}
	}

	private void cantAffordMaverickMessage()
	{
		Global.level.gameMode.setHUDErrorMessage(player, "Maverick requires " + getMaverickCost() + " metal");
	}

	private bool canAffordMaverick(MaverickWeapon mw)
	{
		if (player.isStriker() || player.isTagTeam())
		{
			return true;
		}
		if (player.isRefundableMode() && mw.summonedOnce)
		{
			return true;
		}
		return player.scrap >= getMaverickCost();
	}

	public int getMaverickCost()
	{
		if (Global.level.isHyperMatch())
			return 0;
		if (player.isSummoner())
		{
			return 2;
		}
		if (player.isPuppeteer())
		{
			return 0;
		}
		if (player.isStriker())
		{
			return 0;
		}
		if (player.isTagTeam())
		{
			return 0;
		}
		return 0;
	}

	public bool hasFrozenCastleBarrier() {
		if (!player.isVile) {
			return false;
		}
		if (player.loadout.vileLoadout.ex1 == (byte)VileModuleIds.FrozenCastle) {
			return true;
		}
		else if (player.loadout.vileLoadout.ex2 == (byte)VileModuleIds.FrozenCastle) {
			return true;
		}
		else if (player.loadout.vileLoadout.ex3 == (byte)VileModuleIds.FrozenCastle) {
			return true;
		}
		return false;
	}

	public bool frozenCastleActive() {
		return (hasFrozenCastleBarrier() && !sprite.name.Contains("_ra_"));
	}

	public void releaseSharpnel(byte type, byte hitTime, bool playSfx = true) {
		Actor enemyPos = null; 
		if (type != 0) {
			enemyPos = Global.level.getClosestTarget(new Point (pos.x, pos.y -23), player.alliance, checkWalls: false, 80);
		}

		Point spawnPoint;
		if (enemyPos != null) {
			spawnPoint.x = enemyPos.pos.x + Helpers.randomRange(-12, 12);
			spawnPoint.y = enemyPos.pos.y + Helpers.randomRange(-38, -10);
		}
		else {
			spawnPoint = new Point(
				pos.x + Helpers.randomRange(-18, 18),
				pos.y + Helpers.randomRange(-42, -10)
			);
			if (charState is Crouch)  {
				spawnPoint.y = pos.y + Helpers.randomRange(-30, -10);
			} else if (charState is InRideArmor) {
				spawnPoint.y = pos.y + Helpers.randomRange(-20, 5);
			}
		}
		new VileSharpnel(spawnPoint, type, hitTime, player, lastStandSharpnelNum, player.getNextActorNetId(), sendRpc: true);
		if (sharpnelSoundPlayedYet == false && playSfx) {
			playSound("explosion", sendRpc: true);
			sharpnelSoundPlayedYet = true;
		}
		lastStandSharpnelNum++;
		if (lastStandSharpnelNum > 30)
			lastStandSharpnelNum = 0;
	}

	public void releaseRideSharpnel() {
		if (vileStartRideArmor == null) {
			return;
		}
		Point spawnPoint;

		spawnPoint = new Point(
			vileStartRideArmor.pos.x + Helpers.randomRange(-35, 35),
			vileStartRideArmor.pos.y + Helpers.randomRange(-50, -10)
		);

		if (vileStartRideArmor.rideArmorState is RADeactive) {
			spawnPoint.y = vileStartRideArmor.pos.y + Helpers.randomRange(-35, -10);
		}
		new VileSharpnel(spawnPoint, 0, 1, player, lastStandSharpnelNum, player.getNextActorNetId(), sendRpc: true);
		lastStandSharpnelNum++;
		if (lastStandSharpnelNum > 30)
			lastStandSharpnelNum = 0;
	}

	public Sprite getCannonSprite(out Point poiPos, out int zIndexDir)
	{
		poiPos = getCenterPos();
		zIndexDir = 0;
		string vilePrefix = "vile_";
		if (isVileMK2)
		{
			vilePrefix = "vilemk2_";
		}
		if (isVileMK5)
		{
			vilePrefix = "vilemk5_";
		}
		string cannonSprite = vilePrefix + "cannon";
		for (int i = 0; i < base.currentFrame.POIs.Count; i++)
		{
			Point poi = base.currentFrame.POIs[i];
			string tag = base.currentFrame.POITags[i] ?? "";
			zIndexDir = ((!tag.EndsWith("b")) ? 1 : (-1));
			int? frameIndexToDraw = null;
			if (tag.StartsWith("cannon1") && cannonAimNum == 0)
			{
				frameIndexToDraw = 0;
			}
			if (tag.StartsWith("cannon2") && cannonAimNum == 1)
			{
				frameIndexToDraw = 1;
			}
			if (tag.StartsWith("cannon3") && cannonAimNum == 2)
			{
				frameIndexToDraw = 2;
			}
			if (tag.StartsWith("cannon4") && cannonAimNum == 3)
			{
				frameIndexToDraw = 3;
			}
			if (tag.StartsWith("cannon5") && cannonAimNum == 4)
			{
				frameIndexToDraw = 4;
			}
			if (frameIndexToDraw.HasValue)
			{
				poiPos = new Point(pos.x + poi.x * (float)getShootXDirSynced(), pos.y + poi.y);
				return Global.sprites[cannonSprite];
			}
		}
		return null;
	}

	public Point setCannonAim(Point shootDir)
	{
		float num = 0f - shootDir.y;
		float shootX = MathF.Abs(shootDir.x);
		float ratio = num / shootX;
		if (ratio > 1.25f)
		{
			cannonAimNum = 3;
		}
		else if (ratio <= 1.25f && ratio > 0.75f)
		{
			cannonAimNum = 2;
		}
		else if (ratio <= 0.75f && ratio > 0.25f)
		{
			cannonAimNum = 1;
		}
		else if (ratio <= 0.25f && ratio > -0.25f)
		{
			cannonAimNum = 0;
		}
		else
		{
			cannonAimNum = 4;
		}
		Point poiPos;
		int zIndexDir;
		Point? nullablePos = getCannonSprite(out poiPos, out zIndexDir)?.frames?.ElementAtOrDefault(cannonAimNum)?.POIs?.FirstOrDefault();
		_ = nullablePos.HasValue;
		Point cannonSpritePOI = nullablePos ?? Point.zero;
		return poiPos.addxy(cannonSpritePOI.x * (float)getShootXDir(), cannonSpritePOI.y);
	}

	public void updateVile()
	{
		// Last Stand HP reduction.
		if (ownedByLocalPlayer && isLastStand
			&& !(charState is WarpIn)
			&& !(charState is WarpOut) && !(charState is ResistDeathVile)
			&& !(charState is ResistDeathVile) //&& !(charState is Grabbed)
		) {
			vileAmmoRechargeCooldown = 0;
			usedAmmoLastFrame = false;

			float lastStandTimer = 5f / 16f; // 20 seconds

			lastStandDamageCooldown += Global.spf;
			if (lastStandDamageCooldown > lastStandTimer) {
				lastStandDamageCooldown = -lastStandTimer;
				releaseSharpnel(0, 1);
				if (player.disguise == null &&
					sprite.name != "vilemk2_grab"
					&& sprite.name != "vile_grab"
					&& sprite.name != "vilemk5_grab"
				) {
					applyDamage(null, null, 0.25f, null);
				}
				if (vileStartRideArmor != null) {
					releaseRideSharpnel();
					vileStartRideArmor.applyDamage(null, null, 1, (int)NewProjIds.SelfDmg);
				}
			}
			if (lastStandDamageStacks >= 2 && lastStandStacksCooldown <= 0) {
				lastStandDamageStacks -= 2;
				releaseSharpnel(1, 0, false);
				lastStandStacksCooldown = lastStandStacksMaxCooldown;
			} else if (lastStandStacksCooldown > 0) {
				lastStandStacksCooldown--;
			}
		}

		if (ownedByLocalPlayer && hasFrozenCastleBarrier()) {
			if (frozenCastleStacks > 0) {
				frozenCastleDrawStacks = frozenCastleStacks * 2;
			} else {
				frozenCastleDrawStacks = 0;
			}
			if (frozenCastleStacks < 2 && frozenCastlePending > 0) {
				if (frozenCastleCooldown > 0) {
					Helpers.decrementTime(ref frozenCastleCooldown);
					if (frozenCastleCooldown <= 0.2f) {
						frozenCastleDrawStacks = (frozenCastleStacks * 2 + 2) - (frozenCastleCooldown * 10f);
					}
				} else {
					frozenCastleStacks++;
					frozenCastlePending--;
					frozenCastleDrawStacks = frozenCastleStacks * 2;
					frozenCastleCooldown = 1f;
				}
			} else {
				frozenCastlePending = 0;
			}
		}

		if (mk5RideArmorPlatform != null && mk5RideArmorPlatform.destroyed)
		{
			getOffMK5Platform();
		}
		if (mk5RideArmorPlatform != null)
		{
			changePos(mk5RideArmorPlatform.getMK5Pos().addxy(0, 1));
			xDir = mk5RideArmorPlatform.xDir;
			grounded = true;
		}
		if ((grounded ||
			charState is LadderClimb ||
			charState is LadderEnd ||
			charState is WallSlide ||
			charState is InRideArmor) &&
			vileHoverTime > 0f
		) {
			vileHoverTime -= Global.spf * 2f;
			if (vileHoverTime < 0f)
			{
				vileHoverTime = 0f;
			}
		}
		bool isShootingVulcan = (
			vulcanLingerTime > 0 ||
			charState is VulcanShootState
		);
		// Ammo reload
		if (!ownedByLocalPlayer) {
			// Do nothing
		}
		else if (isShootingVulcan || charState is HexaInvoluteState) {
			vileAmmoRechargeCooldown = 0.05f;
		}
		else if (usedAmmoLastFrame || vileAmmoRechargeCooldown > 0f) {
			usedAmmoLastFrame = false;
			Helpers.decrementTime(ref vileAmmoRechargeCooldown);
		}
		else if (
			!isShootingLongshotGizmo &&
			!isShootingVulcan &&
			(player.isGrapplerVile() || !charState.isVileAttack)
		) {
			if (isLastStand) {
				player.vileAmmo += Global.spf * 20f;
			}
			else if (player.isPilotVile() && !isLastStand) {
				if (isVileMK5) {
					player.vileAmmo += Global.spf * 16f;
				} else if (isVileMK2) {
					player.vileAmmo += Global.spf * 12f;
				} else {
					if (mk5RideArmorPlatform != null) {
						player.vileAmmo += Global.spf * 20f;
					} else {
						player.vileAmmo += Global.spf * 12f;
					}
				}
			}
			else if (player.isGunner()) {
				if (isVileMK1) {
					player.vileAmmo += Global.spf * 20f;
				} else {
					player.vileAmmo += Global.spf * 16f;
				}
			}
			else {
				if (charState.isVileAttack) {
					player.vileAmmo += Global.spf * 5f;
				} else {
					player.vileAmmo += Global.spf * 20f;
				}
			}
			if (isLastStand) {
				player.vileAmmo += Global.spf * 2;
			}
			if (player.vileAmmo > player.vileMaxAmmo) {
				player.vileAmmo = player.vileMaxAmmo;
			}
		}

		if (player.vileAmmo >= player.vileMaxAmmo)
		{
			weaponHealAmount = 0f;
		}
		if (weaponHealAmount > 0f && player.health > 0f)
		{
			weaponHealTime += Global.spf;
			if ((double)weaponHealTime > 0.05)
			{
				weaponHealTime = 0f;
				weaponHealAmount -= 1f;
				player.vileAmmo = Helpers.clampMax(player.vileAmmo + 1f, player.vileMaxAmmo);
				playSound("heal", forcePlay: true);
			}
		}
		// Vulcan energy cooldown.
		if (vulcanLingerTime > 0) {
			vulcanLingerTime -= Global.spf;
			if (vulcanLingerTime <= 0) {
				if (sprite.name.EndsWith("shoot")) {
					changeSpriteFromName(charState.sprite, resetFrame: false);
				}
				vulcanLingerTime = 0;
			}
		}

		if (calldownMechCooldown > 0f)
		{
			calldownMechCooldown -= Global.spf;
			if (calldownMechCooldown < 0f)
			{
				calldownMechCooldown = 0f;
			}
		}
		Helpers.decrementTime(ref grabCooldown);
		Helpers.decrementTime(ref vileLadderShootCooldown);
		Helpers.decrementTime(ref mechBusterCooldown);
		Helpers.decrementTime(ref gizmoCooldown);
		Helpers.decrementTime(ref sharedNapalmCooldown);
		Helpers.decrementTime(ref thundergodSharpnelCooldown);

		if (ctfFlag == null && player.hasModule(VileModuleIds.ShiningSpark)) {
			if (charState is not Hurt &&
				charState is not InRideArmor && (
				deltaPos.x != 0 ||
				charState is Run ||
				charState is Dash ||
				charState is AirDash ||
				charState is WallKick 
			)) {
				if (shiningSparkStacks < 6) {
					shiningSparkStacks += Global.spf * 0.75f;
				} else {
					shiningSparkStacks += Global.spf;
				}
				if (shiningSparkStacks < 125 && shiningSparkStacks > 6) {
					if (shiningSparkStacks < 16) {
						shiningSparkStacks += (Global.spf * (shiningSparkStacks - 6f)) / 8;
					} else {
						shiningSparkStacks += 0.125f;
					}
				}
			} else if (
				shiningSparkStacks > 0 &&
				!charState.inTransition() && (
					charState is Idle ||
					charState is Jump ||
					charState is Crouch ||
					charState is Fall ||
					charState is VileHover ||
					//charState is LadderClimb ||
					//charState is WallSlide ||
					charState is Hurt
				)
			) {
				if (shiningSparkStacks > 1) {
					shiningSparkStacks -= Global.spf * (10 * shiningSparkStacks);
				} else {
					shiningSparkStacks -= Global.spf * 10;
				}
				if (shiningSparkStacks < 0) {
					shiningSparkStacks = 0;
				}
			}
		} else {
			shiningSparkStacks = 0;
		}

		if (charState is DarkHoldState) {
			return;
		}
		if (isInvulnerableAttack() ||
			charState is Die ||
			charState is VileRevive ||
			charState is DarkHoldState ||
			charState is HexaInvoluteState
		) {
			if (chargeTime != 0) {
				stopCharge();
			}
			return;
		}
		bool cannotAct = false;
		if (!player.canControl ||
			charState is Hurt ||
			charState is VileMK2Grabbed ||
			charState is DeadLiftGrabbed ||
			charState is WhirlpoolGrabbed ||
			charState is UPGrabbed ||
			charState is Taunt ||
			charState is CallDownMech
		) {
			cannotAct = true;
		}
		// ChargeShotLogic
		if (!(player.weapon is AssassinBullet)) {
			string[] inputs = new String[] { "dash", "shoot", "special1" };
			chargeTime = 0;

			for (int i = 0; i < 3; i++) {
				if (player.vileModules[i] != null) {
					if (player.input.isHeld(inputs[i], player) && invulnTime == 0f && ctfFlag == null) {
						chargeTimeEx[i] += Global.spf * (isLastStand ? 2 : 1);
					} else if (!cannotAct) {
						float chargeRequired = charge3Time;

						if ((player.vileModules[i] as VileLaser)?.moduleId == (int)VileModuleIds.NecroBurst) {
							chargeRequired = charge4Time;
						}
						if (chargeTimeEx[i] >= chargeRequired) {
							chargeTimeEx[0] = 0;
							chargeTimeEx[1] = 0;
							chargeTimeEx[2] = 0;
							shiningSparkStacks = 0;
							player.vileModules[i].vileShoot(this);
						}
						chargeTimeEx[i] = 0;
					}
					if (chargeTimeEx[i] > chargeTime) { chargeTime = chargeTimeEx[i]; }
				}
			}
			if (chargeTime <= 0) {
				stopCharge();
			}
			chargeLogic();
		}
		if (cannotAct) {
			return;
		}

		InRideArmor raState = charState as InRideArmor;
		if (rideArmor != null && raState != null && !raState.isHiding)
		{
			if (rideArmor.rideArmorState is RAIdle ||
				rideArmor.rideArmorState is RARun ||
				rideArmor.rideArmorState is RAJump ||
				rideArmor.rideArmorState is RAFall ||
				rideArmor.rideArmorState is RADash
			) {
				bool goliathShotPressed = (
					player.input.isPressed("weaponleft", player) ||
					player.input.isPressed("weaponright", player)
				);
				if (goliathShotPressed && rideArmor.raNum == 4 && !rideArmor.isAttacking() && mechBusterCooldown == 0f) {
					rideArmor.changeState(new RAGoliathShoot(rideArmor.grounded), forceChange: true);
					mechBusterCooldown = 1f;
				}
			}
			player.gridModeHeld = false;
			player.gridModePos = default(Point);
		}
		else
		{
			if (charState is InRideChaser)
			{
				return;
			}
			player.changeWeaponControls();
			if (player.weapons.Count == 1 && player.weapon is MechMenuWeapon mmw2 && mmw2.isMenuOpened && (player.input.isPressed("weaponleft", player) || player.input.isPressed("weaponright", player)))
			{
				mmw2.isMenuOpened = false;
			}
			bool wL = player.input.isHeld("weaponleft", player);
			bool wR = player.input.isHeld("weaponright", player);
			if (isVileMK5 && vileStartRideArmor != null && Options.main.mk5PuppeteerHoldOrToggle && player.weapon is MechMenuWeapon && !wL && !wR)
			{
				if (lastFrameWeaponRightHeld)
				{
					player.weaponSlot--;
					if (player.weaponSlot < 0)
					{
						player.weaponSlot = player.weapons.Count - 1;
					}
				}
				else
				{
					player.weaponSlot++;
					if (player.weaponSlot >= player.weapons.Count)
					{
						player.weaponSlot = 0;
					}
				}
			}
			lastFrameWeaponLeftHeld = wL;
			lastFrameWeaponRightHeld = wR;
			MechMenuWeapon mmw = player.weapon as MechMenuWeapon;
			if (!isVileMK5 || vileStartRideArmor == null)
			{
				if (player.input.isPressed("shoot", player) && mmw != null && calldownMechCooldown == 0f)
				{
					onMechSlotSelect(mmw);
					return;
				}
			}
			else if (player.input.isPressed("special2", player) && !player.input.isHeld("down", player))
			{
				onMechSlotSelect(mmw);
				return;
			}
			if (isVileMK5 && vileStartRideArmor != null)
			{
				if (canLinkMK5())
				{
					if (vileStartRideArmor.character == null)
					{
						vileStartRideArmor.linkMK5(this);
					}
				}
				else if (vileStartRideArmor.character != null)
				{
					vileStartRideArmor.unlinkMK5();
				}
			}
			if (isVileMK5 && vileStartRideArmor != null
				&& player.input.isPressed("special2", player)
				&& player.input.isHeld("down", player)
			) {
				if (vileStartRideArmor.rideArmorState is RADeactive) {
					vileStartRideArmor.manualDisabled = false;
					vileStartRideArmor.changeState(new RAIdle("ridearmor_activating"), forceChange: true);
				} else {
					vileStartRideArmor.manualDisabled = true;
					vileStartRideArmor.changeState(new RADeactive(), forceChange: true);
					Global.level.gameMode.setHUDErrorMessage(
						player, "Deactivated Ride Armor.",
						playSound: false, resetCooldown: true
					);
				}
			}

			VileWeaponSystem weaponSystem = null;
			foreach (Weapon wps in player.weapons) {
				if (wps is VileWeaponSystem vws) {
					weaponSystem = vws;
				}
			}

			if (!isInvulnerableAttack() && weaponSystem != null) {
				if (canVileAttack()) {
					weaponSystem.vileShoot(this);

					if (!vileShootThisFrame && weaponSystem.extraWeapons.Count > 0) {
						weaponSystem.extraWeaponShoot(player, this);
					}
				}
				/*
				if ((charState is Dash || charState is AirDash) &&
					isVileMK2 && player.isGrapplerVile() &&
					sprite.name.EndsWith("dash")
				) {
					charState.isGrabbing = true;
					changeSpriteFromName("dash_grab_st", resetFrame: true);
					charState.superArmor = true;
				}
				*/
			}
		}
	}

	public bool canVileAttack() {
		if (charState is Idle
			|| charState is Run
			|| charState is Dash
			|| charState is Jump
			|| charState is Crouch
			|| charState is Fall
			|| charState is AirDash
			|| charState is VileHover
			|| charState is LadderClimb
			|| charState is WallKick
			|| charState is WallSlide
			|| charState is VileMK2GrabState grabState && grabState.appliedDamage >= 2
		) {
			return true;
		}
		return false;
	}

	public bool canLandOnRideArmor()
	{
		if (charState is Fall)
		{
			return true;
		}
		if (charState is VileHover vh && vh.fallY > 0f)
		{
			return true;
		}
		return false;
	}

	public bool canLinkMK5()
	{
		if (vileStartRideArmor == null)
		{
			return false;
		}
		float maxDistance = 250;
		if (isVileMK5Linked()) {
			maxDistance += 30;
		}
		if (vileStartRideArmor.pos.x > pos.x + maxDistance
			|| vileStartRideArmor.pos.x < pos.x - maxDistance
			|| vileStartRideArmor.pos.y > pos.y + maxDistance
			|| vileStartRideArmor.pos.y < pos.y - maxDistance
		) {
			return false;
		}
		if (vileStartRideArmor.rideArmorState is RADeactive && vileStartRideArmor.manualDisabled)
		{
			return false;
		}
		if (!(charState is Die) && !(charState is VileRevive) && !(charState is CallDownMech))
		{
			return !(charState is HexaInvoluteState);
		}
		return false;
	}

	public bool isVileMK5Linked()
	{
		if (isVileMK5)
		{
			return vileStartRideArmor?.character == this;
		}
		return false;
	}

	public void getOffMK5Platform(bool isFlinch = false)
	{
		if (mk5RideArmorPlatform != null)
		{
			mk5RideArmorPlatform.character = null;
			if (!isVileMK5) {
				mk5RideArmorPlatform.character = null;
				mk5RideArmorPlatform.mk5Rider = null;
				mk5RideArmorPlatform.enterCooldown = 0.5f;
				if (isFlinch) {
					mk5RideArmorPlatform.enterCooldown = 1;
				}
				if (!mk5RideArmorPlatform.destroyed && mk5RideArmorPlatform.rideArmorState is not RADeactive) {
					mk5RideArmorPlatform.changeState(new RADeactive(), forceChange: true);
				}
				mk5RideArmorPlatform.claimed = false;
				rideArmor = null;
			}
			mk5RideArmorPlatform = null;
		}
	}

	public bool canVileHover()
	{
		if (isVileMK5 && vileHoverTime < vileMaxHoverTime)
		{
			return ctfFlag == null;
		}
		return false;
	}

	public void onMechSlotSelect(MechMenuWeapon mmw) {
		if (vileStartRideArmor == null && !mmw.isMenuOpened) {
			mmw.isMenuOpened = true;
			return;
		}
		if (player.isAI) {
			calldownMechCooldown = 2f;
		}
		if (vileStartRideArmor == null) {
			if (alreadySummonedNewMech) {
				Global.level.gameMode.setHUDErrorMessage(player, "Can only summon a mech once per life");
			}
			else if (canAffordRideArmor()) {
				if (!(charState is Idle) && !(charState is Run) && !(charState is Crouch)) {
					return;
				}
				if (player.selectedRAIndex == 4 && player.scrap < 10) {
					if (isVileMK2 || !isVileMK5) {
						Global.level.gameMode.setHUDErrorMessage(player, "Goliath armor requires 10 metal");
					} else {
						Global.level.gameMode.setHUDErrorMessage(player, "Devil Bear armor requires 10 metal");
					}
					return;
				}
				alreadySummonedNewMech = true;
				if (vileStartRideArmor != null) {
					vileStartRideArmor.selfDestructTime = 1000f;
				}
				buyRideArmor();
				mmw.isMenuOpened = false;
				int raIndex = player.selectedRAIndex;
				if (isVileMK5 && raIndex == 4) {
					raIndex++;
				}
				vileStartRideArmor = new RideArmor(
					player, pos, raIndex, 0, player.getNextActorNetId(),
					ownedByLocalPlayer: true, sendRpc: true
				);
				if (vileStartRideArmor.raNum == 4) {
					summonedGoliath = true;
				}
				if (isVileMK5) {
					vileStartRideArmor.ownedByMK5 = true;
					vileStartRideArmor.zIndex = zIndex - 1;
					player.weaponSlot = 0;
					if (player.weapon is MechMenuWeapon) {
						player.weaponSlot = 1;
					}
				}
				changeState(new CallDownMech(vileStartRideArmor, isNew: true, player.isVile), forceChange: true);
			} else if (player.selectedRAIndex == 4 && player.scrap < 10) {
				if (isVileMK2 || !isVileMK5) {
					Global.level.gameMode.setHUDErrorMessage(player, "Goliath armor requires 10 metal");
				} else {
					Global.level.gameMode.setHUDErrorMessage(player, "Devil Bear armor requires 10 metal");
				}
			} else {
				cantAffordRideArmorMessage();
			}
		} else if (charState is Idle || charState is Run || charState is Crouch) {
			changeState(new CallDownMech(vileStartRideArmor, isNew: false, player.isVile), forceChange: true);
		} else {
			vileStartRideArmor.changeState(new RACalldown(pos, false), true);
			vileStartRideArmor.xDir = xDir;
		}
	}

	public bool tryUseVileAmmo(float ammo)
	{
		if (player.vileAmmo > ammo - 0.1f)
		{
			usedAmmoLastFrame = true;
			if (weaponHealAmount == 0f)
			{
				player.vileAmmo -= ammo;
				if (player.vileAmmo < 0f)
				{
					player.vileAmmo = 0f;
				}
			}
			return true;
		}
		return false;
	}

	int getRideArmorCost() {
		if (player.selectedRAIndex == 4)
			return 10;
		return 5;
	}

	private void buyRideArmor()
	{
		if (Global.level.is1v1())
		{
			player.health -= player.maxHealth / 2f;
		}
		else
		{
			player.scrap -= getRideArmorCost();
		}
	}

	private void cantAffordRideArmorMessage()
	{
		if (Global.level.is1v1())
		{
			Global.level.gameMode.setHUDErrorMessage(player, "Ride Armor requires 16 HP");
		}
		else
		{
			Global.level.gameMode.setHUDErrorMessage(player, "Ride Armor requires " + getRideArmorCost() + " metal");
		}
	}

	private bool canAffordRideArmor()
	{
		if (Global.level.is1v1())
		{
			return player.health > player.maxHealth / 2f;
		}
		return player.scrap >= getRideArmorCost();
	}

	public Point getVileShootVel(bool aimable)
	{
		Point vel = new Point(1f, 0f);
		if (rideArmor != null) {
			if ((charState as InRideArmor)?.isHiding == true) {
				return new Point(0.75f, -0.1875f);
			}
			return new Point(0.75f, 0.125f);
		}
		if (!aimable)
		{
			return vel;
		}
		else if (charState is VileMK2GrabState)
		{
			vel = new Point(1f, -0.75f);
		}
		else if (player.input.isHeld("up", player))
		{
			vel = ((canVileAim60Degrees() && !player.input.isHeld("left", player) && !player.input.isHeld("right", player)) ? new Point(1f, -3f) : new Point(1f, -0.75f));
		}
		else if (player.input.isHeld("down", player) && !(player.character.charState is Crouch) && !(charState is MissileAttack))
		{
			vel = new Point(1f, 0.5f);
		}
		else if (player.input.isHeld("down", player) && player.input.isLeftOrRightHeld(player) && player.character.charState is Crouch)
		{
			vel = new Point(1f, 0.5f);
		}
		if (charState is RisingSpecterState)
		{
			vel = new Point(1f, -0.75f);
		}
		return vel;
	}

	public bool canVileAim60Degrees()
	{
		if (!(charState is MissileAttack) && !(charState is Idle))
		{
			return charState is CannonAttack;
		}
		return true;
	}

	public Point? getVileMK2StunShotPos()
	{
		if (charState is InRideArmor)
		{
			return pos.addxy(xDir * -8, -12f);
		}
		Point? headPos = getHeadPos();
		if (!headPos.HasValue)
		{
			return null;
		}
		return headPos.Value.addxy(-xDir * 5, 3f);
	}

	public void setVileShootTime(Weapon weapon, float modifier = 1f, Weapon targetCooldownWeapon = null)
	{
		/*
		targetCooldownWeapon = targetCooldownWeapon ?? weapon;
		if (isVileMK2)
		{
			float innerModifier = 1f;
			if (weapon is VileMissile)
			{
				innerModifier = 0.33f;
			}
			weapon.shootTime = targetCooldownWeapon.rateOfFire * innerModifier * modifier;
		}
		else
		{
			weapon.shootTime = targetCooldownWeapon.rateOfFire * modifier;
		}*/
		weapon.shootTime = weapon.rateOfFire * modifier;
	}

	public Projectile getVileProjFromHitbox(Point centerPoint)
	{
		Projectile proj = null;
		if (sprite.name.Contains("dash_grab_st"))
		{
			proj = new GenericMeleeProj(
				new VileMK2Grab(), centerPoint,
				ProjIds.VileMK2Grab, player, 0f, 0, 0f
			);
			proj.netcodeOverride = NetcodeModel.FavorDefender;
		}
		return proj;
	}

	public void stockCharge(bool stockOrUnstock)
	{
		if (stockOrUnstock && stockedCharge < 1) {
			stockedCharge++;
		} else if (!stockOrUnstock && stockedCharge > 0) {
			stockedCharge--;
		} else {
			return;
		}
		if (ownedByLocalPlayer)
		{
			RPC.playerToggle.sendRpc(player.id, stockOrUnstock ? RPCToggleType.StockCharge : RPCToggleType.UnstockCharge);
		}
	}

	public void stockSaber(bool addCharge)
	{
		if (addCharge && stockedXSaber < 2) {
			stockedXSaber++;
		} else if (!addCharge && stockedXSaber > 0){
			stockedXSaber--;
		} else {
			return;
		}
		if (ownedByLocalPlayer) {
			RPC.playerToggle.sendRpc(player.id, addCharge ? RPCToggleType.StockSaber : RPCToggleType.UnstockSaber);
		}
	}

	public void stockSaberNonStack(bool addCharge) {
		if (addCharge && stockedXSaber < 1) {
			stockedXSaber++;
		} else if (!addCharge && stockedXSaber > 0) {
			stockedXSaber--;
		} else {
			return;
		}
		if (ownedByLocalPlayer) {
			RPC.playerToggle.sendRpc(player.id, addCharge ? RPCToggleType.StockSaber : RPCToggleType.UnstockSaber);
		}
	}

	public bool canShootSpecialBuster() {
		if (isHyperX && (charState is Dash || charState is AirDash)) {
			return false;
		}
		if (player.hasAllArmor(ArmorId.Force)) {
			return true;
		}
		if ((player.isSpecialBuster() && player.armorFlag == 0)) {
			if (!isInvisibleBS.getValue()) {
				return streamCooldown == 0f;
			}
		}
		return false;
	}

	public bool canShootSpecialBusterShot() {
		if (player.hasAllArmor(ArmorId.Force) && getChargeLevel() > 0) {
			return true;
		}
		if (player.armorFlag == 0) {
			return canShootSpecialBuster();
		}
		return false;
	}

	public bool canShootSpecialBusterOnBuster() {
		if ((player.isSpecialBuster() && player.armorFlag == 0)) {
			if (!isInvisibleBS.getValue()) {
				return true;
			}
		}
		return false;
	}

	public void refillUnpoBuster()
	{
		if (player.weapons.Count > 0)
		{
			player.weapons[0].ammo = 32f;
		}
	}

	public void updateX()
	{
		if (hasHadoukenEquipped()) {
			fgMoveAmmo += Global.spf;
			if (fgMoveAmmo > 8f) {
				fgMoveAmmo = 8f;
			}
		}
		if (hasShoryukenEquipped()) {
			fgMove2Ammo += Global.spf;
			if (fgMove2Ammo > 8f) {
				fgMove2Ammo = 8f;
			}
		}
		Helpers.decrementTime(ref xSaberCooldown);
		Helpers.decrementTime(ref scannerCooldown);
		Helpers.decrementTime(ref hadoukenCooldownTime);
		Helpers.decrementTime(ref shoryukenCooldownTime);
		Helpers.decrementTime(ref xtremeDashCooldown);
		Helpers.decrementTime(ref streamCooldown);

		for (int i = 0; i < 4; i++) {
			ArmorId currentArmor = (ArmorId)Player.getArmorNum(player.armorFlag, i);
			if (currentArmor != ArmorId.None && currentArmor != ArmorId.Max) {
				Helpers.decrementTime(ref overclockTime[i]);
			}
		}

		if (ownedByLocalPlayer) {
			double tempRate = 9000;
			for (int i = 0; i < 4; i++) {
				if (overclockTime[i] > overclockCooldownTime
					&& overclockTime[i] <= overclockCooldownTime + 3
					&& overclockTime[i] < tempRate
				) {
					tempRate = overclockTime[i];
				}
				if (tempRate < 9000) {
					overclockBlink = (byte)((tempRate-overclockCooldownTime) * 60);
				} else {
					overclockBlink = 0;
				}
			}
		}

		if (player.weapon.ammo >= player.weapon.maxAmmo)
		{
			weaponHealAmount = 0f;
		}
		if (weaponHealAmount > 0f && player.health > 0f)
		{
			weaponHealTime += Global.spf;
			if ((double)weaponHealTime > 0.05)
			{
				weaponHealTime = 0f;
				weaponHealAmount -= 1f;
				player.weapon.ammo = Helpers.clampMax(player.weapon.ammo + 1f, player.weapon.maxAmmo);
				playSound("heal", forcePlay: true);
			}
		}
		if (shootAnimTime > 0f && strikeChainProj == null && !charState.isGrabbing)
		{
			shootAnimTime -= Global.spf;
			if (shootAnimTime <= 0f)
			{
				shootAnimTime = 0f;
				changeSpriteFromName(charState.sprite, resetFrame: false);
				if (charState is WallSlide)
				{
					base.frameIndex = sprite.frames.Count - 1;
				}
			}
		}
		if (player.hasChip(2) && !isInvisible() && player.health < 10) { // && totalChipHealAmount < 32
			noDamageTime += Global.spf;
			if ((player.health < player.maxHealth) && noDamageTime >= 4) {
				rechargeHealthTime -= Global.spf;
				if (rechargeHealthTime <= 0f) {
					rechargeHealthTime = 1f;
					addHealth(1f, false);
					//totalChipHealAmount++;
				}
			}
		}
		Point inputDir = player.input.getInputDir(player);
		if (canShoot() && charState is not Die && charState is not Hurt) {
			CharState obj = charState;
			if (obj != null && obj.canShoot()) {
				if (Global.level.is1v1() && player.weapons.Count == 10) {
					if (player.weaponSlot != 9) {
						player.weapons[9].update();
					}
					if (player.input.isPressed("special1", player) && chargeTime == 0f) {
						int oldSlot = player.weaponSlot;
						player.changeWeaponSlot(9);
						if (shootTime <= 0f) {
							shoot(doCharge: false);
						}
						player.weaponSlot = oldSlot;
						player.changeWeaponSlot(oldSlot);
					}
				}
				if (player.input.isPressed("special1", player) &&
					player.input.isHeld("down", player) &&
					player.weapons.Any((Weapon w) => (
						w is GigaCrush gCrushSlot &&
						gCrushSlot.canShoot(0, player) &&
						gCrushSlot.shootTime <= 0
					))
				) {
					GigaCrush gigaCrush = player.weapons.Find((Weapon w) => w is GigaCrush) as GigaCrush;
					gigaCrush.setAttackState(player);
				} else if (
					player.input.isPressed("special1", player) &&
					player.input.isHeld("down", player) &&
					player.weapons.Any((Weapon w) => (
						w is MegaCrush mCrushSlot &&
						mCrushSlot.canShoot(0, player) &&
						mCrushSlot.shootTime <= 0
					))
				) {
					MegaCrush megaCrush = player.weapons.Find((Weapon w) => w is MegaCrush) as MegaCrush;
					megaCrush.setAttackState(player);
				} else if (
					player.input.isPressed("special1", player) &&
					player.input.isHeld("down", player) &&
					player.weapons.Any((Weapon wpn) => (
						wpn is ForceNovaStrike forceNova &&
						wpn.canShoot(0, player) &&
						wpn.shootTime <= 0
					))
				) {
					var forceNovaStrike = player.weapons.Find((Weapon w) => w is ForceNovaStrike) as ForceNovaStrike;
					if (forceNovaStrike.ammo >= ForceNovaStrike.ammoUsage) {
						forceNovaStrike.ammo -= ForceNovaStrike.ammoUsage;
						forceNovaStrike.setAttackState(player);
						forceNovaStrike.shootTime = forceNovaStrike.rateOfFire;
					}
				} else if (
					!isHyperX && Options.main.novaStrikeSpecial
					&& player.input.isPressed("special1", player)
					&& !inputDir.isZero()
					&& player.weapons.Any((Weapon wpn) => (
						wpn is NovaStrikeSeraph nova &&
						nova.shootTime <= 0f
					))
				) {
					var novaStrike = player.weapons.Find((Weapon w) => w is NovaStrikeSeraph) as NovaStrikeSeraph;
					novaStrike.setAttackState(player);
					novaStrike.ammo -= (novaStrike.getAmmoUsage(0));
					if (novaStrike.ammo <= 0) { novaStrike.ammo = 0; }
				}
			}
		}

		quickArmorUpgrade();
		/*
		if (!(charState is Die) && player.input.isPressed("special1", player) && player.hasAllX3Armor() && !player.hasGoldenArmor() && !player.hasUltimateArmor() && player.hasAnyChip())
		{
			if (player.input.isHeld("down", player))
			{
				player.setChipNum(0, remove: false);
				Global.level.gameMode.setHUDErrorMessage(player, "Equipped foot chip.", playSound: false, resetCooldown: true);
			}
			else if (player.input.isHeld("up", player))
			{
				player.setChipNum(2, remove: false);
				Global.level.gameMode.setHUDErrorMessage(player, "Equipped head chip.", playSound: false, resetCooldown: true);
			}
			else if (player.input.isHeld("left", player) || player.input.isHeld("right", player))
			{
				player.setChipNum(3, remove: false);
				Global.level.gameMode.setHUDErrorMessage(player, "Equipped arm chip.", playSound: false, resetCooldown: true);
			}
			else
			{
				player.setChipNum(1, remove: false);
				Global.level.gameMode.setHUDErrorMessage(player, "Equipped body chip.", playSound: false, resetCooldown: true);
			}
		}
		*/

		Helpers.decrementTime(ref upPunchCooldown);
		if (isHyperX && !isInvulnerableAttack())
		{
			if (player.input.isPressed("shoot", player) && (charState is Idle || charState is Run || charState is Fall || charState is Jump || charState is Dash))
			{
				if (unpoShotCount <= 0)
				{
					upPunchCooldown = 0.5f;
					changeState(new XUPPunchState(grounded), forceChange: true);
					return;
				}
			}
			else if (player.input.isPressed("special1", player) && !isInvisible() && (charState is Dash || charState is AirDash))
			{
				charState.isGrabbing = true;
				changeSpriteFromName("unpo_grab_dash", resetFrame: true);
			}
			else if (player.input.isPressed("weaponleft", player) && player.weapons.Any((Weapon w) => w is NovaStrikeSeraph || w is ForceNovaStrike)) {
				int oldSlot = player.weaponSlot;
				int novaStrikeSlot = player.weapons.FindIndex((Weapon w) => w is NovaStrikeSeraph || w is ForceNovaStrike);
				player.changeWeaponSlot(novaStrikeSlot);
				if (player.weapon.shootTime <= 0f) {
					player.weapon.shootTime = player.weapon.rateOfFire;
					player.weapon.getProjectile(pos, xDir, player, 0, 0);
					player.weapon.useAmmo(player.weapon.getAmmoUsage(1), player);
				}
				player.weaponSlot = oldSlot;
				player.changeWeaponSlot(oldSlot);
			}
			else
			{
				if (player.input.isPressed("special1", player) && (charState is Idle || charState is Run || charState is Fall || charState is Jump))
				{
					upPunchCooldown = 0.5f;
					changeState(new XUPPunchState(grounded), forceChange: true);
					return;
				}
				if (player.input.isWeaponLeftOrRightPressed(player) && parryCooldown == 0f && (charState is Idle || charState is Run || charState is Fall || charState is Jump || charState is XUPPunchState || charState is XUPGrabState))
				{
					if (unpoAbsorbedProj != null)
					{
						changeState(new XUPParryProjState(unpoAbsorbedProj, shootProj: true, absorbThenShoot: false), forceChange: true);
						unpoAbsorbedProj = null;
						return;
					}
					changeState(new XUPParryStartState(), forceChange: true);
				}
			}
		}
		if (stockedXSaber >= 1 && xSaberCooldown <= 0f &&
			player.input.isPressed("special1", player) &&
			canShoot() &&
			charState is not XSaberState &&
			charState is not GigaCrushCharState &&
			charState is not MegaCrushCharState &&
			charState is not NovaStrikeSeraphState &&
			charState is not GadokenState &&
			charState is not KoryukenState &&
			charState is not Hadouken &&
			charState is not Shoryuken &&
			!isInvisible()
		) {
			stockSaber(addCharge: false);
			changeState(new XSaberState(grounded), forceChange: true);
			return;
		}
		if (player.isSpecialSaber() && canShoot() && canChangeWeapons() && 
			player.armorFlag == 0 && player.input.isPressed("special1", player) && !isAttacking() && 
			!isInvisible() && !charState.isGrabbing && !isHyperX &&
			(charState is Idle || charState is Run || charState is Fall || charState is Jump ||
			charState is Dash) && xSaberCooldown == 0f)
		{
			xSaberCooldown = xSaberCooldownMax;
			changeState(new X6SaberState(grounded, player.hasUltimateArmor()), forceChange: true);
			return;
		}
		if (isHyperX)
		{
			unpoTime += Global.spf;
			unpoDamageMaxCooldown = 1.5f;
			/*
			if (unpoTime > 12f)
			{
				unpoDamageMaxCooldown = 1f;
			}
			if (unpoTime > 24f)
			{
				unpoDamageMaxCooldown = 0.75f;
			}
			if (unpoTime > 36f)
			{
				unpoDamageMaxCooldown = 0.5f;
			}
			if (unpoTime > 48f)
			{
				unpoDamageMaxCooldown = 0.25f;
			}
			*/
			if (!(charState is XUPGrabState) && !(charState is XUPParryMeleeState) && !(charState is XUPParryProjState))
			{
				unpoTime += Global.spf;
				UPDamageCooldown += Global.spf;
				if (UPDamageCooldown > unpoDamageMaxCooldown)
				{
					UPDamageCooldown = 0f;
					applyDamage(null, null, 1f, (int)NewProjIds.SelfDmg);
				}
			}
		}
		if (!player.isRaidBoss && player.hasHelmetArmor(2) && scannerCooldown == 0f && canScan() && inputDir.isZero())
		{
			Point? headPos = getHeadPos();
			Point scanPos = ((!headPos.HasValue) ? getCenterPos().addxy(0f, -10f) : headPos.Value.addxy(xDir * 10, 0f));
			if (Global.level.raycast(scanPos, scanPos.addxy(getShootXDir() * 150, 0f), new List<Type> { typeof(Actor) })?.gameObject is Character chr && chr.player.alliance != player.alliance && !chr.player.scanned && !chr.isStealthy(player.alliance))
			{
				new ItemTracer().getProjectile(scanPos, getShootXDir(), player, 0f, player.getNextActorNetId());
			}
			else if (player.input.isPressed("special1", player))
			{
				new ItemTracer().getProjectile(scanPos, getShootXDir(), player, 0f, player.getNextActorNetId());
			}
		}

		// Xtreme Armor Scan.
		if (!player.isRaidBoss && player.hasHelmetArmor((int)ArmorId.Xtreme) && scannerCooldown == 0f
			&& player.input.isPressed("special1", player) && !player.input.isPressed("down", player)
			&& canScanXtr()
		) {
			Point scanPos = getHeadPos() ?? getCenterPos().addxy(0f, -10f);
			new EnemyTracer().getProjectile(scanPos, getShootXDir(), player, 0f, player.getNextActorNetId());
		}

		player.specialBusterWeapon.update();
		Weapon oldWeapon = player.weapon;
		if (canShootSpecialBuster() && oldWeapon.shootTime <= 0) {
			if (player.input.isHeld("special1", player)) {
				lastFrameSpecialHeld = true;
			} else {
				if (lastFrameSpecialHeld && !player.input.isHeld(Control.Shoot, player)) {
					lastShotWasSpecialBuster = true;
				}
				lastFrameSpecialHeld = false;
			}
		} else {
			lastFrameSpecialHeld = false;
			lastShotWasSpecialBuster = false;
			player.isShootingSpecialBuster = false;
		}
		if (charState.canShoot()) {
			bool shootPressed = player.input.isPressed(Control.Shoot, player);

			if (shootPressed) {
				lastShotWasSpecialBuster = false;
				if (lastFrameSpecialHeld) {
					lastFrameSpecialHeld = false;
					shootPressed = false;
				}
			} else if (
				oldWeapon.shootTime <= 0 &&
				!player.input.isHeld(Control.Shoot, player) &&
				canShootSpecialBusterShot()
			) {
				shootPressed = player.input.isPressed(Control.Special1, player);
				if (shootPressed) {
					lastShotWasSpecialBuster = true;
				}
			}

			if (shootPressed) {
				lastShootPressed = Global.frameCount;
			}

			int framesSinceLastShootPressed = Global.frameCount - lastShootPressed;
			int framesSinceLastShootReleased = Global.frameCount - lastShootReleased;
			var shootHeld = player.input.isHeld(Control.Shoot, player);

			if (lastShotWasSpecialBuster) { 
				player.isShootingSpecialBuster = true;
			}
	
			bool offCooldown = oldWeapon.shootTime == 0f && shootTime == 0f;
			bool skipCharge = false;

			if (player.isRaidBoss) {
				if (!shootPressed && stockedCharge == 0 && player.input.isHeld("shoot", player)) {
					shootPressed = true;
					stopChargeRelease = true;
					skipCharge = true;
					lastShootPressed = Global.frameCount;
				} else if (offCooldown && framesSinceLastShootPressed >= 4 * Global.spf) {
					shootPressed = false;
					shootHeld = false;
					streamCooldown = 0;
					framesSinceLastShootPressed = 20;
					stopChargeRelease = false;
				}
			}

			bool shootCondition = (
				shootPressed || (
					framesSinceLastShootPressed < Global.normalizeFrames(6) &&
					framesSinceLastShootReleased > Global.normalizeFrames(30)
				) || (
					shootHeld && player.weapon.isStream && chargeTime < charge2Time
				)
			);

			/*if (shootPressed && stockedXSaber >= 1 && xSaberCooldown <= 0f) {
				shoot(doCharge: false);
			}*/
			if (!fgMotion && offCooldown && shootCondition) {
				shoot(doCharge: false, skipCharge);
			}
			if (!isHyperX || player.isRaidBoss) {
				chargeControls();
			}
			else {
				unpoChargeControls();
			}
		}
		else if ((charState is Dash || charState is AirDash || charState is XUPParryMeleeState || charState is XUPParryProjState || charState is XUPParryStartState || charState is XUPGrabState) && isHyperX)
		{
			unpoChargeControls();
		}
		player.isShootingSpecialBuster = false;
		if (chargedSpinningBlade != null || chargedFrostShield != null || chargedTunnelFang != null)
		{
			changeSprite("mmx_" + charState.shootSprite, resetFrame: true);
		}
		if (!isHyperX)
		{
			player.changeWeaponControls();
		}
		chargeLogic();
		if (charState is Hurt || charState is Die)
		{
			shotgunIceChargeTime = 0f;
		}
		if (string.IsNullOrEmpty(charState.shootSprite))
		{
			shotgunIceChargeTime = 0f;
		}
		if (shotgunIceChargeTime > 0f && ownedByLocalPlayer)
		{
			changeSprite("mmx_" + charState.shootSprite, resetFrame: true);
			shotgunIceChargeTime -= Global.spf;
			Point busterPos2 = getShootPos().addxy(xDir * 10, 0f);
			if (shotgunIceChargeCooldown == 0f)
			{
				new ShotgunIceProjCharged(player.weapon, busterPos2, xDir, player, shotgunIceChargeMod % 2, isChillP: false, player.getNextActorNetId(), rpc: true);
				shotgunIceChargeMod++;
			}
			shotgunIceChargeCooldown += Global.spf;
			if ((double)shotgunIceChargeCooldown > 0.1)
			{
				shotgunIceChargeCooldown = 0f;
			}
			if (shotgunIceChargeTime < 0f)
			{
				shotgunIceChargeTime = 0f;
				shotgunIceChargeCooldown = 0f;
				changeSprite("mmx_" + charState.defaultSprite, resetFrame: true);
			}
		}
		if (isShootingRaySplasher && ownedByLocalPlayer)
		{
			changeSprite("mmx_" + charState.shootSprite, resetFrame: true);
			if (raySplasherCooldown > 0f)
			{
				raySplasherCooldown += Global.spf;
				if (raySplasherCooldown >= 0.03f)
				{
					raySplasherCooldown = 0f;
				}
			}
			else
			{
				Point busterPos = getShootPos();
				if (raySplasherCooldown2 == 0f)
				{
					//player.weapon.addAmmo(-player.weapon.getAmmoUsage(0), player);
					raySplasherCooldown2 = 0.03f;
					new RaySplasherProj(player.weapon, busterPos, getShootXDir(), raySplasherMod % 3, raySplasherMod / 3 % 3, isTurret: false, player, player.getNextActorNetId(), rpc: true);
					raySplasherMod++;
					if (raySplasherMod % 3 == 0)
					{
						if (raySplasherMod >= 21)
						{
							setShootRaySplasher(isShooting: false);
							changeSprite("mmx_" + charState.defaultSprite, resetFrame: true);
						}
						else
						{
							raySplasherCooldown = Global.spf;
						}
					}
				}
				else
				{
					raySplasherCooldown2 -= Global.spf;
					if (raySplasherCooldown2 <= 0f)
					{
						raySplasherCooldown2 = 0f;
					}
				}
			}
		}
		if (iceSled != null && !Global.level.gameObjects.Contains(iceSled))
		{
			iceSled = null;
		}
		if (iceSled != null)
		{
			changePos(iceSled.pos.addxy(0f, -16.1f));
		}

		if (!player.hasArmArmor((int)ArmorId.Force) || !player.hasAltArmor(ArmorP.Arm)) {
			stockBusterCount = 0;
		}
	}

	public void chargeControls()
	{
		if (player.chargeButtonHeld() && canCharge()) {
			if (player.hasArmArmor((int)ArmorId.Force) && player.hasAltArmor(ArmorP.Arm)) {
				// Add stock charge code here.
			}
			increaseCharge();
			if (player.weapon is ParasiticBomb && getChargeLevel() == 3)
			{
				shoot(doCharge: true);
			}
		}
		else if (stopChargeRelease) {
			return;
		} else if (isCharging()) {
			if (player.weapon is AssassinBullet)
			{
				shootAssassinShot();
				return;
			}
			if (shootTime == 0f)
			{
				shoot(doCharge: true);
			}
			stopCharge();
			lastShootReleased = Global.frameCount;
		}
		else if (!(charState is Hurt))
		{
			stopCharge();
		}
	}

	public void quickArmorUpgrade() {
		if (!player.input.isPressed("special2", player)) {
			return;
		}
		if (player.health <= 0) {
			return;
		}

		int dirPressed = 0;
		if (player.input.isHeld("up", player)) { dirPressed -= 10; }
		if (player.input.isHeld("down", player)) { dirPressed += 10; }
		if (player.input.isHeld("left", player)) { dirPressed -= 1; }
		if (player.input.isHeld("right", player)) { dirPressed += 1; }

		bool[] canUpgrade = new bool[4];
		if (player.scrap >= player.overclockPrice()) {
			for(int i = 0; i < 4; i++) {
				int armorNum = Player.getArmorNum(player.armorFlag, i);
				if (armorNum == (int)ArmorId.Max && !player.hasChip(i)) {
					canUpgrade[i] = true;
				}
				else if (armorNum == (int)ArmorId.Xtreme && overclockTime[i] <= 0) {
					canUpgrade[i] = true;
				}
			}
		}

		if (!(charState is WarpIn))
		{
			// Ultimate Armor
			if (dirPressed == 0 && player.canUpgradeUltimateX()) {
				if (!player.character.boughtUltimateArmorOnce && !Global.level.isHyperMatch()) {
					player.scrap -= Player.ultimateArmorCost;
					player.character.boughtUltimateArmorOnce = true;
				}
				player.setUltimateArmor(addOrRemove: true);
				Global.level.gameMode.setHUDErrorMessage(
					player, "Ultimate Force Armor\n- Activated -",
					playSound: false, resetCooldown: true
				);
				Global.playSound("chingX4");
			}
			// Left
			if (dirPressed == -1 && canUpgrade[(int)ArmorP.Arm]) {
				upgradeHyperAmor(ArmorP.Arm);
			}
			// Rigth
			else if (dirPressed == 1 && canUpgrade[(int)ArmorP.Body]) {
				upgradeHyperAmor(ArmorP.Body);
			}
			// Up
			else if (dirPressed == -10 && canUpgrade[(int)ArmorP.Helm]) {
				upgradeHyperAmor(ArmorP.Helm);
			}
			// Down
			else if (dirPressed == 10 && canUpgrade[(int)ArmorP.Boots]) {
				upgradeHyperAmor(ArmorP.Boots);
			}
		}
	}

	public void upgradeHyperAmor(ArmorP arg) {
		if (player.scrap < player.overclockPrice()) {
			return;
		}
		player.scrap -= player.overclockPrice();

		int armorPart = (int)arg;
		enableOverclock(armorPart);
		chipPucrashed[armorPart] = true;

		if (Player.getArmorNum(player.armorFlag, armorPart) == 3) {
			player.setChipNum(armorPart, remove: false);
		}

		Global.level.gameMode.setHUDErrorMessage(
			player, "Upgraded all " + ArmorParts.name[armorPart] + " armors.",
			playSound: false, resetCooldown: true
		);
	}

	public void unpoChargeControls()
	{
		if (player.chargeButtonHeld() && canCharge())
		{
			increaseCharge();
			if (getChargeLevel() == 1)
			{
				unpoShotCount = Math.Max(unpoShotCount, 1);
			}
			if (getChargeLevel() == 2)
			{
				unpoShotCount = Math.Max(unpoShotCount, 2);
			}
			if (getChargeLevel() == 3)
			{
				unpoShotCount = Math.Max(unpoShotCount, 3);
			}
			if (getChargeLevel() == 4)
			{
				unpoShotCount = Math.Max(unpoShotCount, 4);
			}
		}
		else if (isCharging())
		{
			stopCharge();
		}
		else if (!(charState is Hurt))
		{
			stopCharge();
		}
	}

	public void shoot(bool doCharge, bool skipCharge = false)
	{
		int chargeLevel = getChargeLevel();
		bool lv4Charge = false;
		int baseChargeLevel = chargeLevel;
		if (chargeLevel > 3) {
			chargeLevel = 3;
			lv4Charge = true;
		}
		if ((!doCharge && !player.isRaidBoss && chargeLevel == 3) || (!player.isRaidBoss && isHyperX && unpoShotCount <= 0) || !player.weapon.canShoot(chargeLevel, player) || player.weapon is AssassinBullet || player.weapon is UndisguiseWeapon)
		{
			return;
		}
		if (player.weapon is HyperBuster hb)
		{
			if (player.hyperChargeSlot > 2 && player.weapons[player.hyperChargeSlot] is not HyperBuster) {
				player.hyperChargeSlot = player.weapons.FindIndex(wp => wp is HyperBuster);
			}
			Weapon hyperChargeWeapon = player.weapons[player.hyperChargeSlot];
			shootTime = hb.getRateOfFire(player);
			if (hyperChargeWeapon is Sting || hyperChargeWeapon is RollingShield || hyperChargeWeapon is BubbleSplash || hyperChargeWeapon is ParasiticBomb)
			{
				doCharge = true;
				chargeLevel = 3;
				hb.shootTime = hb.getRateOfFire(player);
				hb.ammo -= hb.getChipFactoredAmmoUsage(player, chargeLevel);
				if (hb.ammo < 0) {
					hb.ammo = 0;
				}
				player.changeWeaponSlot(player.hyperChargeSlot);
				if (hyperChargeWeapon is BubbleSplash bs)
				{
					bs.hyperChargeDelay = 0.25f;
				}
			}
		}
		else
		{
			shootTime = player.weapon.rateOfFire;
		}
		if ((chargeLevel == 2 || chargeLevel == 3) && player.weapons.FirstOrDefault((Weapon w) => w is HyperBuster) is HyperBuster hbWep)
		{
			hbWep.shootTime = hbWep.getRateOfFire(player);
		}
		/*
		if (stockedXSaber >= 1 && chargeLevel < 3) {
			if (xSaberCooldown == 0f) {
				stockSaber(stockOrUnstock: false);
				changeState(new XSaberState(grounded), forceChange: true);
			}
			return;
		}
		*/
		if (isHyperX && !player.weapon.canShoot(chargeLevel, player)) {
			return;
		}
		bool hasShootSprite = !string.IsNullOrEmpty(charState.shootSprite);
		if (shootAnimTime == 0f) {
			if (hasShootSprite) {
				changeSprite(getSprite(charState.shootSprite), resetFrame: false);
			}
		}
		else if (charState is Idle)
		{
			base.frameIndex = 0;
			base.frameTime = 0f;
		}
		if (charState is LadderClimb)
		{
			if (player.input.isHeld("left", player))
			{
				base.xDir = -1;
			}
			else if (player.input.isHeld("right", player))
			{
				base.xDir = 1;
			}
		}
		if (charState is XUPGrabState)
		{
			changeToIdleOrFall();
		}
		if (!base.currentFrame.getBusterOffset().HasValue && hasShootSprite)
		{
			changeSprite(getSprite(charState.shootSprite), resetFrame: false);
		}
		if (hasShootSprite)
		{
			shootAnimTime = 0.3f;
		}
		int xDir = getShootXDir();
		int cl = (doCharge ? chargeLevel : 0);
		if (player.weapon is GigaCrush) {
			cl = 0;
		}
		if (Buster.isWeaponUnpoBuster(player.weapon)) {
			cl = 2;
		}
		int rpcChargeLevel = cl;
		if (player.weapon is Buster && doCharge) {
			rpcChargeLevel = baseChargeLevel;
		}
		if (player.weapon is not Buster) {
			float ammoUseMul = 0.5f;
			bool canShoot = false;
			if (player.armArmorNum == (int)ArmorId.Max) {
				ammoUseMul *= 0.75f;
			}

			while (!canShoot && rpcChargeLevel > 1) {
				if (player.weapon.ammo >= player.weapon.getAmmoUsage(rpcChargeLevel) * ammoUseMul) {
					canShoot = true;
				} else {
					rpcChargeLevel--;
				}
			}
		}
		bool useXtremeBuster = (!player.isRaidBoss && rpcChargeLevel < 3 && player.character.stockedChargeLv == 0);
		if (player.character.stockedCharge > 0 && !useXtremeBuster) {
			player.character.stockedChargeLv = 0;
			if (player.ownedByLocalPlayer) {
				Global.serverClient?.rpc(
					RPC.playerToggle, (byte)player.id,
					(int)RPCToggleType.StockSetLv1
				);
			}
			rpcChargeLevel = 4;
		}
		if (player.character.stockedCharge > 0 && useXtremeBuster && rpcChargeLevel < 3) {
			if (player.character.hasOverclock(ArmorP.Arm) && player.character.stockedCharge % 2 == 1) {
				if (player.character.charState is not WallSlide) {
					shootTime = 0;
				}
				player.character.changeState(new XtremeChargeShot(2), forceChange: true);
			} else {
				if (player.character.charState is not WallSlide) {
					shootTime = 0;
				}
				player.character.changeState(new XtremeChargeShot(1), forceChange: true);
			}
			if (player != null && player.character?.ownedByLocalPlayer == true) {
				player.character.playSound("buster2X3", forcePlay: false, sendRpc: true);
			}
		} else if (
			!player.weapon.forceDefaultXShot &&
			rpcChargeLevel >= 3 &&
			(player.hasArmArmor(ArmorId.Giga) || player.hasArmArmor(ArmorId.Xtreme))
		) {
			changeState(new X2ChargeShot(stockedCharge % 2 == 1 ? 1 : 0));
		} else {
			shootRpc(
				getShootPos(), player.weapon.index, xDir,
				rpcChargeLevel, player.getNextActorNetId(), sendRpc: true
			);
		}
		if (!skipCharge && baseChargeLevel >= 3 && lv4Charge && player.hasAllX3Armor()) {
			stockSaberNonStack(true);
			xSaberCooldown = 0.2f;
		}
		if (!isHyperX && !skipCharge && chargeLevel >= 3) {
			if (player.weapon is ParasiticBomb) {
				// Do nothing
			}
			else if (player.hasArmArmor((int)ArmorId.Xtreme)) {
				if (hasOverclock(ArmorP.Arm)) {
					if (stockedCharge < 4) {
						stockedCharge++;
					}
					if (stockedCharge < 3) {
						stockedCharge++;
					}
				} else {
					if (stockedCharge < 2) {
						stockedCharge++;
					}
				}
				shootTime = 0.25f;
				Global.serverClient?.rpc(RPC.playerToggle, (byte)player.id, (int)RPCToggleType.StockCharge);

				if (player.isRaidBoss) {
					if(lv4Charge) {
						stockedChargeLv = 1;
						stockedCharge = 4;
						Global.serverClient?.rpc(
							RPC.playerToggle, (byte)player.id,
							(int)RPCToggleType.StockSetLv2
						);
					} else {
						stockedCharge = 3;
					}
				}
			}
			else if (player.hasArmArmor(2)) {
				if (stockedCharge < 1) {
					stockedCharge = 1;
					Global.serverClient?.rpc(RPC.playerToggle, (byte)player.id, (int)RPCToggleType.StockCharge);
				}
				if (lv4Charge) {
					stockedChargeLv = 1;
					Global.serverClient?.rpc(
						RPC.playerToggle, (byte)player.id,
						(int)RPCToggleType.StockSetLv2
					);
				}
				if (lv4Charge || player.weapon is Buster) {
					shootTime = 0.25f;
					if (!hasUltimateArmorBS.getValue()) {
						shootTime = 0.5f;
					}
				} else {
					if (player.weapon.rateOfFire < 0.5f) {
						shootTime = 0.5f;
					}
				}
				Global.serverClient?.rpc(RPC.playerToggle, (byte)player.id, 5);
			}
		}
		else if (stockedCharge > 0)
		{
			stockedCharge--;
			if (stockedCharge <= 0) {
				Global.serverClient?.rpc(RPC.playerToggle, (byte)player.id, 6);
			}
		}
		if (!player.weapon.isStream && !(player.isX && player.isRaidBoss))
		{
			chargeTime = 0f;
		}
		else
		{
			streamCooldown = 0.25f;
		}
		if (isHyperX)
		{
			unpoShotCount--;
			if (unpoShotCount < 0)
			{
				unpoShotCount = 0;
			}
		}
		if (player.hasArmArmor((int)ArmorId.Force) &&
			player.hasAltArmor(ArmorP.Arm) &&
			player.weapon is Buster
		) {
			stockBusterCount--;
			if (stockBusterCount < 0) {
				stockBusterCount = 0;
			}
		}
	}

	public void shootRpc(Point pos, int weaponIndex, int xDir, int chargeLevel, ushort netProjId, bool sendRpc)
	{
		if (!player.isAI) {
			player.changeWeaponFromWi(weaponIndex);
		}
		Weapon weapon = player.weapon;
		if (weapon is not Buster && chargeLevel > 3) {
			chargeLevel = 3;
		}
		if (ownedByLocalPlayer && weaponIndex == 28 && weapon is HyperBuster hb) {
			Weapon hyperChargeWeapon = player.weapons[player.hyperChargeSlot];

			if (hyperChargeWeapon is not Buster || player.hasUltimateArmor()) {
				hb.ammo -= hb.getChipFactoredAmmoUsage(player, chargeLevel);
				if (hb.ammo < 0) { hb.ammo = 0; }
				weapon = hyperChargeWeapon;
				chargeLevel = 3;
			}
		}
		weapon.shoot(pos, xDir, player, chargeLevel, netProjId);
		if (ownedByLocalPlayer && sendRpc)
		{
			byte playerIdByte = (byte)player.id;
			byte xDirByte = (byte)(xDir + 128);
			byte chargeLevelByte = (byte)chargeLevel;
			byte[] netProjIdBytes = BitConverter.GetBytes(netProjId);
			byte[] xBytes = BitConverter.GetBytes((short)pos.x);
			byte[] yBytes = BitConverter.GetBytes((short)pos.y);
			byte weaponIndexByte = (byte)weapon.index;
			RPC shootRpc = RPC.shoot;
			if (weapon is FireWave)
			{
				shootRpc = RPC.shootFast;
			}
			Global.serverClient?.rpc(shootRpc, playerIdByte, xBytes[0], xBytes[1], yBytes[0], yBytes[1], xDirByte, chargeLevelByte, netProjIdBytes[0], netProjIdBytes[1], weaponIndexByte);
		}
	}

	public bool canScan()
	{
		if (player.isAI)
		{
			return false;
		}
		if (invulnTime > 0f)
		{
			return false;
		}
		if (!(charState is Idle) && !(charState is Run) && !(charState is Jump) && !(charState is Fall) && !(charState is WallKick) && !(charState is WallSlide) && !(charState is Dash) && !(charState is Crouch) && !(charState is AirDash))
		{
			return false;
		}
		if (Global.level.is1v1())
		{
			return false;
		}
		return true;
	}

	public bool canScanXtr() {
		if (!player.isAI
			&& (charState is Idle || charState is Run ||charState is Jump
			|| charState is Fall || charState is WallKick ||charState is WallSlide || charState is Dash
			|| charState is Crouch || charState is AirDash) 
		){
			return true;
		}
		return false;
	}

	public bool isHyperXOrReviving()
	{
		if (sprite.name.Contains("revive"))
		{
			return true;
		}
		if (isHyperXBS.getValue())
		{
			return true;
		}
		return false;
	}

	public bool hasBarrier(bool isOrange)
	{
		bool hasBarrier = barrierTime > 0f && barrierTime < barrierDuration - 0.12f;
		if (!isOrange)
		{
			if (hasBarrier)
			{
				return !player.hasChip(1);
			}
			return false;
		}
		if (hasBarrier)
		{
			return player.hasChip(1);
		}
		return false;
	}

	public void updateBarrier()
	{
		if (barrierTime <= 0f)
		{
			return;
		}
		if (barrierAnim != null)
		{
			if (barrierAnim.sprite.name == "barrier_start" && barrierAnim.isAnimOver())
			{
				string spriteName = (player.hasChip(1) ? "barrier2" : "barrier");
				barrierAnim.changeSprite(spriteName, resetFrame: true);
			}
			barrierAnim.changePos(getCenterPos());
		}
		barrierTime -= Global.spf;
		if (barrierTime <= 0f)
		{
			removeBarrier();
			barrierCooldown = maxBarrierCooldown;
		}
	}

	public void addBarrier(bool isFlinch)
	{
		if (ownedByLocalPlayer && barrierAnim == null && !(barrierTime > 0f) && !(barrierCooldown > 0f))
		{
			barrierFlinch = isFlinch;
			barrierAnim = new Anim(getCenterPos(), "barrier_start", 1, player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			barrierTime = barrierDuration;
			RPC.playerToggle.sendRpc(player.id, RPCToggleType.StartBarrier);
		}
	}

	public void removeBarrier()
	{
		if (ownedByLocalPlayer)
		{
			barrierTime = 0f;
			barrierAnim?.destroySelf();
			barrierAnim = null;
			RPC.playerToggle.sendRpc(player.id, RPCToggleType.StopBarrier);
		}
	}

	public void setShootRaySplasher(bool isShooting)
	{
		isShootingRaySplasher = isShooting;
		if (!isShooting)
		{
			raySplasherCooldown = 0f;
			raySplasherMod = 0;
			raySplasherCooldown2 = 0f;
			if (ownedByLocalPlayer)
			{
				RPC.playerToggle.sendRpc(player.id, RPCToggleType.StopRaySplasher);
			}
		}
	}

	public void removeBusterProjs()
	{
		chargedSpinningBlade = null;
		chargedFrostShield = null;
		chargedTunnelFang = null;
		changeSprite("mmx_" + charState.sprite, resetFrame: true);
	}

	public bool hasBusterProj()
	{
		if (chargedSpinningBlade == null && chargedFrostShield == null)
		{
			return chargedTunnelFang != null;
		}
		return true;
	}

	public void destroyBusterProjs()
	{
		chargedSpinningBlade?.destroySelf();
		chargedFrostShield?.destroySelf();
		chargedTunnelFang?.destroySelf();
	}

	public bool checkMaverickWeakness(ProjIds projId)
	{
		if (player.weapon is Torpedo)
		{
			return projId == ProjIds.ArmoredARoll;
		}
		if (player.weapon is Sting)
		{
			return projId == ProjIds.BoomerKBoomerang;
		}
		if (player.weapon is RollingShield)
		{
			return projId == ProjIds.SparkMSpark;
		}
		if (player.weapon is FireWave)
		{
			return projId == ProjIds.StormETornado;
		}
		if (player.weapon is Tornado)
		{
			return projId == ProjIds.StingCSting;
		}
		if (player.weapon is ElectricSpark)
		{
			if (projId != ProjIds.ChillPIcePenguin)
			{
				return projId == ProjIds.ChillPIceShot;
			}
			return true;
		}
		if (player.weapon is Boomerang)
		{
			if (projId != ProjIds.LaunchOMissle)
			{
				return projId == ProjIds.LaunchOTorpedo;
			}
			return true;
		}
		if (player.weapon is ShotgunIce)
		{
			if (projId != ProjIds.FlameMFireball)
			{
				return projId == ProjIds.FlameMOilFire;
			}
			return true;
		}
		if (player.weapon is CrystalHunter)
		{
			return projId == ProjIds.MagnaCMagnetMine;
		}
		if (player.weapon is BubbleSplash)
		{
			return projId == ProjIds.WheelGSpinWheel;
		}
		if (player.weapon is SilkShot)
		{
			if (projId != ProjIds.FStagFireball && projId != ProjIds.FStagDash && projId != ProjIds.FStagDashCharge)
			{
				return projId == ProjIds.FStagDashTrail;
			}
			return true;
		}
		if (player.weapon is SpinWheel)
		{
			if (projId != ProjIds.WSpongeChain)
			{
				return projId == ProjIds.WSpongeUpChain;
			}
			return true;
		}
		if (player.weapon is SonicSlicer)
		{
			return projId == ProjIds.CSnailCrystalHunter;
		}
		if (player.weapon is StrikeChain)
		{
			if (projId != ProjIds.OverdriveOSonicSlicer)
			{
				return projId == ProjIds.OverdriveOSonicSlicerUp;
			}
			return true;
		}
		if (player.weapon is MagnetMine)
		{
			if (projId != ProjIds.MorphMCScrap)
			{
				return projId == ProjIds.MorphMBeam;
			}
			return true;
		}
		if (player.weapon is SpeedBurner)
		{
			return projId == ProjIds.BCrabBubbleSplash;
		}
		if (player.weapon is AcidBurst)
		{
			if (projId != ProjIds.BBuffaloIceProj)
			{
				return projId == ProjIds.BBuffaloIceProjGround;
			}
			return true;
		}
		if (player.weapon is ParasiticBomb)
		{
			if (projId != ProjIds.GBeetleGravityWell)
			{
				return projId == ProjIds.GBeetleBall;
			}
			return true;
		}
		if (player.weapon is TriadThunder)
		{
			if (projId != ProjIds.TunnelRTornadoFang && projId != ProjIds.TunnelRTornadoFang2)
			{
				return projId == ProjIds.TunnelRTornadoFangDiag;
			}
			return true;
		}
		if (player.weapon is SpinningBlade)
		{
			if (projId != ProjIds.VoltCBall && projId != ProjIds.VoltCTriadThunder && projId != ProjIds.VoltCUpBeam)
			{
				return projId == ProjIds.VoltCUpBeam2;
			}
			return true;
		}
		if (player.weapon is RaySplasher)
		{
			return projId == ProjIds.CrushCArmProj;
		}
		if (player.weapon is GravityWell)
		{
			return projId == ProjIds.NeonTRaySplasher;
		}
		if (player.weapon is FrostShield)
		{
			if (projId != ProjIds.BHornetBee)
			{
				return projId == ProjIds.BHornetHomingBee;
			}
			return true;
		}
		if (player.weapon is TunnelFang)
		{
			if (projId != ProjIds.TSeahorseAcid1)
			{
				return projId == ProjIds.TSeahorseAcid2;
			}
			return true;
		}
		return false;
	}

	public Projectile getXProjFromHitbox(Point centerPoint)
	{
		Projectile proj = null;
		if (sprite.name.Contains("beam_saber") && sprite.name.Contains("2")) {
			float overrideDamage = 2f;
			if (!grounded) {
				overrideDamage = 2f;
			}
			proj = new GenericMeleeProj(new XSaber(player), centerPoint, ProjIds.X6Saber, player, overrideDamage, 0);
		} else if (sprite.name.Contains("beam_saber")) {
			proj = new GenericMeleeProj(
				new XSaber(player), centerPoint, ProjIds.XSaber, player,
				3, 26
			);
			if (!player.hasAnyArmor()) {
				proj.damager.damage = 2;
				proj.damager.flinch = 0;
			} else if (player.hasGoldenArmor()) {
				proj.damager.damage = 3;
			}
			if (hasUltimateArmorBS.getValue()) {
				proj.damager.damage = 2;
				proj.damager.flinch = 12;
			}
		}
		else if (sprite.name.Contains("nova_strike"))
		{
			if (specialState != (int)SpecialStateIds.ForceNovaStrike) {
				proj = new GenericMeleeProj(new NovaStrikeSeraph(player), centerPoint, ProjIds.NovaStrike, player);
			} else {
				proj = new GenericMeleeProj(new ForceNovaStrike(player), centerPoint, NewProjIds.ForceNovaStrike, player);
			}
		}
		else if (sprite.name.Contains("speedburner"))
		{
			proj = new GenericMeleeProj(new SpeedBurner(player), centerPoint, ProjIds.SpeedBurnerCharged, player);
		}
		else if (sprite.name.Contains("shoryuken"))
		{
			if (player.hasAllArmor(ArmorId.Giga)) {
				proj = new GenericMeleeProj(new ShoryukenWeapon(player), centerPoint, ProjIds.Shoryuken, player);
			} else {
				proj = new GenericMeleeProj(new KoryukennWeapon(player), centerPoint, NewProjIds.Koryuken, player);
			}
		}
		else if (sprite.name.Contains("unpo_grab_dash"))
		{
			proj = new GenericMeleeProj(new XUPGrab(), centerPoint, ProjIds.UPGrab, player, 0f, 0, 0f);
		}
		else if (sprite.name.Contains("unpo_punch"))
		{
			proj = new GenericMeleeProj(new XUPPunch(player), centerPoint, ProjIds.UPPunch, player);
		}
		else if (sprite.name.Contains("unpo_air_punch"))
		{
			proj = new GenericMeleeProj(new XUPPunch(player), centerPoint, ProjIds.UPPunch, player, 3f, 12);
		}
		else if (sprite.name.Contains("unpo_parry_start"))
		{
			proj = new GenericMeleeProj(new XUPParry(), centerPoint, ProjIds.UPParryBlock, player, 0f, 0, 1f);
		}
		return proj;
	}

	public bool isAttacking()
	{
		if (!sprite.name.Contains("attack") && !sprite.name.Contains("zero_hyouretsuzan") && !sprite.name.Contains("zero_raijingeki") && !sprite.name.Contains("zero_ryuenjin") && !sprite.name.Contains("zero_rakukojin") && !sprite.name.Contains("zero_raijingeki2") && !sprite.name.Contains("zero_eblade") && !sprite.name.Contains("zero_rising") && !sprite.name.Contains("zero_quakeblazer") && !sprite.name.Contains("zero_genmu") && !sprite.name.Contains("zero_projswing") && !sprite.name.Contains("zero_tbreaker") && !sprite.name.Contains("zero_spear") && !sprite.name.Contains("punch") && !sprite.name.Contains("zero_kick_air"))
		{
			return sprite.name.Contains("zero_dropkick");
		}
		return true;
	}

	public void updateZero()
	{
		if (ownedByLocalPlayer && reversedGravity && pos.y < -10) {
			HyorogaWeapon.enterReversal(this);
		}

		player.raijingekiWeapon.update();
		player.zeroAirSpecialWeapon.update();
		player.zeroUppercutWeaponA.update();
		player.zeroUppercutWeaponS.update();
		player.zeroDownThrustWeaponA.update();
		player.zeroDownThrustWeaponS.update();
		player.zeroGigaAttackWeapon.update();
		player.zeroGigaAttackWeapon.charLinkedUpdate(this, true);
		if (dashAttackCooldown > 0f)
		{
			dashAttackCooldown = Helpers.clampMin0(dashAttackCooldown - Global.spf);
		}
		if (airAttackCooldown > 0f)
		{
			airAttackCooldown = Helpers.clampMin0(airAttackCooldown - Global.spf);
		}
		Helpers.decrementTime(ref wallKickCooldown);
		Helpers.decrementTime(ref saberCooldown);
		Helpers.decrementTime(ref xSaberCooldown);
		Helpers.decrementTime(ref genmuCooldown);
		Helpers.decrementTime(ref zSaberShotCooldown);
		Helpers.decrementTime(ref knuckleSoundCooldown);
		Helpers.decrementTime(ref hyorogaCooldown);
		if (shootAnimTime > 0f)
		{
			shootAnimTime -= Global.spf;
			if (shootAnimTime <= 0f)
			{
				shootAnimTime = 0f;
				changeSpriteFromName(charState.defaultSprite, resetFrame: false);
				if (charState is WallSlide)
				{
					base.frameIndex = sprite.frames.Count - 1;
				}
			}
		}
		Weapon gigaWeapon = player.zeroGigaAttackWeapon;
		if (gigaWeapon.ammo >= gigaWeapon.maxAmmo)
		{
			weaponHealAmount = 0f;
		}
		if (weaponHealAmount > 0f && player.health > 0f)
		{
			weaponHealTime += Global.spf;
			if ((double)weaponHealTime > 0.05)
			{
				weaponHealTime = 0f;
				weaponHealAmount -= 1f;
				gigaWeapon.ammo = Helpers.clampMax(gigaWeapon.ammo + 1f, gigaWeapon.maxAmmo);
				playSound("heal", forcePlay: true);
			}
		}
		bool attackPressed = false;
		if (!(player.weapon is AssassinBullet))
		{
			if (player.input.isPressed("shoot", player))
			{
				attackPressed = true;
				framesSinceLastAttack = 0;
			}
			else
			{
				framesSinceLastAttack++;
			}
		}
		if (player.chargeButtonHeld() && (player.scrap > 0 || !player.isSaberZero() || player.weapon is AssassinBullet) && ctfFlag == null && rideChaser == null && rideArmor == null)
		{
			if (stockedXSaber <= 0 && !isInvulnerableAttack())
			{
				increaseCharge();
			}
		} else {
			// ToDo: Add a bool to CharState to check this.
			if (isCharging() &&
				charState is not DropKickState &&
				charState is not Ryuenjin &&
				charState is not Rekkoha &&
				charState is not Rakuhouha &&
				charState is not Hyouretsuzan &&
				charState is not HyorogaState &&
				charState is not KKnuckleParryMeleeState &&
				charState is not ZSaberProjSwingState &&
				charState is not Hurt
			) {
				int chargeLevel = getChargeLevel();
				if (player.weapon is AssassinBullet) {
					shootAssassinShot();
				} else {
					zeroShoot(chargeLevel);
				}
				stopCharge();
			} else if (isCharging() && stockedXSaber <= 0 && !isInvulnerableAttack()) {
				increaseCharge();
			} else {
				stopCharge();
			}
		}
		chargeLogic();
		Helpers.decrementTime(ref zeroLemonCooldown);

		if (!player.isZBusterZero() &&
			player.input.isPressed("special2", player) &&
			charState is not HyperZeroStart && (
				!hyperZeroUsed ||
				!isNightmareZero &&
				!isAwakenedZero() &&
				!isBlackZero() &&
				!isBlackZero2()
			) && !(charState is WarpIn)
		) {
			if (player.scrap >= hyperZeroCost) {
				if (player.isZBusterZero() && player.zeroHyperMode != 0) {
					player.zeroHyperMode = 0;
				}
				changeState(new HyperZeroStart(player.zeroHyperMode), forceChange: true);
			} else {
				Global.level.gameMode.setHUDErrorMessage(
					player, hyperZeroCost + " scrap needed to enter hypermode.",
					playSound: false, resetCooldown: true
				);
			}
		}

		if (player.isZBusterZero())
		{
			if (charState.canShoot() && !isCharging())
			{
				bool num = player.input.isPressed("shoot", player);
				if (num)
				{
					lastShootPressed = Global.frameCount;
				}
				int framesSinceLastShootPressed = Global.frameCount - lastShootPressed;
				int framesSinceLastShootReleased = Global.frameCount - lastShootReleased;
				player.input.isHeld("shoot", player);
				if (num || (framesSinceLastShootPressed < Global.normalizeFrames(6) && framesSinceLastShootReleased > Global.normalizeFrames(30)))
				{
					if (stockedXSaber >= 1)
					{
						if (!doubleBusterDone || stockedCharge >= 1)
						{
							changeState(new ZeroDoubleBuster(isSecond: true, isPinkCharge: false), forceChange: true);
						}
						else if (xSaberCooldown == 0f)
						{
							swingStockedSaber();
						}
						return;
					}
					if (zeroLemonCooldown == 0f)
					{
						zeroLemonCooldown = 0.15f;
						zeroShoot(0);
						return;
					}
				}
			}
			if (player.input.isPressed("special1", player) && charState.canAttack() && xSaberCooldown == 0f)
			{
				xSaberCooldown = 1f;
				if (stockedXSaber >= 1)
				{
					swingStockedSaber();
				}
				else
				{
					changeState(new ZSaberProjSwingState(grounded, shootProj: false), forceChange: true);
				}
			}
			if (player.input.isPressed("special2", player) &&
				!isBlackZero2() && !(charState is WarpIn) && 
				!(charState is HyperZeroStart)
			)
			{
				if (player.scrap >= hyperZeroCost)
				{
					changeState(new HyperZeroStart(0), forceChange: true);
				}
				else
				{
					Global.level.gameMode.setHUDErrorMessage(
						player, hyperZeroCost + " metal needed to enter hypermode.",
						playSound: false, resetCooldown: true
				);
				}
			}
			/*
			if (player.input.isWeaponLeftOrRightHeld(player)
				&& player.scrap >= hyperZeroCost && !isBlackZero2()
				&& !(charState is HyperZeroStart) && invulnTime == 0f
				&& rideChaser == null && rideArmor == null && !(charState is WarpIn)
			) {
				hyperProgress += Global.spf;
			}
			else
			{
				hyperProgress = 0f;
			}
			if (hyperProgress >= 1f &&
				player.scrap >= hyperZeroCost
				&& !isBlackZero2()
			) {
				hyperProgress = 0f;
				changeState(new HyperZeroStart(0), forceChange: true);
			}
			*/
			return;
		}
		bool lenientAttackPressed = attackPressed || framesSinceLastAttack < 5;
		bool spcPressed = player.input.isPressed("special1", player);

		//bool spcActivated = false;
		/*
		if (hyorogaCooldown > 0f && charState is HyorogaState)
		{
			lenientAttackPressed = false;
		}
		if (lenientAttackPressed && charState is HyorogaState)
		{
			hyorogaCooldown = 0.4f;
		}
		if (player.isDisguisedAxl && player.axlWeapon is UndisguiseWeapon)
		{
			lenientAttackPressed = false;
			spcPressed = false;
		}
		bool isMidairRising = ((lenientAttackPressed && player.zeroUppercutWeaponA is RisingWeapon) || (spcPressed && player.zeroUppercutWeaponS is RisingWeapon)) && canAirDash() && flag == null;
		bool notUpLogic = !player.input.isHeld("up", player) || !isMidairRising;
		if (player.zeroAirSpecialWeapon.type != 0 && spcPressed && !player.input.isHeld("down", player) && !isAttacking() && !player.hasKnuckle() && (charState is Jump || charState is Fall || charState is WallKick) && !isInvulnerableAttack() && (player.zeroUppercutWeaponS.type != 2 || !player.input.isHeld("up", player)))
		{
			player.zeroAirSpecialWeapon.attack(this);
		}
		else if (lenientAttackPressed && !player.hasKnuckle() && charState.canAttack() && !isAttacking() && notUpLogic && !player.input.isHeld("down", player) && (charState is Idle || charState is Crouch || charState is Run || charState is Dash || charState is AirDash || charState is Jump || charState is Fall))
		{
			if (stockedXSaber)
			{
				if (xSaberCooldown == 0f)
				{
					xSaberCooldown = 1f;
					stockSaber(stockOrUnstock: false);
					changeState(new ZSaberProjSwingState(grounded, shootProj: true), forceChange: true);
				}
				return;
			}
			if ((charState is Idle || charState is Crouch || charState is Run || charState is Dash) && isAwakenedGenmuZero())
			{
				if (genmuCooldown == 0f && xSaberCooldown < 0.5f)
				{
					genmuCooldown = 2f;
					changeState(new GenmuState(), forceChange: true);
				}
				return;
			}
			if (isAwakenedZero())
			{
				if (xSaberCooldown == 0f && genmuCooldown < 1f)
				{
					xSaberCooldown = 1f;
					changeState(new ZSaberProjSwingState(grounded, shootProj: true), forceChange: true);
				}
				return;
			}
		}
		if (charState.canAttack() && charState is Idle && !player.hasKnuckle() && ((sprite.name == "zero_attack" && base.framePercent > 0.7f) || (sprite.name == "zero_attack2" && base.framePercent > 0.55f)) && spcPressed && !player.input.isHeld("up", player) && !player.input.isHeld("down", player))
		{
			player.raijingekiWeapon.attack2(this);
		}
		else if (charState.canAttack() && charState is Idle && player.hasKnuckle() && ((sprite.name == "zero_punch" && base.framePercent > 0.6f) || (sprite.name == "zero_punch2" && base.framePercent > 0.6f)) && spcPressed && !player.input.isHeld("up", player) && !player.input.isHeld("down", player))
		{
			player.raijingekiWeapon.attack2(this);
		}
		else if (charState.canAttack() && (spcPressed || lenientAttackPressed) && !isAttacking())
		{
			if (charState is Idle || charState is Run || charState is Crouch)
			{
				if (player.input.isHeld("up", player))
				{
					spcActivated = true;
					if (ryuenjinCooldown <= 0f)
					{
						changeState(new Ryuenjin(lenientAttackPressed ? player.zeroUppercutWeaponA : player.zeroUppercutWeaponS, isUnderwater()), forceChange: true);
					}
				}
				else if (player.input.isHeld("down", player))
				{
					if (spcPressed && rakuhouhaCooldown == 0f && flag == null)
					{
						spcActivated = true;
						float gigaAmmoUsage = gigaWeapon.getAmmoUsage(0);
						if (gigaWeapon.ammo >= gigaAmmoUsage)
						{
							player.zeroGigaAttackWeapon.addAmmo(0f - gigaAmmoUsage, player);
							if (player.zeroGigaAttackWeapon is RekkohaWeapon)
							{
								changeState(new Rekkoha(player.zeroGigaAttackWeapon), forceChange: true);
							}
							else
							{
								changeState(new Rakuhouha(player.zeroGigaAttackWeapon), forceChange: true);
							}
						}
					}
				}
				else if (!lenientAttackPressed)
				{
					player.raijingekiWeapon.attack(this);
				}
			}
			else if (charState is Jump || charState is Fall || charState is WallKick)
			{
				if (player.input.isHeld("up", player) && isMidairRising)
				{
					spcActivated = true;
					if (ryuenjinCooldown <= 0f)
					{
						changeState(new Ryuenjin((player.zeroUppercutWeaponA is RisingWeapon) ? player.zeroUppercutWeaponA : player.zeroUppercutWeaponS, isUnderwater()), forceChange: true);
					}
				}
				else if (player.input.isHeld("down", player))
				{
					spcActivated = true;
					if (hyouretsuzanCooldown <= 0f)
					{
						if (!player.hasKnuckle())
						{
							changeState(new Hyouretsuzan(lenientAttackPressed ? player.zeroDownThrustWeaponA : player.zeroDownThrustWeaponS), forceChange: true);
						}
						else
						{
							changeState(new DropKickState(), forceChange: true);
						}
					}
				}
				else if ((Options.main.swapAirAttacks || airAttackCooldown == 0f) && !lenientAttackPressed && !player.hasKnuckle() && (player.zeroAirSpecialWeapon.type == 0 || !spcPressed))
				{
					playSound("saber1", forcePlay: false, sendRpc: true);
					changeState(new Fall(), forceChange: true);
					changeSprite(Options.main.getSpecialAirAttack(), resetFrame: true);
					if (!Options.main.swapAirAttacks)
					{
						airAttackCooldown = maxAirAttackCooldown;
					}
				}
			}
			else if (charState is Dash && !lenientAttackPressed)
			{
				if (player.hasKnuckle())
				{
					if (!(dashAttackCooldown > 0f))
					{
						changeState(new ZeroSpinKickState(), forceChange: true);
					}
					return;
				}
				if (dashAttackCooldown > 0f)
				{
					return;
				}
				dashAttackCooldown = maxDashAttackCooldown;
				slideVel = (float)xDir * getDashSpeed() * getRunSpeed();
				changeState(new Idle(), forceChange: true);
				playSound("saber1", forcePlay: false, sendRpc: true);
				changeSprite("zero_attack_dash2", resetFrame: true);
			}
		}
		if (charState.canAttack() && !spcActivated && lenientAttackPressed)
		{
			if (!isAttacking())
			{
				if (charState is LadderClimb)
				{
					if (player.input.isHeld("left", player))
					{
						xDir = -1;
					}
					else if (player.input.isHeld("right", player))
					{
						xDir = 1;
					}
				}
				string attackSprite = charState.attackSprite;
				if (player.hasKnuckle())
				{
					attackSprite = attackSprite.Replace("attack", "punch");
					string attackSound = "punch1";
					if (charState is Jump || charState is Fall || charState is WallKick)
					{
						attackSprite = "kick_air";
					}
					if (charState is Dash)
					{
						if (!(dashAttackCooldown > 0f))
						{
							changeState(new ZeroSpinKickState(), forceChange: true);
						}
						return;
					}
					if (charState is Crouch)
					{
						return;
					}
					if (Global.spriteNames.Contains(getSprite(attackSprite)))
					{
						playSound(attackSound, forcePlay: false, sendRpc: true);
					}
					if (charState is Run)
					{
						changeState(new Idle(), forceChange: true);
					}
					else if (charState is Jump)
					{
						changeState(new Fall(), forceChange: true);
					}
				}
				else
				{
					if (charState is Run)
					{
						changeState(new Idle(), forceChange: true);
					}
					else if (charState is Jump)
					{
						changeState(new Fall(), forceChange: true);
					}
					else if (charState is Dash)
					{
						if (dashAttackCooldown > 0f)
						{
							return;
						}
						dashAttackCooldown = maxDashAttackCooldown;
						slideVel = (float)xDir * getDashSpeed() * getRunSpeed();
						changeState(new Idle(), forceChange: true);
					}
					if (charState is Fall && Options.main.swapAirAttacks)
					{
						if (airAttackCooldown > 0f)
						{
							return;
						}
						airAttackCooldown = maxAirAttackCooldown;
					}
				}
				changeSprite(getSprite(attackSprite), resetFrame: true);
				if (!player.hasKnuckle())
				{
					if (stockedXSaber || isAwakenedZero())
					{
						stockSaber(stockOrUnstock: false);
						playSound("saberShot", forcePlay: false, sendRpc: true);
						if (zSaberShotCooldown == 0f)
						{
							zSaberShotCooldown = maxZSaberShotCooldown;
							Global.level.delayedActions.Add(new DelayedAction(delegate
							{
								new ZSaberProj(new ZSaber(player), pos.addxy(30 * getShootXDir(), -20f), getShootXDir(), player, player.getNextActorNetId(), rpc: true);
							}, 0.1f));
						}
					}
					else
					{
						playSound("saber1", forcePlay: false, sendRpc: true);
					}
				}
			}
			else if (charState is Idle && sprite.name == "zero_attack" && base.framePercent > 0.4f)
			{
				playSound("saber2", forcePlay: false, sendRpc: true);
				changeSprite("zero_attack2", resetFrame: true);
				turnToInput(player.input, player);
			}
			else if (charState is Idle && sprite.name == "zero_attack2" && base.framePercent > 0.4f)
			{
				playSound("saber3", forcePlay: false, sendRpc: true);
				changeSprite("zero_attack3", resetFrame: true);
				turnToInput(player.input, player);
			}
			else if (charState is Idle && sprite.name == "zero_punch" && base.framePercent > 0.4f)
			{
				changeSprite("zero_punch2", resetFrame: true);
				playSound("punch2");
				turnToInput(player.input, player);
			}
		}
		*/
		if (!isInvulnerableAttack() && !(sprite.name.Contains("shoot") && !isCharging())) {
			if (charState is Idle || charState is Run || charState is Crouch || charState is Dash) {
				updateZeroGroundCommands();
			} else if (charState is Jump || charState is Fall
				|| charState is LadderClimb || charState is WallKick
			) {
				updateZeroAirCommands();
			} else if (charState is WallSlide && lenientAttackPressed && !isAttacking()) {
				doZeroGenericAttack(charState.attackSprite, "saber1"); return;
			}
		}
		if (isAttacking() && isAnimOver() && sprite.name != "zero_attack_air2" && !(charState is ZSaberProjSwingState))
		{
			changeSprite(getSprite(charState.defaultSprite), resetFrame: true);
			if (charState is WallSlide)
			{
				base.frameIndex = sprite.frames.Count - 1;
			}
		}
	}

	public void swingStockedSaber()
	{
		xSaberCooldown = 1f;
		doubleBusterDone = false;
		stockSaber(addCharge: false);
		changeState(new ZSaberProjSwingState(grounded, shootProj: true), forceChange: true);
	}

	public Projectile getZeroProjFromHitbox(Collider collider, Point centerPoint)
	{
		Projectile proj = null;
		if (sprite.name == "zero_attack")
		{
			proj = new GenericMeleeProj(
				player.zSaberWeapon, centerPoint, ProjIds.ZSaber1, player, 2f, 0, 0.25f, null,
				isShield: false, isDeflectShield: false, isReflectShield: false
			);
		}
		else if (sprite.name == "zero_attack2")
		{
			proj = new GenericMeleeProj(
				player.zSaberWeapon, centerPoint, ProjIds.ZSaber2, player, 2f, 4, 0.5f, null,
				isShield: false, isDeflectShield: false, isReflectShield: false
			);
		}
		else if (sprite.name == "zero_attack3")
		{
			proj = new GenericMeleeProj(
				player.zSaberWeapon, centerPoint, ProjIds.ZSaber3, player, 3, 26, 0.25f, null,
				isShield: false, isDeflectShield: false, isReflectShield: false
			);
		}
		else if (sprite.name == "zero_punch")
		{
			proj = new GenericMeleeProj(player.kKnuckleWeapon, centerPoint, ProjIds.KKnuckle, player, 2f, 0, 0.25f);
		}
		else if (sprite.name == "zero_punch2")
		{
			proj = new GenericMeleeProj(player.kKnuckleWeapon, centerPoint, ProjIds.KKnuckle2, player, 2f, 4, 0.25f);
		}
		else if (sprite.name == "zero_spinkick")
		{
			proj = new GenericMeleeProj(player.kKnuckleWeapon, centerPoint, ProjIds.KKnuckleSpinKick, player, 2f, 0, 0.5f);
		}
		else if (sprite.name == "zero_kick_air")
		{
			proj = new GenericMeleeProj(player.kKnuckleWeapon, centerPoint, ProjIds.KKnuckleAirKick, player, 2f, 0, 0.25f);
		}
		else if (sprite.name == "zero_parry_start")
		{
			proj = new GenericMeleeProj(new KKnuckleParry(), centerPoint, ProjIds.KKnuckleParryStart, player, 0f, 26, 0.25f);
		}
		else if (sprite.name == "zero_parry")
		{
			proj = new GenericMeleeProj(new KKnuckleParry(), centerPoint, ProjIds.KKnuckleParry, player, 1, 26, 2f);
		}
		else if (sprite.name == "zero_shoryuken")
		{
			proj = new GenericMeleeProj(player.zeroUppercutWeaponA, centerPoint, ProjIds.KKnuckleShoryuken, player, 3f, 4, 2f);
		}
		else if (sprite.name == "zero_megapunch")
		{
			proj = new GenericMeleeProj(player.raijingekiWeapon, centerPoint, ProjIds.KKnuckleMegaPunch, player, 4f, 26, 0.25f);
		}
		else if (sprite.name == "zero_dropkick")
		{
			proj = new GenericMeleeProj(player.zeroDownThrustWeaponA, centerPoint, ProjIds.KKnuckleDropKick, player, 3f, 4, 2f);
		}
		else if (sprite.name == "zero_hyoroga_attack")
		{
			proj = new GenericMeleeProj(player.zeroAirSpecialWeapon, centerPoint, ProjIds.HyorogaSwing, player, 3f, 4, 0.25f);
		}
		else if (sprite.name == "zero_attack_dash")
		{
			proj = new GenericMeleeProj(
				player.zSaberWeapon, centerPoint, ProjIds.ZSaberdash, player, 2f, 0, 0.25f, null,
				isShield: false, isDeflectShield: false, isReflectShield: false
			);
		}
		else if (sprite.name == "zero_attack_dash2")
		{
			proj = new GenericMeleeProj(player.zSaberWeapon, centerPoint, ProjIds.Shippuuga, player, 2f, 13, 0.25f);
		}
		else if (sprite.name == "zero_attack_air")
		{
			proj = new GenericMeleeProj(
				player.zSaberWeapon, centerPoint, ProjIds.ZSaberair, player, 2f, 0, 0.25f, null,
				isShield: false, isDeflectShield: false, isReflectShield: false
			);
		}
		else if (sprite.name == "zero_attack_air2")
		{
			proj = new GenericMeleeProj(
				player.zSaberWeapon, centerPoint, NewProjIds.ZSaberSpin, player, 1f, 0, 1, null,
				isShield: false, isDeflectShield: false
			);
		}
		else if (sprite.name == "zero_ladder_attack")
		{
			proj = new GenericMeleeProj(
				player.zSaberWeapon, centerPoint, ProjIds.ZSaberladder, player, 3f, 0, 0.25f, null,
				isShield: false, isDeflectShield: false, isReflectShield: false
			);
		}
		else if (sprite.name == "zero_wall_slide_attack")
		{
			proj = new GenericMeleeProj(
				player.zSaberWeapon, centerPoint, ProjIds.ZSaberslide, player, 2f, 4, 0.25f, null,
				isShield: false, isDeflectShield: false, isReflectShield: false
			);
		}
		else if (sprite.name == "zero_attack_crouch")
		{
			proj = new GenericMeleeProj(
				player.zSaberWeapon, centerPoint, ProjIds.ZSabercrouch, player, 2f, 4, 0.25f, null,
				isShield: false, isDeflectShield: false, isReflectShield: false
			);
		}
		else if (sprite.name == "zero_raijingeki")
		{
			proj = new GenericMeleeProj(player.raijingekiWeapon, centerPoint, ProjIds.Raijingeki, player, 2f, 26, 1.25f);
		}
		else if (sprite.name == "zero_raijingeki2")
		{
			proj = new GenericMeleeProj(player.raijingeki2Weapon, centerPoint, ProjIds.Raijingeki2, player, 2f, 26, 1.25f);
		}
		else if (sprite.name == "zero_tbreaker")
		{
			proj = new GenericMeleeProj(player.raijingekiWeapon, centerPoint, ProjIds.TBreaker, player, 6f, 26, 0.5f);
		}
		else if (sprite.name == "zero_ryuenjin")
		{
			proj = new GenericMeleeProj(new RyuenjinWeapon(player), centerPoint, ProjIds.Ryuenjin, player, 2f, 0, 2f);
		}
		else if (sprite.name == "zero_eblade")
		{
			proj = new GenericMeleeProj(new EBladeWeapon(player), centerPoint, ProjIds.EBlade, player, 2f, 26, 1.75f);
		}
		else if (sprite.name == "zero_rising")
		{
			proj = new GenericMeleeProj(new RisingWeapon(player), centerPoint, ProjIds.Rising, player, 2f, 4, 2f);
		}
		else if (sprite.name.Contains("hyouretsuzan"))
		{
			proj = new GenericMeleeProj(new HyouretsuzanWeapon(player), centerPoint, ProjIds.Hyouretsuzan2, player, 2, 13, 2.25f);
		}
		else if (sprite.name.Contains("rakukojin")) {
			proj = new GenericMeleeProj(new RakukojinWeapon(player), centerPoint, ProjIds.Rakukojin, player, 3, 26, 2.25f);
		}
		else if (sprite.name.Contains("quakeblazer"))
		{
			proj = new GenericMeleeProj(new QuakeBlazerWeapon(player), centerPoint, ProjIds.QuakeBlazer, player, 2, 0, 1.75f);
		}
		else if (sprite.name.Contains("zero_projswing"))
		{
			proj = new GenericMeleeProj(
				player.zSaberProjSwingWeapon, centerPoint, ProjIds.ZSaberProjSwing, player, 3, 13, 0.5f, null,
				isShield: false, isDeflectShield: false, isReflectShield: true
			);
		}
		else if (sprite.name.Contains("zero_block") && !collider.isHurtBox())
		{
			proj = new GenericMeleeProj(
				player.zSaberWeapon, centerPoint, ProjIds.SwordBlock, player, 0f, 0, 0f, null,
				isShield: false, isDeflectShield: false, isReflectShield: false
			);
		}
		return proj;
	}

	private void zeroShoot(int chargeLevel)
	{
		if (player.isSaberZero() && player.scrap <= 0) {
			return;
		}
		if (player.scrap <= 0 && player.hasKnuckle() && isAwakenedZero()) {
			return;
		}
		if (player.isZBusterZero() && chargeLevel == 0)
		{
			for (int i = zeroLemonsOnField.Count - 1; i >= 0; i--)
			{
				if (zeroLemonsOnField[i].destroyed)
				{
					zeroLemonsOnField.RemoveAt(i);
				}
			}
			if (zeroLemonsOnField.Count >= 2)
			{
				return;
			}
		}
		if (shootAnimTime == 0f && (
			charState is ZeroGroundAttackState ||
			charState is ZeroGroundPunches ||
			charState is ZeroSpinKickState ||
			charState is MegaPunchState ||
			charState is KKnuckleParryStartState ||
			charState is Raijingeki ||
			charState is TBreakerState ||
			charState is SuiretsusanState ||
			charState is SwordBlock
		)) {
			changeToIdleOrFall();
		}
		string zeroShootSprite = getSprite(charState.shootSprite);
		bool nonDefaultSprite = false;
		if (!Global.sprites.ContainsKey(zeroShootSprite)) {
			zeroShootSprite = ((!grounded) ? "zero_fall_shoot" : "zero_shoot");
			nonDefaultSprite = true;
		}
		bool hasShootSprite = !string.IsNullOrEmpty(charState.shootSprite);
		if (shootAnimTime == 0f) {
			if (hasShootSprite) {
				changeSprite(zeroShootSprite, resetFrame: false);
				if (!nonDefaultSprite && zeroShootSprite == "zero_shoot") {
					sprite.frameIndex = 0;
					sprite.frameTime = 0;
					sprite.animTime = 0f;
				}
			}
			else if (!(charState is Crouch)) {
				return;
			}
		}
		else if (charState is Idle)
		{
			base.frameIndex = 0;
			base.frameTime = 0f;
		}
		if (charState is LadderClimb)
		{
			if (player.input.isHeld("left", player))
			{
				base.xDir = -1;
			}
			else if (player.input.isHeld("right", player))
			{
				base.xDir = 1;
			}
		}
		if (!base.currentFrame.getBusterOffset().HasValue && hasShootSprite)
		{
			changeSprite(zeroShootSprite, resetFrame: false);
		}
		if (hasShootSprite)
		{
			shootAnimTime = 0.3f;
		}
		Point shootPos = getShootPos();
		int xDir = getShootXDir();
		if (isAwakenedZero() && !player.isZBusterZero())
		{
			if (chargeLevel == 1)
			{
				new ShingetsurinProj(new Shingetsurin(player), getShootPos(), xDir, 0, player, player.getNextActorNetId(), rpc: true);
				playSound("ShingetsurinX5", forcePlay: false, sendRpc: true);
			}
			if (chargeLevel == 2)
			{
				playSound("ShingetsurinX5", forcePlay: false, sendRpc: true);
				new ShingetsurinProj(new Shingetsurin(player), getShootPos(), xDir, 0, player, player.getNextActorNetId(), rpc: true);
				Global.level.delayedActions.Add(new DelayedAction(delegate
				{
					new ShingetsurinProj(new Shingetsurin(player), getShootPos(), xDir, 0.15f, player, player.getNextActorNetId(), rpc: true);
					playSound("ShingetsurinX5", forcePlay: false, sendRpc: true);
				}, 0.15f));
			}
			if (chargeLevel == 3)
			{
				playSound("ShingetsurinX5", forcePlay: false, sendRpc: true);
				new ShingetsurinProj(new Shingetsurin(player), getShootPos(), xDir, 0, player, player.getNextActorNetId(), rpc: true);
				Global.level.delayedActions.Add(new DelayedAction(delegate
				{
					new ShingetsurinProj(new Shingetsurin(player), getShootPos(), xDir, 0.15f, player, player.getNextActorNetId(), rpc: true);
					playSound("ShingetsurinX5", forcePlay: false, sendRpc: true);
				}, 0.15f));
				Global.level.delayedActions.Add(new DelayedAction(delegate
				{
					new ShingetsurinProj(new Shingetsurin(player), getShootPos(), xDir, 0.3f, player, player.getNextActorNetId(), rpc: true);
					playSound("ShingetsurinX5", forcePlay: false, sendRpc: true);
				}, 0.3f));
			}
			if (chargeLevel == 4)
			{
				playSound("ShingetsurinX5", forcePlay: false, sendRpc: true);
				new ShingetsurinProj(new Shingetsurin(player), getShootPos(), xDir, 0, player, player.getNextActorNetId(), rpc: true);
				Global.level.delayedActions.Add(new DelayedAction(delegate
				{
					new ShingetsurinProj(new Shingetsurin(player), getShootPos(), xDir, 0.15f, player, player.getNextActorNetId(), rpc: true);
					playSound("ShingetsurinX5", forcePlay: false, sendRpc: true);
				}, 0.15f));
				Global.level.delayedActions.Add(new DelayedAction(delegate
				{
					new ShingetsurinProj(new Shingetsurin(player), getShootPos(), xDir, 0.3f, player, player.getNextActorNetId(), rpc: true);
					playSound("ShingetsurinX5", forcePlay: false, sendRpc: true);
				}, 0.3f));
			}
			if (!player.isZBusterZero() || !player.isAI) {
				player.scrap--;
			}
			if (player.scrap < 0)
			{
				player.scrap = 0;
			}
		} 
		else if(isNightmareZeroBS.getValue() && (!player.hasKnuckle() && !player.isRaidBoss))
		{
			if (chargeLevel == 1)
			{
			changeState(new ZSaberProjSwingState(grounded, shootProj: true), forceChange: true);
			}
			if (chargeLevel == 2)
			{
			playSound("NZBuster", forcePlay: false, sendRpc: true);
			new AZBusterProj(player.zeroBusterWeapon, shootPos, xDir, 0, player, player.getNextActorNetId(), rpc: true);
			}
			if (chargeLevel == 3)
			{
			changeState(new ZeroNightmareDoubleBuster(isSecond: false, isPinkCharge: true), forceChange: true);
			}
			if (chargeLevel == 4)
			{
			changeState(new ZeroNightmareDoubleBuster(isSecond: false, isPinkCharge: false), forceChange: true);
			}
			if (!player.isZBusterZero() || !player.isAI) {
				player.scrap--;
			}
			if (player.scrap < 0)
			{
				player.scrap = 0;
			}
		}
		 else {
			int type = 0;
			if (player.isZBusterZero()) {
				type = 1;
			} else if (player.hasKnuckle()) {
				type = 2;
			}
		
			if (player.isRaidBoss && player.isZBusterZero() && chargeLevel == 0) {
				playSound("buster2", forcePlay: false, sendRpc: true);
				zeroLemonCooldown = 0.15f;
				var lemon = new ZBuster2Proj(
					player.zeroBusterWeapon, shootPos,
					xDir, type, player,
					player.getNextActorNetId(), rpc: true
				);
				zeroLemonsOnField.Add(lemon);
				return;
			}
			if (stockedCharge >= 1) {
				changeState(new ZeroDoubleBuster(isSecond: true, isPinkCharge: true), forceChange: true);
			}
			else {
				switch (chargeLevel)
				{
				case 0:
				{
					playSound("busterX3", forcePlay: false, sendRpc: true);
					zeroLemonCooldown = 0.15f;
					BusterProj lemon = new BusterProj(player.zeroBusterWeapon, shootPos, xDir, 1, player, player.getNextActorNetId(), rpc: true);
					zeroLemonsOnField.Add(lemon);
					break;
				}
				case 1:
					if (type == 0 && !player.isAI) {
						player.scrap--;
					}
					zeroLemonCooldown = 0.375f;
					if (type == 2) {
						playSound("zbusterweak", forcePlay: false, sendRpc: true);
						new ZBuster1KProj(
							player.zeroBusterWeapon, shootPos, xDir,
							player, player.getNextActorNetId(), rpc: true
						);
						break;
					}
					playSound("buster2", forcePlay: false, sendRpc: true);
					new ZBuster2Proj(
						player.zeroBusterWeapon, shootPos, xDir,
						type, player, player.getNextActorNetId(), rpc: true
					);
					break;
				case 2:
					if (type == 0 && !player.isAI) {
						player.scrap--;
					}
					zeroLemonCooldown = 0.375f;
					if (type == 2) {
						playSound("buster2", forcePlay: false, sendRpc: true);
						new ZBuster2Proj(
							player.zeroBusterWeapon,
							shootPos, xDir, type, player,
							player.getNextActorNetId(), rpc: true
						);
					} else if (type == 0) { 
						playSound("buster3", forcePlay: false, sendRpc: true);
						new ZBuster3Proj(
							player.zeroBusterWeapon,
							shootPos, xDir, type, player,
							player.getNextActorNetId(), rpc: true
						);
					} else {
						playSound("buster3X3", forcePlay: false, sendRpc: true);
						new ZBuster4Proj(
							player.zeroBusterWeapon,
							shootPos, xDir, type, player,
							player.getNextActorNetId(), rpc: true
						);
					}
					break;
				case 3:
				case 4:
					if (type == 0 && !player.isAI) {
						player.scrap--;
					}
					if (chargeLevel == 3 && type == 1)
					{
						changeState(new ZeroDoubleBuster(isSecond: false, isPinkCharge: true), forceChange: true);
						break;
					}
					if (chargeLevel == 4 && canUseDoubleBusterCombo())
					{
						changeState(new ZeroDoubleBuster(isSecond: false, isPinkCharge: false), forceChange: true);
						break;
					}
					zeroLemonCooldown = 0.375f;
					if (chargeLevel == 3 && type == 2) {
						playSound("buster3", forcePlay: false, sendRpc: true);
						new ZBuster3Proj(
							player.zeroBusterWeapon,
							shootPos, xDir, type, player,
							player.getNextActorNetId(), rpc: true
						);
						break;
					}
					playSound("buster4", forcePlay: false, sendRpc: true);
					new ZBuster4Proj(player.zeroBusterWeapon, shootPos, xDir, type, player, player.getNextActorNetId(), rpc: true);
					break;
				}
			}
		}
		chargeTime = 0f;
	}

	public bool canUseDoubleBusterCombo()
	{
		if (player.isZBusterZero())
		{
			return true;
		}
		if (awakenedZeroTime > 0 && player.isAI) {
			return true;
		}
		//if (blackZeroTime > 0 && player.isAI) {
		//	return true;
		//}
		if (isNightmareZeroBS.getValue() && !player.hasKnuckle()) {
			return true;
		}
		return false;
	}

	public bool isCrouchSlashing()
	{
		if (charState is Crouch)
		{
			return isAttacking();
		}
		return false;
	}

	public bool isHyperZeroClangImmue()
	{
		if (isNightshadeZero() || isAwakenedGenmuZeroBS.getValue()) {
			return true;
		}
		return false;
	}

	public bool isBlackZero() {
		if (!player.isZero) {
			return false;
		}
		if (player.isRaidBoss) {
			return !player.isZBusterZero();
		}
		if (blackZeroTime > 0f) {
			return !player.isZBusterZero();
		}
		return false;
	}

	public bool isBlackZero2() {
		if (!player.isZero) {
			return false;
		}
		if (player.isRaidBoss) {
			return player.isZBusterZero();
		}
		if (blackZeroTime > 0f) {
			return player.isZBusterZero();
		}
		return false;
	}

	public bool isNightshadeZero() {
		if (!isBlackZero() && !isBlackZero2()) {
			return false;
		}
		if (player.isRaidBoss) {
			return true;
		}
		if (isBlackZero2() && timeInBlackZero > 60) {
			return true;
		}
		if (timeInBlackZero % 30 >= 15) {
			return true;
		}
		return false;
	}

	public bool isAwakenedZero() {
		if (!player.isZero) {
			return false;
		}
		if (player.isRaidBoss) {
			return true;
		}
		return awakenedZeroTime > 0f;
	}

	public bool isAwakenedGenmuZero() {
		if (!player.isZero) {
			return false;
		}
		if (player.isRaidBoss) {
			return true;
		}
		if (awakenedZeroTime % 30 >= 15) {
			return true;
		}
		return awakenedZeroTime > 60;
	}

	public bool isTwinPhantasm() {
		if (player.isZero) {
			return twinPhantasmTime > 0;// || player.isRaidBoss;
		}
		return false;
	}

	public bool isTriplePhantasm() {
		if (player.isZero) {
			return twinPhantasmTime > 0 && timeInTwinPhantasm % 30 >= 15;
		}
		return false;
	}

	public void updateAwakenedZero() {
		awakenedZeroTime += Global.spf;

		if (!player.isRaidBoss && !Global.level.isHyperMatch() && awakenedZeroTime > maxAwakenedZeroTime + Global.spf) {
			awakenedZeroTime = 0f;
		}
		updateAwakenedAura();
	}

	public void updateAwakenedAura()
	{
		if (lastAwakenedAuraFrameUpdate == Global.frameCount)
		{
			return;
		}
		lastAwakenedAuraFrameUpdate = Global.frameCount;
		awakenedAuraAnimTime += Global.spf;
		if (awakenedAuraAnimTime > 0.06f)
		{
			awakenedAuraAnimTime = 0f;
			awakenedAuraFrame++;
			if (awakenedAuraFrame > 3)
			{
				awakenedAuraFrame = 0;
			}
		}
	}

	public Collider getKaiserSigmaGlobalCollider()
	{
		if (player.isKaiserViralSigma())
		{
			if (sprite.name == "sigma3_kaiser_virus_return")
			{
				return null;
			}
			return new Collider(new Rect(0f, 0f, 20f, 32f).getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.Hurtbox, new Point(0f, 0f));
		}
		return new Collider(new Rect(0f, 0f, 60f, 110f).getPoints(), isTrigger: false, this, isClimbable: false, isStatic: false, HitboxFlag.None, new Point(0f, 0f));
	}

	public void changeToKaiserIdleOrFall()
	{
		changeState(new KaiserSigmaIdleState(), forceChange: true);
	}

	public bool isKaiserSigmaGrounded()
	{
		if (!(charState is KaiserSigmaHoverState))
		{
			return !(charState is KaiserSigmaFallState);
		}
		return false;
	}

	public bool canKaiserSpawn(out Point spawnPos)
	{
		Point? groundHit = getGroundHit(Global.halfScreenH);
		if (groundHit.HasValue)
		{
			Point groundPos = groundHit.Value;
			int w = 60;
			int h2 = 110;
			Rect rect = new Rect(new Point(groundPos.x - (float)(w / 2), groundPos.y - (float)h2), new Point(groundPos.x + (float)(w / 2), groundPos.y - 1f));
			List<CollideData> hits = null;
			hits = Global.level.checkCollisionsShape(rect.getShape(), null);
			if (hits.Any((CollideData h) => h.gameObject is Wall))
			{
				List<Point> hitPoints = new List<Point>();
				foreach (CollideData hit in hits)
				{
					if (hit?.hitData?.hitPoints != null)
					{
						hitPoints.AddRange(hit.hitData.hitPoints.Where((Point p) => p.y > pos.y - 30f));
					}
				}
				if (hitPoints.Count > 0)
				{
					Point bestHitPoint = hitPoints.OrderBy((Point p) => p.y).First();
					float savedH = rect.h();
					rect.y2 = bestHitPoint.y - 1f;
					rect.y1 = rect.y2 - savedH;
					groundPos.y = bestHitPoint.y;
				}
			}
			hits = Global.level.checkCollisionsShape(rect.getShape(), null);
			if (hits.Any((CollideData h) => h.gameObject is Wall))
			{
				spawnPos = Point.zero;
				return false;
			}
			foreach (Player player in Global.level.players)
			{
				Character otherChar = player?.character;
				if (otherChar != null && otherChar != this && otherChar.isHyperSigmaBS.getValue() && otherChar.player.isSigma1Or3() && pos.distanceTo(otherChar.pos) < 298f)
				{
					spawnPos = Point.zero;
					return false;
				}
			}
			spawnPos = groundPos;
			return true;
		}
		spawnPos = Point.zero;
		return false;
	}

	public void initNetCharState1()
	{
		isFrozenCastleActiveBS = new NetCharBoolState(this, 0, NetCharBoolStateNum.One, (Character character) => character.hasFrozenCastleBarrier());
		isStrikeChainHookedBS = new NetCharBoolState(this, 1, NetCharBoolStateNum.One, (Character character) => character.charState is StrikeChainHooked);
		shouldDrawArmBS = new NetCharBoolState(this, 2, NetCharBoolStateNum.One, (Character character) => character.shouldDrawArm());
		isAwakenedZeroBS = new NetCharBoolState(this, 3, NetCharBoolStateNum.One, (Character character) => character.isAwakenedZero());
		isAwakenedGenmuZeroBS = new NetCharBoolState(this, 4, NetCharBoolStateNum.One, (Character character) => character.isAwakenedGenmuZero());
		isInvisibleBS = new NetCharBoolState(this, 5, NetCharBoolStateNum.One, (Character character) => character.isInvisible());
		isHyperXBS = new NetCharBoolState(this, 6, NetCharBoolStateNum.One, (Character character) => character.isHyperX);
		isHyperSigmaBS = new NetCharBoolState(this, 7, NetCharBoolStateNum.One, (Character character) => character.isHyperSigma);
	}

	public byte updateAndGetNetCharState1()
	{
		isFrozenCastleActiveBS.updateValue();
		isStrikeChainHookedBS.updateValue();
		shouldDrawArmBS.updateValue();
		isAwakenedZeroBS.updateValue();
		isAwakenedGenmuZeroBS.updateValue();
		isInvisibleBS.updateValue();
		isHyperXBS.updateValue();
		isHyperSigmaBS.updateValue();
		return netCharState1;
	}

	public void initNetCharState2()
	{
		isHyperChargeActiveBS = new NetCharBoolState(this, 0, NetCharBoolStateNum.Two, (Character character) => character.player.showHyperBusterCharge());
		isSpeedDevilActiveBS = new NetCharBoolState(this, 1, NetCharBoolStateNum.Two, (Character character) => character.speedDevilTimer > 0);
		isInvulnBS = new NetCharBoolState(this, 2, NetCharBoolStateNum.Two, (Character character) => character.invulnTime > 0f);
		hasUltimateArmorBS = new NetCharBoolState(this, 3, NetCharBoolStateNum.Two, (Character character) => character.player.hasUltimateArmor());
		isDefenderFavoredBS = new NetCharBoolState(this, 4, NetCharBoolStateNum.Two, (Character character) => character.player.isDefenderFavored);
		hasSubtankCapacityBS = new NetCharBoolState(this, 5, NetCharBoolStateNum.Two, (Character character) => character.player.hasSubtankCapacity());
		isNightmareZeroBS = new NetCharBoolState(this, 6, NetCharBoolStateNum.Two, (Character character) => character.isNightmareZero);
		isDarkHoldBS = new NetCharBoolState(this, 7, NetCharBoolStateNum.Two, (Character character) => character.charState is DarkHoldState);
	}

	public byte updateAndGetNetCharState2()
	{
		isHyperChargeActiveBS.updateValue();
		isSpeedDevilActiveBS.updateValue();
		isInvulnBS.updateValue();
		hasUltimateArmorBS.updateValue();
		isDefenderFavoredBS.updateValue();
		hasSubtankCapacityBS.updateValue();
		isNightmareZeroBS.updateValue();
		isDarkHoldBS.updateValue();
		return netCharState2;
	}

	public void useAllSubTanks() {
		SubTank[] stList = player.subtanks.ToArray();
		if (!ownedByLocalPlayer || stList.Length <= 0  || player.health + healAmount >= player.maxHealth) {
			return;
		}
		int startPoint = (stList.Length - 1);

		for (int i = startPoint; i >= 0; i--) {
			if (i >= stList.Length || stList[i] == null) {
				continue;
			}
			if (stList[i].health > 0) {
				stList[i].use(this, false);
			}
			if (player.health + healAmount >= player.maxHealth) {
				break;
			}
		}
	}

	public void addCharMusicSource(string musicName, Point worldPos, bool moveWithActor) {
		if (destroyed || charMusicSource != null) {
			return;
		}
		if (musicSource != null) {
			removeCharMusicSource();
		}
		MusicWrapper ms = player.musicWrappers[musicName];
		ms.musicSourcePos = worldPos;
		ms.musicSourceActor = this;
		ms.volume = 0f;
		ms.moveWithActor = moveWithActor;
		ms.moveSnap = moveWithActor;
		ms.play();
		Global.level.musicSources.Add(ms);
		charMusicSource = ms;
	}

	public void removeCharMusicSource() {
		if (charMusicSource != null) {
			Global.level.musicSources.Remove(charMusicSource);
			charMusicSource.pause();
			charMusicSource.musicSourceActor = null;
			charMusicSource.volume = 0f;
			charMusicSource = null;
		}
	}
}
