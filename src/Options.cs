using System;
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

	public bool logTelemetry = false;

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

	public float networkTimeoutSeconds = 3f;

	public bool fullScreen;

	public int? graphicsPreset;

	public uint windowScale = 4u;

	public bool disableShaders;

	public int textQuality;

	public bool enablePostProcessing = true;

	public int particleQuality;

	public int gridModeX;

	public int hyperChargeSlot;

	public bool novaStrikeSpecial;

	public bool gigaCrushSpecial;

	public XLoadout xLoadout = new XLoadout();

	public bool swapAirAttacks;

	public ZeroLoadout zeroLoadout = new ZeroLoadout();

	public int weaponOrderingVile;

	public bool swapGoliathInputs;

	public bool blockMechSlotScroll;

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

	public bool startAllowFullSpriteMods;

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

	public uint getTextQuality()
	{
		if (textQuality == 0)
		{
			return 1u;
		}
		if (textQuality == 1)
		{
			return 2u;
		}
		return 4u;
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
		if (playerName != null && playerName.Length > 7)
		{
			playerName = playerName.Substring(0, 7);
		}
		playerName = Helpers.censor(playerName);
		playerName = Regex.Replace(playerName, "[^\\u0000-\\u007F]+", "?");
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
