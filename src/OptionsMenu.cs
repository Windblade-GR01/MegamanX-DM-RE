using System;
using System.Collections.Generic;
using SFML.Graphics;
using SFML.Window;

namespace MMXOnline;

public class OptionsMenu : IMainMenu
{
	public int selectedArrowPosY;

	public IMainMenu previous;

	public int startY = 40;

	public const int lineH = 9;

	public const uint fontSize = 20u;

	public const int presetYPos = 7;

	public int frames;

	public List<MenuOption> menuOptions;

	public float blinkTime;

	public bool isChangingName;

	public string playerName;

	public bool inGame;

	public int? charNum;

	public bool isGraphics;

	public bool oldFullscreen;

	public uint oldWindowScale;

	public int oldMaxFPS;

	public bool oldDisableShaders;

	public bool oldEnablePostprocessing;

	public bool oldUseOptimizedAssets;

	private int oldParticleQuality;

	public bool oldIntegerFullscreen;

	public bool oldVsync;

	public string helpText = "";

	public OptionsMenu(IMainMenu mainMenu, bool inGame, int? charNum, bool isGraphics)
	{
		OptionsMenu optionsMenu = this;
		previous = mainMenu;
		this.inGame = inGame;
		this.isGraphics = isGraphics;
		oldIntegerFullscreen = Options.main.integerFullscreen;
		oldFullscreen = Options.main.fullScreen;
		oldWindowScale = Options.main.windowScale;
		oldDisableShaders = Options.main.disableShaders;
		oldMaxFPS = Options.main.maxFPS;
		oldEnablePostprocessing = Options.main.enablePostProcessing;
		oldUseOptimizedAssets = Options.main.useOptimizedAssets;
		oldParticleQuality = Options.main.particleQuality;
		oldVsync = Options.main.vsync;
		playerName = Options.main.playerName;
		this.charNum = charNum;
		if (!isGraphics && !charNum.HasValue)
		{
			startY = 35;
		}
		if (isGraphics)
		{
			menuOptions = new List<MenuOption>
			{
				new MenuOption(30, startY, delegate
				{
					if (!inGame)
					{
						if (Global.input.isPressedMenu("menuleft"))
						{
							if (Options.main.fullScreen)
							{
								Options.main.fullScreen = false;
							}
						}
						else if (Global.input.isPressedMenu("menuright") && !Options.main.fullScreen)
						{
							Options.main.fullScreen = true;
						}
					}
				}, delegate(Point pos, int index)
				{
					string textStr52 = "FULLSCREEN: " + (Options.main.fullScreen ? "Yes" : "No");
					float x52 = pos.x;
					float y52 = pos.y;
					Color? color14 = optionsMenu.getColor();
					bool selected52 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr52, x52, y52, Alignment.Left, outline: true, 20u, color14, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected52, isWorldPos: false, 26);
				}, "Set to Yes to make the game render fullscreen."),
				new MenuOption(30, startY, delegate
				{
					if (!inGame)
					{
						if (Global.input.isPressedMenu("menuleft"))
						{
							Options.main.windowScale = (uint)Helpers.clamp((int)(Options.main.windowScale - 1), 1, 6);
						}
						else if (Global.input.isPressedMenu("menuright"))
						{
							Options.main.windowScale = (uint)Helpers.clamp((int)(Options.main.windowScale + 1), 1, 6);
						}
					}
				}, delegate(Point pos, int index)
				{
					string textStr51 = "WINDOWED RESOLUTION: " + optionsMenu.getWindowedResolution();
					float x51 = pos.x;
					float y51 = pos.y;
					Color? color13 = optionsMenu.getColor();
					bool selected51 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr51, x51, y51, Alignment.Left, outline: true, 20u, color13, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected51, isWorldPos: false, 26);
				}, "Change the windowed resolution of the game."),
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						Options.main.showFPS = false;
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						Options.main.showFPS = true;
					}
				}, delegate(Point pos, int index)
				{
					string textStr50 = "SHOW FPS: " + Helpers.boolYesNo(Options.main.showFPS);
					float x50 = pos.x;
					float y50 = pos.y;
					bool selected50 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr50, x50, y50, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected50, isWorldPos: false, 26);
				}, "Show the frames per second (FPS) in the bottom right."),
				new MenuOption(30, startY, delegate
				{
					if (!inGame)
					{
						if (Global.input.isHeldMenu("menuleft"))
						{
							Options.main.maxFPS--;
							if (Options.main.maxFPS < 30)
							{
								Options.main.maxFPS = 30;
							}
						}
						else if (Global.input.isHeldMenu("menuright"))
						{
							Options.main.maxFPS++;
							if (Options.main.maxFPS > 60)
							{
								Options.main.maxFPS = 60;
							}
						}
					}
				}, delegate(Point pos, int index)
				{
					string textStr49 = "MAX FPS: " + Options.main.maxFPS;
					float x49 = pos.x;
					float y49 = pos.y;
					Color? color12 = optionsMenu.getColor();
					bool selected49 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr49, x49, y49, Alignment.Left, outline: true, 20u, color12, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected49, isWorldPos: false, 26);
				}, "Controls the max framerate the game can run.\nLower values are more choppy but use less CPU."),
				new MenuOption(30, startY, delegate
				{
					if (!inGame)
					{
						Helpers.menuLeftRightBool(ref Options.main.vsync);
					}
				}, delegate(Point pos, int index)
				{
					string textStr48 = "ENABLE VSYNC: " + Helpers.boolYesNo(Options.main.vsync);
					float x48 = pos.x;
					float y48 = pos.y;
					Color? color11 = optionsMenu.getColor();
					bool selected48 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr48, x48, y48, Alignment.Left, outline: true, 20u, color11, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected48, isWorldPos: false, 26);
				}, "Set to Yes to enable vsync.\nMakes movement/scrolling smoother, but adds input lag."),
				new MenuOption(30, startY, delegate
				{
					if (!inGame)
					{
						Helpers.menuLeftRightBool(ref Options.main.useOptimizedAssets);
					}
				}, delegate(Point pos, int index)
				{
					string textStr47 = "USE OPTIMIZED ASSETS: " + Helpers.boolYesNo(Options.main.useOptimizedAssets);
					float x47 = pos.x;
					float y47 = pos.y;
					Color? color10 = optionsMenu.getColor();
					bool selected47 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr47, x47, y47, Alignment.Left, outline: true, 20u, color10, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected47, isWorldPos: false, 26);
				}, "Set to Yes to use optimized assets.\nThis can result in better performance."),
				new MenuOption(30, startY, delegate
				{
					if (!inGame)
					{
						Helpers.menuLeftRightBool(ref Options.main.integerFullscreen);
					}
				}, delegate(Point pos, int index)
				{
					string textStr46 = "FULLSCREEN ROUNDING: " + Helpers.boolYesNo(Options.main.integerFullscreen);
					float x46 = pos.x;
					float y46 = pos.y;
					Color? color9 = optionsMenu.getColor();
					bool selected46 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr46, x46, y46, Alignment.Left, outline: true, 20u, color9, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected46, isWorldPos: false, 26);
				}, "Set to Yes to round down fullscreen pixels to the nearest integer.\nReduces distortion on lower resolution monitors."),
				new MenuOption(30, startY, delegate
				{
					if (!inGame)
					{
						if (Global.input.isPressedMenu("menuleft"))
						{
							if (Options.main.graphicsPreset > 0)
							{
								Options.main.graphicsPreset--;
								setPresetQuality(Options.main.graphicsPreset.Value);
							}
						}
						else if (Global.input.isPressedMenu("menuright") && Options.main.graphicsPreset < 3)
						{
							Options.main.graphicsPreset++;
							setPresetQuality(Options.main.graphicsPreset.Value);
						}
					}
				}, delegate(Point pos, int index)
				{
					string textStr45 = "PRESET QUALITY: " + optionsMenu.qualityToString(Options.main.graphicsPreset.Value);
					float x45 = pos.x;
					float y45 = pos.y;
					Color? color8 = optionsMenu.getColor();
					bool selected45 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr45, x45, y45, Alignment.Left, outline: true, 20u, color8, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected45, isWorldPos: false, 26);
				}, "Choose a pre-configured set of graphics settings."),
				new MenuOption(40, startY, delegate
				{
					if (!inGame && !(Options.main.graphicsPreset < 3))
					{
						if (Global.input.isPressedMenu("menuleft"))
						{
							Options.main.disableShaders = true;
						}
						else if (Global.input.isPressedMenu("menuright"))
						{
							Options.main.disableShaders = false;
						}
					}
				}, delegate(Point pos, int index)
				{
					string textStr44 = "ENABLE SHADERS: " + Helpers.boolYesNo(!Options.main.disableShaders);
					float x44 = pos.x;
					float y44 = pos.y;
					Color? color7 = optionsMenu.getVideoSettingColor();
					bool selected44 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr44, x44, y44, Alignment.Left, outline: true, 20u, color7, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected44, isWorldPos: false, 26);
				}, "Enables special effects like weapon palettes.\nNot all PCs support this."),
				new MenuOption(40, startY, delegate
				{
					if (!inGame && !(Options.main.graphicsPreset < 3))
					{
						Helpers.menuLeftRightBool(ref Options.main.enablePostProcessing);
					}
				}, delegate(Point pos, int index)
				{
					string textStr43 = "ENABLE POST PROCESSING: " + Helpers.boolYesNo(Options.main.enablePostProcessing);
					float x43 = pos.x;
					float y43 = pos.y;
					Color? color6 = optionsMenu.getVideoSettingColor();
					bool selected43 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr43, x43, y43, Alignment.Left, outline: true, 20u, color6, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected43, isWorldPos: false, 26);
				}, "Enables special screen distortion effects.\nNot all PCs support this."),
				new MenuOption(40, startY, delegate
				{
					if (!inGame && !(Options.main.graphicsPreset < 3))
					{
						Helpers.menuLeftRightInc(ref Options.main.fontType, 0, 2);
					}
				}, delegate(Point pos, int index)
				{
					string textStr42 = "FONT TYPE: " + optionsMenu.fontTypeToString(Options.main.fontType);
					float x42 = pos.x;
					float y42 = pos.y;
					Color? color5 = optionsMenu.getVideoSettingColor();
					bool selected42 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr42, x42, y42, Alignment.Left, outline: true, 20u, color5, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected42, isWorldPos: false, 26);
				}, "Set the font type. Bitmap uses PNG, Vector uses TFF.\nHybrid will use Bitmap in menus and Vector in-game."),
				new MenuOption(40, startY, delegate
				{
					if (!inGame && !(Options.main.graphicsPreset < 3))
					{
						Helpers.menuLeftRightInc(ref Options.main.particleQuality, 0, 2);
					}
				}, delegate(Point pos, int index)
				{
					string textStr41 = "PARTICLE QUALITY: " + optionsMenu.qualityToString(Options.main.particleQuality);
					float x41 = pos.x;
					float y41 = pos.y;
					Color? color4 = optionsMenu.getVideoSettingColor();
					bool selected41 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr41, x41, y41, Alignment.Left, outline: true, 20u, color4, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected41, isWorldPos: false, 26);
				}, "Set the particle effect quality.\nLower quality results in faster performance."),
				new MenuOption(40, startY, delegate
				{
					if (!inGame && !(Options.main.graphicsPreset < 3))
					{
						Helpers.menuLeftRightBool(ref Options.main.enableMapSprites);
					}
				}, delegate(Point pos, int index)
				{
					string textStr40 = "ENABLE MAP SPRITES: " + Helpers.boolYesNo(Options.main.enableMapSprites);
					float x40 = pos.x;
					float y40 = pos.y;
					Color? color3 = optionsMenu.getVideoSettingColor();
					bool selected40 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr40, x40, y40, Alignment.Left, outline: true, 20u, color3, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected40, isWorldPos: false, 26);
				}, "Enable or disable map sprites.\nDisabling map sprites results in faster performance.")
				,
				new MenuOption(
					30, startY,
					delegate { Helpers.menuLeftRightBool(ref Options.main.smallBars); },
					delegate(Point pos, int index) {
						Helpers.drawTextStd(TCat.Option,
							"ENABLE SMALL ENERGY BARS: " + Helpers.boolYesNo(Options.main.smallBars),
							pos.x, pos.y,
							Alignment.Left, outline: true, 20u,
							null, null, Text.Styles.Regular,
							null, 1f, 2f, VAlignment.Top,
							optionsMenu.selectedArrowPosY == index,
							isWorldPos: false, 26
						);
					},
					"Makes the energy bars smaller."
				),
			};
		}
		else if (!charNum.HasValue)
		{
			if (!Global.regionPingTask.IsCompleted)
			{
				Global.regionPingTask.Wait();
			}
			menuOptions = new List<MenuOption>
			{
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.musicVolume = Helpers.clamp(Options.main.musicVolume - 0.01f, 0f, 1f);
						Global.music.updateVolume();
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.musicVolume = Helpers.clamp(Options.main.musicVolume + 0.01f, 0f, 1f);
						Global.music.updateVolume();
					}
				}, delegate(Point pos, int index)
				{
					int num3 = (int)Math.Round(Options.main.musicVolume * 100f);
					string textStr39 = "MUSIC VOLUME: " + num3;
					float x39 = pos.x;
					float y39 = pos.y;
					bool selected39 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr39, x39, y39, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected39, isWorldPos: false, 26);
				}, "Adjust the game music volume."),
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.soundVolume = Helpers.clamp(Options.main.soundVolume - 0.01f, 0f, 1f);
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.soundVolume = Helpers.clamp(Options.main.soundVolume + 0.01f, 0f, 1f);
					}
				}, delegate(Point pos, int index)
				{
					int num2 = (int)Math.Round(Options.main.soundVolume * 100f);
					string textStr38 = "SOUND VOLUME: " + num2;
					float x38 = pos.x;
					float y38 = pos.y;
					bool selected38 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr38, x38, y38, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected38, isWorldPos: false, 26);
				}, "Adjust the game sound volume."),
				new MenuOption(30, startY, delegate
				{
					if (!inGame && !optionsMenu.isChangingName && (Global.input.isPressedMenu("menuleft") || Global.input.isPressedMenu("menuright") || Global.input.isPressedMenu("menuselectprimary")))
					{
						optionsMenu.isChangingName = true;
					}
				}, delegate(Point pos, int index)
				{
					string textStr37 = "MULTIPLAYER NAME: " + optionsMenu.playerName;
					float x37 = pos.x;
					float y37 = pos.y;
					Color? color2 = optionsMenu.getColor();
					bool selected37 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr37, x37, y37, Alignment.Left, outline: true, 20u, color2, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected37, isWorldPos: false, 26);
				}, "Your name that appears to others when you play online."),
				new MenuOption(30, startY, delegate
				{
					if (!inGame)
					{
						if (Global.input.isPressedMenu("menuleft"))
						{
							Options.main.regionIndex--;
							if (Options.main.regionIndex < 0)
							{
								Options.main.regionIndex = 0;
							}
						}
						else if (Global.input.isPressedMenu("menuright"))
						{
							Options.main.regionIndex++;
							if (Options.main.regionIndex > Global.regions.Count - 1)
							{
								Options.main.regionIndex = Global.regions.Count - 1;
							}
						}
					}
				}, delegate(Point pos, int index)
				{
					string textStr36 = "MULTIPLAYER REGION: " + Options.main.getRegion().name + " (" + Options.main.getRegion().getDisplayPing() + " ping)";
					float x36 = pos.x;
					float y36 = pos.y;
					Color? color = (optionsMenu.isRegionDisabled() ? Helpers.Gray : Color.White);
					bool selected36 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr36, x36, y36, Alignment.Left, outline: true, 20u, color, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected36, isWorldPos: false, 26);
				}, "Preferred server region for hosting matches.\nChoose the one with lowest ping."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.preferredCharacter, 0, 4);
				}, delegate(Point pos, int index)
				{
					string text3 = Character.charDisplayNames[Options.main.preferredCharacter];
					string textStr35 = "PREFERRED CHARACTER: " + text3;
					float x35 = pos.x;
					float y35 = pos.y;
					bool selected35 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr35, x35, y35, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected35, isWorldPos: false, 26);
				}, "Choose a default character the game will\npre-select for you."),
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						Options.main.showInGameMenuHUD = false;
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						Options.main.showInGameMenuHUD = true;
					}
				}, delegate(Point pos, int index)
				{
					string textStr34 = "SHOW IN-GAME MENU KEYS: " + Helpers.boolYesNo(Options.main.showInGameMenuHUD);
					float x34 = pos.x;
					float y34 = pos.y;
					bool selected34 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr34, x34, y34, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected34, isWorldPos: false, 26);
				}, "Show or hide additional menu help text in\nbottom right of the in-match HUD."),
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						Options.main.showSysReqPrompt = false;
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						Options.main.showSysReqPrompt = true;
					}
				}, delegate(Point pos, int index)
				{
					string textStr33 = "SHOW STARTUP WARNINGS: " + Helpers.boolYesNo(Options.main.showSysReqPrompt);
					float x33 = pos.x;
					float y33 = pos.y;
					bool selected33 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr33, x33, y33, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected33, isWorldPos: false, 26);
				}, "On launch, check for system requirements\nand other startup warnings."),
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.disableChat = false;
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.disableChat = true;
					}
				}, delegate(Point pos, int index)
				{
					string textStr32 = "DISABLE CHAT: " + Helpers.boolYesNo(Options.main.disableChat);
					float x32 = pos.x;
					float y32 = pos.y;
					bool selected32 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr32, x32, y32, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected32, isWorldPos: false, 26);
				}, "Set to Yes to disable sending and receiving\nchat messages in online matches."),
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.disableDoubleDash = false;
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.disableDoubleDash = true;
					}
				}, delegate(Point pos, int index)
				{
					string textStr31 = "DISABLE DOUBLE TAP DASH: " + Helpers.boolYesNo(Options.main.disableDoubleDash);
					float x31 = pos.x;
					float y31 = pos.y;
					bool selected31 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr31, x31, y31, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected31, isWorldPos: false, 26);
				}, "Disables ability to dash by quickly\ntapping LEFT or RIGHT twice."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.showMashProgress);
				}, delegate(Point pos, int index)
				{
					string textStr30 = "SHOW MASH PROGRESS: " + Helpers.boolYesNo(Options.main.showMashProgress);
					float x30 = pos.x;
					float y30 = pos.y;
					bool selected30 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr30, x30, y30, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected30, isWorldPos: false, 26);
				}, "When hit by moves that can be mashed out of, like grabs,\nshows the mash progress above your head."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.killOnLoadoutChange);
				}, delegate(Point pos, int index)
				{
					string textStr29 = "KILL ON LOADOUT CHANGE: " + Helpers.boolYesNo(Options.main.killOnLoadoutChange);
					float x29 = pos.x;
					float y29 = pos.y;
					bool selected29 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr29, x29, y29, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected29, isWorldPos: false, 26);
				}, "If Yes, will instantly die on loadout change mid-match.\nIf No, on next death loadout changes will apply."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.killOnCharChange);
				}, delegate(Point pos, int index)
				{
					string textStr28 = "KILL ON CHARACTER CHANGE: " + Helpers.boolYesNo(Options.main.killOnCharChange);
					float x28 = pos.x;
					float y28 = pos.y;
					bool selected28 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr28, x28, y28, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected28, isWorldPos: false, 26);
				}, "If Yes, will instantly die on character change mid-match.\nIf No, on next death character change will apply."),
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.networkTimeoutSeconds = Helpers.clamp(Options.main.networkTimeoutSeconds - 0.1f, 1f, 5f);
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.networkTimeoutSeconds = Helpers.clamp(Options.main.networkTimeoutSeconds + 0.1f, 1f, 5f);
					}
				}, delegate(Point pos, int index)
				{
					string textStr27 = "MATCHMAKING TIMEOUT: " + Options.main.networkTimeoutSeconds.ToString("0.0") + " seconds";
					float x27 = pos.x;
					float y27 = pos.y;
					bool selected27 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr27, x27, y27, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected27, isWorldPos: false, 26);
				}, "How long match search will take before erroring out.\nIf always erroring out in match search, try increasing this."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.enableDeveloperConsole);
				}, delegate(Point pos, int index)
				{
					string textStr26 = "ENABLE DEV CONSOLE: " + Helpers.boolYesNo(Options.main.enableDeveloperConsole);
					float x26 = pos.x;
					float y26 = pos.y;
					bool selected26 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr26, x26, y26, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected26, isWorldPos: false, 26);
				}, "If enabled, press BACKQUOTE to open the dev-console in-match.\nSee the game website for a list of commands.")
			};
		}
		else if (charNum == 0) // X Settings
		{
			menuOptions = new List<MenuOption>
			{
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.gridModeX, 0, 2);
				}, delegate(Point pos, int index)
				{
					string textStr25 = "WEAPON SWITCH GRID MODE: " + optionsMenu.gridModeToStr(Options.main.gridModeX);
					float x25 = pos.x;
					float y25 = pos.y;
					bool selected25 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr25, x25, y25, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected25, isWorldPos: false, 26);
				}, "Enable Grid Mode for weapon switch in certain or all modes.\nIn Grid Mode, hold WEAPON L/R and use ARROW KEYS to switch weapon."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.hyperChargeSlot, 0, 3);
				}, delegate(Point pos, int index)
				{
					string textStr24 = "HYPER CHARGE SLOT: ";
					if (Options.main.hyperChargeSlot == 3) {
						textStr24 += "Buster";
					} else {
						textStr24 += (Options.main.hyperChargeSlot + 1);
					}
					float x24 = pos.x;
					float y24 = pos.y;
					bool selected24 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr24, x24, y24, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected24, isWorldPos: false, 26);
				}, "Weapon slot number which Hyper Charge uses."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.gigaCrushSpecial);
				}, delegate(Point pos, int index)
				{
					string textStr23 = "G.CRUSH DOWN SPECIAL: " + Helpers.boolYesNo(Options.main.gigaCrushSpecial);
					float x23 = pos.x;
					float y23 = pos.y;
					bool selected23 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr23, x23, y23, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected23, isWorldPos: false, 26);
				}, "If Yes, you can perform Giga Crush by pressing DOWN + SPECIAL,\nbut you lose the ability to switch to Giga Crush manually."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.novaStrikeSpecial);
				}, delegate(Point pos, int index)
				{
					string textStr22 = "N.STRIKE SIDE SPECIAL: " + Helpers.boolYesNo(Options.main.novaStrikeSpecial);
					float x22 = pos.x;
					float y22 = pos.y;
					bool selected22 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr22, x22, y22, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected22, isWorldPos: false, 26);
				}, "If Yes, you can perform Nova Strike by pressing ARROW KEY + SPECIAL,\nbut you lose the ability to switch to Nova Strike manually."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.megaCrushSpecial);
				}, delegate(Point pos, int index)
				{
					string textStr21 = "M.CRUSH DOWN SPECIAL: " + Helpers.boolYesNo(Options.main.megaCrushSpecial);
					float x21 = pos.x;
					float y21 = pos.y;
					bool selected21 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr21, x21, y21, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected21, isWorldPos: false, 26);
				}, "If Yes, you can perform Mega Crush by pressing DOWN + SPECIAL,\nbut you lose the ability to switch to Mega Crush manually.")
			};
		}
		else if (charNum == 1) // Zero Settings
		{
			menuOptions = new List<MenuOption>
			{
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.swapAirAttacks);
				}, delegate(Point pos, int index)
				{
					string textStr21 = "SWAP AIR ATTACKS: " + Helpers.boolYesNo(Options.main.swapAirAttacks);
					float x21 = pos.x;
					float y21 = pos.y;
					bool selected21 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr21, x21, y21, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected21, isWorldPos: false, 26);
				}, "You can swap the inputs for air slash attack (default ATTACK),\nand Kuuenbu (air spin attack, default SPECIAL)."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.showGigaAttackCooldown);
				}, delegate(Point pos, int index)
				{
					string textStr20 = "SHOW GIGA COOLDOWN: " + Helpers.boolYesNo(Options.main.showGigaAttackCooldown);
					float x20 = pos.x;
					float y20 = pos.y;
					bool selected20 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr20, x20, y20, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected20, isWorldPos: false, 26);
				}, "If Yes, shows a cooldown circle of giga moves like Rakuhouha.")
			};
		}
		else if (charNum == 2) // Vile Settings
		{
			menuOptions = new List<MenuOption>
			{
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.swapGoliathInputs);
				}, delegate(Point pos, int index)
				{
					string textStr19 = "SWAP GOLIATH SHOOT: " + Helpers.boolYesNo(Options.main.swapGoliathInputs);
					float x19 = pos.x;
					float y19 = pos.y;
					bool selected19 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr19, x19, y19, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected19, isWorldPos: false, 26);
				}, "You can swap the inputs for Goliath buster (default WEAPON L/R),\nand missiles (default SPECIAL)."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.blockMechSlotScroll);
				}, delegate(Point pos, int index)
				{
					string textStr18 = "BLOCK MECH SCROLL: " + Helpers.boolYesNo(Options.main.blockMechSlotScroll);
					float x18 = pos.x;
					float y18 = pos.y;
					bool selected18 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr18, x18, y18, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected18, isWorldPos: false, 26);
				}, "Prevents ability to scroll to the Ride Armor slot.\nYou will only be able to switch to it by pressing 3."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.weaponOrderingVile, 0, 1);
				}, delegate(Point pos, int index)
				{
					string text2 = "F.Runner,Vulcan,R.Armors";
					if (Options.main.weaponOrderingVile == 1)
					{
						text2 = "Vulcan,F.Runner,R.Armors";
					}
					string textStr17 = "WEAPON ORDER: " + text2;
					float x17 = pos.x;
					float y17 = pos.y;
					bool selected17 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr17, x17, y17, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected17, isWorldPos: false, 26);
				}, "Choose the order in which Vile's weapons are arranged."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.mk5PuppeteerHoldOrToggle);
				}, delegate(Point pos, int index)
				{
					string textStr16 = "VILE V RIDE CONTROL: " + (Options.main.mk5PuppeteerHoldOrToggle ? "Hold" : "Toggle");
					float x16 = pos.x;
					float y16 = pos.y;
					bool selected16 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr16, x16, y16, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected16, isWorldPos: false, 26);
				}, "If set to Hold, Vile V will control the Mech as long as\nWEAPON L/R is held."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.lockInAirCannon);
				}, delegate(Point pos, int index)
				{
					string textStr15 = "LOCK IN AIR CANNON: " + (Options.main.lockInAirCannon ? "Yes" : "No");
					float x15 = pos.x;
					float y15 = pos.y;
					bool selected15 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr15, x15, y15, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected15, isWorldPos: false, 26);
				}, "If No, Front Runner and Fat Boy cannons will not\nroot Vile in the air when shot."),

				//-------------------
				new MenuOption(
					30, startY,
					delegate {
						Helpers.menuLeftRightBool(ref Options.main.mkvRideEnter);
					},
					delegate(Point pos, int index) {
						string textStr =
							"ALLOW MKV ENTER ACTIVE RIDES: " +
							(Options.main.mkvRideEnter ? "Yes" : "No");
						Helpers.drawTextStd(
							TCat.Option, textStr, pos.x, pos.y,
							Alignment.Left, outline: true, 20u,
							null, null, Text.Styles.Regular, null,
							1f, 2f, VAlignment.Top,
							optionsMenu.selectedArrowPosY == index,
							isWorldPos: false, 26
						);
					},
					"If disabled vile will only be able to enter deactivated rides."
				)
			};
		}
		else if (charNum == 3) // Axl Settings
		{
			menuOptions = new List<MenuOption>
			{
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isPressedMenu("menuleft")) {
						Options.main.axlAimMode--;
					}
					else if (Global.input.isPressedMenu("menuright")) {
						Options.main.axlAimMode++;
					}
					if (Options.main.axlAimMode > 2) {
						Options.main.axlAimMode = 0;
					}
					else if (Options.main.axlAimMode < 0) {
						Options.main.axlAimMode = 2;
					}
				}, delegate(Point pos, int index)
				{
					string text = "Directional";
					if (Options.main.axlAimMode == 1)
					{
						text = "Angular";
					}
					else if (Options.main.axlAimMode == 2)
					{
						text = "Cursor";
					}
					string textStr14 = "AIM MODE: " + text;
					float x14 = pos.x;
					float y14 = pos.y;
					bool selected14 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr14, x14, y14, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected14, isWorldPos: false, 26);
				}, "Change Axl's aim controls to either use\nARROW KEYS (Directional) or mouse aim (Cursor)."),
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.aimSensitivity = Helpers.clamp(Options.main.aimSensitivity - 0.01f, 0f, 1f);
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.aimSensitivity = Helpers.clamp(Options.main.aimSensitivity + 0.01f, 0f, 1f);
					}
				}, delegate(Point pos, int index)
				{
					int num = (int)Math.Round(Options.main.aimSensitivity * 100f);
					string textStr13 = "AIM SENSITIVITY: " + num;
					float x13 = pos.x;
					float y13 = pos.y;
					bool selected13 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr13, x13, y13, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected13, isWorldPos: false, 26);
				}, "Change aim sensitivity (for Cursor aim mode only.)"),
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.lockOnSound = false;
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.lockOnSound = true;
					}
				}, delegate(Point pos, int index)
				{
					string textStr12 = "AUTO AIM: " + Helpers.boolYesNo(Options.main.lockOnSound);
					float x12 = pos.x;
					float y12 = pos.y;
					bool selected12 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr12, x12, y12, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected12, isWorldPos: false, 26);
				}, "Enable/disable auto-aim (for Directional aim mode only.)"),
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.aimAnalog = false;
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.aimAnalog = true;
					}
				}, delegate(Point pos, int index)
				{
					string textStr11 = "ANALOG STICK AIM: " + Helpers.boolYesNo(Options.main.aimAnalog);
					float x11 = pos.x;
					float y11 = pos.y;
					bool selected11 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr11, x11, y11, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected11, isWorldPos: false, 26);
				}, "If Yes, enables 360 degree aim if binding Axl aim controls\nto a controller analog stick."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.aimKeyFunction, 0, 2);
				}, delegate(Point pos, int index)
				{
					string textStr10 = "AIM KEY FUNCTION: " + optionsMenu.aimKeyFunctionToStr(Options.main.aimKeyFunction);
					float x10 = pos.x;
					float y10 = pos.y;
					bool selected10 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr10, x10, y10, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected10, isWorldPos: false, 26);
				}, "Change the behavior of Axl's \"aim key\" (default SHIFT)."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.aimKeyToggle);
				}, delegate(Point pos, int index)
				{
					string textStr9 = "AIM KEY BEHAVIOR: " + (Options.main.aimKeyToggle ? "Toggle" : "Hold");
					float x9 = pos.x;
					float y9 = pos.y;
					bool selected9 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr9, x9, y9, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected9, isWorldPos: false, 26);
				}, "Change whether Axl's \"aim key\" is toggle or hold based."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.moveInDiagAim);
				}, delegate(Point pos, int index)
				{
					string textStr8 = "MOVE IN DIAGONAL AIM: " + Helpers.boolYesNo(Options.main.moveInDiagAim);
					float x8 = pos.x;
					float y8 = pos.y;
					bool selected8 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr8, x8, y8, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected8, isWorldPos: false, 26);
				}, "If Yes, Axl can move when aiming diagonally, otherwise he is\nlocked in place."),
				new MenuOption(30, startY, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.axlSeparateAimDownAndCrouch = false;
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.axlSeparateAimDownAndCrouch = true;
					}
				}, delegate(Point pos, int index)
				{
					string textStr7 = "SEPARATE AIM DOWN & CROUCH: " + Helpers.boolYesNo(Options.main.axlSeparateAimDownAndCrouch);
					float x7 = pos.x;
					float y7 = pos.y;
					bool selected7 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr7, x7, y7, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected7, isWorldPos: false, 26);
				}, "If Yes, aim down and crouch bindings will not conflict,\nbut you will need to bind the Axl Crouch control to something else."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.gridModeAxl, 0, 2);
				}, delegate(Point pos, int index)
				{
					string textStr6 = "WEAPON SWITCH GRID MODE: " + optionsMenu.gridModeToStr(Options.main.gridModeAxl);
					float x6 = pos.x;
					float y6 = pos.y;
					bool selected6 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr6, x6, y6, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected6, isWorldPos: false, 26);
				}, "Enables Grid Mode for Axl, which works the same way as X's."),
				new MenuOption(30, startY, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.showRollCooldown);
				}, delegate(Point pos, int index)
				{
					string textStr5 = "SHOW ROLL COOLDOWN: " + Helpers.boolYesNo(Options.main.showRollCooldown);
					float x5 = pos.x;
					float y5 = pos.y;
					bool selected5 = optionsMenu.selectedArrowPosY == index;
					Helpers.drawTextStd(TCat.Option, textStr5, x5, y5, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected5, isWorldPos: false, 26);
				},
				"If enabled, shows a cooldown circle above Axl's head\nafter Dodge Roll is used, indicating time until next available roll."
				),
				// ----------------------------------------
				// ----------------------------------------
				new MenuOption(
					30, startY,
					delegate {
						Helpers.menuLeftRightBool(ref Options.main.showAimLaser);
					},
					delegate(Point pos, int index) {
						Helpers.drawTextStd(
							TCat.Option, "SHOW CURSOR AIM LINE: " + Helpers.boolYesNo(Options.main.showAimLaser),
							pos.x, pos.y, Alignment.Left,
							outline: true, 20u, null, null,
							Text.Styles.Regular, null, 1f, 2f,
							VAlignment.Top, optionsMenu.selectedArrowPosY == index,
							isWorldPos: false, 26
						);
					},
					"Shows a line that displays the angle that Axl gun is aiming."
				),
				// ----------------------------------------
				new MenuOption(
					30, startY,
					delegate {
						Helpers.menuLeftRightInc(ref Options.main.angularSensitivity, 4, 20);
					},
					delegate(Point pos, int index) {
						string textStr5 = "ANGULAR SENSITIVITY: " + Options.main.angularSensitivity;
						bool selected5 = optionsMenu.selectedArrowPosY == index;
						Helpers.drawTextStd(TCat.Option, textStr5, pos.x, pos.y, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected5, isWorldPos: false, 26);
					},
					"Ajust the frame delay of angular change if the button is held.\nLower is faster."
				),
				// ----------------------------------------
				new MenuOption(30, startY, delegate
                {
                    Helpers.menuLeftRightBool(ref Options.main.blockAssassinationSlot);
                }, delegate(Point pos, int index)
                {
                    string textStr4 = "BLOCK ASSASSINATION SLOT: " + Helpers.boolYesNo(Options.main.blockAssassinationSlot);
                    float x4 = pos.x;
                    float y4 = pos.y;
                    bool selected4 = optionsMenu.selectedArrowPosY == index;
                    Helpers.drawTextStd(TCat.Option, textStr4, x4, y4, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected4, isWorldPos: false, 26);
                },
                "If enabled, it will block the assassination slot in DNA Core\nto avoid accidental shoots.(recommended for Cursor players)"
                ),
				// ----------------------------------------
				new MenuOption(30, startY, delegate
                {
                    Helpers.menuLeftRightBool(ref Options.main.blockUndesigueSlot);
                }, delegate(Point pos, int index)
                {
                    string textStr3 = "BLOCK UNDISGUISE SLOT: " + Helpers.boolYesNo(Options.main.blockUndesigueSlot);
                    float x3 = pos.x;
                    float y3 = pos.y;
                    bool selected3 = optionsMenu.selectedArrowPosY == index;
                    Helpers.drawTextStd(TCat.Option, textStr3, x3, y3, Alignment.Left, outline: true, 20u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected3, isWorldPos: false, 26);
                },
                "If enabled, it will block the undisguise slot\nto avoid accidental undesigue."
                )
			};
		}
		else if (charNum == 4) // Sigma Settings
		{
			menuOptions = new List<MenuOption>
			{
				new MenuOption(
					30, startY,
					delegate { Helpers.menuLeftRightInc(ref Options.main.sigmaWeaponSlot, 0, 2); },
					delegate(Point pos, int index) {
						Helpers.drawTextStd(
							TCat.Option,
							"SIGMA SLOT: " + (Options.main.sigmaWeaponSlot + 1),
							pos.x, pos.y,
							Alignment.Left, outline: true, 20u,
							null, null, Text.Styles.Regular,
							null, 1f, 2f, VAlignment.Top,
							optionsMenu.selectedArrowPosY == index,
							isWorldPos: false, 32
						);
					},
					"Changes the position of the Sigma slot in Sigma's hotbar."
				),
				// ------------------------------------------------------------
				// ------------------------------------------------------------
				new MenuOption(
					30, startY,
					delegate { Helpers.menuLeftRightInc(ref Options.main.puppeteerHold, 0, 2); },
					delegate(Point pos, int index) {
						string textOptionStr = "Toggle";
						if (Options.main.puppeteerHold == 1) {
							textOptionStr = "Hold";
						} else if (Options.main.puppeteerHold == 2) {
							textOptionStr = "Switch";
						}
						Helpers.drawTextStd(
							TCat.Option,
							"PUPPETEER CONTROL: " + textOptionStr,
							pos.x, pos.y,
							Alignment.Left, outline: true, 20u,
							null, null, Text.Styles.Regular,
							null, 1f, 2f, VAlignment.Top,
							optionsMenu.selectedArrowPosY == index,
							isWorldPos: false, 32
						);
					},
					"If set to Hold, Puppeteer Sigma will control a Maverick as long as\nWEAPON L/R is held."
				),
				// ------------------------------------------------------------
				// ------------------------------------------------------------
				new MenuOption(
					30, startY,
					delegate { Helpers.menuLeftRightBool(ref Options.main.puppeteerCancel); },
					delegate(Point pos, int index) {
						Helpers.drawTextStd(
							TCat.Option,
							"PUPPETEER CANCEL: " + (Options.main.puppeteerCancel ? "Yes" : "No"),
							pos.x, pos.y,
							Alignment.Left, outline: true, 20u,
							null, null, Text.Styles.Regular,
							null, 1f, 2f, VAlignment.Top,
							optionsMenu.selectedArrowPosY == index,
							isWorldPos: false, 32
						);
					},
					"If set to Yes, Mavericks will revert to their idle state\nwhen switched to in Puppeteer mode."
				),
				// ------------------------------------------------------------
				// ------------------------------------------------------------
				new MenuOption(
					30, startY,
					delegate { Helpers.menuLeftRightBool(ref Options.main.maverickStartFollow); },
					delegate(Point pos, int index) {
						Helpers.drawTextStd(
							TCat.Option,
							"PUPPETEER MAVERICK START MODE: "
							+ (Options.main.maverickStartFollow ? "Follow" : "Hold Position"),
							pos.x, pos.y,
							Alignment.Left, outline: true, 20u,
							null, null, Text.Styles.Regular,
							null, 1f, 2f, VAlignment.Top,
							optionsMenu.selectedArrowPosY == index,
							isWorldPos: false, 32
						);
					},
					"Change whether Puppeteer Mavericks will follow Sigma,\nor hold position, after summoned."
				),
				// ------------------------------------------------------------
				// ------------------------------------------------------------
				new MenuOption(
					30, startY,
					delegate { Helpers.menuLeftRightBool(ref Options.main.smallBarsEx); },
					delegate(Point pos, int index) {
						Helpers.drawTextStd(TCat.Option,
							"PUPPETEER SMALL ENERGY BARS: " + Helpers.boolYesNo(Options.main.smallBarsEx),
							pos.x, pos.y,
							Alignment.Left, outline: true, 20u,
							null, null, Text.Styles.Regular,
							null, 1f, 2f, VAlignment.Top,
							optionsMenu.selectedArrowPosY == index,
							isWorldPos: false, 32
						);
					},
					"Makes the energy bars smaller for Puppeteer.\nRequires the \"small bars\" option to work."
				),
				// ------------------------------------------------------------
				// ------------------------------------------------------------
				new MenuOption(
					30, startY,
					delegate { Helpers.menuLeftRightBool(ref Options.main.maverickStartFollowSummon); },
					delegate(Point pos, int index) {
						Helpers.drawTextStd(
							TCat.Option,
							"SUMMONER MAVERICK START MODE: "
							+ (Options.main.maverickStartFollowSummon ? "Follow" : "Hold Position"),
							pos.x, pos.y,
							Alignment.Left, outline: true, 22u,
							null, null, Text.Styles.Regular,
							null, 1f, 2f, VAlignment.Top,
							optionsMenu.selectedArrowPosY == index,
							isWorldPos: false, 32
						);
					},
					"Change whether summoner Mavericks will follow Sigma,\nor hold position, after summoned."
				),
				// ------------------------------------------------------------
				// ------------------------------------------------------------
				new MenuOption(
					30, startY,
					delegate { Helpers.menuLeftRightInc(ref Options.main.summonerContolMode, 0, 1); },
					delegate(Point pos, int index) {
						string textOptionStr = "Toggle";
						if (Options.main.summonerContolMode == 1) {
							textOptionStr = "Switch";
						}
						Helpers.drawTextStd(
							TCat.Option,
							"SUMMONER CONTROL: " + textOptionStr,
							pos.x, pos.y,
							Alignment.Left, outline: true, 20u,
							null, null, Text.Styles.Regular,
							null, 1f, 2f, VAlignment.Top,
							optionsMenu.selectedArrowPosY == index,
							isWorldPos: false, 32
						);
					},
					"Changes summoner contol mode."
				),
			};
		}
		for (int i = 0; i < menuOptions.Count; i++)
		{
			menuOptions[i].pos.y = startY + 9 * i;
		}
	}

	private string fontTypeToString(int fontType)
	{
		return fontType switch
		{
			0 => "Bitmap", 
			1 => "Hybrid", 
			_ => "Vector", 
		};
	}

	public static void setPresetQuality(int graphicsPreset)
	{
		if (graphicsPreset < 3)
		{
			Options.main.graphicsPreset = graphicsPreset;
			Options.main.fontType = 0;
			Options.main.particleQuality = graphicsPreset;
			Options.main.enablePostProcessing = graphicsPreset > 0;
			Options.main.disableShaders = graphicsPreset == 0;
			Options.main.useOptimizedAssets = graphicsPreset <= 1;
			Options.main.enableMapSprites = graphicsPreset > 0;
			Options.main.saveToFile();
		}
	}

	public static void inferPresetQuality(uint textureSize)
	{
		if (textureSize <= 1024)
		{
			setPresetQuality(0);
		}
		else if (textureSize <= 2048)
		{
			setPresetQuality(1);
		}
		else
		{
			setPresetQuality(2);
		}
	}

	private string qualityToString(int quality)
	{
		return quality switch
		{
			0 => "Low", 
			1 => "Medium", 
			2 => "High", 
			_ => "Custom", 
		};
	}

	private string aimKeyFunctionToStr(int aimKeyFunction)
	{
		return aimKeyFunction switch
		{
			0 => "Aim backwards/backpedal", 
			1 => "Lock position", 
			_ => "Lock aim", 
		};
	}

	private string gridModeToStr(int gridMode)
	{
		return gridMode switch
		{
			0 => "No", 
			1 => "1v1 Only", 
			2 => "Always", 
			_ => "Error", 
		};
	}

	public bool isRegionDisabled()
	{
		if (inGame)
		{
			return true;
		}
		if (Global.regions != null)
		{
			return Global.regions.Count < 2;
		}
		return true;
	}

	public Color getColor()
	{
		if (!inGame)
		{
			return Color.White;
		}
		return Helpers.Gray;
	}

	public Color getVideoSettingColor()
	{
		if (Options.main.graphicsPreset < 3)
		{
			return Helpers.Gray;
		}
		if (!inGame)
		{
			return Color.White;
		}
		return Helpers.Gray;
	}

	public void update()
	{
		if (!isGraphics && !charNum.HasValue)
		{
			frames++;
			if (frames > 240)
			{
				frames = 0;
				Global.updateRegionPings();
			}
		}
		if (isChangingName)
		{
			blinkTime += Global.spf;
			if (blinkTime >= 1f)
			{
				blinkTime = 0f;
			}
			playerName = Helpers.getTypedString(playerName, 10);
			if (Global.input.isPressed(Keyboard.Key.Enter) && !string.IsNullOrWhiteSpace(playerName.Trim()))
			{
				isChangingName = false;
				Options.main.playerName = Helpers.censor(playerName).Trim();
				Options.main.saveToFile();
			}
			return;
		}
		if (Global.input.isPressedMenu("menuup"))
		{
			selectedArrowPosY--;
			if (selectedArrowPosY < 0)
			{
				selectedArrowPosY = menuOptions.Count - 1;
				if (isGraphics && Options.main.graphicsPreset < 3 && selectedArrowPosY > 7 && selectedArrowPosY < 13)
				{
					selectedArrowPosY = 7;
				}
			}
			Global.playSound("menu");
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selectedArrowPosY++;
			if (selectedArrowPosY > menuOptions.Count - 1)
			{
				selectedArrowPosY = 0;
			}
			if (isGraphics && Options.main.graphicsPreset < 3 && selectedArrowPosY > 7 && selectedArrowPosY < 13)
			{
				selectedArrowPosY = 13;
			}
			Global.playSound("menu");
		}
		menuOptions[selectedArrowPosY].update();
		helpText = menuOptions[selectedArrowPosY].configureMessage;
		if (!Global.input.isPressedMenu("menuback"))
		{
			return;
		}
		if ((Options.main.xLoadout.weapon1 == Options.main.xLoadout.weapon2 && Options.main.xLoadout.weapon1 >= 0) || (Options.main.xLoadout.weapon1 == Options.main.xLoadout.weapon3 && Options.main.xLoadout.weapon2 >= 0) || (Options.main.xLoadout.weapon2 == Options.main.xLoadout.weapon3 && Options.main.xLoadout.weapon3 >= 0))
		{
			Menu.change(new ErrorMenu(new string[1] { "Error: same weapon selected twice" }, this));
			return;
		}
		if (Options.main.axlLoadout.weapon2 == Options.main.axlLoadout.weapon3)
		{
			Menu.change(new ErrorMenu(new string[1] { "Error: same weapon selected twice" }, this));
			return;
		}
		Options.main.saveToFile();
		if (oldFullscreen != Options.main.fullScreen || oldWindowScale != Options.main.windowScale || oldMaxFPS != Options.main.maxFPS || oldDisableShaders != Options.main.disableShaders || oldEnablePostprocessing != Options.main.enablePostProcessing || oldUseOptimizedAssets != Options.main.useOptimizedAssets || oldParticleQuality != Options.main.particleQuality || oldIntegerFullscreen != Options.main.integerFullscreen || oldVsync != Options.main.vsync)
		{
			Menu.change(new ErrorMenu(new string[2] { "Note: options were changed that", "require restart to apply." }, previous));
		}
		else
		{
			Menu.change(previous);
		}
	}

	public string getWindowedResolution()
	{
		if (Options.main.windowScale == 1)
		{
			return "298x224";
		}
		if (Options.main.windowScale == 2)
		{
			return "596x448";
		}
		if (Options.main.windowScale == 3)
		{
			return "894x672";
		}
		if (Options.main.windowScale == 4)
		{
			return "1192x896";
		}
		if (Options.main.windowScale == 5)
		{
			return "1490x1120";
		}
		if (Options.main.windowScale == 6)
		{
			return "1788x1344";
		}
		throw new Exception("Invalid window scale.");
	}

	public void render()
	{
		float cursorPos = 20f;
		if (isGraphics && selectedArrowPosY > 7 && selectedArrowPosY < 13)
		{
			cursorPos = 32f;
		}
		if (!inGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
			DrawWrappers.DrawTextureHUD(Global.textures["cursor"], cursorPos, startY + selectedArrowPosY * 9 - 2);
		}
		else
		{
			DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
			//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
			Global.sprites["cursor"].drawToHUD(0, cursorPos, startY + selectedArrowPosY * 9 + 3);
		}
		string subtitle = "GENERAL SETTINGS";
		if (isGraphics)
		{
			subtitle = "GRAPHICS SETTINGS";
		}
		else if (charNum == 0)
		{
			subtitle = "X SETTINGS";
		}
		else if (charNum == 1)
		{
			subtitle = "ZERO SETTINGS";
		}
		else if (charNum == 2)
		{
			subtitle = "VILE SETTINGS";
		}
		else if (charNum == 3)
		{
			subtitle = "AXL SETTINGS";
		}
		else if (charNum == 4)
		{
			subtitle = "SIGMA SETTINGS";
		}
		Helpers.drawTextStd(TCat.Title, subtitle, Global.halfScreenW, 15f, Alignment.Center, outline: true, 32u);
		Helpers.drawTextStd(TCat.BotHelp, "Left/Right: Change", Global.halfScreenW, 200f, Alignment.Center, outline: true, 24u);
		Helpers.drawTextStd(TCat.BotHelp, "[Z]: Save and Back", Global.halfScreenW, 210f, Alignment.Center, outline: true, 24u);
		for (int i = 0; i < menuOptions.Count; i++)
		{
			menuOptions[i].render(menuOptions[i].pos, i);
		}
		float rectY = 180f;
		if (!string.IsNullOrEmpty(helpText))
		{
			DrawWrappers.DrawRect(10f, rectY - 15f, 288f, rectY + 15f, filled: true, new Color(0, 0, 0, 224), 0.5f, 1000000L, isWorldPos: false, Color.White);
			float yOff = 0f;
			if (Options.main.fontType == 2)
			{
				yOff = -5f;
			}
			Helpers.drawTextStd(helpText, Global.halfScreenW, rectY + yOff, Alignment.Center, outline: true, 16u, null, null, Text.Styles.Italic, null, 1f, 24f, VAlignment.Center);
		}
		if (isChangingName)
		{
			float top = 89.6f;
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0, 224), 0f, 1000000L, isWorldPos: false);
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
	}
}
