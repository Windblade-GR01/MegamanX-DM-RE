using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using SFML.Graphics;
using SFML.System;

namespace MMXOnline;

public class Level
{
	public HashSet<GameObject> gameObjects = new HashSet<GameObject>();

	public List<Actor> mapSprites = new List<Actor>();

	public List<List<HashSet<GameObject>>> grid = new List<List<HashSet<GameObject>>>();

	public HashSet<HashSet<GameObject>> occupiedGridSets = new HashSet<HashSet<GameObject>>();

	public HashSet<Effect> effects = new HashSet<Effect>();

	public Dictionary<string, List<float>> recentClipCount = new Dictionary<string, List<float>>();

	public List<LoopingSound> loopingSounds = new List<LoopingSound>();

	public List<MusicWrapper> musicSources = new List<MusicWrapper>();

	public List<BoundBlasterAltProj> boundBlasterAltProjs = new List<BoundBlasterAltProj>();

	public List<CrystalHunterCharged> chargedCrystalHunters = new List<CrystalHunterCharged>();

	public List<DarkHoldProj> darkHoldProjs = new List<DarkHoldProj>();

	public List<GravityWellProj> unchargedGravityWells = new List<GravityWellProj>();

	public List<BackloggedSpawns> backloggedSpawns = new List<BackloggedSpawns>();

	public List<DelayedAction> delayedActions = new List<DelayedAction>();

	public Dictionary<ushort, float> recentlyDestroyedNetActors = new Dictionary<ushort, float>();

	public List<BufferedDestroyActor> bufferedDestroyActors = new List<BufferedDestroyActor>();

	public Dictionary<int, FailedSpawn> failedSpawns = new Dictionary<int, FailedSpawn>();

	public List<SpawnPoint> spawnPoints = new List<SpawnPoint>();

	public List<SpawnPoint> raceStartSpawnPoints = new List<SpawnPoint>();

	public List<NoScroll> noScrolls = new List<NoScroll>();

	public List<Rect> waterRects = new List<Rect>();

	public List<NavMeshNode> navMeshNodes = new List<NavMeshNode>();

	public List<ItemSpawner> itemSpawners = new List<ItemSpawner>();

	public List<Gate> gates = new List<Gate>();

	public Flag blueFlag;

	public Flag redFlag;

	public NavMeshNode redFlagNode;

	public NavMeshNode blueFlagNode;

	public ControlPoint hill;

	public List<ControlPoint> controlPoints = new List<ControlPoint>();

	public List<MovingPlatform> movingPlatforms = new List<MovingPlatform>();

	public VictoryPoint goal;

	public NavMeshNode goalNode;

	public float gravity;

	public bool camSetFirstTime;

	public float camX;

	public float camY;

	public float zoomScale;

	public int frameCount;

	public float twoFrameCycle;

	public string debugString;

	public string debugString2;

	public float lerpCamTime;

	public GameMode gameMode;

	public float cellWidth;

	public LevelData levelData;

	public int mirrorX;

	public long autoIncActorZIndex = -500000L;

	public long autoIncCharZIndex = -2000000L;

	public Texture[,] backgroundSprites;

	public Texture[,] backwallSprites;

	public Texture[,] foregroundSprites;

	public const int gridSize = 50;

	public bool started;

	public bool joinedLate;

	public int width;

	public int height;

	public bool equalCharDistribution;

	public bool supportsRideChasers;

	public bool rideArmorFlight;

	public float syncValue;

	public float? hostSyncValue;

	public byte crackedWallAutoIncId;

	public List<Action> debugDrawCalls = new List<Action>();

	public List<Parallax> parallaxes = new List<Parallax>();

	public List<Point> parallaxOffsets = new List<Point>();

	public List<Texture[,]> parallaxTextures = new List<Texture[,]>();

	public List<List<ParallaxSprite>> parallaxSprites = new List<List<ParallaxSprite>>();

	public float afkWarnTime = 60f;

	public float afkKickTime = 90f;

	public int startGoCount;

	public int startGridCount;

	public int flaggerCount;

	public const ushort maxReservedNetId = 50;

	public const ushort maxReservedCharNetId = 50;

	public const ushort redFlagNetId = 10;

	public const ushort blueFlagNetId = 11;

	public const ushort redFlagPedNetId = 12;

	public const ushort blueFlagPedNetId = 13;

	public const ushort cp1NetId = 14;

	public const ushort cp2NetId = 15;

	public ShaderWrapper backgroundShader;

	public Texture backgroundShaderImage;

	public ShaderWrapper parallaxShader;

	public Texture parallaxShaderImage;

	public List<Player> players = new List<Player>();

	public Player mainPlayer;

	private Player _specPlayer;

	public float time;

	public List<int> initSelWepIndices;

	public List<int> initAxlSelWepIndices;

	public PlayerCharData playerData;

	public List<PlayerCharData> cpuDatas;

	public float scaleW;

	public float scaleH;

	public float scaledW;

	public float scaledH;

	public Server server;

	public int equalCharDistributer;

	public int equalCharDistributerRed;

	public int equalCharDistributerBlue;

	private float powerplant2DarkTime = -1f;

	private int powerplant2State;

	public float blackJoinTime;

	public int camNotSetFrames;

	private int virusColorState;

	private float virusColorTime;

	private Color virusColor1 = new Color(99, 20, 99, 128);

	private Color virusColor2 = new Color(66, 20, 99, 128);

	public float shakeX;

	public float shakeY;

	public bool hasMovingPlatforms => movingPlatforms.Count > 0;

	public Player otherPlayer => players.FirstOrDefault((Player p) => !p.isMainPlayer);

	public Player specPlayer
	{
		get
		{
			return _specPlayer;
		}
		set
		{
			if (_specPlayer != value)
			{
				Point? prevCamPos = _specPlayer?.character?.getCamCenterPos();
				_specPlayer = value;
				if (_specPlayer?.character != null)
				{
					snapCamPos(_specPlayer.character.getCamCenterPos(), prevCamPos);
				}
			}
		}
	}

	public Player camPlayer
	{
		get
		{
			if (mainPlayer.isSpectator)
			{
				if (!Global.level.players.Contains(specPlayer))
				{
					specPlayer = getNextSpecPlayer(1);
					if (specPlayer == null)
					{
						return mainPlayer;
					}
					return specPlayer;
				}
				return specPlayer;
			}
			return mainPlayer;
		}
	}

	public bool isHost
	{
		get
		{
			if (Global.serverClient == null)
			{
				return true;
			}
			return Global.serverClient.isHost;
		}
	}

	public float camCenterX => camX + (float)(Global.halfScreenW * Global.viewSize);

	public float camCenterY => camY + (float)(Global.halfScreenH * Global.viewSize);

	public float killY
	{
		get
		{
			if (levelData.killY.HasValue)
			{
				return levelData.killY.Value;
			}
			return height + 60;
		}
	}

	public string getListCounts()
	{
		return effects.Count + "," + recentClipCount.Keys.Count + "," + loopingSounds.Count + "," + musicSources.Count + "," + boundBlasterAltProjs.Count + "," + chargedCrystalHunters.Count + "," + unchargedGravityWells.Count + "," + backloggedSpawns.Count + "," + delayedActions.Count + "," + recentlyDestroyedNetActors.Keys.Count + "," + bufferedDestroyActors.Count + "," + failedSpawns.Keys.Count;
	}

	public Player getNextSpecPlayer(int inc)
	{
		List<Player> otherPlayers = spectatablePlayers();
		if (otherPlayers.Count == 0)
		{
			return null;
		}
		int index = otherPlayers.IndexOf(specPlayer);
		if (index == -1)
		{
			index = 0;
		}
		index += inc;
		if (index < 0)
		{
			index = otherPlayers.Count - 1;
		}
		if (index >= otherPlayers.Count)
		{
			index = 0;
		}
		return otherPlayers[index];
	}

	public List<Player> spectatablePlayers()
	{
		return (from p in players
			where p != mainPlayer && !p.isSpectator
			orderby p.name
			select p).ToList();
	}

	public List<Player> nonSpecPlayers()
	{
		return players.Where((Player p) => !p.isSpectator).ToList();
	}

	public Level(LevelData levelData, PlayerCharData playerData, ExtraCpuCharData extraCpuCharData, bool joinedLate)
	{
		this.levelData = levelData;
		zoomScale = 3f;
		gravity = 800f;
		frameCount = 0;
		this.joinedLate = joinedLate;
		this.playerData = playerData;
		cpuDatas = extraCpuCharData?.cpuDatas;
		if (!string.IsNullOrEmpty(levelData.backgroundShader))
		{
			backgroundShader = Helpers.cloneShaderSafe(levelData.backgroundShader);
		}
		if (!string.IsNullOrEmpty(levelData.backgroundShaderImage))
		{
			backgroundShaderImage = Global.textures.GetValueOrDefault(levelData.backgroundShaderImage);
		}
		if (!string.IsNullOrEmpty(levelData.parallaxShader))
		{
			parallaxShader = Helpers.cloneShaderSafe(levelData.parallaxShader);
		}
		if (!string.IsNullOrEmpty(levelData.parallaxShaderImage))
		{
			parallaxShaderImage = Global.textures.GetValueOrDefault(levelData.parallaxShaderImage);
		}
		updateLevelShaders();
	}

	public void startLevel(Server server, bool joinedLate)
	{
		started = true;
		if (Global.isOffline)
		{
			SavedMatchSettings.mainOffline.saveToFile();
		}
		else
		{
			SavedMatchSettings.mainOnline.saveToFile();
		}
		InGameMainMenu.selectY = 0;
		UpgradeMenu.onUpgradeMenu = true;
		UpgradeArmorMenu.xGame = 1;
		Menu.exit();
		this.server = server;
		if (Global.quickStart && Global.quickStartFixedCam)
		{
			server.fixedCamera = true;
		}
		if (server.gameMode == "deathmatch")
		{
			gameMode = new FFADeathMatch(this, server.playTo, server.timeLimit);
		}
		else if (server.gameMode == "team deathmatch")
		{
			gameMode = new TeamDeathMatch(this, server.playTo, server.timeLimit);
		}
		else if (server.gameMode == "ctf")
		{
			gameMode = new CTF(this, server.playTo, server.timeLimit);
		}
		else if (server.gameMode == "control point")
		{
			gameMode = new ControlPoints(this, server.timeLimit);
		}
		else if (server.gameMode == "elimination")
		{
			gameMode = new Elimination(this, server.playTo, server.timeLimit);
		}
		else if (server.gameMode == "team elimination")
		{
			gameMode = new TeamElimination(this, server.playTo, server.timeLimit);
		}
		else if (server.gameMode == "king of the hill")
		{
			gameMode = new KingOfTheHill(this, server.timeLimit);
		}
		else if (server.gameMode == "race")
		{
			gameMode = new Race(this);
		}
		else if (isRaidBossMode()) {
			gameMode = new RaidBoss(this, server.playTo, server.timeLimit);
		}
		else if (isTripleTeamMode()) {
			gameMode = new TripleTeams(this, server.playTo, server.timeLimit);
		}
		float maxDim = 50f;
		if (levelData.width > levelData.height * 3)
		{
			maxDim = 80f;
		}
		scaleW = maxDim / (float)Math.Max(levelData.width, levelData.height);
		scaleH = scaleW;
		if (gameMode is Race && (float)levelData.height * scaleH < 2f)
		{
			scaleH = 2f / (float)levelData.height;
		}
		scaledW = (float)levelData.width * scaleW;
		scaledH = (float)levelData.height * scaleH;
		Global.radarRenderTexture = new RenderTexture((uint)(scaledW * 4f), (uint)(scaledH * 4f));
		Global.input.lastUpdateTime = 0f;
		foreach (ServerPlayer serverPlayer in server.players)
		{
			addPlayer(serverPlayer, joinedLate);
		}
		if (levelData.isTraining())
		{
			AI.trainingBehavior = AITrainingBehavior.Idle;
		}
		else
		{
			AI.trainingBehavior = AITrainingBehavior.Default;
		}
		if (Global.anyQuickStart)
		{
			Global.level.mainPlayer.readyTime = 10f;
		}
		if (levelData.isMirrored)
		{
			mirrorX = levelData.mirrorX;
		}
		width = levelData.width;
		height = levelData.height;
		if (server.fixedCamera)
		{
			Global.viewSize = 2;
			Global.view.Size = new Vector2f(Global.viewScreenW, Global.viewScreenH);
			Global.screenRenderTexture = Global.screenRenderTextureL;
			Global.srtBuffer1 = Global.srtBuffer1L;
			Global.srtBuffer2 = Global.srtBuffer2L;
		}
		else
		{
			Global.screenRenderTexture = Global.screenRenderTextureS;
			Global.srtBuffer1 = Global.srtBuffer1S;
			Global.srtBuffer2 = Global.srtBuffer2S;
		}
		levelData.loadLevelImages();
		backgroundSprites = levelData.getBackgroundTextures();
		backwallSprites = levelData.getBackwallTextures();
		foregroundSprites = levelData.getForegroundTextures();
		parallaxes = (server.fixedCamera ? levelData.getLargeCamParallaxes() : levelData.getParallaxes());
		for (int j = 0; j < parallaxes.Count; j++)
		{
			parallaxTextures.Add(levelData.getParallaxTextures(parallaxes[j].path));
			parallaxOffsets.Add(default(Point));
			parallaxSprites.Add(new List<ParallaxSprite>());
		}
		setupGrid(50f);
		foreach (dynamic instance in levelData.levelJson.instances)
		{
			if ((instance.mirrorEnabled == 1 && levelData.isMirrored) || ((instance.mirrorEnabled == 2 && !levelData.isMirrored) ? true : false))
			{
				continue;
			}
			string instanceName = instance.name;
			string objectName = instance.objectName;
			List<Point> points = new List<Point>();
			bool? nullableFlipX = instance.properties?.flipX;
			int xDir = ((!nullableFlipX.GetValueOrDefault()) ? 1 : (-1));
			int yDir = ((!(bool)(instance.properties?.flipY ?? ((object)false))) ? 1 : (-1));
			if (instance.points != null)
			{
				foreach (dynamic point in instance.points)
				{
					points.Add(new Point((float)point.x, (float)point.y));
				}
			}
			Point pos = new Point((float)(instance.pos?.x ?? ((object)0)), (float)(instance.pos?.y ?? ((object)0)));
			switch (objectName)
			{
			case "Collision Shape":
			{
				Wall wall = new Wall(instanceName, points);
				float moveX = instance?.properties?.moveX ?? ((object)0);
				wall.moveX = moveX;
				if (instance?.properties?.slippery != null && instance.properties.slippery == true)
				{
					wall.slippery = true;
				}
				if (instance?.properties?.topWall != null && instance.properties.topWall == true)
				{
					wall.topWall = true;
				}
				bool isPitWall = false;
				if (instance?.properties?.pitWall != null && instance.properties.pitWall == true)
				{
					isPitWall = true;
					wall.collider._shape.points[2] = new Point(wall.collider._shape.points[2].x, Global.level.height + 45);
					wall.collider._shape.points[3] = new Point(wall.collider._shape.points[3].x, Global.level.height + 45);
					Rect rect2 = wall.collider.shape.getRect();
					Rect newRect2 = new Rect(rect2.x1, rect2.y2, rect2.x2, rect2.y2 + 1000f);
					Wall pitWall = new Wall(wall.name + "Pit", newRect2.getPoints());
					pitWall.collider.isClimbable = false;
					addGameObject(pitWall);
				}
				if (instance?.properties?.unclimbable != null && instance.properties.unclimbable == true)
				{
					wall.collider.isClimbable = false;
				}
				else
				{
					wall.collider.isClimbable = true;
				}
				if (instance?.properties?.boundary == true && !isPitWall)
				{
					wall.collider.isClimbable = false;
					Rect rect = wall.collider.shape.getRect();
					Rect newRect = new Rect(rect.x1, rect.y1 - 1000f, rect.x2, rect.y1);
					Wall unclimbableWall = new Wall(wall.name + "Unclimbable", newRect.getPoints());
					unclimbableWall.collider.isClimbable = false;
					addGameObject(unclimbableWall);
				}
				addGameObject(wall);
				continue;
			}
			case "Water Zone":
				if (!Global.level.isTraining() || Global.underwaterTraining)
				{
					Rect waterRect = new Rect(points[0], points[2]);
					waterRects.Add(waterRect);
				}
				continue;
			case "Ladder":
				if (!Global.level.isTraining() || Global.debug)
				{
					addGameObject(new Ladder(instanceName, points));
				}
				continue;
			case "Backwall Zone":
				if (!Global.disableBackwalls)
				{
					addGameObject(new BackwallZone(instanceName, points, ((bool?)instance.properties.isExclusion).GetValueOrDefault()));
				}
				continue;
			case "Gate":
				if (isRace())
				{
					Gate gate = new Gate(instanceName, points);
					if (instance?.properties?.unclimbable != null && instance.properties.unclimbable == true)
					{
						gate.collider.isClimbable = false;
					}
					else
					{
						gate.collider.isClimbable = true;
					}
					addGameObject(gate);
					gates.Add(gate);
				}
				continue;
			case "No Scroll":
			{
				if (server.fixedCamera)
				{
					continue;
				}
				Shape shape = new Shape(points);
				ScrollFreeDir dir = ScrollFreeDir.None;
				bool snap = false;
				if (instance.properties != null)
				{
					if (instance.properties.snap != null)
					{
						snap = true;
					}
					if ((string)instance.properties.freeDir == "up")
					{
						dir = ScrollFreeDir.Up;
					}
					if ((string)instance.properties.freeDir == "down")
					{
						dir = ScrollFreeDir.Down;
					}
					if ((string)instance.properties.freeDir == "left")
					{
						dir = ScrollFreeDir.Left;
					}
					if ((string)instance.properties.freeDir == "right")
					{
						dir = ScrollFreeDir.Right;
					}
				}
				noScrolls.Add(new NoScroll(instanceName, shape, dir, snap));
				continue;
			}
			case "Kill Zone":
			{
				bool killInvuln = instance.properties.killInvuln ?? ((object)false);
				float? damage = instance.properties.damage;
				bool flinch = instance.properties.flinch ?? ((object)false);
				float hitCooldown = instance.properties.hitCooldown ?? ((object)1);
				KillZone killZone = new KillZone(instanceName, points, killInvuln, damage, flinch, hitCooldown);
				addGameObject(killZone);
				continue;
			}
			case "Move Zone":
				if (levelData.name != "giantdam" || enableGiantDamPropellers())
				{
					float moveX = 0;
					float moveY = 0;
					if (instance.properties.moveX == null) {
						moveX = (float)instance.properties.moveX;
					}
					if (instance.properties.moveX == null) {
						moveY = (float)instance.properties.moveY;
					}
					MoveZone moveZone = new MoveZone(instanceName, points, moveX, moveY);
					addGameObject(moveZone);
				}
				continue;
			case "Jump Zone":
			{
				float jumpTime = instance.properties.jumpTime ?? ((object)1);
				JumpZone jumpZone = new JumpZone(instanceName, points, (string)instance.properties.targetNode, Helpers.convertDynamicToDir(instance.properties.forceDir), jumpTime);
				addGameObject(jumpZone);
				continue;
			}
			case "Turn Zone":
			{
				bool jumpAfterTurn = instance.properties.jumpAfterTurn ?? ((object)false);
				int turnDir = (((instance.properties.turnDir ?? "") == "right") ? 1 : (-1));
				TurnZone turnZone = new TurnZone(instanceName, points, turnDir, jumpAfterTurn);
				addGameObject(turnZone);
				continue;
			}
			case "Brake Zone":
			{
				BrakeZone brakeZone = new BrakeZone(instanceName, points);
				addGameObject(brakeZone);
				continue;
			}
			case "Spawn Point":
			{
				object properties = instance.properties;
				SpawnPoint sp = new SpawnPoint(instanceName, pos, xDir, -1);
				if (((dynamic)properties)?.raceStartSpawn == true)
				{
					if (isRace())
					{
						spawnPoints.Add(sp);
						raceStartSpawnPoints.Add(sp);
					}
				}
				else
				{
					spawnPoints.Add(sp);
				}
				continue;
			}
			case "Red Spawn":
			{
				_ = instance.properties;
				float xOff = 0f;
				if (levelData.name == "centralcomputer" && gameMode is ControlPoints)
				{
					xOff = -500f;
				}
				int redSpawnXDir = -1;
				if (nullableFlipX.HasValue)
				{
					redSpawnXDir = ((!nullableFlipX.Value) ? 1 : (-1));
				}
				spawnPoints.Add(new SpawnPoint(instanceName, pos.addxy(xOff, 0f), redSpawnXDir, 1));
				continue;
			}
			case "Blue Spawn":
				_ = instance.properties;
				spawnPoints.Add(new SpawnPoint(instanceName, pos, xDir, 0));
				continue;
			case "Red Flag":
				if (gameMode is CTF)
				{
					redFlag = new Flag(1, pos, 10, isHost);
				}
				continue;
			case "Blue Flag":
				if (gameMode is CTF)
				{
					blueFlag = new Flag(0, pos, 11, isHost);
				}
				continue;
			case "Control Point":
				if (gameMode is ControlPoints)
				{
					int num = (int)instance.properties.num;
					float offsetY2 = 0f;
					ushort netId2 = (ushort)((num != 1) ? 15 : 14);
					int captureTime2 = ((instance.properties.captureTime != null) ? ((int)instance.properties.captureTime) : 30);
					int awardTime = ((instance.properties.awardTime != null) ? ((int)instance.properties.awardTime) : 0);
					controlPoints.Add(new ControlPoint(1, pos, num, isHill: false, captureTime2, awardTime, netId2, isHost)
					{
						yOff = offsetY2
					});
				}
				else if (gameMode is KingOfTheHill && ((bool?)instance.properties.hill).GetValueOrDefault())
				{
					ushort netId = 14;
					int captureTime = 30;
					float offsetY = 0f;
					hill = new ControlPoint(2, pos, 1, isHill: true, captureTime, 0f, netId, isHost)
					{
						yOff = offsetY
					};
				}
				continue;
			case "Node":
			{
				NavMeshNode node2 = new NavMeshNode(instanceName, pos, instance.properties);
				navMeshNodes.Add(node2);
				continue;
			}
			case "Large Health":
				if ((!pickupRestricted(instance)))
				{
					itemSpawners.Add(new ItemSpawner(pos, typeof(LargeHealthPickup), 0, 15f, xDir));
				}
				continue;
			case "Small Health":
				if ((!pickupRestricted(instance)))
				{
					itemSpawners.Add(new ItemSpawner(pos, typeof(SmallHealthPickup), 0, 15f, xDir));
				}
				continue;
			case "Large Ammo":
				if ((!pickupRestricted(instance)))
				{
					itemSpawners.Add(new ItemSpawner(pos, typeof(LargeAmmoPickup), 0, 15f, xDir));
				}
				continue;
			case "Small Ammo":
				if ((!pickupRestricted(instance)))
				{
					itemSpawners.Add(new ItemSpawner(pos, typeof(SmallAmmoPickup), 0, 15f, xDir));
				}
				continue;
			case "Ride Armor":
				if (!pickupRestricted(instance) && !server.disableVehicles)
				{
					int rideArmorType = 0;
					if (instance.properties?.raType == "k")
					{
						rideArmorType = 1;
					}
					if (instance.properties?.raType == "h")
					{
						rideArmorType = 2;
					}
					if (instance.properties?.raType == "f")
					{
						rideArmorType = 3;
					}
					itemSpawners.Add(new ItemSpawner(pos, typeof(RideArmor), rideArmorType, 60f, xDir));
				}
				continue;
			case "Ride Chaser":
			{
				supportsRideChasers = true;
				bool isCheckpoint = instance.properties?.isCheckpoint ?? ((object)false);
				if (!((!pickupRestricted(instance) && !server.disableVehicles) ? true : false))
				{
					continue;
				}
				if (!isCheckpoint)
				{
					ItemSpawner rcSpawner2 = new ItemSpawner(pos, typeof(RideChaser), 0, 60f, xDir);
					itemSpawners.Add(rcSpawner2);
					continue;
				}
				List<ItemSpawner> rcSpawners = new List<ItemSpawner>();
				for (int k = 0; k < 12; k++)
				{
					ItemSpawner rcSpawner = new ItemSpawner(pos, typeof(RideChaser), 0, 60f, xDir);
					rcSpawner.isStacked = true;
					rcSpawner.stackAssignedPlayerId = k;
					itemSpawners.Add(rcSpawner);
					rcSpawners.Add(rcSpawner);
				}
				continue;
			}
			}
			if (objectName.StartsWith("Map Sprite"))
			{
				bool enabledInLargeCam = instance.properties.enabledInLargeCam ?? ((object)true);
				int destructableFlag = instance.properties?.destructableFlag ?? ((object)0);
				int repeatX = instance.properties.repeatX ?? ((object)1);
				int repeatY = instance.properties.repeatY ?? ((object)1);
				string spriteName = instance.properties.spriteName;
				string gibSpriteName = instance.properties.gibSpriteName;
				int repeatXPadding = instance.properties.repeatXPadding ?? ((object)0);
				int repeatYPadding = instance.properties.repeatYPadding ?? ((object)0);
				long zIndex = getZIndexFromProperty(instance.properties.zIndex, -2999995L);
				int? rawParallaxIndex = instance.properties.parallaxIndex;
				if (rawParallaxIndex.HasValue)
				{
					zIndex = -5000005L;
				}
				int health = instance.properties.destructableHealth ?? ((object)12);
				string destroyInstanceName = instance.properties.destroyInstanceName ?? "";
				float spriteWidth = Global.sprites[spriteName].frames[0].rect.w();
				float spriteHeight = Global.sprites[spriteName].frames[0].rect.h();
				if (!enabledInLargeCam && server.fixedCamera)
				{
					continue;
				}
				if (rawParallaxIndex.HasValue)
				{
					if (!Options.main.enableMapSprites)
					{
						continue;
					}
					int parallaxIndex = rawParallaxIndex.Value - 1;
					if (!parallaxSprites.InRange(parallaxIndex))
					{
						continue;
					}
					for (int l = 0; l < repeatY; l++)
					{
						for (int j2 = 0; j2 < repeatX; j2++)
						{
							Point mapSpritePos = new Point(pos.x + (float)(j2 * xDir) * ((float)repeatXPadding + spriteWidth), pos.y + (float)(l * yDir) * ((float)repeatYPadding + spriteHeight));
							ParallaxSprite parallaxSprite = new ParallaxSprite(spriteName, mapSpritePos, xDir, yDir);
							parallaxSprites[parallaxIndex].Add(parallaxSprite);
						}
					}
					continue;
				}
				if (destructableFlag > 0)
				{
					for (int m = 0; m < repeatY; m++)
					{
						for (int j3 = 0; j3 < repeatX; j3++)
						{
							new CrackedWall(new Point(pos.x + (float)(j3 * xDir) * ((float)repeatXPadding + spriteWidth), pos.y + (float)(m * yDir) * ((float)repeatYPadding + spriteHeight)), spriteName, gibSpriteName, xDir, yDir, destructableFlag, health, destroyInstanceName, ownedByLocalPlayer: true).setzIndex(zIndex);
						}
					}
					continue;
				}
				if (!Options.main.enableMapSprites)
				{
					continue;
				}
				for (int n = 0; n < repeatY; n++)
				{
					for (int j4 = 0; j4 < repeatX; j4++)
					{
						Point mapSpritePos2 = new Point(pos.x + (float)(j4 * xDir) * ((float)repeatXPadding + spriteWidth), pos.y + (float)(n * yDir) * ((float)repeatYPadding + spriteHeight));
						Actor anim = new Actor(spriteName, mapSpritePos2, null, ownedByLocalPlayer: true, dontAddToLevel: true);
						anim.xDir = xDir;
						anim.yDir = yDir;
						anim.setzIndex(zIndex);
						if (spriteName == "ms_dam_propeller" && !enableGiantDamPropellers())
						{
							anim.frameSpeed = 0f;
						}
						mapSprites.Add(anim);
					}
				}
			}
			else if (objectName.StartsWith("Jape Memorial"))
			{
				if (DateTime.UtcNow.Month == 6 && Math.Abs(DateTime.UtcNow.Day - 27) < 4)
				{
					new Anim(pos, "jape_memorial", 1, null, destroyOnEnd: false).zIndex = -2999900L;
				}
			}
			else if (objectName.StartsWith("Goal"))
			{
				if (isRace())
				{
					if (goal != null)
					{
						throw new Exception("Multiple goals not allowed in race mode.");
					}
					VictoryPoint actor4 = new VictoryPoint(pos);
					actor4.name = instanceName;
					goal = actor4;
					addGameObject(actor4);
				}
			}
			else if (objectName.StartsWith("Moving Platform"))
			{
				string spriteName2 = instance.properties.spriteName ?? "";
				string idleSpriteName = instance.properties.idleSpriteName ?? "";
				string moveData = instance.properties.moveData ?? "";
				float timeOffset = instance.properties.timeOffset ?? ((object)0);
				float moveSpeed = instance.properties.moveSpeed ?? ((object)50);
				string nodeName = instance.properties.nodeName ?? "";
				string killZoneName = instance.properties.killZoneName ?? "";
				string crackedWallName = instance.properties.crackedWallName ?? "";
				bool flipXOnMoveLeft = instance.properties.flipXOnMoveLeft ?? ((object)false);
				bool flipYOnMoveUp = instance.properties.flipYOnMoveUp ?? ((object)false);
				long zIndex2 = getZIndexFromProperty(instance.properties.zIndex, 0L);
				MovingPlatform platform = new MovingPlatform(spriteName2, idleSpriteName, pos, moveData, moveSpeed, timeOffset, nodeName, killZoneName, crackedWallName, zIndex2, flipXOnMoveLeft, flipYOnMoveUp);
				movingPlatforms.Add(platform);
				addGameObject(platform);
			}
			else if (objectName.StartsWith("Music Source"))
			{
				string musicName = instance.properties.musicName ?? "";
				if (Global.musics.ContainsKey(musicName))
				{
					Actor actor3 = new Actor("empty", pos, null, ownedByLocalPlayer: true, dontAddToLevel: false);
					actor3.useGravity = false;
					actor3.name = instanceName;
					actor3.addMusicSource(musicName, pos, moveWithActor: true);
					addGameObject(actor3);
				}
			}
			else
			{
				Actor actor2 = new Actor(instance.spriteName, pos, Global.level.mainPlayer.getNextActorNetId(), isHost, false);
				actor2.name = instanceName;
				addGameObject(actor2);
			}
		}
		if (isTraining() && isRace())
		{
			VictoryPoint actor = new VictoryPoint(new Point(151f, 177f));
			actor.name = "Victory Point1";
			goal = actor;
			addGameObject(actor);
		}
		if (Global.isHost && isNon1v1Elimination())
		{
			SpawnPoint randomSpawn = spawnPoints.Where((SpawnPoint spawnPoint) => spawnPoint.alliance == -1).ToList().GetRandomItem();
			int indexOf = spawnPoints.IndexOf(randomSpawn);
			if (indexOf == -1)
			{
				indexOf = 0;
			}
			gameMode.safeZoneSpawnIndex = (byte)indexOf;
		}
		controlPoints.Sort((ControlPoint cp1, ControlPoint cp2) => cp1.num - cp2.num);
		foreach (NavMeshNode navMeshNode in navMeshNodes)
		{
			navMeshNode.setNeighbors(navMeshNodes, getGameObjectArray());
		}
		if (controlPoints.Count > 0)
		{
			controlPoints[0].navMeshNode = navMeshNodes.OrderBy((NavMeshNode node) => node.pos.distanceTo(controlPoints[0].pos)).First();
		}
		if (controlPoints.Count > 1)
		{
			controlPoints[1].navMeshNode = navMeshNodes.OrderBy((NavMeshNode node) => node.pos.distanceTo(controlPoints[1].pos)).First();
		}
		if (hill != null)
		{
			hill.navMeshNode = navMeshNodes.OrderBy((NavMeshNode node) => node.pos.distanceTo(hill.pos)).First();
		}
		if (redFlag != null)
		{
			redFlagNode = navMeshNodes.OrderBy((NavMeshNode node) => node.pos.distanceTo(redFlag.pos)).First();
		}
		if (blueFlag != null)
		{
			blueFlagNode = navMeshNodes.OrderBy((NavMeshNode node) => node.pos.distanceTo(blueFlag.pos)).First();
		}
		if (goal != null && navMeshNodes.Count > 0)
		{
			goalNode = navMeshNodes.OrderBy((NavMeshNode node) => node.pos.distanceTo(goal.pos)).First();
		}
		if (navMeshNodes.Count == 0)
		{
			foreach (SpawnPoint spawnPoint2 in spawnPoints)
			{
				navMeshNodes.Add(new NavMeshNode("Node" + spawnPoint2.name, spawnPoint2.pos, null));
			}
		}
		twoFrameCycle = 0f;
		if (Global.serverClient == null)
		{
			for (int i = 0; i < server.botCount; i++)
			{
				int id = mainPlayer.id + i + 1;
				int alliance = (gameMode.isTeamMode ? ((i + mainPlayer.serverPlayer.alliance + 1) % 2) : id);
				int charNum;
				if (equalCharDistribution)
				{
					if (!Global.level.gameMode.isTeamMode)
					{
						charNum = equalCharDistributer % 5;
						equalCharDistributer++;
					}
					else if (alliance == 1)
					{
						charNum = equalCharDistributerRed % 5;
						equalCharDistributerRed++;
					}
					else
					{
						charNum = equalCharDistributerBlue % 5;
						equalCharDistributerBlue++;
					}
				}
				else
				{
					charNum = Helpers.randomRange(0, 4);
				}
				PlayerCharData playerData = null;
				if (i < cpuDatas.Count)
				{
					if (!cpuDatas[i].isRandom)
					{
						charNum = cpuDatas[i].charNum;
					}
					if (gameMode.isTeamMode && cpuDatas[i].alliance >= 0)
					{
						alliance = cpuDatas[i].alliance;
					}
				}
				playerData = (cpuDatas.InRange(i) ? cpuDatas[i] : null);
				if (Global.anyQuickStart)
				{
					charNum = Global.quickStartBotCharNum;
					Global.quickStartBotCharNum++;
					Global.quickStartBotCharNum %= 5;
				}
				if (Global.quickStartSameChar.HasValue)
				{
					charNum = Global.quickStartSameChar.Value;
				}
				if (isRaidBossMode()) {
					int redCount = players.Count((Player p) => p.alliance == 1 && !p.isSpectator);
					if (redCount >= 1) {
						alliance = 0;
					}
				}
				Player cpu = new Player("CPU" + (i + 1), id, charNum, playerData, isAI: true, ownedByLocalPlayer: true, alliance, new Input(isAI: true), null);
				players.Add(cpu);
			}
		}
		Global.changeMusic(levelData.getMusicKey(players));
		if (isHost)
		{
			Global.serverClient?.rpc(RPC.updateStarted);
		}
		if (joinedLate)
		{
			Global.serverClient?.rpc(RPC.joinLateRequest, Helpers.serialize(Global.serverClient.serverPlayer));
		}
		startGoCount = gameObjects.Count;
		startGridCount = getGridCount();
	}

	private long getZIndexFromProperty(dynamic property, long defaultZIndex)
	{
		return (string)property switch
		{
			"aboveForeground" => 2000100L, 
			"aboveInstances" => -5L, 
			"aboveBackground" => -2999995L, 
			"aboveBackwall" => -3999995L, 
			"aboveParallax" => -4999995L, 
			_ => defaultZIndex, 
		};
	}

	public void addEffect(Effect effect)
	{
		effects.Add(effect);
	}

	public float getTopScreenY(float charY)
	{
		float topScreenY = Global.level.camY;
		if (Global.level.server.fixedCamera)
		{
			float incAmount = Math.Min(Helpers.clampMin0(charY - (Global.level.camY + 112f)), 112f);
			topScreenY += incAmount;
		}
		return topScreenY;
	}

	public CrackedWall getCrackedWallById(byte crackedWallId)
	{
		foreach (GameObject gameObject in gameObjects)
		{
			if (gameObject is CrackedWall cw && cw.id == crackedWallId)
			{
				return cw;
			}
		}
		return null;
	}

	private bool enableGiantDamPropellers()
	{
		if (levelData.name == "giantdam" && !levelData.isMirrored)
		{
			return true;
		}
		return false;
	}

	public void addFailedSpawn(int playerId, Point point, int xDir, ushort netId)
	{
		if (!failedSpawns.ContainsKey(playerId))
		{
			failedSpawns[playerId] = new FailedSpawn(point, xDir, netId);
		}
		else
		{
			failedSpawns[playerId].time += Global.spf;
		}
	}

	public bool pickupRestricted(dynamic instance)
	{
		if (isNon1v1Elimination())
		{
			return true;
		}
		if (instance.properties.nonDmOnly == true && Global.level.server.gameMode.Contains("deathmatch"))
		{
			return true;
		}
		if (instance.properties.nonCpOnly == true && Global.level.server.gameMode.Contains("control point"))
		{
			return true;
		}
		if (instance.properties.nonCtfOnly == true && Global.level.server.gameMode.Contains("ctf"))
		{
			return true;
		}
		if (instance.properties.nonKothOnly == true && Global.level.server.gameMode.Contains("king of the hill"))
		{
			return true;
		}
		if (instance.properties.dmOnly == true && !Global.level.server.gameMode.Contains("deathmatch"))
		{
			return true;
		}
		return false;
	}

	public void joinedLateSyncPlayers(List<PlayerPB> hostPlayers)
	{
		if (hostPlayers == null)
		{
			return;
		}
		foreach (PlayerPB hostPlayer in hostPlayers)
		{
			if (hostPlayer.serverPlayer.id == mainPlayer.id)
			{
				continue;
			}
			Player player = players.Find((Player p) => p.id == hostPlayer.serverPlayer.id);
			if (player == null)
			{
				continue;
			}
			player.alliance = hostPlayer.serverPlayer.alliance;
			player.newAlliance = hostPlayer.newAlliance;
			player.kills = hostPlayer.serverPlayer.kills;
			player.deaths = hostPlayer.serverPlayer.deaths;
			player.charNum = hostPlayer.serverPlayer.charNum;
			player.newCharNum = hostPlayer.newCharNum;
			player.curMaxNetId = hostPlayer.curMaxNetId;
			player.warpedIn = hostPlayer.warpedIn;
			player.readyTime = hostPlayer.readyTime;
			player.readyTextOver = hostPlayer.spawnChar;
			player.armorFlag = hostPlayer.armorFlag;
			player.loadout = hostPlayer.loadoutData;
			player.disguise = hostPlayer.disguise;
			if (hostPlayer.charNetId.HasValue && player.character == null)
			{
				player.spawnCharAtPoint(new Point(hostPlayer.charXPos, hostPlayer.charYPos), hostPlayer.charXDir, hostPlayer.charNetId.Value, sendRpc: false);
				player.changeWeaponFromWi(hostPlayer.weaponIndex);
				if (hostPlayer.charRollingShieldNetId.HasValue)
				{
					new RollingShieldProjCharged(player.weapon, player.character.pos, player.character.xDir, player, hostPlayer.charRollingShieldNetId.Value);
				}
			}
		}
	}

	public void joinedLateSyncControlPoints(List<ControlPointResponseModel> controlPointResponseModels)
	{
		if (controlPointResponseModels == null)
		{
			return;
		}
		foreach (ControlPointResponseModel controlPointResponseModel in controlPointResponseModels)
		{
			ControlPoint? controlPoint = controlPoints.Where((ControlPoint c) => c.num == controlPointResponseModel.num).FirstOrDefault();
			controlPoint.alliance = controlPointResponseModel.alliance;
			controlPoint.num = controlPointResponseModel.num;
			controlPoint.locked = controlPointResponseModel.locked;
			controlPoint.captured = controlPointResponseModel.captured;
			controlPoint.captureTime = controlPointResponseModel.captureTime;
		}
	}

	public void joinedLateSyncMagnetMines(List<MagnetMineResponseModel> magnetMines)
	{
		if (magnetMines == null)
		{
			return;
		}
		foreach (MagnetMineResponseModel magnetMine in magnetMines)
		{
			Player player = getPlayerById(magnetMine.playerId);
			if (player != null)
			{
				new MagnetMineProj(new MagnetMine(), new Point(magnetMine.x, magnetMine.y), 1, 1, player, magnetMine.netId);
			}
		}
	}

	public void joinedLateSyncTurrets(List<TurretResponseModel> turrets)
	{
		if (turrets == null)
		{
			return;
		}
		foreach (TurretResponseModel turret in turrets)
		{
			Player player = getPlayerById(turret.playerId);
			if (player != null)
			{
				new RaySplasherTurret(new Point(turret.x, turret.y), player, 1, turret.netId, ownedByLocalPlayer: false);
			}
		}
	}

	public Actor getActorByNetId(ushort netId)
	{
		foreach (GameObject gameObject in gameObjects)
		{
			Actor actor = gameObject as Actor;
			if (actor?.netId == netId)
			{
				return actor;
			}
		}
		return null;
	}

	public string getNetIdDump()
	{
		string dump = "";
		foreach (GameObject gameObject in gameObjects)
		{
			if (gameObject is Actor actor && actor.netId.HasValue)
			{
				string[] obj = new string[7]
				{
					dump,
					actor.name,
					":",
					actor.sprite?.name,
					":",
					null,
					null
				};
				ushort? netId = actor.netId;
				obj[5] = netId.ToString();
				obj[6] = "\n";
				dump = string.Concat(obj);
			}
		}
		return dump;
	}

	public Player getPlayerById(int id)
	{
		return players.Find((Player p) => p.id == id);
	}

	public Player getPlayerByName(string name)
	{
		return players.Find((Player p) => p.name == name);
	}

	public void addPlayer(ServerPlayer serverPlayer, bool joinedLate)
	{
		bool isPlayerIdMainPlayer = ((Global.serverClient == null) ? (serverPlayer.id == 0) : (serverPlayer.id == Global.serverClient.serverPlayer.id));
		if (players.Any((Player p) => p.id == serverPlayer.id))
		{
			return;
		}
		Input input = (isPlayerIdMainPlayer ? Global.input : new Input(isAI: false));
		bool ownedByLocalPlayer = (serverPlayer.isBot ? Global.isHost : isPlayerIdMainPlayer);
		bool isBot = Global.isHost && serverPlayer.isBot;

		Player player = new Player(serverPlayer.name, serverPlayer.id, serverPlayer.charNum, playerData, isBot, ownedByLocalPlayer, serverPlayer.alliance, input, serverPlayer);
		if (joinedLate)
		{
			player.warpedIn = true;
			player.readyTime = 10f;
		}
		players.Add(player);
		if (isPlayerIdMainPlayer)
		{
			mainPlayer = player;
			equalCharDistribution = ((Helpers.randomRange(0, 1) == 0) ? true : false);
			if (equalCharDistribution)
			{
				equalCharDistributer = mainPlayer.charNum + 1;
				equalCharDistributerRed = equalCharDistributer;
				equalCharDistributerBlue = equalCharDistributer;
			}
		}
		if (joinedLate && gameMode != null && player.ownedByLocalPlayer)
		{
			string joinMsg = serverPlayer.name + " joined";
			if (player.isBot)
			{
				joinMsg = serverPlayer.name + " added to match.";
			}
			gameMode.chatMenu.addChatEntry(new ChatEntry(joinMsg, null, null, alwaysShow: true), sendRpc: true);
		}
		if (isRaidBossMode()) {
			int redCount = players.Count((Player p) => p.alliance == 1 && !p.isSpectator);
			if (redCount >= 1) {
				player.alliance = 0;
			}
		}
	}

	public void removePlayer(Player player)
	{
		if (Global.level.players.Contains(player))
		{
			string leaveMsg = player.name + " left match.";
			if (player.isBot)
			{
				leaveMsg = player.name + " removed from match.";
			}
			gameMode.chatMenu.addChatEntry(new ChatEntry(leaveMsg, null, null, alwaysShow: true));
			player.destroy();
			players.Remove(player);
			List<Player> nsps = nonSpecPlayers();
			if (nsps.Count == 1 && is1v1())
			{
				nsps[0].kills = server.playTo;
			}
		}
	}

	public bool isSendMessageFrame()
	{
		return Global.level.frameCount % Global.normalizeFrames(2) == 0;
	}

	public bool isAfkWarn()
	{
		if (!Global.isOffline)
		{
			Server obj = server;
			if ((obj == null || !obj.hidden) && !Global.debug)
			{
				if (gameMode.isOver && !Global.isHost)
				{
					return false;
				}
				if (Global.level.mainPlayer.isSpectator)
				{
					return false;
				}
				return time - Global.input.lastUpdateTime > afkWarnTime;
			}
		}
		return false;
	}

	public string afkWarnTimeAmount()
	{
		return ((int)(afkKickTime - (time - Global.input.lastUpdateTime))).ToString();
	}

	public bool isAfk()
	{
		if (!Global.isOffline)
		{
			Server obj = server;
			if ((obj == null || !obj.hidden) && !Global.debug)
			{
				if (gameMode.isOver && !Global.isHost)
				{
					return false;
				}
				if (Global.level.mainPlayer.isSpectator)
				{
					return false;
				}
				return time - Global.input.lastUpdateTime > afkKickTime;
			}
		}
		return false;
	}

	public void checkAfk()
	{
		if (isAfk() && !Global.level.mainPlayer.isSpectator)
		{
			Global.leaveMatchSignal = new LeaveMatchSignal(LeaveMatchScenario.Kicked, null, "Automatic AFK Kick");
		}
	}

	public void setMainPlayerSpectate()
	{
		Global.level.mainPlayer.isNonSpectatorOverride = Global.level.mainPlayer.isSpectator;
		Global.level.mainPlayer.setSpectate(!Global.level.mainPlayer.isSpectator);
		Global.level.mainPlayer.isSpectator = !Global.level.mainPlayer.isNonSpectatorOverride;
		Global.level.mainPlayer.forceKill();
		Global.level.specPlayer = Global.level.getNextSpecPlayer(1);
	}

	public void updateLevelShaders()
	{
		if (backgroundShader != null)
		{
			backgroundShader.SetUniform("t", time);
			if (backgroundShaderImage != null)
			{
				backgroundShader.SetUniform("image", backgroundShaderImage);
				backgroundShader.SetUniform("imageW", (int)backgroundShaderImage.Size.X);
				backgroundShader.SetUniform("imageH", (int)backgroundShaderImage.Size.Y);
			}
		}
		if (parallaxShader != null)
		{
			parallaxShader.SetUniform("t", time);
			if (parallaxShaderImage != null)
			{
				parallaxShader.SetUniform("image", parallaxShaderImage);
				parallaxShader.SetUniform("imageW", (int)parallaxShaderImage.Size.X);
				parallaxShader.SetUniform("imageH", (int)parallaxShaderImage.Size.Y);
			}
		}
	}

	public void update()
	{
		time += Global.spf;
		updateLevelShaders();
		checkAfk();
		Global.input.updateAimToggle(mainPlayer);
		Global.input.updateFrameToPressedControls(mainPlayer);
		syncValue += Global.spf;
		if (!Global.isHost && hostSyncValue.HasValue)
		{
			syncValue = Helpers.lerp(syncValue, hostSyncValue.Value, Global.spf * 5f);
		}
		foreach (MovingPlatform movingPlatform in movingPlatforms)
		{
			movingPlatform.update(syncValue);
		}
		for (int l = 0; l < parallaxOffsets.Count; l++)
		{
			float speedX = parallaxes[l].scrollSpeedX;
			float speedY = parallaxes[l].scrollSpeedY;
			if (speedX == 0f && speedY == 0f)
			{
				continue;
			}
			parallaxOffsets[l] = parallaxOffsets[l].add(new Point(Global.spf * speedX, Global.spf * speedY));
			Texture[,] parallaxTextures = levelData.getParallaxTextures(parallaxes[l].path);
			if (parallaxTextures != null)
			{
				Point size = Helpers.getTextureArraySize(parallaxTextures);
				if (MathF.Abs(parallaxOffsets[l].x) > size.x)
				{
					parallaxOffsets[l] = new Point(0f, parallaxOffsets[l].y);
				}
				if (MathF.Abs(parallaxOffsets[l].y) > size.y)
				{
					parallaxOffsets[l] = new Point(parallaxOffsets[l].x, 0f);
				}
			}
		}
		if (enableGiantDamPropellers())
		{
			if (Global.frameCount % 30 == 0)
			{
				new Anim(new Point(1728f, 596f), "bubbles", 1, null, destroyOnEnd: false)
				{
					vel = new Point(-100f, 0f),
					ttl = 4f
				};
			}
			else if (Global.frameCount % 20 == 0)
			{
				new Anim(new Point(1728f, 620f), "bubbles", 1, null, destroyOnEnd: false)
				{
					vel = new Point(-100f, 0f),
					ttl = 4f
				};
			}
			else if (Global.frameCount % 40 == 0)
			{
				new Anim(new Point(1728f, 645f), "bubbles", 1, null, destroyOnEnd: false)
				{
					vel = new Point(-100f, 0f),
					ttl = 4f
				};
			}
			else if (Global.frameCount % 30 == 15)
			{
				new Anim(new Point(1728f, 660f), "bubbles", 1, null, destroyOnEnd: false)
				{
					vel = new Point(-100f, 0f),
					ttl = 4f
				};
			}
			else if (Global.frameCount % 20 == 10)
			{
				new Anim(new Point(1728f, 685f), "bubbles", 1, null, destroyOnEnd: false)
				{
					vel = new Point(-100f, 0f),
					ttl = 4f
				};
			}
			else if (Global.frameCount % 40 == 20)
			{
				new Anim(new Point(1728f, 700f), "bubbles", 1, null, destroyOnEnd: false)
				{
					vel = new Point(-100f, 0f),
					ttl = 4f
				};
			}
		}
		foreach (string key3 in recentClipCount.Keys.ToList())
		{
			List<float> val = recentClipCount[key3];
			for (int m = val.Count - 1; m >= 0; m--)
			{
				val[m] += Global.spf;
				if ((double)val[m] >= 0.05)
				{
					val.RemoveAt(m);
				}
			}
			recentClipCount[key3] = val;
		}
		players.Sort(delegate(Player a, Player b)
		{
			if (a.kills > b.kills)
			{
				return -1;
			}
			if (a.kills == b.kills)
			{
				if (a.deaths < b.deaths)
				{
					return -1;
				}
				if (a.deaths == b.deaths)
				{
					return 0;
				}
				return 1;
			}
			return 1;
		});
		for (int k = delayedActions.Count - 1; k >= 0; k--)
		{
			delayedActions[k].time -= Global.spf;
			if (delayedActions[k].time <= 0f)
			{
				delayedActions[k].action();
				delayedActions.RemoveAt(k);
			}
		}
		float playerX = 0f;
		float playerY = 0f;
		if (camPlayer.character != null)
		{
			camPlayer.character.stopCamUpdate = false;
			playerX = camPlayer.character.getCamCenterPos().x;
			playerY = camPlayer.character.getCamCenterPos().y;
		}
		bool isNon1v1Elimination = Global.level.isNon1v1Elimination();
		List<GameObject> gos = gameObjects.ToList();
		try
		{
			foreach (GameObject go3 in gos)
			{
				if (isTimeSlowed(go3, out var slowAmount3))
				{
					Global.crystalSlowAmount = slowAmount3;
				}
				go3.preUpdate();
				Global.crystalSlowAmount = 1f;
			}
			foreach (Actor mapSprite in mapSprites)
			{
				mapSprite.sprite?.update();
			}
			foreach (GameObject go2 in gos)
			{
				if (isTimeSlowed(go2, out var slowAmount2))
				{
					Global.crystalSlowAmount = slowAmount2;
				}
				go2.update();
				if (isNon1v1Elimination && gameMode.virusStarted > 0 && go2 is Actor actor2 && actor2.ownedByLocalPlayer && go2 is IDamagable damagable)
				{
					Rect szRect = gameMode.safeZoneRect;
					if (actor2.collider != null)
					{
						Rect colRect = actor2.collider.shape.getRect();
						float w4 = colRect.w() / 4f;
						float h4 = colRect.h() / 4f;
						colRect.x1 += w4;
						colRect.y1 += h4;
						colRect.x2 -= w4;
						colRect.y2 -= h4;
						if (!szRect.overlaps(colRect))
						{
							if (!damagable.projectileCooldown.ContainsKey("sigmavirus"))
							{
								damagable.projectileCooldown["sigmavirus"] = 0f;
							}
							if (damagable.projectileCooldown["sigmavirus"] == 0f)
							{
								actor2.playSound("hit");
								actor2.addRenderEffect(RenderEffectType.Hit, 0.05f, 0.1f);
								damagable.applyDamage(null, null, 2f, null);
								damagable.projectileCooldown["sigmavirus"] = 1f;
							}
						}
					}
				}
				Global.crystalSlowAmount = 1f;
			}
			foreach (GameObject go in gos)
			{
				if (isTimeSlowed(go, out var slowAmount))
				{
					Global.crystalSlowAmount = slowAmount;
				}
				go.postUpdate();
				Global.crystalSlowAmount = 1f;
				go.netUpdate();
			}
		}
		finally
		{
			Global.crystalSlowAmount = 1f;
		}
		if (camPlayer.character != null)
		{
			if (!camPlayer.character.stopCamUpdate)
			{
				Point camPos = camPlayer.character.getCamCenterPos();
				Point point = computeCamPos(camPos, new Point(playerX, playerY));
				float moveDeltaX = camPos.x - playerX;
				float moveDeltaY = camPos.y - playerY;
				float fullDeltaX = point.x - camX;
				float fullDeltaY = point.y - camY;
				float deltaX = moveDeltaX;
				float deltaY = moveDeltaY;
				if (MathF.Abs(moveDeltaX) > 0f)
				{
					deltaX = Helpers.lerp(deltaX, fullDeltaX, Global.spf * 3f);
				}
				if (MathF.Abs(moveDeltaY) > 0f)
				{
					deltaY = Helpers.lerp(deltaY, fullDeltaY, Global.spf * 3f);
				}
				updateCamPos(deltaX, deltaY);
			}
			else
			{
				shakeX = 0f;
				shakeY = 0f;
			}
			if (camPlayer.character.isZooming())
			{
				Player p = camPlayer.character.player;
				p.axlScopeCursorWorldPos.x = Helpers.clamp(p.axlScopeCursorWorldPos.x, camCenterX - (float)Global.halfViewScreenW, camCenterX + (float)Global.halfViewScreenW);
				p.axlScopeCursorWorldPos.y = Helpers.clamp(p.axlScopeCursorWorldPos.y, camCenterY - (float)Global.halfViewScreenH, camCenterY + (float)Global.halfViewScreenH);
			}
		}
		else
		{
			shakeX = 0f;
			shakeY = 0f;
		}
		foreach (Effect item in effects.ToList())
		{
			item.update();
		}
		foreach (Player player3 in players.ToList())
		{
			if (player3.isAI && AI.trainingBehavior != AITrainingBehavior.Idle)
			{
				player3.clearAiInput();
			}
			player3.input.clearMashCount();
		}
		foreach (Player item2 in players.ToList())
		{
			item2.update();
		}
		foreach (ItemSpawner itemSpawner in itemSpawners)
		{
			itemSpawner.update();
		}
		frameCount++;
		twoFrameCycle += 1f;
		if (twoFrameCycle > 2f)
		{
			twoFrameCycle = -2f;
		}
		gameMode.update();
		if (Global.serverClient != null)
		{
			if (isSendMessageFrame())
			{
				Global.serverClient.flush();
			}
			Global.serverClient.getMessages(out var messages, invokeRpcs: true);
			foreach (string message in messages)
			{
				if (message.StartsWith("hostdisconnect:"))
				{
					if (message.Split(':')[1] != "Recreate")
					{
						Global.leaveMatchSignal = new LeaveMatchSignal(LeaveMatchScenario.ServerShutdown, null, null);
					}
					else
					{
						Global.leaveMatchSignal = new LeaveMatchSignal(LeaveMatchScenario.Rejoin, server, null);
					}
				}
				else
				{
					if (!message.StartsWith("clientdisconnect:"))
					{
						continue;
					}
					ServerPlayer playerLeft = JsonConvert.DeserializeObject<ServerPlayer>(message.RemovePrefix("clientdisconnect:"));
					if (playerLeft != null)
					{
						Player player2 = Global.level.getPlayerById(playerLeft.id);
						if (player2 != null)
						{
							removePlayer(player2);
						}
					}
				}
			}
			for (int j = bufferedDestroyActors.Count - 1; j >= 0; j--)
			{
				BufferedDestroyActor bufferedDestroyedActor = bufferedDestroyActors[j];
				bufferedDestroyedActor.time += Global.spf;
				Actor actor = getActorByNetId(bufferedDestroyedActor.netId);
				if (actor != null)
				{
					actor.destroySelf(bufferedDestroyedActor.destroySprite, bufferedDestroyedActor.destroySound, disableRpc: true);
					bufferedDestroyActors.RemoveAt(j);
				}
				else if (bufferedDestroyedActor.time > 5f)
				{
					bufferedDestroyActors.RemoveAt(j);
				}
			}
			for (int i = backloggedSpawns.Count - 1; i >= 0; i--)
			{
				backloggedSpawns[i].time += Global.spf;
				if (backloggedSpawns[i].time >= 5f || backloggedSpawns[i].trySpawnPlayer())
				{
					backloggedSpawns.RemoveAt(i);
				}
			}
			List<int> keysToRemove = new List<int>();
			foreach (KeyValuePair<int, FailedSpawn> kvp in failedSpawns)
			{
				Player player = getPlayerById(kvp.Key);
				if (player == null || player.character != null)
				{
					keysToRemove.Add(kvp.Key);
				}
				else if (kvp.Value.time >= 2.5f)
				{
					keysToRemove.Add(kvp.Key);
					if (player.character == null)
					{
						player?.spawnCharAtPoint(kvp.Value.spawnPos, kvp.Value.xDir, kvp.Value.netId, sendRpc: false);
					}
				}
			}
			foreach (int key2 in keysToRemove)
			{
				failedSpawns.Remove(key2);
			}
			foreach (ushort key in recentlyDestroyedNetActors.Keys.ToList())
			{
				recentlyDestroyedNetActors[key] += Global.spf;
				if (recentlyDestroyedNetActors[key] > 5f)
				{
					recentlyDestroyedNetActors.Remove(key);
				}
			}
		}
		updateMusicSources();
	}

	private void updateMusicSources()
	{
		Point listenerPos = new Point(camCenterX, camCenterY);
		if ((is1v1() || isTraining()) && mainPlayer.character != null)
		{
			listenerPos = mainPlayer.character.getCenterPos();
		}
		bool found = false;
		float foundVolume = 0f;
		for (int i = musicSources.Count - 1; i >= 0; i--)
		{
			MusicWrapper musicWrapper = musicSources[i];
			musicWrapper.update();
			musicWrapper.updateMusicSource();
			if (found)
			{
				musicWrapper.volume = 0f;
			}
			else
			{
				musicWrapper.updateMusicSourceVolume(listenerPos);
				if (musicWrapper.volume > 0f)
				{
					found = true;
					foundVolume = musicWrapper.volume;
				}
			}
		}
		if (found)
		{
			Global.music.volume = 100f - foundVolume;
			return;
		}
		Global.music.volume = 100f;
		Global.music.updateVolume();
	}

	public bool isTimeSlowed(GameObject go, out float slowAmount)
	{
		slowAmount = 0.75f;
		if (!(go is Actor actor))
		{
			return false;
		}
		bool isSlown = false;
		if (actor is Character chr2 && chr2.infectedTime > 0f)
		{
			slowAmount = 1f - 0.25f * (chr2.infectedTime / 8f);
			isSlown = true;
		}
		if (actor is Projectile || actor is Character || actor is Anim || actor is RideArmor || actor is OverdriveOstrich)
		{
			foreach (CrystalHunterCharged cch in chargedCrystalHunters)
			{
				Character chr = go as Character;
				if ((chr == null || chr.player.alliance != cch.owner.alliance) && (chr == null || !chr.isCCImmune()))
				{
					Projectile proj = go as Projectile;
					if (proj == null || proj.damager.owner.alliance != cch.owner.alliance)
					{
						if (proj != null)
						{
							Damager damager = proj.damager;
							if (damager != null && damager.owner?.character?.isCCImmune() == true)
							{
								continue;
							}
						}
						if (!(go is RideArmor mech) || mech.player == null || mech.player.alliance != cch.owner.alliance)
						{
							OverdriveOstrich oo = actor as OverdriveOstrich;
							if ((oo == null || oo.player == null || oo.player.alliance != cch.owner.alliance) && cch.pos.distanceTo(actor.getCenterPos()) < 120f)
							{
								if (cch.isSnails)
								{
									slowAmount = 0.5f;
								}
								if (oo != null && oo.ownedByLocalPlayer && !(oo.state is OverdriveOCrystalizedState) && oo.crystalizeCooldown == 0f)
								{
									oo.changeState(new OverdriveOCrystalizedState());
								}
								return true;
							}
						}
					}
				}
			}
			return isSlown;
		}
		return isSlown;
	}

	public void render()
	{
		if (Global.level.mainPlayer == null)
		{
			return;
		}
		if (Global.level.joinedLate && !Global.level.mainPlayer.warpedIn && Global.level.mainPlayer.character == null && blackJoinTime < 3f)
		{
			blackJoinTime += Global.spf;
			return;
		}
		if (!camSetFirstTime)
		{
			camNotSetFrames++;
			if (camNotSetFrames > 10)
			{
				camSetFirstTime = true;
				Global.view.Center = new Vector2f(camCenterX, camCenterY);
				Global.window.SetView(Global.view);
			}
			return;
		}
		RenderTexture srt = null;
		if (Options.main.enablePostProcessing)
		{
			srt = Global.screenRenderTexture;
			Color? bgColor = Global.level?.levelData?.bgColor;
			if (!bgColor.HasValue)
			{
				bgColor = new Color(0, 0, 0, 0);
			}
			srt.Clear(bgColor.Value);
			srt.Display();
		}
		for (int i = 0; i < parallaxes.Count; i++)
		{
			Parallax parallax = parallaxes[i];
			Texture[,] parallaxTextures = levelData.getParallaxTextures(parallaxes[i].path);
			if (parallaxTextures == null)
			{
				continue;
			}
			Point parallaxOffset = parallaxOffsets[i];
			float px = parallax.startX + parallax.speedX * camX;
			float py = parallax.startY + parallax.speedY * camY;
			DrawWrappers.DrawMapTiles(parallaxTextures, parallaxOffset.x + px, parallaxOffset.y + py, srt, parallaxShader);
			Point size = Helpers.getTextureArraySize(parallaxTextures);
			int signX = MathF.Sign(parallax.scrollSpeedX);
			int signY = MathF.Sign(parallax.scrollSpeedY);
			if (parallax.scrollSpeedX != 0f)
			{
				DrawWrappers.DrawMapTiles(parallaxTextures, parallaxOffset.x + px - size.x * (float)signX, parallaxOffset.y + py, srt, parallaxShader);
			}
			if (parallax.scrollSpeedY != 0f)
			{
				DrawWrappers.DrawMapTiles(parallaxTextures, parallaxOffset.x + px, parallaxOffset.y + py - size.y * (float)signY, srt, parallaxShader);
				DrawWrappers.DrawMapTiles(parallaxTextures, parallaxOffset.x + px - size.x * (float)signX, parallaxOffset.y + py - size.y * (float)signY, srt, parallaxShader);
			}
			foreach (ParallaxSprite item in parallaxSprites[i])
			{
				float ppx = parallax.speedX * camX;
				float ppy = parallax.speedY * camY;
				item.render(ppx, ppy);
			}
		}
		if (levelData.name == "powerplant2")
		{
			drawPowerplant2();
		}
		if (isNon1v1Elimination() && gameMode.virusStarted > 0)
		{
			drawSigmaVirus();
		}
		foreach (GameObject gameObject in gameObjects)
		{
			gameObject.render(0f, 0f);
		}
		foreach (Actor mapSprite in mapSprites)
		{
			mapSprite.render(0f, 0f);
		}
		foreach (Effect effect in effects)
		{
			effect.render(0f, 0f);
		}
		foreach (Action debugDrawCall in debugDrawCalls)
		{
			debugDrawCall();
		}
		if (debugDrawCalls.Count > 100)
		{
			debugDrawCalls.RemoveAt(0);
		}
		List<long> keys = DrawWrappers.walDrawObjects.Keys.ToList();
		keys.Sort();
		drawKeyRange(keys, long.MinValue, -4000000L, srt);
		if (backwallSprites != null)
		{
			DrawWrappers.DrawMapTiles(backwallSprites, 0f, 0f, srt, backgroundShader);
		}
		else
		{
			DrawWrappers.DrawMapTiles(backgroundSprites, 0f, 0f, srt, backgroundShader);
		}
		drawKeyRange(keys, -4000000L, -3000000L, srt);
		if (backwallSprites != null)
		{
			DrawWrappers.DrawMapTiles(backgroundSprites, 0f, 0f, srt, backgroundShader);
		}
		drawKeyRange(keys, -3000000L, 2000000L, srt);
		DrawWrappers.DrawMapTiles(foregroundSprites, 0f, 0f, srt, backgroundShader);
		drawKeyRange(keys, 2000000L, long.MaxValue, srt);
		DrawWrappers.walDrawObjects.Clear();
		if (srt != null)
		{
			SFML.Graphics.Sprite screenSprite = new SFML.Graphics.Sprite(srt.Texture);
			screenSprite.Position = new Vector2f(camX, camY);
			List<ShaderWrapper> ppShaders = new List<ShaderWrapper>();
			foreach (CrystalHunterCharged cch in chargedCrystalHunters)
			{
				if (cch.timeSlowShader != null)
				{
					ppShaders.Add(cch.timeSlowShader);
				}
			}
			foreach (DarkHoldProj dhp in darkHoldProjs)
			{
				if (dhp.screenShader != null)
				{
					ppShaders.Add(dhp.screenShader);
				}
			}
			Global.window.SetView(Global.view);
			if (ppShaders.Count == 1)
			{
				Global.window.Draw(screenSprite, new RenderStates(ppShaders[0].getShader()));
			}
			else if (ppShaders.Count > 1)
			{
				RenderTexture prevRT = Global.srtBuffer2;
				RenderTexture currentRT = Global.srtBuffer1;
				for (int k = 0; k < ppShaders.Count; k++)
				{
					prevRT = ((k % 2 == 1) ? Global.srtBuffer1 : Global.srtBuffer2);
					currentRT = ((k % 2 == 0) ? Global.srtBuffer1 : Global.srtBuffer2);
					SFML.Graphics.Sprite bufferSprite = ((k == 0) ? new SFML.Graphics.Sprite(srt.Texture) : new SFML.Graphics.Sprite(prevRT.Texture));
					currentRT.Clear(new Color(0, 0, 0, 0));
					currentRT.Display();
					RenderStates renderStates = new RenderStates(ppShaders[k].getShader());
					currentRT.Draw(bufferSprite, renderStates);
				}
				SFML.Graphics.Sprite sprite2 = new SFML.Graphics.Sprite(currentRT.Texture);
				sprite2.Position = new Vector2f(camX, camY);
				Global.window.Draw(sprite2);
			}
			else
			{
				Global.window.Draw(screenSprite);
			}
		}
		foreach (Action deferredTextDraw in DrawWrappers.deferredTextDraws)
		{
			deferredTextDraw();
		}
		DrawWrappers.deferredTextDraws.Clear();
		gameMode.render();
		if (mainPlayer.readyTime > 0f)
		{
			if ((double)mainPlayer.readyTime < 0.4)
			{
				int frameIndex = (int)Math.Round((double)mainPlayer.readyTime / 0.4 * 9.0);
				Global.sprites["ready"].drawToHUD(frameIndex, 128f, 112f);
			}
			else if ((double)mainPlayer.readyTime < 1.75 && (int)Math.Round((double)mainPlayer.readyTime * 7.5) % 2 == 0)
			{
				Global.sprites["ready"].drawToHUD(9, 128f, 112f);
			}
		}
		if (Global.showGridHitboxes)
		{
			int gridItemCount = 0;
			for (int j = 0; j < grid.Count; j++)
			{
				for (int l = 0; l < grid[j].Count; l++)
				{
					if (grid[j][l].Count > 0)
					{
						gridItemCount += grid[j][l].Count;
						DrawWrappers.DrawRect(l * 50, j * 50, 50 + l * 50, 50 + j * 50, filled: true, new Color(0, byte.MaxValue, 0, 128), 1f, 1000100L, isWorldPos: true, Color.Magenta);
						Helpers.drawTextStd("i:" + j + ",j:" + l, (float)(l * 50) - Global.level.camX / (float)Global.viewSize, (float)(10 + j * 50) - Global.level.camY / (float)Global.viewSize, Alignment.Left, outline: true, 18u);
						Helpers.drawTextStd("count:" + grid[j][l].Count, (float)(l * 50) - Global.level.camX / (float)Global.viewSize, (float)(j * 50) - Global.level.camY / (float)Global.viewSize, Alignment.Left, outline: true, 18u);
					}
				}
			}
			Global.debugString2 = "Grid item count: " + gridItemCount;
		}
		if (Global.showAIDebug)
		{
			foreach (NavMeshNode navMeshNode in navMeshNodes)
			{
				_ = navMeshNode.pos;
				_ = Global.level.camX / (float)Global.viewSize;
				_ = (navMeshNode.pos.y - 20f - Global.level.camY) / (float)Global.viewSize;
				DrawWrappers.DrawRect(navMeshNode.pos.x - 10f, navMeshNode.pos.y - 10f, navMeshNode.pos.x + 10f, navMeshNode.pos.y + 10f, filled: true, new Color(0, byte.MaxValue, 0, 128), 1f, 1000100L);
				DrawWrappers.DrawText(navMeshNode.name, navMeshNode.pos.x, navMeshNode.pos.y - 20f, Alignment.Center, outline: true, 0.75f, Color.White, Color.Black, Text.Styles.Regular, 1f, isWorldPos: true, 1000000L);
			}
		}
		if (!Global.showHitboxes || !Global.debug)
		{
			return;
		}
		HashSet<WallPathNode> visitedNodes = new HashSet<WallPathNode>();
		foreach (WallPathNode wallPathNode in levelData.wallPathNodes)
		{
			if (!visitedNodes.Contains(wallPathNode))
			{
				visitedNodes.Add(wallPathNode);
				DrawWrappers.DrawLine(wallPathNode.point.x, wallPathNode.point.y, wallPathNode.next.point.x, wallPathNode.next.point.y, Color.Red, 1f, 1000500L);
			}
		}
	}

	public void drawKeyRange(List<long> keys, long minVal, long maxVal, RenderTexture srt)
	{
		foreach (long key in keys)
		{
			if (key >= minVal && key < maxVal)
			{
				DrawLayer drawLayer = DrawWrappers.walDrawObjects[key];
				if (srt != null)
				{
					srt.Draw(drawLayer);
				}
				else
				{
					Global.window.Draw(drawLayer);
				}
			}
		}
	}

	private void drawSigmaVirus()
	{
		Rect rect = gameMode.safeZoneRect;
		if (virusColorState == 0)
		{
			virusColorTime += Global.spf;
			if (virusColorTime >= 1f)
			{
				virusColorState = 1;
			}
		}
		else if (virusColorState == 1)
		{
			virusColorTime -= Global.spf;
			if (virusColorTime <= 0f)
			{
				virusColorState = 0;
			}
		}
		Color color = new Color((byte)Helpers.lerp((int)virusColor1.R, (int)virusColor2.R, virusColorTime), (byte)Helpers.lerp((int)virusColor1.G, (int)virusColor2.G, virusColorTime), (byte)Helpers.lerp((int)virusColor1.B, (int)virusColor2.B, virusColorTime), 128);
		DrawWrappers.DrawRect(0f, 0f, rect.x1, height, filled: true, color, 1f, 1000000L);
		DrawWrappers.DrawRect(rect.x2, 0f, width, height, filled: true, color, 1f, 1000000L);
		DrawWrappers.DrawRect(rect.x1, 0f, rect.x2, rect.y1, filled: true, color, 1f, 1000000L);
		DrawWrappers.DrawRect(rect.x1, rect.y2, rect.x2, height, filled: true, color, 1f, 1000000L);
	}

	private void drawPowerplant2()
	{
		byte alpha = 0;
		if (powerplant2State == 0)
		{
			powerplant2DarkTime += Global.spf * 0.5f;
			if (powerplant2DarkTime >= 1f)
			{
				powerplant2State = 1;
				powerplant2DarkTime = 0f;
			}
		}
		else if (powerplant2State == 1)
		{
			alpha = (byte)(powerplant2DarkTime * 255f);
			powerplant2DarkTime += Global.spf * 2f;
			if (powerplant2DarkTime >= 1f)
			{
				powerplant2State = 2;
				powerplant2DarkTime = 0f;
			}
		}
		else if (powerplant2State == 2)
		{
			alpha = byte.MaxValue;
			powerplant2DarkTime += Global.spf * 0.5f;
			if (powerplant2DarkTime >= 1f)
			{
				powerplant2State = 3;
				powerplant2DarkTime = 0f;
			}
		}
		else if (powerplant2State == 3)
		{
			alpha = (byte)((1f - powerplant2DarkTime) * 255f);
			powerplant2DarkTime += Global.spf * 2f;
			if (powerplant2DarkTime >= 1f)
			{
				powerplant2State = 0;
				powerplant2DarkTime = 0f;
			}
		}
		DrawWrappers.DrawRect(0f, 0f, width, height, filled: true, new Color(0, 0, 0, alpha), 1f, Global.level.mainPlayer?.character?.zIndex ?? 1000000);
	}

	public bool ignoreNoScrolls()
	{
		if (!(mainPlayer.weapon is WolfSigmaHandWeapon))
		{
			return mainPlayer.character?.isAnyZoom() ?? false;
		}
		return true;
	}

	public void updateCamPos(float deltaX, float deltaY)
	{
		float x = camPlayer.character.getCamCenterPos().x;
		float playerY = camPlayer.character.getCamCenterPos().y;
		bool dontMoveX = false;
		bool dontMoveY = false;
		uint scaledCanvasW = Global.viewScreenW;
		uint scaledCanvasH = Global.viewScreenH;
		long halfScaledCanvasW = Global.halfScreenW * Global.viewSize;
		long halfScaledCanvasH = Global.halfScreenH * Global.viewSize;
		long maxX = width - halfScaledCanvasW;
		long maxY = height - halfScaledCanvasH;
		if (x < (float)halfScaledCanvasW && camX <= 0f)
		{
			dontMoveX = true;
		}
		if (playerY < (float)halfScaledCanvasH && camY <= 0f)
		{
			dontMoveY = true;
		}
		if (x > (float)maxX && camX >= (float)(width - scaledCanvasW))
		{
			dontMoveX = true;
		}
		if (playerY > (float)maxY && camY >= (float)(height - scaledCanvasH))
		{
			dontMoveY = true;
		}
		if (x > camX + (float)halfScaledCanvasW && deltaX < 0f)
		{
			dontMoveX = true;
		}
		if (x < camX + (float)halfScaledCanvasW && deltaX > 0f)
		{
			dontMoveX = true;
		}
		if (playerY > camY + (float)halfScaledCanvasH && deltaY < 0f)
		{
			dontMoveY = true;
		}
		if (playerY < camY + (float)halfScaledCanvasH && deltaY > 0f)
		{
			dontMoveY = true;
		}
		float prevCamX = camX;
		float prevCamY = camY;
		if (!dontMoveX)
		{
			camX += deltaX;
		}
		if (!dontMoveY)
		{
			camY += deltaY;
		}
		Shape camRectShape = new Rect(camX, camY, camX + (float)scaledCanvasW, camY + (float)scaledCanvasH).getShape();
		if (!ignoreNoScrolls())
		{
			foreach (NoScroll noScroll in noScrolls)
			{
				if (!noScroll.snap)
				{
					if (camRectShape.maxY > noScroll.shape.minY && camRectShape.minY < noScroll.shape.maxY)
					{
						if ((noScroll.freeDir == ScrollFreeDir.Left || noScroll.freeDir == ScrollFreeDir.None) && prevCamX + 298f <= noScroll.shape.minX && camX + 298f > noScroll.shape.minX)
						{
							camX = noScroll.shape.minX - 298f;
						}
						if ((noScroll.freeDir == ScrollFreeDir.Right || noScroll.freeDir == ScrollFreeDir.None) && prevCamX >= noScroll.shape.maxX && camX < noScroll.shape.maxX)
						{
							camX = noScroll.shape.maxX;
						}
					}
					if (camRectShape.maxX > noScroll.shape.minX && camRectShape.minX < noScroll.shape.maxX)
					{
						if ((noScroll.freeDir == ScrollFreeDir.Up || noScroll.freeDir == ScrollFreeDir.None) && prevCamY + 224f <= noScroll.shape.minY && camY + 224f > noScroll.shape.minY)
						{
							camY = noScroll.shape.minY - 224f;
						}
						if ((noScroll.freeDir == ScrollFreeDir.Down || noScroll.freeDir == ScrollFreeDir.None) && prevCamY >= noScroll.shape.maxY && camY < noScroll.shape.maxY)
						{
							camY = noScroll.shape.maxY;
						}
					}
				}
				else
				{
					if (noScroll.shape.intersectsShape(camRectShape) == null)
					{
						continue;
					}
					if (noScroll.freeDir == ScrollFreeDir.Left)
					{
						Point? mtv4 = camRectShape.getMinTransVectorDir(noScroll.shape, new Point(-1f, 0f));
						if (mtv4.HasValue)
						{
							camX += mtv4.Value.x;
						}
					}
					else if (noScroll.freeDir == ScrollFreeDir.Right)
					{
						Point? mtv3 = camRectShape.getMinTransVectorDir(noScroll.shape, new Point(1f, 0f));
						if (mtv3.HasValue)
						{
							camX += mtv3.Value.x;
						}
					}
					if (noScroll.freeDir == ScrollFreeDir.Up)
					{
						Point? mtv2 = camRectShape.getMinTransVectorDir(noScroll.shape, new Point(0f, -1f));
						if (mtv2.HasValue)
						{
							camY += mtv2.Value.y;
						}
					}
					else if (noScroll.freeDir == ScrollFreeDir.Down)
					{
						Point? mtv = camRectShape.getMinTransVectorDir(noScroll.shape, new Point(0f, 1f));
						if (mtv.HasValue)
						{
							camY += mtv.Value.y;
						}
					}
				}
			}
		}
		camX = Helpers.clamp(camX, 0f, width - scaledCanvasW);
		camY = Helpers.clamp(camY, 0f, height - scaledCanvasH);
		float offsetX = 0f;
		float offsetY = 0f;
		if (shakeX > 0f || shakeY > 0f)
		{
			offsetX = 3f * (float)Math.Sin(shakeX * 100f);
			offsetY = 3f * (float)Math.Sin(shakeY * 100f);
			shakeX = Helpers.clampMin(shakeX - Global.spf, 0f);
			shakeY = Helpers.clampMin(shakeY - Global.spf, 0f);
		}
		float yOff = 0f;
		if (Global.level.isRace() && server.fixedCamera && Global.level.height < 448)
		{
			yOff = (448 - Global.level.height) / 2;
		}
		Global.view.Center = new Vector2f(camCenterX + offsetX, camCenterY + offsetY + yOff);
		Global.window.SetView(Global.view);
		camSetFirstTime = true;
	}

	public HashSet<byte> getCrackedWallBytes()
	{
		HashSet<byte> retBytes = new HashSet<byte>();
		foreach (GameObject gameObject in gameObjects)
		{
			if (gameObject is CrackedWall cw)
			{
				retBytes.Add(cw.id);
			}
		}
		return retBytes;
	}

	public void syncCrackedWalls(HashSet<byte> crackedWallBytes)
	{
		foreach (GameObject item in gameObjects.ToList())
		{
			if (item is CrackedWall cw && !crackedWallBytes.Contains(cw.id))
			{
				cw.destroySilently = true;
				cw.destroySelf();
			}
		}
	}

	public void snapCamPos(Point point, Point? prevCamPos)
	{
		Point camPos = computeCamPos(point, prevCamPos);
		camX = camPos.x;
		camY = camPos.y;
	}

	public Point computeCamPos(Point point, Point? prevCamPos)
	{
		float camX = point.x - (float)(Global.halfScreenW * Global.viewSize);
		float camY = point.y - (float)(Global.halfScreenH * Global.viewSize);
		Shape camRectShape = new Rect(camX, camY, camX + (float)Global.viewScreenW, camY + (float)Global.viewScreenH).getShape();
		if (!ignoreNoScrolls())
		{
			foreach (NoScroll noScroll in noScrolls)
			{
				if ((!noScroll.snap && prevCamPos.HasValue) || noScroll.shape.intersectsShape(camRectShape) == null)
				{
					continue;
				}
				if (noScroll.freeDir == ScrollFreeDir.Left)
				{
					Point? mtv4 = camRectShape.getMinTransVectorDir(noScroll.shape, new Point(-1f, 0f));
					if (mtv4.HasValue)
					{
						camX += mtv4.Value.x;
					}
				}
				else if (noScroll.freeDir == ScrollFreeDir.Right)
				{
					Point? mtv3 = camRectShape.getMinTransVectorDir(noScroll.shape, new Point(1f, 0f));
					if (mtv3.HasValue)
					{
						camX += mtv3.Value.x;
					}
				}
				else if (noScroll.freeDir == ScrollFreeDir.Up)
				{
					Point? mtv2 = camRectShape.getMinTransVectorDir(noScroll.shape, new Point(0f, -1f));
					if (mtv2.HasValue)
					{
						camY += mtv2.Value.y;
					}
				}
				else if (noScroll.freeDir == ScrollFreeDir.Down)
				{
					Point? mtv = camRectShape.getMinTransVectorDir(noScroll.shape, new Point(0f, 1f));
					if (mtv.HasValue)
					{
						camY += mtv.Value.y;
					}
				}
			}
		}
		if (camX < 0f)
		{
			camX = 0f;
		}
		if (camY < 0f)
		{
			camY = 0f;
		}
		long maxX = width - Global.viewScreenW;
		long maxY = height - Global.viewScreenH;
		if (camX > (float)maxX)
		{
			camX = maxX;
		}
		if (camY > (float)maxY)
		{
			camY = maxY;
		}
		return new Point(camX, camY);
	}

	public NavMeshNode getClosestNodeInSight(Point pos)
	{
		NavMeshNode minNode = null;
		float minDist = float.MaxValue;
		foreach (NavMeshNode node2 in navMeshNodes)
		{
			if (noWallsInBetween(pos, node2.pos))
			{
				float dist2 = pos.distanceTo(node2.pos);
				if (dist2 < minDist)
				{
					minDist = dist2;
					minNode = node2;
				}
			}
		}
		if (minNode != null)
		{
			return minNode;
		}
		minDist = float.MaxValue;
		foreach (NavMeshNode node in navMeshNodes)
		{
			float dist = pos.distanceTo(node.pos);
			if (dist < minDist)
			{
				minDist = dist;
				minNode = node;
			}
		}
		return minNode;
	}

	public NavMeshNode getRandomNode()
	{
		return navMeshNodes.GetRandomItem();
	}

	public SpawnPoint getClosestSpawnPoint(Point pos)
	{
		return spawnPoints.OrderBy((SpawnPoint s) => s.pos.distanceTo(pos)).FirstOrDefault();
	}

	public SpawnPoint getSpawnPoint(Player player, bool isFirstTime)
	{
		if (Global.overrideSpawnPoint != null)
		{
			SpawnPoint sp = spawnPoints.FirstOrDefault((SpawnPoint s) => s.name == Global.overrideSpawnPoint);
			if (sp != null)
			{
				return sp;
			}
		}
		if (isRace())
		{
			if (player.lastDeathPos.HasValue)
			{
				Point pos = player.lastDeathPos.Value;
				List<SpawnPoint> orderedSpawnPoints = spawnPoints.OrderBy((SpawnPoint s) => s.pos.distanceTo(pos)).ToList();
				SpawnPoint retval = orderedSpawnPoints.FirstOrDefault((SpawnPoint s) => s.pos.x <= pos.x);
				if (retval == null)
				{
					retval = orderedSpawnPoints.FirstOrDefault();
				}
				return retval;
			}
			return raceStartSpawnPoints[player.getSpawnIndex(raceStartSpawnPoints.Count)];
		}
		if (isNon1v1Elimination() && gameMode.virusStarted > 0)
		{
			return spawnPoints[gameMode.safeZoneSpawnIndex];
		}
		if (is1v1())
		{
			return spawnPoints[player.getSpawnIndex(spawnPoints.Count)];
		}
		if (Global.quickStart && Global.quickStartSpawn.HasValue)
		{
			return spawnPoints[Global.quickStartSpawn.Value];
		}
		List<SpawnPoint> availableSpawns = spawnPoints.Where((SpawnPoint spawnPoint) => (!gameMode.useTeamSpawns() && spawnPoint.alliance == -1) || (gameMode.useTeamSpawns() && spawnPoint.alliance == player.newAlliance)).ToList();
		if (isFirstTime)
		{
			return availableSpawns[player.getSpawnIndex(availableSpawns.Count)];
		}
		return availableSpawns.Where((SpawnPoint spawnPoint) => !spawnPoint.occupied()).ToList().GetRandomItem();
	}

	public bool isRace()
	{
		return gameMode is Race;
	}

	public ControlPoint getCurrentControlPoint()
	{
		foreach (ControlPoint controlPoint in controlPoints)
		{
			if (!controlPoint.locked && !controlPoint.captured)
			{
				return controlPoint;
			}
		}
		return null;
	}

	public bool is1v1()
	{
		return levelData.is1v1();
	}

	public bool isHyperMatch()
	{
		if (server == null)
		{
			return false;
		}
		return server.disableHtSt;
	}

	public bool isHyper1v1() {
		if (is1v1() && isHyperMatch()) {
			return true;
		}
		return false;
	}

	public bool isHyperDM() {
		if (!is1v1() && isHyperMatch()) {
			return true;
		}
		return false;
	}

	public bool isTraining()
	{
		return levelData.isTraining();
	}

	public bool isElimination()
	{
		if (!(gameMode is Elimination))
		{
			return gameMode is TeamElimination;
		}
		return true;
	}

	public bool isNon1v1Elimination()
	{
		if (isElimination())
		{
			return !is1v1();
		}
		return false;
	}

	public Point getSoundListenerOrigin()
	{
		if (Global.level == null)
		{
			return default(Point);
		}
		Point originPoint = new Point(Global.level.camCenterX, Global.level.camCenterY);
		Character mainChar = Global.level.mainPlayer?.character;
		Maverick mainMaverick = Global.level.mainPlayer?.currentMaverick;
		if (mainChar != null && mainChar.isSoundCentered())
		{
			return mainChar.pos;
		}
		if (mainMaverick != null)
		{
			return mainMaverick.pos;
		}
		if (mainChar == null && Global.level.mainPlayer != null && Global.level.mainPlayer.lastDeathPos.HasValue && !Global.level.mainPlayer.isSpectator)
		{
			return Global.level.mainPlayer.lastDeathPos.Value;
		}
		return originPoint;
	}

	public void destroy()
	{
		for (int j = loopingSounds.Count - 1; j >= 0; j--)
		{
			loopingSounds[j].destroy();
		}
		for (int i = musicSources.Count - 1; i >= 0; i--)
		{
			musicSources[i].destroy();
		}
		Global.level.levelData.unloadLevelImages();
		Global.level = null;
		Global.serverClient = null;
		Global.viewSize = 1;
		Global.view.Size = new Vector2f(Global.viewScreenW, Global.viewScreenH);
		Global.radarRenderTexture.Dispose();
		Global.radarRenderTexture = null;
		Global.showHitboxes = false;
		foreach (MusicWrapper musicSource in musicSources)
		{
			musicSource.destroy();
		}
	}

	public string getFlagDataDump()
	{
		string dump = "NET ID DUMP\n\n";
		foreach (GameObject gameObject in gameObjects)
		{
			if (gameObject is Actor actor && actor.netId.HasValue)
			{
				string[] obj = new string[7]
				{
					dump,
					actor.name,
					":",
					actor.sprite?.name,
					":",
					null,
					null
				};
				ushort? netId = actor.netId;
				obj[5] = netId.ToString();
				obj[6] = "\n";
				dump = string.Concat(obj);
			}
		}
		dump += "\nFLAG DATA DUMP\n\n";
		dump += "Red Flag:\n";
		if (redFlag != null)
		{
			string text = dump;
			ushort? netId = redFlag.netId;
			dump = text + "NetId: " + netId + "\n";
			dump = dump + "Owned By Local Player: " + redFlag.ownedByLocalPlayer + "\n";
			dump = dump + "Position: " + redFlag.pos.ToString() + "\n";
			dump = dump + "Carrier: " + redFlag.chr?.player?.name + "\n";
			if (redFlag.destroyed)
			{
				dump += "DESTROYED\n";
			}
		}
		dump += "\nBlue Flag:\n";
		if (blueFlag != null)
		{
			string text2 = dump;
			ushort? netId = blueFlag.netId;
			dump = text2 + "NetId: " + netId + "\n";
			dump = dump + "Owned By Local Player: " + blueFlag.ownedByLocalPlayer + "\n";
			dump = dump + "Position: " + blueFlag.pos.ToString() + "\n";
			dump = dump + "Carrier: " + blueFlag.chr?.player?.name + "\n";
			if (blueFlag.destroyed)
			{
				dump += "DESTROYED\n";
			}
		}
		return dump;
	}

	public void resetFlags()
	{
		if (!Global.isHost)
		{
			return;
		}
		if (Global.level.redFlag == null || Global.level.blueFlag == null)
		{
			Logger.logException(new Exception("Host tried to reset flag but they were null"), isServer: false);
			Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry("Could not reset flags. Error: flags null", null, null, alwaysShow: true), sendRpc: true);
			return;
		}
		if (Global.level.redFlag.destroyed || Global.level.blueFlag.destroyed)
		{
			Logger.logException(new Exception("Host tried to reset flag but they were destroyed"), isServer: false);
			Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry("Flags were reset. Error: flags destroyed", null, null, alwaysShow: true), sendRpc: true);
			return;
		}
		if (!Global.level.gameObjects.Contains(Global.level.redFlag) || !Global.level.gameObjects.Contains(Global.level.blueFlag))
		{
			Logger.logException(new Exception("Host tried to reset flag but they were not in gameobject set"), isServer: false);
			Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry("Flags were reset. Error: flags missing", null, null, alwaysShow: true), sendRpc: true);
			return;
		}
		if (!Global.level.redFlag.ownedByLocalPlayer)
		{
			Global.level.redFlag.takeOwnership();
			Global.level.redFlag.pedestal?.takeOwnership();
		}
		if (!Global.level.blueFlag.ownedByLocalPlayer)
		{
			Global.level.blueFlag.takeOwnership();
			Global.level.blueFlag.pedestal?.takeOwnership();
		}
		Global.level.redFlag.returnFlag();
		Global.level.blueFlag.returnFlag();
		Global.level.redFlag.pickupCooldown = 1f;
		Global.level.blueFlag.pickupCooldown = 1f;
		Global.level.gameMode.chatMenu.addChatEntry(new ChatEntry("Flags were reset.", null, null, alwaysShow: true), sendRpc: true);
	}

	public int getLeaderKills()
	{
		List<ServerPlayer> players = Global.level?.server?.players;
		if (players == null || players.Count == 0)
		{
			return 0;
		}
		return players.Max((ServerPlayer p) => p.kills);
	}

	public void setupGrid(float cellWidth)
	{
		this.cellWidth = cellWidth;
		int num = width;
		int height = this.height;
		double hCellCount = Math.Ceiling((float)num / cellWidth);
		double vCellCount = Math.Ceiling((float)height / cellWidth);
		for (int i = 0; (double)i < vCellCount; i++)
		{
			List<HashSet<GameObject>> curRow = new List<HashSet<GameObject>>();
			grid.Add(curRow);
			for (int j = 0; (double)j < hCellCount; j++)
			{
				curRow.Add(new HashSet<GameObject>());
			}
		}
	}

	public List<Cell> getGridCells(Shape shape)
	{
		List<Cell> cells = new List<Cell>();
		if (shape.points.Count == 2)
		{
			Point point1 = shape.points[0];
			Point point2 = shape.points[1];
			Point dir = point1.directionToNorm(point2);
			float curX = point1.x;
			float curY = point1.y;
			float dist = 0f;
			float maxDist = point1.distanceTo(point2);
			float mag = cellWidth / 2f;
			HashSet<int> usedCoords = new HashSet<int>();
			while (dist < maxDist)
			{
				int j = MathF.Floor(curY / (float)height * (float)grid.Count);
				int l = MathF.Floor(curX / (float)width * (float)grid[0].Count);
				curX += dir.x * mag;
				curY += dir.y * mag;
				dist += mag;
				if (j >= 0 && l >= 0 && j < grid.Count && l < grid[0].Count)
				{
					int gridCoordKey = Helpers.getGridCoordKey((ushort)j, (ushort)l);
					if (!usedCoords.Contains(gridCoordKey))
					{
						usedCoords.Add(gridCoordKey);
						cells.Add(new Cell(j, l, grid[j][l]));
					}
				}
			}
			return cells;
		}
		int num = Helpers.clamp(MathF.Floor(shape.minY / (float)height * (float)grid.Count), 0, grid.Count - 1);
		int minJ = Helpers.clamp(MathF.Floor(shape.minX / (float)width * (float)grid[0].Count), 0, grid[0].Count - 1);
		int maxI = Helpers.clamp(MathF.Floor(shape.maxY / (float)height * (float)grid.Count), 0, grid.Count - 1);
		int maxJ = Helpers.clamp(MathF.Floor(shape.maxX / (float)width * (float)grid[0].Count), 0, grid[0].Count - 1);
		for (int i = num; i <= maxI; i++)
		{
			for (int k = minJ; k <= maxJ; k++)
			{
				if (i >= 0 && k >= 0 && i < grid.Count && k < grid[0].Count)
				{
					cells.Add(new Cell(i, k, grid[i][k]));
				}
			}
		}
		return cells;
	}

	public List<GameObject> getGameObjectsInSameCell(Shape shape)
	{
		List<Cell> gridCells = getGridCells(shape);
		HashSet<GameObject> retGameobjects = new HashSet<GameObject>();
		foreach (Cell cell in gridCells)
		{
			if (cell.gameobjects == null)
			{
				continue;
			}
			foreach (GameObject cell2 in cell.gameobjects)
			{
				if (gameObjects.Contains(cell2))
				{
					retGameobjects.Add(cell2);
				}
				else
				{
					gameObjects.Remove(cell2);
				}
			}
		}
		List<GameObject> arr = new List<GameObject>();
		foreach (GameObject go in retGameobjects)
		{
			arr.Add(go);
		}
		return arr;
	}

	public void removeFromGrid(GameObject go)
	{
		foreach (HashSet<GameObject> gridSet in occupiedGridSets)
		{
			if (gridSet.Contains(go))
			{
				gridSet.Remove(go);
			}
			if (gridSet.Count == 0)
			{
				occupiedGridSets.Remove(gridSet);
			}
		}
	}

	public void removeFromGridFast(GameObject go)
	{
		Shape? allCollidersShape = go.getAllCollidersShape();
		if (!allCollidersShape.HasValue)
		{
			return;
		}
		foreach (Cell cell in getGridCells(allCollidersShape.Value))
		{
			if (cell.gameobjects.Contains(go))
			{
				cell.gameobjects.Remove(go);
			}
		}
	}

	public void addGameObjectToGrid(GameObject go)
	{
		if (!gameObjects.Contains(go))
		{
			return;
		}
		Shape? allCollidersShape = go.getAllCollidersShape();
		if (!allCollidersShape.HasValue)
		{
			return;
		}
		if (go is Actor actor) {
			Collider terrainCollider = actor.getTerrainCollider();
			if (terrainCollider != null) {
				allCollidersShape = terrainCollider.shape;
			}
		}
		foreach (Cell cell in getGridCells(allCollidersShape.Value))
		{
			if (grid.InRange(cell.i) && grid[cell.i].InRange(cell.j) && !grid[cell.i][cell.j].Contains(go))
			{
				grid[cell.i][cell.j].Add(go);
				occupiedGridSets.Add(grid[cell.i][cell.j]);
			}
		}
	}

	public Point getGroundPos(Point pos, float depth = 60f)
	{
		return Global.level.raycast(pos, pos.addxy(0f, depth), new List<Type> { typeof(Wall) })?.hitData.hitPoint.Value.addxy(0f, -1f) ?? pos;
	}

	public Point? getGroundPosNoKillzone(Point pos, float depth = 60f)
	{
		if (Global.level.raycast(pos, pos.addxy(0f, depth), new List<Type> { typeof(KillZone) }) != null)
		{
			return null;
		}
		return Global.level.raycast(pos, pos.addxy(0f, depth), new List<Type> { typeof(Wall) })?.hitData.hitPoint.Value.addxy(0f, -1f);
	}

	public Point? getGroundPosWithNull(Point pos, float depth = 60f)
	{
		return Global.level.raycast(pos, pos.addxy(0f, depth), new List<Type> { typeof(Wall) })?.hitData.hitPoint.Value.addxy(0f, -1f);
	}

	public int getGridCount()
	{
		int gridItemCount = 0;
		for (int i = 0; i < grid.Count; i++)
		{
			for (int j = 0; j < grid[i].Count; j++)
			{
				if (grid[i][j].Count > 0)
				{
					gridItemCount += grid[i][j].Count;
				}
			}
		}
		return gridItemCount;
	}

	public void getTotalCountInGrid()
	{
		int count = 0;
		int orphanedCount = 0;
		int num = width;
		int height = this.height;
		double hCellCount = Math.Ceiling((float)num / cellWidth);
		double vCellCount = Math.Ceiling((float)height / cellWidth);
		for (int i = 0; (double)i < vCellCount; i++)
		{
			for (int j = 0; (double)j < hCellCount; j++)
			{
				count += grid[i][j].Count;
				foreach (GameObject go in grid[i][j])
				{
					if (!gameObjects.Contains(go))
					{
						orphanedCount++;
					}
				}
			}
		}
		debugString = count.ToString();
		debugString2 = orphanedCount.ToString();
	}

	public bool hasGameObject(GameObject go)
	{
		return gameObjects.Contains(go);
	}

	public void addGameObject(GameObject go)
	{
		gameObjects.Add(go);
		addGameObjectToGrid(go);
	}

	public void removeGameObject(GameObject go)
	{
		removeFromGrid(go);
		gameObjects.Remove(go);
	}

	public List<GameObject> getGameObjectArray()
	{
		return new List<GameObject>(gameObjects);
	}

	public bool shouldTrigger(Actor actor, GameObject gameObject, Collider actorCollider, Collider gameObjectCollider, Point intersection, bool otherway = false)
	{
		if (actor is Character && gameObject is Character)
		{
			Character obj = actor as Character;
			Character goChar = gameObject as Character;
			if (obj.isCrystalized || goChar.isCrystalized)
			{
				return false;
			}
			return true;
		}
		if (actor is Character chr3 && (chr3.player.isViralSigma() || chr3.player.isKaiserViralSigma()) && gameObject is Ladder)
		{
			return true;
		}
		if (!actorCollider.isTrigger && gameObject is Ladder && actor.pos.y < gameObject.collider.shape.getRect().y1 && intersection.y > 0f && !actor.checkLadderDown)
		{
			return false;
		}
		if (actorCollider.disabled || gameObjectCollider.disabled)
		{
			return false;
		}
		if (actorCollider.isTrigger || gameObjectCollider.isTrigger)
		{
			return true;
		}
		if (actor is ShotgunIceProjSled sled && gameObject is Character chr && sled.damager.owner == chr.player)
		{
			return false;
		}
		if (actor is Character chr2 && gameObject is ShotgunIceProjSled sled2 && sled2.damager.owner == chr2.player)
		{
			return false;
		}
		if (actorCollider.wallOnly && !(gameObject is Wall))
		{
			return true;
		}
		if (gameObject is Actor && gameObjectCollider.wallOnly)
		{
			return true;
		}
		if (actor is Character && gameObject is RideArmor)
		{
			return true;
		}
		if (actor is RideArmor && gameObject is Character)
		{
			return true;
		}
		if (actor is RideArmor && gameObject is RideArmor)
		{
			return true;
		}
		RideArmor ra = gameObject as RideArmor;
		if (actor is ShotgunIceProjSled && ra != null && (ra.character == null || ra.character.player.alliance == (actor as ShotgunIceProjSled).damager.owner.alliance))
		{
			return true;
		}
		if (actor is ShotgunIceProjSled && gameObject is Projectile)
		{
			return true;
		}
		if (gameObject is Actor && !otherway)
		{
			return shouldTrigger((Actor)gameObject, actor, gameObjectCollider, actorCollider, intersection.times(-1f), otherway: true);
		}
		return false;
	}

	public Point? getMtvDir(Actor actor, float inX, float inY, Point? vel, bool pushIncline, List<CollideData> overrideCollideDatas = null)
	{
		List<CollideData> collideDatas = overrideCollideDatas;
		if (collideDatas == null)
		{
			collideDatas = Global.level.checkCollisionsActor(actor, inX, inY, vel);
		}
		bool onlyWalls = collideDatas.Where((CollideData cd) => !(cd.gameObject is Wall)).Count() == 0;
		Shape actorShape = actor.collider.shape.clone(inX, inY);
		Point? pushDir = null;
		if (vel.HasValue)
		{
			pushDir = vel?.times(-1f).normalize();
			if (collideDatas.Count > 0)
			{
				foreach (CollideData collideData2 in collideDatas)
				{
					if (collideData2.hitData != null && collideData2.hitData.normal.HasValue && collideData2.hitData.normal.Value.isAngled() && pushIncline && onlyWalls)
					{
						pushDir = new Point(0f, -1f);
					}
				}
			}
		}
		if (collideDatas.Count > 0)
		{
			float maxMag = 0f;
			Point? maxMtv = null;
			{
				foreach (CollideData collideData in collideDatas)
				{
					actor.registerCollision(collideData);
					Point? mtv = ((!pushDir.HasValue) ? actorShape.getMinTransVector(collideData.otherCollider.shape) : actorShape.getMinTransVectorDir(collideData.otherCollider.shape, pushDir.Value));
					if (mtv.HasValue && mtv.Value.magnitude >= maxMag)
					{
						maxMag = mtv.Value.magnitude;
						maxMtv = mtv.Value;
					}
				}
				return maxMtv;
			}
		}
		return null;
	}

	public CollideData checkCollisionPoint(Point point, List<GameObject> exclusions)
	{
		List<Point> points = new List<Point>();
		points.Add(point);
		points.Add(point.addxy(1f, 0f));
		points.Add(point.addxy(1f, 1f));
		points.Add(point.addxy(0f, 1f));
		Shape shape = new Shape(points);
		return checkCollisionShape(shape, exclusions);
	}

	public CollideData checkCollisionShape(Shape shape, List<GameObject> exclusions)
	{
		foreach (GameObject go in getGameObjectsInSameCell(shape))
		{
			if (go.collider != null && (go is Actor || !go.collider.isTrigger) && (!(go is Actor) || (!go.collider.isTrigger && !go.collider.wallOnly)) && (exclusions == null || !exclusions.Contains(go)))
			{
				HitData hitData = shape.intersectsShape(go.collider.shape);
				if (hitData != null)
				{
					return new CollideData(null, go.collider, null, isTrigger: false, go, hitData);
				}
			}
		}
		return null;
	}

	public List<CollideData> checkCollisionsShape(Shape shape, List<GameObject> exclusions)
	{
		List<CollideData> hitDatas = new List<CollideData>();
		foreach (GameObject go in getGameObjectsInSameCell(shape))
		{
			if (go.collider != null && (exclusions == null || !exclusions.Contains(go)))
			{
				HitData hitData = shape.intersectsShape(go.collider.shape);
				if (hitData != null)
				{
					hitDatas.Add(new CollideData(null, go.collider, null, isTrigger: false, go, hitData));
				}
			}
		}
		return hitDatas;
	}

	public CollideData checkCollisionActor(Actor actor, float incX, float incY, Point? vel = null, bool autoVel = false, bool checkPlatforms = false)
	{
		return checkCollisionsActor(actor, incX, incY, vel, autoVel, returnOne: true, checkPlatforms).FirstOrDefault();
	}

	public List<CollideData> checkCollisionsActor(Actor actor, float incX, float incY, Point? vel = null, bool autoVel = false, bool returnOne = false, bool checkPlatforms = false)
	{
		List<CollideData> collideDatas = new List<CollideData>();
		// Use custom terrain collider by default.
		Collider terrainCollider = actor.getTerrainCollider();
		// If terrain collider is not used or is null we use the default colliders.
		if (terrainCollider == null) {
			terrainCollider = actor.standartCollider;
		}
		// If there is no collider we return.
		if (actor.standartCollider == null) {
			return collideDatas;
		}
		if (autoVel && !vel.HasValue)
		{
			vel = new Point(incX, incY);
		}
		Shape actorShape = terrainCollider.shape.clone(incX, incY);
		foreach (GameObject go in getGameObjectsInSameCell(actorShape))
		{
			if (go == actor || go.collider == null)
			{
				continue;
			}
			bool isTrigger = shouldTrigger(actor, go, terrainCollider, go.collider, new Point(incX, incY));
			if (go is Actor goActor && goActor.isPlatform && checkPlatforms)
			{
				isTrigger = false;
			}
			if (isTrigger)
			{
				continue;
			}
			HitData hitData = actorShape.intersectsShape(go.collider.shape, vel);
			if (hitData != null)
			{
				collideDatas.Add(new CollideData(terrainCollider, go.collider, vel, isTrigger, go, hitData));
				if (returnOne)
				{
					return collideDatas;
				}
			}
		}
		return collideDatas;
	}

	public List<CollideData> getTriggerList(Actor actor, float incX, float incY, Point? vel = null, params Type[] classTypes)
	{
		List<CollideData> triggers = new List<CollideData>();
		List<Collider> myColliders = actor.getAllColliders();
		if (myColliders.Count == 0)
		{
			return triggers;
		}
		foreach (Collider myCollider in myColliders)
		{
			Shape myActorShape = myCollider.shape.clone(incX, incY);
			foreach (GameObject go in getGameObjectsInSameCell(myActorShape))
			{
				if (go == actor || (classTypes.Length != 0 && !classTypes.Contains(go.GetType())))
				{
					continue;
				}
				List<Collider> otherColliders = go.getAllColliders();
				if (otherColliders.Count == 0)
				{
					continue;
				}
				foreach (Collider otherCollider in otherColliders)
				{
					bool isTrigger = shouldTrigger(actor, go, myCollider, otherCollider, new Point(incX, incY));
					if (isTrigger)
					{
						HitData hitData = myActorShape.intersectsShape(otherCollider.shape, vel);
						if (hitData != null)
						{
							triggers.Add(new CollideData(myCollider, otherCollider, vel, isTrigger, go, hitData));
						}
					}
				}
			}
		}
		return triggers;
	}

	public List<CollideData> getTriggerList(Shape shape, params Type[] classTypes)
	{
		List<CollideData> triggers = new List<CollideData>();
		foreach (GameObject go in getGameObjectsInSameCell(shape))
		{
			if (classTypes.Length != 0 && !classTypes.Contains(go.GetType()))
			{
				continue;
			}
			List<Collider> otherColliders = go.getAllColliders();
			if (otherColliders.Count == 0)
			{
				continue;
			}
			foreach (Collider otherCollider in otherColliders)
			{
				bool isTrigger = otherCollider.isTrigger;
				if (isTrigger)
				{
					HitData hitData = shape.intersectsShape(otherCollider.shape);
					if (hitData != null)
					{
						triggers.Add(new CollideData(null, otherCollider, null, isTrigger, go, hitData));
					}
				}
			}
		}
		return triggers;
	}

	public bool isOfClass(object go, List<Type> classNames)
	{
		return Helpers.isOfClass(go, classNames);
	}

	public List<CollideData> raycastAll(Point pos1, Point pos2, List<Type> classNames, bool isChargeBeam = false)
	{
		List<CollideData> hits = new List<CollideData>();
		Shape shape = new Shape(new List<Point> { pos1, pos2 });
		foreach (GameObject go in getGameObjectsInSameCell(shape))
		{
			if (go.collider == null || !isOfClass(go, classNames))
			{
				continue;
			}
			Collider goCollider = go.collider;
			if (isChargeBeam && go is Character chr && chr.player.isKaiserNonViralSigma())
			{
				goCollider = go.getAllColliders().FirstOrDefault((Collider c) => c.name == "head");
				if (goCollider == null)
				{
					continue;
				}
			}
			List<CollideData> lineIntersectCollisions = goCollider.shape.getLineIntersectCollisions(new Line(pos1, pos2));
			CollideData closestCollideData = null;
			float minDist = float.MaxValue;
			foreach (CollideData collideData in lineIntersectCollisions)
			{
				float? dist = collideData.hitData.hitPoint?.distanceTo(pos1);
				if (dist.HasValue && dist.Value < minDist)
				{
					minDist = dist.Value;
					closestCollideData = collideData;
				}
			}
			if (closestCollideData != null)
			{
				closestCollideData.otherCollider = goCollider;
				closestCollideData.gameObject = go;
				hits.Add(closestCollideData);
			}
		}
		return hits;
	}

	public List<CollideData> raycastAllSorted(Point pos1, Point pos2, List<Type> classNames)
	{
		List<CollideData> list = raycastAll(pos1, pos2, classNames);
		list.Sort(delegate(CollideData cd1, CollideData cd2)
		{
			float num = pos1.distanceTo(cd1.getHitPointSafe());
			float num2 = pos1.distanceTo(cd2.getHitPointSafe());
			if (num < num2)
			{
				return -1;
			}
			return (num > num2) ? 1 : 0;
		});
		return list;
	}

	public CollideData raycast(Point pos1, Point pos2, List<Type> classNames)
	{
		List<CollideData> list = raycastAll(pos1, pos2, classNames);
		float minDist = float.MaxValue;
		CollideData best = null;
		foreach (CollideData collideData in list)
		{
			float? dist = collideData.hitData.hitPoint?.distanceTo(pos1);
			if (dist.HasValue && dist.Value < minDist)
			{
				minDist = dist.Value;
				best = collideData;
			}
		}
		return best;
	}

	public List<Actor> getTargets(Point pos, int alliance, bool checkWalls, float? aMaxDist = null, bool isRequesterAI = false, bool includeAllies = false, Actor callingActor = null)
	{
		float maxDist = aMaxDist ?? 223.5f;
		List<Actor> targets = new List<Actor>();
		Shape shape = Rect.createFromWH(pos.x - (float)Global.halfScreenW, pos.y - 168f, 298f, 224f).getShape();
		foreach (CollideData hit in Global.level.checkCollisionsShape(shape, null))
		{
			IDamagable damagable = hit.gameObject as IDamagable;
			Actor actor2 = damagable?.actor();
			if (actor2 != null && !(actor2.pos.distanceTo(pos) > maxDist) && (!checkWalls || noWallsInBetween(pos, actor2.getCenterPos())) && actor2 != callingActor && (!(hit.gameObject is Character character) || (!character.player.isDead && (includeAllies || character.player.alliance != alliance) && (character.player.alliance == alliance || !character.player.isDisguisedAxl || !gameMode.isTeamMode || (isRequesterAI && character.disguiseCoverBlown)) && !character.isInvisibleBS.getValue())) && (includeAllies || damagable.canBeDamaged(alliance, null, null)))
			{
				targets.Add(actor2);
			}
		}
		return targets.OrderBy((Actor actor) => actor.pos.distanceTo(pos)).ToList();
	}

	public Actor getClosestTarget(Point pos, int alliance, bool checkWalls, float? aMaxDist = null, bool isRequesterAI = false, bool includeAllies = false, Actor callingActor = null)
	{
		List<Type> filters = new List<Type>
		{
			typeof(Character),
			typeof(Maverick),
			typeof(RaySplasher),
			typeof(Mechaniloid)
		};
		List<Actor> targets = getTargets(pos, alliance, checkWalls, aMaxDist, isRequesterAI, includeAllies, callingActor);
		for (int i = 0; i < targets.Count; i++)
		{
			if (isOfClass(targets[i], filters))
			{
				return targets[i];
			}
		}
		return null;
	}

	public bool noWallsInBetween(Point pos1, Point pos2)
	{
		if (raycastAll(pos1, pos2, new List<Type> { typeof(Wall) }).Count == 0)
		{
			return true;
		}
		return false;
	}

	public bool isRaidBossMode() {
		if (server?.gameMode == GameMode.RaidBossStr || gameMode is RaidBoss) {
			return true;
		}
		return false;
	}

	public bool isTripleTeamMode() {
		if (server?.gameMode == GameMode.TripleTeamsStr || gameMode is TripleTeams) {
			return true;
		}
		return false;
	}
}
