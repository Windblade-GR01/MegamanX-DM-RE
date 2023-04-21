using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using SFML.Window;

namespace MMXOnline;

public static class Control
{
	public const string KeyboardName = "keyboard";

	public const string GenericControllerName = "generic";

	public const string Up = "up";

	public const string Down = "down";

	public const string Left = "left";

	public const string Right = "right";

	public const string Jump = "jump";

	public const string Shoot = "shoot";

	public const string Dash = "dash";

	public const string Special1 = "special1";

	public const string WeaponLeft = "weaponleft";

	public const string WeaponRight = "weaponright";

	public const string Scoreboard = "scoreboard";

	public const string AimUp = "aimup";

	public const string AimDown = "aimdown";

	public const string AimLeft = "aimleft";

	public const string AimRight = "aimright";

	public const string AimLock = "aimlock2";

	public const string AimAngleUp = "aimangleup";

	public const string AimAngleDown = "aimangledown";

	public const string AimAngleReset = "aimanglereset";

	public const string AxlCrouch = "axlcrouch2";

	public const string AxlAimBackwards = "axlaimbackwards";

	public const string MenuUp = "menuup";

	public const string MenuDown = "menudown";

	public const string MenuLeft = "menuleft";

	public const string MenuRight = "menuright";

	public const string MenuEnter = "menuenter";

	public const string MenuSelectPrimary = "menuselectprimary";

	public const string MenuSelectSecondary = "menuselectsecondary";

	public const string MenuBack = "menuback";

	public const string TeamChat = "menuteamchat";

	public const string AllChat = "menuallchat";

	public const string Taunt = "taunt";

	public const string SigmaCommand = "sigmacommand";

	public static JoystickInfo joystick;

	private static Dictionary<string, Dictionary<string, int?>> _controllerNameToMapping;

	public static Dictionary<string, Dictionary<string, int?>> controllerNameToMapping
	{
		get
		{
			if (_controllerNameToMapping == null)
			{
				string text = Helpers.ReadFromFile("controls.txt");
				if (string.IsNullOrEmpty(text))
				{
					_controllerNameToMapping = new Dictionary<string, Dictionary<string, int?>>
					{
						{
							"keyboard",
							new Dictionary<string, int?>
							{
								{ "up", 73 },
								{ "down", 74 },
								{ "left", 71 },
								{ "right", 72 },
								{ "menuup", 73 },
								{ "menudown", 74 },
								{ "menuleft", 71 },
								{ "menuright", 72 },
								{ "jump", 23 },
								{ "shoot", 2 },
								{ "dash", 25 },
								{ "special1", 3 },
								{ "weaponleft", 0 },
								{ "weaponright", 18 },
								{ "scoreboard", 60 },
								{ "menuenter", 36 },
								{ "menuselectprimary", 58 },
								{ "menuselectsecondary", 57 },
								{ "menuback", 59 },
								{ "menuteamchat", 19 },
								{ "menuallchat", 24 },
								{ "taunt", 6 },
								{ "special2", (int)Keyboard.Key.M }
							}
						},
						{
							getCharSpecificName("keyboard", 4, 0),
							new Dictionary<string, int?> { { "sigmacommand", 37 } }
						},
						{
							getCharSpecificName("keyboard", 3, 0),
							new Dictionary<string, int?>
							{
								{ "aimup", 73 },
								{ "aimdown", 74 },
								{ "aimleft", 71 },
								{ "aimright", 72 },
								{ "aimlock2", 37 },
								{ "axlaimbackwards", 38 },
								{ "axlcrouch2", 37 }
							}
						},
						{
							getCharSpecificName("keyboard", 3, 1),
							new Dictionary<string, int?>
							{
								{ "aimangleup", 73 },
								{ "aimangledown", 74 },
								{ "aimanglereset", 57 },
								{ "aimlock2", 37 },
								{ "axlaimbackwards", 38 },
								{ "axlcrouch2", 37 }
							}
						},
						{
							getCharSpecificName("keyboard", 3, 2),
							new Dictionary<string, int?>
							{
								{ "up", 22 },
								{ "down", 18 },
								{ "left", 0 },
								{ "right", 3 },
								{ "menuup", 73 },
								{ "menudown", 74 },
								{ "menuleft", 71 },
								{ "menuright", 72 },
								{ "jump", 57 },
								{ "shoot", 41 },
								{ "dash", 38 },
								{ "special1", 5 },
								{ "weaponleft", 16 },
								{ "weaponright", 4 },
								{ "scoreboard", 60 },
								{ "menuenter", 36 },
								{ "menuselectprimary", 58 },
								{ "menuselectsecondary", 57 },
								{ "menuback", 59 },
								{ "menuteamchat", 19 },
								{ "menuallchat", 24 },
								{ "aimup", 73 },
								{ "aimdown", 74 },
								{ "aimleft", 71 },
								{ "aimright", 72 },
								{ "taunt", 6 }
							}
						}
					};
				}
				else
				{
					try
					{
						_controllerNameToMapping = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, int?>>>(text);
					}
					catch
					{
						throw new Exception("Your controls.txt file is corrupted, or no longer works with this version. Please delete it, launch the game again and rebind your controls.");
					}
				}
			}
			return _controllerNameToMapping;
		}
	}

	public static bool isJoystick()
	{
		return joystick != null;
	}

	public static string getKeyName(string inputName)
	{
		return getKeyName(getKeyboardMapping(-1, 0).GetValueOrDefault(inputName));
	}

	public static string getKeyOrButtonName(string inputName, bool isController)
	{
		if (isController)
		{
			Dictionary<string, int?> cMap = getControllerMapping(-1, 0);
			if (cMap.ContainsKey(inputName))
			{
				return getButtonName(cMap[inputName]);
			}
		}
		return getKeyName(getKeyboardMapping(-1, 0).GetValueOrDefault(inputName));
	}

	public static string getKeyOrButtonName(string inputName, Dictionary<string, int?> mappingClone, bool isController)
	{
		if (!mappingClone.ContainsKey(inputName))
		{
			return "";
		}
		if (isController)
		{
			return getButtonName(mappingClone[inputName]);
		}
		return getKeyName(mappingClone[inputName]);
	}

	public static string getKeyName(int? keyCode)
	{
		if (!keyCode.HasValue)
		{
			return "";
		}
		Keyboard.Key key = (Keyboard.Key)keyCode.Value;
		if (key == Keyboard.Key.Enter)
		{
			return "Enter";
		}
		return Enum.GetName(typeof(Keyboard.Key), key);
	}

	public static string getButtonName(int? button)
	{
		if (!button.HasValue)
		{
			return "";
		}
		return "button " + button;
	}

	public static string getControllerName()
	{
		if (joystick == null)
		{
			return null;
		}
		return joystick.name;
	}

	public static string getCharSpecificName(string baseStr, int charNum, int aimMode)
	{
		if (charNum == -1)
		{
			return baseStr;
		}
		baseStr += "_";
		if (charNum == 0)
		{
			baseStr += "x";
		}
		if (charNum == 1)
		{
			baseStr += "zero";
		}
		if (charNum == 2)
		{
			baseStr += "vile";
		}
		if (charNum == 3)
		{
			baseStr += "axl";
			if (aimMode == 0)
			{
				baseStr += "_dir";
			}
			if (aimMode == 1)
			{
				baseStr += "_ang";
			}
			if (aimMode == 2)
			{
				baseStr += "_cur";
			}
		}
		if (charNum == 4)
		{
			baseStr += "sigma";
		}
		return baseStr;
	}

	public static Dictionary<string, int?> getKeyboardMapping(int charNum, int aimMode, bool inControlMenu = false)
	{
		string charSpecificName = getCharSpecificName("keyboard", charNum, aimMode);
		Dictionary<string, int?> baseKeyboardMapping = new Dictionary<string, int?>(controllerNameToMapping["keyboard"]);
		Dictionary<string, int?> charSpecificMapping = controllerNameToMapping.GetValueOrCreate(charSpecificName, new Dictionary<string, int?>());
		if (inControlMenu)
		{
			return charSpecificMapping;
		}
		foreach (KeyValuePair<string, int?> kvp in charSpecificMapping)
		{
			if (kvp.Value.HasValue)
			{
				baseKeyboardMapping[kvp.Key] = kvp.Value;
			}
		}
		return baseKeyboardMapping;
	}

	public static void setKeyboardMapping(Dictionary<string, int?> val, int charNum, int aimMode)
	{
		controllerNameToMapping[getCharSpecificName("keyboard", charNum, aimMode)] = val;
	}

	public static Dictionary<string, int?> getControllerMapping(int charNum, int aimMode, bool inControlMenu = false)
	{
		try
		{
			string controllerName = getControllerName();
			string charSpecificName = getCharSpecificName(controllerName, charNum, aimMode);
			Dictionary<string, int?> baseControllerMapping = new Dictionary<string, int?>(controllerNameToMapping[controllerName]);
			Dictionary<string, int?> charSpecificMapping = controllerNameToMapping.GetValueOrCreate(charSpecificName, new Dictionary<string, int?>());
			if (inControlMenu)
			{
				return charSpecificMapping;
			}
			foreach (KeyValuePair<string, int?> kvp in charSpecificMapping)
			{
				if (kvp.Value.HasValue)
				{
					baseControllerMapping[kvp.Key] = kvp.Value;
				}
			}
			return baseControllerMapping;
		}
		catch
		{
			return new Dictionary<string, int?>();
		}
	}

	public static void setControllerMapping(Dictionary<string, int?> val, int charNum, int aimMode)
	{
		controllerNameToMapping[getCharSpecificName(getControllerName(), charNum, aimMode)] = val;
	}

	public static Dictionary<string, int?> getGenericMapping()
	{
		return new Dictionary<string, int?>
		{
			{ "up", -1001 },
			{ "down", 1001 },
			{ "left", -1000 },
			{ "right", 1000 },
			{ "menuup", -1001 },
			{ "menudown", 1001 },
			{ "menuleft", -1000 },
			{ "menuright", 1000 },
			{ "jump", 0 },
			{ "shoot", 2 },
			{ "dash", 1 },
			{ "special1", 3 },
			{ "weaponleft", 4 },
			{ "weaponright", 5 },
			{ "scoreboard", 8 },
			{ "menuenter", 9 },
			{ "menuselectprimary", 0 },
			{ "menuselectsecondary", 2 },
			{ "menuback", 1 },
			{ "aimup", -1001 },
			{ "aimdown", 1001 },
			{ "aimleft", -1000 },
			{ "aimright", 1000 },
			{ "aimangleup", -1001 },
			{ "aimangledown", 1001 }
		};
	}

	public static void saveToFile()
	{
		string text = JsonConvert.SerializeObject(_controllerNameToMapping);
		Helpers.WriteToFile("controls.txt", text);
	}

	public static bool isNumberBound(int charNum, int axlAimMode)
	{
		foreach (KeyValuePair<string, int?> map in getKeyboardMapping(charNum, axlAimMode))
		{
			if (map.Value == 27 || map.Value == 28 || map.Value == 29 || map.Value == 30 || map.Value == 31 || map.Value == 32 || map.Value == 33 || map.Value == 34 || map.Value == 35)
			{
				return true;
			}
		}
		return false;
	}
}
