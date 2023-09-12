using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Lidgren.Network;
using SFML.Audio;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace MMXOnline;

internal static class Program
{
	[STAThread]
	public static void Main(string[] args)
	{
		try
		{
			Run();
		}
		catch (Exception ex)
		{
			Logger.LogFatalException(ex);
			Thread.Sleep(1000);
			throw;
		}
	}

	private static void Run()
	{
		Global.Init();
		if (Global.debug && Enum.GetNames(typeof(WeaponIds)).Length > 256)
		{
			throw new Exception("Too many weapon ids, max 256");
		}
		if (Global.debug)
		{
			Global.promptDebugSettings();
		}
		if (false)//(!Global.debug || Global.testDocumentsInDebug)
		{
			string baseDocumentsPath = Helpers.getBaseDocumentsPath();
			string mmxodDocumentsPath = Helpers.getMMXODDocumentsPath();
			if (string.IsNullOrEmpty(mmxodDocumentsPath) && !string.IsNullOrEmpty(baseDocumentsPath) && !Options.main.autoCreateDocFolderPromptShown)
			{
				Options.main.autoCreateDocFolderPromptShown = true;
				if (Helpers.showMessageBoxYesNo("Auto-create MMXOD folder in Documents folder?\nThis will be used to store settings, controls, logs and more and will persist across updates.", "MMXOD folder not found in Documents"))
				{
					try
					{
						Directory.CreateDirectory(baseDocumentsPath + "/MMXOD");
						mmxodDocumentsPath = Helpers.getMMXODDocumentsPath();
					}
					catch (Exception e)
					{
						Helpers.showMessageBox("Could not create MMXOD folder in Documents. Error details:\n\n" + e.Message, "Error creating MMXOD folder");
					}
				}
			}
			if (!string.IsNullOrEmpty(mmxodDocumentsPath))
			{
				Global.writePath = mmxodDocumentsPath;
				if (Directory.Exists(mmxodDocumentsPath + "/assets"))
				{
					Global.assetPath = Global.writePath;
				}
			}
		}
		if (!checkSystemRequirements())
		{
			return;
		}
		Global.initMainWindow(Options.main);
		RenderWindow window = Global.window;
		window.Closed += onClosed;
		window.Resized += onWindowResized;
		window.KeyPressed += onKeyPressed;
		window.KeyReleased += onKeyReleased;
		window.MouseMoved += onMouseMove;
		window.MouseButtonPressed += onMousePressed;
		window.MouseButtonReleased += onMouseReleased;
		window.MouseWheelScrolled += onMouseScrolled;
		if (!Options.main.areShadersDisabled())
		{
			loadShaders();
		}
		loadImages();
		loadSprites();
		loadLevels();
		loadSounds();
		loadMusics();
		Global.computeChecksum();
		Global.input = new Input(isAI: false);
		_ = Global.regions;
		Global.regionPingTask = Task.Run(delegate
		{
			foreach (Region region in Global.regions)
			{
				region.computePing();
			}
		});
		Global.mainStartupNetworkTask = Task.Run(delegate
		{
			if (Global.ignoreUpgradeChecks)
			{
				Global.serverVersion = Global.version;
			}
			else
			{
				Task task = Task.Run(delegate
				{
					Global.fetchServerVersion();
				});
				Task task2 = Task.Run(delegate
				{
					Global.fetchLaunchDataFromGithub();
				});
				task.Wait();
				if (Global.officialServerVersion == decimal.MaxValue)
				{
					task2.Wait();
					Global.serverVersion = Global.githubServerVersion;
				}
				else
				{
					Global.serverVersion = Global.officialServerVersion;
				}
			}
		});
		if (Global.quickStartOnline)
		{
			Global.mainStartupNetworkTask.Wait();
		}
		setupControllers(window);
		Menu.change(new MainMenu());
		Global.changeMusic("menu");
		Clock fpsClock = new Clock();
		Clock diagnosticsClock = new Clock();
		Stopwatch packetDiagStopwatch = new Stopwatch();
		while (window.IsOpen)
		{
			if (Global.level != null && Global.level.started)
			{
				Global.spf = fpsClock.ElapsedTime.AsSeconds();
				if (Global.spf != 0f && Global.frameCount % 60 == 0)
				{
					Global.currentFPS = 1f / Global.spf;
				}
				if (Global.spf > 0.033f)
				{
					Global.spf = 0.033f;
				}
				fpsClock.Restart();
			}
			window.DispatchEvents();
			if (Global.isMouseLocked)
			{
				Mouse.SetPosition(new Vector2i((int)Global.halfScreenW, (int)Global.halfScreenH), Global.window);
			}
			Color clearColor = Color.Black;
			Level level = Global.level;
			if (level != null && (level.levelData?.bgColor).HasValue)
			{
				clearColor = Global.level.levelData.bgColor;
			}
			window.Clear(clearColor);
			long prevPackets = 0L;
			if (Global.showDiagnostics)
			{
				diagnosticsClock.Restart();
				prevPackets = getBytesPerFrame();
			}
			update();
			render();
			if (Global.showDiagnostics)
			{
				Global.lastFrameProcessTime = diagnosticsClock.ElapsedTime.AsMilliseconds();
				Global.lastFrameProcessTimes.Add(Global.lastFrameProcessTime);
				if (Global.lastFrameProcessTimes.Count > 120)
				{
					Global.lastFrameProcessTimes.RemoveAt(0);
				}
				long packetIncrease = getBytesPerFrame() - prevPackets;
				Global.lastFramePacketIncreases.Add(packetIncrease);
				if (Global.lastFramePacketIncreases.Count > 120)
				{
					Global.lastFramePacketIncreases.RemoveAt(0);
				}
				if (!packetDiagStopwatch.IsRunning)
				{
					packetDiagStopwatch.Start();
				}
				if (packetDiagStopwatch.ElapsedMilliseconds > 1000)
				{
					long packetTotalDelta = getPacketsReceived() - Global.packetTotal1SecondAgo;
					Global.packetTotal1SecondAgo = getPacketsReceived();
					packetDiagStopwatch.Restart();
					Global.last10SecondsPacketsReceived.Add(packetTotalDelta);
					if (Global.last10SecondsPacketsReceived.Count > 10)
					{
						Global.last10SecondsPacketsReceived.RemoveAt(0);
					}
				}
			}
			window.Display();
		}
	}

	private static long getPacketsReceived()
	{
		return Global.serverClient?.packetsReceived ?? 0;
	}

	private static long getBytesPerFrame()
	{
		if (Global.serverClient?.client?.ServerConnection?.Statistics != null)
		{
			long receivedBytes = Global.serverClient.client.ServerConnection.Statistics.ReceivedBytes;
			long uploadedBytes = Global.serverClient.client.ServerConnection.Statistics.SentBytes;
			return receivedBytes + uploadedBytes;
		}
		return 0L;
	}

	private static void setupControllers(Window window)
	{
		window.JoystickButtonPressed += onJoystickButtonPressed;
		window.JoystickButtonReleased += onJoystickButtonReleased;
		window.JoystickMoved += onJoystickMoved;
		window.JoystickConnected += onJoystickConnected;
		window.JoystickDisconnected += onJoystickDisconnected;
		Joystick.Update();
		if (Joystick.IsConnected(0u))
		{
			joystickConnectedHelper(0u);
		}
	}

	private static void update()
	{
		if (Global.levelStarted())
		{
			Helpers.tryWrap(Global.level.update, isServer: false);
		}
		Menu.update();
		if (Global.leaveMatchSignal != null)
		{
			if (Global.level == null)
			{
				Global.leaveMatchSignal = null;
				Menu.change(new MainMenu());
				return;
			}
			string disconnectMessage = "";
			switch (Global.leaveMatchSignal.leaveMatchScenario)
			{
			case LeaveMatchScenario.LeftManually:
				disconnectMessage = "Manually left";
				break;
			case LeaveMatchScenario.MatchOver:
				disconnectMessage = "Match over";
				break;
			case LeaveMatchScenario.ServerShutdown:
				disconnectMessage = "Server was shut down, or you disconnected.";
				break;
			case LeaveMatchScenario.Recreate:
				disconnectMessage = "Recreate";
				break;
			case LeaveMatchScenario.Rejoin:
				disconnectMessage = "Rejoin";
				break;
			case LeaveMatchScenario.Kicked:
				disconnectMessage = "Kicked";
				break;
			}
			Global.serverClient?.disconnect(disconnectMessage);
			Global.level.destroy();
			if (Global.leaveMatchSignal.leaveMatchScenario == LeaveMatchScenario.Recreate)
			{
				Global.leaveMatchSignal.createNewServer();
			}
			else if (Global.leaveMatchSignal.leaveMatchScenario == LeaveMatchScenario.Rejoin)
			{
				Global.leaveMatchSignal.rejoinNewServer();
			}
			else if (Global.leaveMatchSignal.leaveMatchScenario == LeaveMatchScenario.ServerShutdown)
			{
				Menu.change(new ErrorMenu(disconnectMessage, new MainMenu()));
			}
			else if (Global.leaveMatchSignal.leaveMatchScenario == LeaveMatchScenario.Kicked)
			{
				Menu.change(new ErrorMenu(new string[2]
				{
					"You were kicked from the server.",
					"Reason: " + Global.leaveMatchSignal.kickReason
				}, new MainMenu()));
			}
			else
			{
				Menu.change(new MainMenu());
			}
			Global.view.Center = new Vector2f(0f, 0f);
			Global.music?.stop();
			Global.leaveMatchSignal = null;
		}
		Global.frameCount++;
		Global.time += Global.spf;
		Global.calledPerFrame = 0;
		if (!Global.paused)
		{
			if (Global.debug)
			{
				Global.cheats();
			}
			if (Options.main.isDeveloperConsoleEnabled()
				&& Menu.chatMenu != null &&
				Global.input.isPressed(Keyboard.Key.F11))
			{
				DevConsole.toggleShow();
			}
			for (int i = Global.sounds.Count - 1; i >= 0; i--)
			{
				Global.sounds[i].update();
				if (!Global.sounds[i].deleted && Global.sounds[i].sound.Status == SoundStatus.Stopped)
				{
					Global.sounds[i].sound.Dispose();
					Global.sounds[i].deleted = true;
					Global.sounds.RemoveAt(i);
				}
			}
			Global.music.update();
		}
		Global.input.clearInput();
	}

	private static void render()
	{
		if (Global.levelStarted())
		{
			Helpers.tryWrap(Global.level.render, isServer: false);
		}
		if (Global.levelStarted())
		{
			Helpers.tryWrap(Menu.render, isServer: false);
		}
		else
		{
			Menu.render();
		}
		if (Options.main.showFPS && Global.level != null && Global.level.started)
		{
			int fps = MathF.Round(Global.currentFPS);
			float yPos = 215f;
			if (Global.level.gameMode.shouldDrawRadar())
			{
				yPos = 219f;
			}
			Helpers.drawTextStd(TCat.HUD, "FPS:" + fps, 293f, yPos, Alignment.Right, outline: true, 18u);
		}
		if (Global.debug)
		{
			Helpers.drawTextStd(Global.debugString1, 20f, 20f);
			Helpers.drawTextStd(Global.debugString2, 20f, 40f);
			Helpers.drawTextStd(Global.debugString3, 20f, 60f);
		}
		DevConsole.drawConsole();
	}

	private static void onClosed(object sender, EventArgs e)
	{
		List<NetClient> openClients = new List<NetClient>();
		if (Global.serverClient?.client != null)
		{
			openClients.Add(Global.serverClient.client);
		}
		foreach (Region region in Global.regions.Concat(Global.lanRegions))
		{
			if (region.getPingClient() != null)
			{
				openClients.Add(region.getPingClient());
			}
		}
		foreach (NetClient item in openClients)
		{
			item.Shutdown("user quit application");
			item.FlushSendQueue();
		}

		long timer = 0;
		do {
			Thread.Sleep(10);
			timer++;
		} while (
			timer <= 100 &&
			openClients.Any(
				delegate(NetClient c) { return c.ServerConnection != null; }
			)
		);

		((RenderWindow)sender).Close();
	}

	private static void onWindowResized(object sender, SizeEventArgs e)
	{
		if (Global.debug && (float)e.Width / (float)e.Height > 1.33f)
		{
			e.Width = (uint)((float)e.Height * 1.3303572f);
			Global.window.Size = new Vector2u(e.Width, e.Height);
		}
	}

	private static void onKeyPressed(object sender, KeyEventArgs e)
	{
		_ = (RenderWindow)sender;
		Global.input.keyPressed[e.Code] = !Global.input.keyHeld.ContainsKey(e.Code) || !Global.input.keyHeld[e.Code];
		Global.input.keyHeld[e.Code] = true;
		Global.input.setLastUpdateTime();
		if (Global.input.keyPressed[e.Code])
		{
			Global.input.mashCount++;
		}
		if (e.Code == Keyboard.Key.F12 && Global.level?.mainPlayer != null)
		{
			if (Global.level.isTraining() && Global.serverClient == null)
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
			else if (Global.level.isTraining())
			{
				if (!Global.level.mainPlayer.isAI)
				{
					AI.trainingBehavior = AITrainingBehavior.Attack;
					Global.level.mainPlayer.aiTakeover = true;
					Global.level.mainPlayer.isAI = true;
					Global.level.mainPlayer.character?.addAI();
				}
				else if (AI.trainingBehavior == AITrainingBehavior.Attack)
				{
					AI.trainingBehavior = AITrainingBehavior.Jump;
				}
				else if (AI.trainingBehavior == AITrainingBehavior.Jump)
				{
					AI.trainingBehavior = AITrainingBehavior.Default;
				}
				else if (AI.trainingBehavior == AITrainingBehavior.Default)
				{
					AI.trainingBehavior = AITrainingBehavior.Idle;
					Global.level.mainPlayer.aiTakeover = false;
					Global.level.mainPlayer.isAI = false;
					if (Global.level.mainPlayer.character != null)
					{
						Global.level.mainPlayer.character.ai = null;
					}
				}
			}
			else if (!Global.level.mainPlayer.isAI)
			{
				Global.level.mainPlayer.aiTakeover = true;
				Global.level.mainPlayer.isAI = true;
				Global.level.mainPlayer.character?.addAI();
			}
			else
			{
				if (Global.level.isTraining())
				{
					AI.trainingBehavior = AITrainingBehavior.Idle;
				}
				Global.level.mainPlayer.aiTakeover = false;
				Global.level.mainPlayer.isAI = false;
				if (Global.level.mainPlayer.character != null)
				{
					Global.level.mainPlayer.character.ai = null;
				}
			}
		}
		if (e.Code != Keyboard.Key.F12 && Menu.mainMenu is ControlMenu controlMenu && controlMenu.listenForKey && controlMenu.bindFrames == 0)
		{
			controlMenu.bind((int)e.Code);
		}
	}

	private static void onKeyReleased(object sender, KeyEventArgs e)
	{
		Global.input.keyHeld[e.Code] = false;
		Global.input.keyPressed[e.Code] = false;
	}

	private static void onMouseMove(object sender, MouseMoveEventArgs e)
	{
		Input.mouseDeltaX = e.X - Global.halfScreenW;
		Input.mouseDeltaY = e.Y - Global.halfScreenH;
		Global.input.setLastUpdateTime();
	}

	private static void onMousePressed(object sender, MouseButtonEventArgs e)
	{
		if (Global.debug && Global.level == null)
		{
			if (e.Button == Mouse.Button.Middle)
			{
				Global.debugString1 = (long)e.X / (long)Options.main.windowScale + "," + (long)e.Y / (long)Options.main.windowScale;
			}
			else
			{
				Global.debugString1 = "";
			}
		}
		Input.mousePressed[e.Button] = true;
		Input.mouseHeld[e.Button] = true;
		Global.input.setLastUpdateTime();
		Global.input.mashCount++;
	}

	private static void onMouseReleased(object sender, MouseButtonEventArgs e)
	{
		_ = e.Button;
		Input.mousePressed[e.Button] = false;
		Input.mouseHeld[e.Button] = false;
	}

	private static void onMouseScrolled(object sender, MouseWheelScrollEventArgs e)
	{
		if (e.Delta > 0f)
		{
			Input.mouseScrollUp = true;
		}
		else if (e.Delta < 0f)
		{
			Input.mouseScrollDown = true;
		}
		Global.input.setLastUpdateTime();
	}

	private static void onJoystickButtonPressed(object sender, JoystickButtonEventArgs e)
	{
		int button = (int)e.Button;
		buttonPressedHelper(e.JoystickId, button);
		Global.input.mashCount++;
		Global.input.setLastUpdateTime();
	}

	private static void buttonPressedHelper(uint joystickId, int button)
	{
		Dictionary<int, bool> buttonPressed = Global.input.buttonPressed;
		Dictionary<int, bool> buttonHeld = Global.input.buttonHeld;
		buttonPressed[button] = !buttonHeld.ContainsKey(button) || !buttonHeld[button];
		buttonHeld[button] = true;
		if (Menu.mainMenu is ControlMenu controlMenu && controlMenu.listenForKey && controlMenu.bindFrames == 0)
		{
			controlMenu.bind(button);
		}
	}

	private static void onJoystickButtonReleased(object sender, JoystickButtonEventArgs e)
	{
		int button = (int)e.Button;
		buttonReleasedHelper(e.JoystickId, button);
	}

	private static void buttonReleasedHelper(uint joystickId, int button)
	{
		Dictionary<int, bool> buttonPressed = Global.input.buttonPressed;
		Global.input.buttonHeld[button] = false;
		buttonPressed[button] = false;
	}

	private static void onJoystickMoved(object sender, JoystickMoveEventArgs e)
	{
		Global.input.setLastUpdateTime();
		Player obj = Global.level?.mainPlayer;
		int threshold = 70;
		int rawAxisNum = (int)e.Axis;
		int axisNum = 1000 + rawAxisNum;
		Dictionary<string, int?> cMap = Control.getControllerMapping(obj?.realCharNum ?? (-1), Options.main.axlAimMode);
		if (cMap != null)
		{
			int? rightAxis = cMap.GetValueOrDefault("aimright");
			int? downAxis = cMap.GetValueOrDefault("aimdown");
			if (rightAxis.HasValue && axisNum == rightAxis)
			{
				Input.lastAimX = Input.aimX;
				Input.aimX = e.Position;
			}
			if (downAxis.HasValue && axisNum == downAxis)
			{
				Input.lastAimY = Input.aimY;
				Input.aimY = e.Position;
			}
		}
		if (Math.Abs(e.Position) < (float)(threshold - 5))
		{
			buttonReleasedHelper(e.JoystickId, -axisNum);
			buttonReleasedHelper(e.JoystickId, axisNum);
		}
		else if (e.Position < (float)(-threshold))
		{
			buttonPressedHelper(e.JoystickId, -axisNum);
		}
		else if (e.Position > (float)threshold)
		{
			buttonPressedHelper(e.JoystickId, axisNum);
		}
	}

	private static void onJoystickConnected(object sender, JoystickConnectEventArgs e)
	{
		joystickConnectedHelper(e.JoystickId);
	}

	private static void joystickConnectedHelper(uint joystickId)
	{
		if (!Control.isJoystick())
		{
			string controllerName = Joystick.GetIdentification(joystickId).Name;
			Global.input.buttonPressed = new Dictionary<int, bool>();
			Global.input.buttonHeld = new Dictionary<int, bool>();
			if (Control.joystick == null)
			{
				Control.joystick = new JoystickInfo(joystickId);
			}
			if (!Control.controllerNameToMapping.ContainsKey(controllerName))
			{
				Control.controllerNameToMapping[Control.getControllerName()] = Control.getGenericMapping();
			}
		}
	}

	private static void onJoystickDisconnected(object sender, JoystickConnectEventArgs e)
	{
		if (Control.joystick != null && Control.joystick.id == e.JoystickId)
		{
			Control.joystick = null;
		}
	}

	private static void loadImages()
	{
		// Get normal sprites.
		string spritesheetPath = "assets/spritesheets";
		List<string> spritesheets = Helpers.getFiles(Global.assetPath + spritesheetPath, true, "png", "psd");
		List<string> menuImages = Helpers.getFiles(Global.assetPath + "assets/menu", true, "png", "psd");
		List<string> menuImagesHud = Helpers.getFiles(Global.assetPath + "assets/menu_hud", true, "png", "psd");
		spritesheets.AddRange(menuImages);
		spritesheets.AddRange(menuImagesHud);
		for (int i = 0; i < spritesheets.Count; i++) {
			string path = spritesheets[i];
			try {
				Texture texture = new Texture(path);
				Global.textures[Path.GetFileNameWithoutExtension(path)] = texture;
			} catch (SFML.LoadingFailedException exception) {
				if (!Options.main.shouldUseOptimizedAssets()) {
					Options.main.useOptimizedAssets = true;
					Options.main.saveToFile();
					throw;
				}
			}
		}

		// Get optimized textures or spritemods and override those that exist.
		if (Options.main.shouldUseOptimizedAssets()) {
			spritesheetPath += "_optimized";
		} else {
			spritesheetPath += "_visualmods";
		}

		spritesheets = Helpers.getFiles(Global.assetPath + spritesheetPath, true, "png", "psd");
		for (int i = 0; i < spritesheets.Count; i++) {
			Texture texture = new Texture(spritesheets[i]);
			Global.textures[Path.GetFileNameWithoutExtension(spritesheets[i])] = texture;
		}

		foreach (string mapSpriteImage in Helpers.getFiles(Global.assetPath + "assets/maps_custom", true, "png", "psd"))
		{
			string[] pieces = mapSpriteImage.Split("/sprites/");
			if (pieces.Length == 2 && pieces[1].EndsWith(".png"))
			{
				string spriteImageName = pieces[1].Replace(".png", "");
				Texture texture2 = new Texture(mapSpriteImage);
				string mapName = mapSpriteImage.Replace("/sprites/" + pieces[1], "").Split("/").ToList()
					.Pop();
				Global.textures[mapName + ":" + spriteImageName] = texture2;
			}
		}

		// This genereates A LOT of thrash in memory.
		// So we manually call the GC.
		// PS: This is a expensive and slow process. Please do it only sepecialized edge cases.
		System.GC.Collect();
		System.GC.WaitForPendingFinalizers();
	}

	private static void addToFileChecksumBlob(Dictionary<string, string> fileNamesToContents)
	{
		string entireBlob = "";
		List<string> list = fileNamesToContents.Keys.ToList();
		list.Sort(Helpers.invariantStringCompare);
		foreach (string key in list)
		{
			entireBlob = entireBlob + key.ToLowerInvariant() + " " + fileNamesToContents[key];
		}
		Global.fileChecksumBlob = Global.fileChecksumBlob + entireBlob + "|";
	}

	private static void loadLevels()
	{
		List<string> files = Helpers.getFiles(Global.assetPath + "assets/maps", true, "json");
		Dictionary<string, string> fileChecksumDict = new Dictionary<string, string>();
		HashSet<string> invertedMaps = new HashSet<string>();
		foreach (string item in files)
		{
			string levelText = File.ReadAllText(item);
			LevelData levelData2 = new LevelData(levelText, isCustomMap: false);
			List<string> list = item.Split('/').ToList();
			string fileName = list.Pop();
			string folderName = list.Pop();
			fileChecksumDict[folderName + "/" + fileName] = levelText;
			if (levelData2.name.EndsWith("_inverted"))
			{
				invertedMaps.Add(levelData2.name.Replace("_inverted", ""));
			}
			else if (levelData2.name.EndsWith("_mirrored"))
			{
				levelData2.name = levelData2.name.Replace("_inverted", "");
				Global.levelDatas.Add(levelData2.name, levelData2);
				levelData2.isMirrored = true;
				levelData2.name = levelData2.name.Replace("_mirrored", "");
			}
			else
			{
				Global.levelDatas.Add(levelData2.name, levelData2);
			}
		}
		addToFileChecksumBlob(fileChecksumDict);
		foreach (string levelPath in Helpers.getFiles(Global.assetPath + "assets/maps_custom", true, "json"))
		{
			if (!levelPath.Contains("/sprites/"))
			{
				LevelData levelData = new LevelData(File.ReadAllText(levelPath), isCustomMap: true);
				if (levelData.name.EndsWith("_mirrored"))
				{
					Global.levelDatas.Add(levelData.name, levelData);
					levelData.isMirrored = true;
					levelData.name = levelData.name.Replace("_mirrored", "");
				}
				else
				{
					Global.levelDatas.Add(levelData.name, levelData);
				}
			}
		}
		foreach (string invertedMap in invertedMaps)
		{
			Global.levelDatas[invertedMap].supportsMirrored = true;
		}
		foreach (LevelData value in Global.levelDatas.Values)
		{
			value.populateMirrorMetadata();
		}
	}

	private static void loadSprites()
	{
		string spritePath = "assets/sprites";
		List<string> files = Helpers.getFiles(Global.assetPath + spritePath, true, "json");
		if (files.Count > 65536)
		{
			throw new Exception("Exceeded max sprite limit of 65536. Fix actor.cs netUpdate() to support more sprites.");
		}
		Dictionary<string, string> fileChecksumDict = new Dictionary<string, string>();
		foreach (string item in files)
		{
			string name = Path.GetFileNameWithoutExtension(item);
			string json = (fileChecksumDict[name] = File.ReadAllText(item));
			Sprite sprite2 = new Sprite(json, name, null);
			Global.sprites[sprite2.name] = sprite2;
		}
		addToFileChecksumBlob(fileChecksumDict);
		string overrideSpriteSource = "assets/sprites_visualmods";
		if (Options.main.shouldUseOptimizedAssets())
		{
			overrideSpriteSource = "assets/sprites_optimized";
		}
		foreach (string file in Helpers.getFiles(Global.assetPath + overrideSpriteSource, true, "json"))
		{
			Sprite sprite = new Sprite(name: Path.GetFileNameWithoutExtension(file), spriteJsonStr: File.ReadAllText(file), customMapName: null);
			if (Global.sprites.ContainsKey(sprite.name))
			{
				Global.sprites[sprite.name].overrideSprite(sprite);
			}
		}
		foreach (string spriteName in Global.sprites.Keys.ToList())
		{
			string alias = Global.spriteAliases.GetValueOrDefault(spriteName);
			if (!string.IsNullOrEmpty(alias)) {
				string[] array = alias.Split(',');
				foreach (string piece in array) {
					if (!Global.sprites.ContainsKey(piece)) {
						Global.sprites[piece] = Global.sprites[spriteName].clone();
						Global.sprites[piece].name = piece;
					}
				}
			}
		}
	}

	private static void loadSounds()
	{
		List<string> soundNames = Helpers.getFiles(Global.assetPath + "assets/sounds", true, "ogg", "wav");
		if (soundNames.Count > 65535)
		{
			throw new Exception("Cannot have more than 65535 sounds.");
		}
		Dictionary<string, string> fileChecksumDict = new Dictionary<string, string>();
		for (int k = 0; k < soundNames.Count; k++)
		{
			string file = soundNames[k];
			string name = Path.GetFileNameWithoutExtension(file);
			fileChecksumDict[name] = "";
			Global.soundBuffers.Add(name, new SoundBufferWrapper(name, file, SoundPool.Regular));
		}
		addToFileChecksumBlob(fileChecksumDict);
		List<string> voiceNames = Helpers.getFiles(Global.assetPath + "assets/voices", true, "ogg", "wav");
		for (int j = 0; j < voiceNames.Count; j++)
		{
			string file2 = voiceNames[j];
			string name2 = Path.GetFileNameWithoutExtension(file2);
			Global.voiceBuffers.Add(name2, new SoundBufferWrapper(name2, file2, SoundPool.Voice));
		}
		List<string> overrideNames = Helpers.getFiles(Global.assetPath + "assets/sounds_overrides", true, "ogg", "wav");
		for (int i = 0; i < overrideNames.Count; i++)
		{
			string file3 = overrideNames[i];
			string name3 = Path.GetFileNameWithoutExtension(file3);
			if (Global.soundBuffers.ContainsKey(name3))
			{
				Global.soundBuffers[name3] = new SoundBufferWrapper(name3, file3, SoundPool.Regular);
			}
			else
			{
				Global.charSoundBuffers.Add(name3, new SoundBufferWrapper(name3, file3, SoundPool.CharOverride));
			}
		}
	}

	private static void loadMusics()
	{
		List<string> files = Helpers.getFiles(Global.assetPath + "assets/music", true, "ogg");
		files = files.Concat(Helpers.getFiles(Global.assetPath + "assets/maps_custom", true, "ogg")).ToList();
		for (int i = 0; i < files.Count; i++)
		{
			string[] pieces = Path.GetFileNameWithoutExtension(files[i]).Split('.');
			string baseName = pieces[0];
			if (files[i].Contains("assets/maps_custom"))
			{
				List<string> list = files[i].Split('/').ToList();
				list.Pop();
				string customMapName = list.Pop();
				baseName = ((!(baseName == "music")) ? (customMapName + ":" + baseName) : customMapName);
			}
			int pieceIndex = 1;
			double startPos = 0.0;
			double endPos = 0.0;
			if (pieceIndex < pieces.Length &&
				double.TryParse(
					pieces[pieceIndex].Replace(',', '.'), NumberStyles.Any,
					CultureInfo.InvariantCulture, out startPos
				)
			) {
				pieceIndex++;
			}
			if (pieceIndex < pieces.Length &&
				double.TryParse(
					pieces[pieceIndex].Replace(',', '.'),
					NumberStyles.Any, CultureInfo.InvariantCulture,
					out endPos
				)
			) {
				pieceIndex++;
			}
			string charOverride = ((pieceIndex < pieces.Length) ? ("." + pieces[pieceIndex]) : "");
			MusicWrapper musicWrapper = new MusicWrapper(files[i], startPos, endPos, endPos != 0.0);
			Global.musics[baseName + charOverride] = musicWrapper;
		}
	}

	private static void loadShaders()
	{
		List<string> files = Helpers.getFiles(Global.assetPath + "assets/shaders", false, "frag");
		files = files.Concat(Helpers.getFiles(Global.assetPath + "assets/maps_custom", true, "frag")).ToList();
		for (int i = 0; i < files.Count; i++)
		{
			if (files[i].Contains("standard.vertex"))
			{
				continue;
			}
			bool num = files[i].Contains("assets/maps_custom");
			string customMapName = "";
			if (num)
			{
				List<string> list = files[i].Split('/').ToList();
				list.Pop();
				customMapName = list.Pop();
			}
			string shaderContents = File.ReadAllText(files[i]);
			string shaderName = Path.GetFileNameWithoutExtension(files[i]);
			if (num)
			{
				shaderName = customMapName + ":" + shaderName;
			}
			Global.shaderCodes[shaderName] = shaderContents;
			try
			{
				Global.shaders[shaderName] = Helpers.createShader(shaderName);
				Global.shaderWrappers[shaderName] = new ShaderWrapper(shaderName);
			}
			catch (Exception ex)
			{
				if (ex.Message.Contains("The system does not support shaders."))
				{
					Global.shadersNotSupported = true;
				}
				else
				{
					Global.shadersFailed.Add(shaderName);
				}
			}
		}
	}

	private static bool checkSystemRequirements()
	{
		List<string> errors = new List<string>();
		uint maxTextureSize = Texture.MaximumSize;
		if (maxTextureSize < 1024)
		{
			errors.Add("Your GPU max texture size (" + maxTextureSize + ") is too small. Required is 1024. The game cannot be played as most visuals require a larger GPU max texture size.\nAttempt to launch game anyway?");
			return Helpers.showMessageBoxYesNo(string.Join(Environment.NewLine, errors), "System Requirements Not Met");
		}
		if (!Options.main.graphicsPreset.HasValue)
		{
			OptionsMenu.inferPresetQuality(maxTextureSize);
		}
		if (Options.main.showSysReqPrompt)
		{
			if (Global.shadersNotSupported)
			{
				errors.Add("Your system does not support shaders. You can still play the game, but you will not see special effects or weapon palettes.");
			}
			else if (Global.shadersFailed.Count > 0)
			{
				string failedShaderStr = string.Join(",", Global.shadersFailed);
				errors.Add("Failed to compile the following shaders:\n\n" + failedShaderStr + "\n\nYou can still play the game, but you will not see these shaders' special effects.");
			}
		}
		if (errors.Count > 0)
		{
			Helpers.showMessageBox(string.Join(Environment.NewLine + Environment.NewLine, errors), "System Requirements Not Met");
		}
		return true;
	}
}
