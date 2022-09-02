using System;
using System.Collections.Generic;
using SFML.Graphics;
using SFML.Window;

namespace MMXOnline;

public class OptionsMenu : IMainMenu
{
	public int selectedArrowPosY;

	public IMainMenu previous;

	public const int startY = 40;

	public const int lineH = 9;

	public const uint fontSize = 20u;

	public const int presetYPos = 5;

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

	private int oldTextQuality;

	public OptionsMenu(IMainMenu mainMenu, bool inGame, int? charNum, bool isGraphics)
	{
		OptionsMenu optionsMenu = this;
		previous = mainMenu;
		this.inGame = inGame;
		this.isGraphics = isGraphics;
		oldFullscreen = Options.main.fullScreen;
		oldWindowScale = Options.main.windowScale;
		oldDisableShaders = Options.main.disableShaders;
		oldMaxFPS = Options.main.maxFPS;
		oldEnablePostprocessing = Options.main.enablePostProcessing;
		oldUseOptimizedAssets = Options.main.useOptimizedAssets;
		oldParticleQuality = Options.main.particleQuality;
		oldTextQuality = Options.main.textQuality;
		playerName = Options.main.playerName;
		this.charNum = charNum;
		if (isGraphics)
		{
			menuOptions = new List<MenuOption>
			{
				new MenuOption(30, 40, delegate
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
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Fullscreen? " + (Options.main.fullScreen ? "Yes" : "No"), pos.x, pos.y, Alignment.Left, outline: true, 20u, optionsMenu.getColor());
				}),
				new MenuOption(30, 40, delegate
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
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Windowed resolution: " + optionsMenu.getWindowedResolution(), pos.x, pos.y, Alignment.Left, outline: true, 20u, optionsMenu.getColor());
				}),
				new MenuOption(30, 40, delegate
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						Options.main.showFPS = false;
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						Options.main.showFPS = true;
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Show FPS: " + Helpers.boolYesNo(Options.main.showFPS), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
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
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Max FPS: " + Options.main.maxFPS, pos.x, pos.y, Alignment.Left, outline: true, 20u, optionsMenu.getColor());
				}),
				new MenuOption(30, 40, delegate
				{
					if (!inGame)
					{
						Helpers.menuLeftRightBool(ref Options.main.useOptimizedAssets);
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Use optimized assets: " + Helpers.boolYesNo(Options.main.useOptimizedAssets), pos.x, pos.y, Alignment.Left, outline: true, 20u, optionsMenu.getColor());
				}),
				new MenuOption(30, 40, delegate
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
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Preset Quality: " + optionsMenu.qualityToString(Options.main.graphicsPreset.Value), pos.x, pos.y, Alignment.Left, outline: true, 20u, optionsMenu.getColor());
				}),
				new MenuOption(40, 40, delegate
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
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Enable shaders: " + Helpers.boolYesNo(!Options.main.disableShaders), pos.x, pos.y, Alignment.Left, outline: true, 20u, optionsMenu.getVideoSettingColor());
				}),
				new MenuOption(40, 40, delegate
				{
					if (!inGame && !(Options.main.graphicsPreset < 3))
					{
						Helpers.menuLeftRightBool(ref Options.main.enablePostProcessing);
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Enable post processing: " + Helpers.boolYesNo(Options.main.enablePostProcessing), pos.x, pos.y, Alignment.Left, outline: true, 20u, optionsMenu.getVideoSettingColor());
				}),
				new MenuOption(40, 40, delegate
				{
					if (!inGame && !(Options.main.graphicsPreset < 3))
					{
						Helpers.menuLeftRightInc(ref Options.main.textQuality, 0, 2);
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Text quality: " + optionsMenu.qualityToString(Options.main.textQuality), pos.x, pos.y, Alignment.Left, outline: true, 20u, optionsMenu.getVideoSettingColor());
				}),
				new MenuOption(40, 40, delegate
				{
					if (!inGame && !(Options.main.graphicsPreset < 3))
					{
						Helpers.menuLeftRightInc(ref Options.main.particleQuality, 0, 2);
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Particle quality: " + optionsMenu.qualityToString(Options.main.particleQuality), pos.x, pos.y, Alignment.Left, outline: true, 20u, optionsMenu.getVideoSettingColor());
				})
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
				new MenuOption(30, 40, delegate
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
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Music volume: " + (int)Math.Round(Options.main.musicVolume * 100f), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.soundVolume = Helpers.clamp(Options.main.soundVolume - 0.01f, 0f, 1f);
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.soundVolume = Helpers.clamp(Options.main.soundVolume + 0.01f, 0f, 1f);
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Sound volume: " + (int)Math.Round(Options.main.soundVolume * 100f), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					if (!inGame && !optionsMenu.isChangingName && (Global.input.isPressedMenu("menuleft") || Global.input.isPressedMenu("menuright") || Global.input.isPressedMenu("menuselectprimary")))
					{
						optionsMenu.isChangingName = true;
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Multiplayer name: " + optionsMenu.playerName, pos.x, pos.y, Alignment.Left, outline: true, 20u, optionsMenu.getColor());
				}),
				new MenuOption(30, 40, delegate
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
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Multiplayer region: " + Options.main.getRegion().name + " (" + Options.main.getRegion().getDisplayPing() + " ping)", pos.x, pos.y, Alignment.Left, outline: true, 20u, optionsMenu.getColor());
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.preferredCharacter, 0, 4);
				}, delegate(Point pos)
				{
					string text3 = Character.charDisplayNames[Options.main.preferredCharacter];
					Helpers.drawTextStd("Preferred character: " + text3, pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						Options.main.showInGameMenuHUD = false;
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						Options.main.showInGameMenuHUD = true;
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Show in-game menu keys: " + Helpers.boolYesNo(Options.main.showInGameMenuHUD), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						Options.main.showSysReqPrompt = false;
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						Options.main.showSysReqPrompt = true;
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Show startup warnings: " + Helpers.boolYesNo(Options.main.showSysReqPrompt), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.disableChat = false;
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.disableChat = true;
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Disable chat: " + Helpers.boolYesNo(Options.main.disableChat), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.disableDoubleDash = false;
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.disableDoubleDash = true;
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Disable double tap dash: " + Helpers.boolYesNo(Options.main.disableDoubleDash), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.showMashProgress);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Show mash progress: " + Helpers.boolYesNo(Options.main.showMashProgress), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.killOnLoadoutChange);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Kill on loadout change: " + Helpers.boolYesNo(Options.main.killOnLoadoutChange), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.networkTimeoutSeconds = Helpers.clamp(Options.main.networkTimeoutSeconds - 0.1f, 1f, 5f);
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.networkTimeoutSeconds = Helpers.clamp(Options.main.networkTimeoutSeconds + 0.1f, 1f, 5f);
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Matchmaking timeout: " + Options.main.networkTimeoutSeconds.ToString("0.0") + " seconds", pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.enableDeveloperConsole);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Enable dev console: " + Helpers.boolYesNo(Options.main.enableDeveloperConsole), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				})
			};
		}
		else if (charNum == 0)
		{
			menuOptions = new List<MenuOption>
			{
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.gridModeX, 0, 2);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Weapon Switch Grid Mode: " + optionsMenu.gridModeToStr(Options.main.gridModeX), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.hyperChargeSlot, 0, 2);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Hyper charge slot: " + (Options.main.hyperChargeSlot + 1), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.gigaCrushSpecial);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("G.Crush Down Special: " + Helpers.boolYesNo(Options.main.gigaCrushSpecial), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.novaStrikeSpecial);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("N.Strike Side Special: " + Helpers.boolYesNo(Options.main.novaStrikeSpecial), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				})
			};
		}
		else if (charNum == 1)
		{
			menuOptions = new List<MenuOption>
			{
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.swapAirAttacks);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Swap air slash and Kuuenbu: " + Helpers.boolYesNo(Options.main.swapAirAttacks), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				})
			};
		}
		else if (charNum == 2)
		{
			menuOptions = new List<MenuOption>
			{
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.swapGoliathInputs);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Swap Goliath Shoot: " + Helpers.boolYesNo(Options.main.swapGoliathInputs), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.blockMechSlotScroll);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Block Mech Scroll: " + Helpers.boolYesNo(Options.main.blockMechSlotScroll), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.weaponOrderingVile, 0, 1);
				}, delegate(Point pos)
				{
					string text2 = "F.Runner,Vulcan,R.Armors";
					if (Options.main.weaponOrderingVile == 1)
					{
						text2 = "Vulcan,F.Runner,R.Armors";
					}
					Helpers.drawTextStd("Weapon Order: " + text2, pos.x, pos.y, Alignment.Left, outline: true, 20u);
				})
			};
		}
		else if (charNum == 3)
		{
			menuOptions = new List<MenuOption>
			{
				new MenuOption(30, 40, delegate
				{
					if (Global.input.isPressedMenu("menuleft"))
					{
						Options.main.axlAimMode = 0;
					}
					else if (Global.input.isPressedMenu("menuright"))
					{
						Options.main.axlAimMode = 2;
					}
				}, delegate(Point pos)
				{
					string text = "Directional";
					if (Options.main.axlAimMode == 1)
					{
						text = "Directional";
					}
					else if (Options.main.axlAimMode == 2)
					{
						text = "Cursor";
					}
					Helpers.drawTextStd("Aim mode: " + text, pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.aimSensitivity = Helpers.clamp(Options.main.aimSensitivity - 0.01f, 0f, 1f);
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.aimSensitivity = Helpers.clamp(Options.main.aimSensitivity + 0.01f, 0f, 1f);
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Aim sensitivity: " + (int)Math.Round(Options.main.aimSensitivity * 100f), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.lockOnSound = false;
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.lockOnSound = true;
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Auto aim: " + Helpers.boolYesNo(Options.main.lockOnSound), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.aimAnalog = false;
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.aimAnalog = true;
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Analog stick aim: " + Helpers.boolYesNo(Options.main.aimAnalog), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.aimKeyFunction, 0, 2);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Aim key function: " + optionsMenu.aimKeyFunctionToStr(Options.main.aimKeyFunction), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.aimKeyToggle);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Aim key behavior: " + (Options.main.aimKeyToggle ? "Toggle" : "Hold"), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.moveInDiagAim);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Move in diagonal aim: " + Helpers.boolYesNo(Options.main.moveInDiagAim), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					if (Global.input.isHeldMenu("menuleft"))
					{
						Options.main.axlSeparateAimDownAndCrouch = false;
					}
					else if (Global.input.isHeldMenu("menuright"))
					{
						Options.main.axlSeparateAimDownAndCrouch = true;
					}
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Separate aim down & crouch: " + Helpers.boolYesNo(Options.main.axlSeparateAimDownAndCrouch), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.gridModeAxl, 0, 2);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Weapon Switch Grid Mode: " + optionsMenu.gridModeToStr(Options.main.gridModeAxl), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.showRollCooldown);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Show roll cooldown: " + Helpers.boolYesNo(Options.main.showRollCooldown), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				})
			};
		}
		else if (charNum == 4)
		{
			menuOptions = new List<MenuOption>
			{
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightInc(ref Options.main.sigmaWeaponSlot, 0, 2);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Sigma Slot: " + (Options.main.sigmaWeaponSlot + 1), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.puppeteerHoldOrToggle);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Puppeteer Control: " + (Options.main.puppeteerHoldOrToggle ? "Hold" : "Toggle"), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				}),
				new MenuOption(30, 40, delegate
				{
					Helpers.menuLeftRightBool(ref Options.main.maverickStartFollow);
				}, delegate(Point pos)
				{
					Helpers.drawTextStd("Maverick Start Mode: " + (Options.main.maverickStartFollow ? "Follow" : "Hold Position"), pos.x, pos.y, Alignment.Left, outline: true, 20u);
				})
			};
		}
		for (int i = 0; i < menuOptions.Count; i++)
		{
			menuOptions[i].pos.y = 40 + 9 * i;
		}
	}

	public static void setPresetQuality(int graphicsPreset)
	{
		if (graphicsPreset < 3)
		{
			Options.main.graphicsPreset = graphicsPreset;
			Options.main.textQuality = ((graphicsPreset == 0) ? 1 : graphicsPreset);
			Options.main.particleQuality = graphicsPreset;
			Options.main.enablePostProcessing = graphicsPreset > 0;
			Options.main.disableShaders = graphicsPreset == 0;
			Options.main.useOptimizedAssets = graphicsPreset <= 1;
			Options.main.saveToFile();
		}
	}

	public static void inferPresetQuality(uint textureSize)
	{
		string presetMessage = "Based on your detected video card texture size of {0}, a Graphics setting of {1} has been automatically selected.\n\nYou can change this in the Settings menu.";
		if (textureSize <= 1024)
		{
			setPresetQuality(0);
			Helpers.showMessageBox(string.Format(presetMessage, textureSize, "Low"), "Graphics settings preset");
		}
		else if (textureSize <= 2048)
		{
			setPresetQuality(1);
			Helpers.showMessageBox(string.Format(presetMessage, textureSize, "Medium"), "Graphics settings preset");
		}
		else
		{
			setPresetQuality(2);
			Helpers.showMessageBox(string.Format(presetMessage, textureSize, "High"), "Graphics settings preset");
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
			playerName = Helpers.getTypedString(playerName, 7);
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
				if (isGraphics && Options.main.graphicsPreset < 3)
				{
					selectedArrowPosY = 5;
				}
			}
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			selectedArrowPosY++;
			if (selectedArrowPosY > menuOptions.Count - 1)
			{
				selectedArrowPosY = 0;
			}
			if (isGraphics && Options.main.graphicsPreset < 3 && selectedArrowPosY > 5)
			{
				selectedArrowPosY = 0;
			}
		}
		menuOptions[selectedArrowPosY].update();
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
		if (oldFullscreen != Options.main.fullScreen || oldWindowScale != Options.main.windowScale || oldMaxFPS != Options.main.maxFPS || oldDisableShaders != Options.main.disableShaders || oldEnablePostprocessing != Options.main.enablePostProcessing || oldUseOptimizedAssets != Options.main.useOptimizedAssets || oldParticleQuality != Options.main.particleQuality || oldTextQuality != Options.main.textQuality)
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
		if (isGraphics && selectedArrowPosY > 5)
		{
			cursorPos = 32f;
		}
		if (!inGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
			DrawWrappers.DrawTextureHUD(Global.textures["cursor"], cursorPos, 40 + selectedArrowPosY * 9 - 2);
		}
		else
		{
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(32, 32, 32, 224), 0f, 1000200L, isWorldPos: false);
			Global.sprites["cursor"].drawToHUD(0, cursorPos, 40 + selectedArrowPosY * 9 + 4);
		}
		string subtitle = "General Settings";
		if (isGraphics)
		{
			subtitle = "Graphics Settings";
		}
		else if (charNum == 0)
		{
			subtitle = "X Settings";
		}
		else if (charNum == 1)
		{
			subtitle = "Zero Settings";
		}
		else if (charNum == 2)
		{
			subtitle = "Vile Settings";
		}
		else if (charNum == 3)
		{
			subtitle = "Axl Settings";
		}
		else if (charNum == 4)
		{
			subtitle = "Sigma Settings";
		}
		Helpers.drawTextStd(subtitle, Global.halfScreenW, 15f, Alignment.Center);
		Helpers.drawTextStd("[Left/Right: Change]", Global.halfScreenW, 200f, Alignment.Center, outline: true, 24u);
		Helpers.drawTextStd(Helpers.controlText("[[Z]: Save and Back]"), Global.halfScreenW, 210f, Alignment.Center, outline: true, 24u);
		foreach (MenuOption menuOption in menuOptions)
		{
			menuOption.render(menuOption.pos);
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
				float width = Helpers.measureTextStd(playerName).x;
				Helpers.drawTextStd("<", xPos + width + 3f, 20f + top);
			}
			Helpers.drawTextStd("Press Enter to continue", 149f, 40f + top, Alignment.Center);
		}
	}
}
