using System;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace MMXOnline;

public class Options
{
	public string playerName;

	public float musicVolume = 1f;

	public float soundVolume = 1f;

	public bool showWeaponHUD = true;

	public int? regionIndex;

	public bool logTelemetry = true;

	public bool showFPS;

	public bool showInGameMenuHUD = true;

	public bool showSysReqPrompt = true;

	public bool enableDeveloperConsole;

	public bool disableChat;

	public int maxFPS = 60;

	public bool cheatWarningShown;

	public bool disableDoubleDash;

	public int preferredCharacter;

	public bool showMashProgress;

	public bool useOptimizedAssets;

	public bool killOnLoadoutChange = true;

	public bool killOnCharChange = true;

	public float networkTimeoutSeconds = 3f;

	public bool autoCreateDocFolderPromptShown;

	public bool fullScreen;

	public bool integerFullscreen;

	public int? graphicsPreset;

	public uint windowScale = 2u;

	public bool disableShaders;

	public bool vsync;

	public int textQuality;

	public int fontType;

	public bool enablePostProcessing = true;

	public int particleQuality;

	public bool enableMapSprites = true;

	public int gridModeX;

	public int hyperChargeSlot;

	public bool novaStrikeSpecial;

	public bool gigaCrushSpecial;

	public XLoadout xLoadout = new XLoadout();

	public bool swapAirAttacks;

	public bool showGigaAttackCooldown;

	public ZeroLoadout zeroLoadout = new ZeroLoadout();

	public int weaponOrderingVile;

	public bool swapGoliathInputs;

	public bool blockMechSlotScroll;

	public bool mk5PuppeteerHoldOrToggle;

	public bool lockInAirCannon = true;

	public VileLoadout vileLoadout = new VileLoadout();

	public int gridModeAxl;

	public bool aimAnalog;

	public float aimSensitivity = 0.5f;

	public int axlAimMode;

	public bool lockOnSound = true;

	public bool backwardsAimInvert;

	public bool axlSeparateAimDownAndCrouch;

	public bool moveInDiagAim;

	public int aimKeyFunction;

	public bool aimKeyToggle;

	public bool showRollCooldown;

	public AxlLoadout axlLoadout = new AxlLoadout();

	public int sigmaWeaponSlot;

	public bool puppeteerHoldOrToggle;

	public SigmaLoadout sigmaLoadout = new SigmaLoadout();

	public bool maverickStartFollow;

	public bool puppeteerCancel;

	public bool smallBars;

	private static Options _main;

	public static Options main
	{
		get
		{
			if (_main == null)
			{
				string text = Helpers.ReadFromFile("options.txt");
				if (string.IsNullOrEmpty(text))
				{
					_main = new Options();
				}
				else
				{
					try
					{
						_main = JsonConvert.DeserializeObject<Options>(text);
					}
					catch
					{
						throw new Exception("Your options.txt file is corrupted, or does no longer work with this version. Please delete it and launch the game again.");
					}
				}
				_main.validate();
				if (Global.debug)
				{
					_main.axlAimMode = Global.overrideAimMode ?? _main.axlAimMode;
					_main.fullScreen = Global.overrideFullscreen ?? _main.fullScreen;
					_main.maxFPS = MathF.Clamp(_main.maxFPS, 30, 60);
					_main.fontType = Global.fontTypeOverride ?? _main.fontType;
				}
			}
			return _main;
		}
	}

	public bool useMouseAim => axlAimMode == 2;

	public int getNetworkTimeoutMs()
	{
		networkTimeoutSeconds = Helpers.clamp(networkTimeoutSeconds, 1f, 5f);
		return MathF.Round(networkTimeoutSeconds * 1000f);
	}

	public bool areShadersDisabled()
	{
		if (Global.disableShaderOverride)
		{
			return true;
		}
		return disableShaders;
	}

	public bool lowQualityParticles()
	{
		return particleQuality == 0;
	}

	public bool shouldUseOptimizedAssets()
	{
		return Global.useOptimizedAssetsOverride ?? useOptimizedAssets;
	}

	public void validate()
	{
		if (playerName != null && playerName.Length > 10)
		{
			playerName = playerName.Substring(0, 10);
		}
		playerName = Helpers.censor(playerName);
		playerName = Regex.Replace(playerName, "[^\\u0000-\\u007F]+", "?");
		hyperChargeSlot = Helpers.clamp(hyperChargeSlot, 0, 2);
		sigmaWeaponSlot = Helpers.clamp(sigmaWeaponSlot, 0, 2);
		preferredCharacter = Helpers.clamp(preferredCharacter, 0, 4);
		xLoadout.validate();
		zeroLoadout.validate();
		vileLoadout.validate();
		axlLoadout.validate();
		sigmaLoadout.validate();
	}

	public static bool isValidLANIP(string LANIPPrefix)
	{
		if (!LANIPPrefix.EndsWith("."))
		{
			return false;
		}
		IPAddress address;
		return IPAddress.TryParse(LANIPPrefix + "1", out address);
	}

	public string getSpecialAirAttack()
	{
		if (swapAirAttacks)
		{
			return "zero_attack_air";
		}
		return "zero_attack_air2";
	}

	public string getAirAttack()
	{
		Level level = Global.level;
		if (level != null && level.mainPlayer?.isSigma == true)
		{
			return "attack_air";
		}
		if (!swapAirAttacks)
		{
			return "attack_air";
		}
		return "attack_air2";
	}

	public void saveToFile()
	{
		string text = JsonConvert.SerializeObject(_main);
		Helpers.WriteToFile("options.txt", text);
	}

	public Region getRegion()
	{
		if (!regionIndex.HasValue || regionIndex.Value >= Global.regions.Count)
		{
			regionIndex = 0;
		}
		return Global.regions[regionIndex.Value];
	}

	public Region getRegionOrDefault()
	{
		if (!regionIndex.HasValue)
		{
			return Global.regions.ElementAtOrDefault(0);
		}
		if (regionIndex.Value >= Global.regions.Count)
		{
			regionIndex = 0;
		}
		return Global.regions[regionIndex.Value];
	}

	public bool isDeveloperConsoleEnabled()
	{
		if (Global.debug)
		{
			return true;
		}
		return enableDeveloperConsole;
	}
}
