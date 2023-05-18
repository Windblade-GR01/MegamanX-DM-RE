using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class ControlMenu : IMainMenu
{
	public int selectArrowPosY;

	public IMainMenu previous;

	public bool listenForKey;

	public int bindFrames;

	public string error;

	public bool inGame;

	private Dictionary<string, int?> mappingClone;

	public bool startedAsJoystick;

	public bool isController;

	public List<string[]> bindableControls;

	private const float ySpace = 7f;

	private const uint fontSize = 24u;

	public const float startX = 70f;

	public int charNum;

	public int axlAimMode;

	public ControlMenu(IMainMenu mainMenu, bool inGame, bool isController, int charNum, int axlAimMode)
	{
		previous = mainMenu;
		this.inGame = inGame;
		this.isController = isController;
		this.charNum = charNum;
		this.axlAimMode = axlAimMode;
		if (isController)
		{
			mappingClone = new Dictionary<string, int?>(Control.getControllerMapping(charNum, axlAimMode, inControlMenu: true));
			startedAsJoystick = true;
		}
		else
		{
			mappingClone = new Dictionary<string, int?>(Control.getKeyboardMapping(charNum, axlAimMode, inControlMenu: true));
		}
		bindableControls = new List<string[]>
		{
			new string[2] { "up", "Up" },
			new string[2] { "down", "Down" },
			new string[2] { "left", "Left" },
			new string[2] { "right", "Right" },
			new string[2] { "jump", "Jump" },
			new string[2] { "shoot", "Shoot" },
			new string[2] { "dash", "Dash" },
			new string[2] { "special1", "Special" },
			new string[2] { "weaponleft", "WeaponL" },
			new string[2] { "weaponright", "WeaponR" },
			new string[2] { "special2", "Command" },
		};
		if (charNum == -1)
		{
			bindableControls.Add(new string[2] { "scoreboard", "Scoreboard" });
			bindableControls.Add(new string[2] { "menuselectprimary", "Menu Select" });
			bindableControls.Add(new string[2] { "menuselectsecondary", "Menu Secondary" });
			bindableControls.Add(new string[2] { "menuback", "Menu Back" });
			bindableControls.Add(new string[2] { "menuup", "Menu Up" });
			bindableControls.Add(new string[2] { "menudown", "Menu Down" });
			bindableControls.Add(new string[2] { "menuleft", "Menu Left" });
			bindableControls.Add(new string[2] { "menuright", "Menu Right" });
			bindableControls.Add(new string[2] { "menuenter", "In-Game Menu" });
			bindableControls.Add(new string[2] { "menuallchat", "All Chat" });
			bindableControls.Add(new string[2] { "menuteamchat", "Team Chat" });
			bindableControls.Add(new string[2] { "taunt", "Taunt" });
		}
		/*
		if (charNum == 4)
		{
			bindableControls.Add(new string[2] { "sigmacommand", "Command Button" });
		}
		*/
		if (charNum == 3)
		{
			switch (axlAimMode)
			{
			case 0:
				bindableControls.Add(new string[2] { "aimup", "Aim Up" });
				bindableControls.Add(new string[2] { "aimdown", "Aim Down" });
				bindableControls.Add(new string[2] { "aimleft", "Aim Left" });
				bindableControls.Add(new string[2] { "aimright", "Aim Right" });
				bindableControls.Add(new string[2] { "axlaimbackwards", "Aim Key" });
				bindableControls.Add(new string[2] { "axlcrouch2", "Crouch" });
				break;
			case 1:
				bindableControls.Add(new string[2] { "aimangleup", "Aim Angle Up" });
				bindableControls.Add(new string[2] { "aimangledown", "Aim Angle Down" });
				bindableControls.Add(new string[2] { "aimanglereset", "Aim Angle Reset" });
				bindableControls.Add(new string[2] { "axlaimbackwards", "Aim Backwards" });
				bindableControls.Add(new string[2] { "axlcrouch2", "Crouch" });
				break;
			case 2:
				bindableControls.Add(new string[2] { "aimup", "Aim Up" });
				bindableControls.Add(new string[2] { "aimdown", "Aim Down" });
				bindableControls.Add(new string[2] { "aimleft", "Aim Left" });
				bindableControls.Add(new string[2] { "aimright", "Aim Right" });
				break;
			}
		}
	}

	public bool isBindingControl()
	{
		return listenForKey;
	}

	public void update()
	{
		if (isController && !Control.isJoystick())
		{
			Menu.change(previous);
			return;
		}
		if (!listenForKey && !string.IsNullOrEmpty(error))
		{
			if (Global.input.isPressedMenu("menuselectprimary"))
			{
				error = null;
			}
			return;
		}
		if (listenForKey)
		{
			if (bindFrames > 0)
			{
				bindFrames--;
				if (bindFrames <= 0)
				{
					bindFrames = 0;
					listenForKey = false;
				}
			}
			return;
		}
		Helpers.menuUpDown(ref selectArrowPosY, 0, bindableControls.Count - 1);
		if (Global.input.isPressedMenu("menuback"))
		{
			if (isController)
			{
				Control.setControllerMapping(mappingClone, charNum, axlAimMode);
			}
			else
			{
				Control.setKeyboardMapping(mappingClone, charNum, axlAimMode);
			}
			Control.saveToFile();
			Menu.change(previous);
		}
		else if (Global.input.isPressedMenu("menuselectprimary"))
		{
			listenForKey = true;
		}
		else if (Global.input.isPressedMenu("menuselectsecondary"))
		{
			string inputName = bindableControls[selectArrowPosY][0];
			if (mappingClone.ContainsKey(inputName))
			{
				mappingClone[inputName] = null;
			}
		}
	}

	public void bind(int key)
	{
		string inputName = bindableControls[selectArrowPosY][0];
		if (!mappingClone.ContainsKey(inputName) || mappingClone[inputName] != key)
		{
			List<string> keysToClear = new List<string>();
			foreach (KeyValuePair<string, int?> kvp in mappingClone)
			{
				if (!kvp.Key.StartsWith("menu", StringComparison.OrdinalIgnoreCase) && !inputName.StartsWith("menu", StringComparison.OrdinalIgnoreCase) && !kvp.Key.StartsWith("aim", StringComparison.OrdinalIgnoreCase) && !inputName.StartsWith("aim", StringComparison.OrdinalIgnoreCase) && !kvp.Key.StartsWith("sigmacommand", StringComparison.OrdinalIgnoreCase) && !inputName.StartsWith("sigmacommand", StringComparison.OrdinalIgnoreCase) && (!(kvp.Key == "jump") || !(inputName == "up")) && (!(kvp.Key == "up") || !(inputName == "jump")) && kvp.Value == key)
				{
					keysToClear.Add(kvp.Key);
				}
			}
			foreach (string keyToClear in keysToClear)
			{
				mappingClone[keyToClear] = null;
			}
			mappingClone[inputName] = key;
		}
		bindFrames = 3;
		selectArrowPosY++;
		if (selectArrowPosY > bindableControls.Count - 1)
		{
			selectArrowPosY = bindableControls.Count - 1;
		}
	}

	public void render()
	{
		Point topLeft = new Point(80f, 28f);
		int startYOff = 10;
		int cursorYOff = 6;
		if (!inGame)
		{
			DrawWrappers.DrawTextureHUD(Global.textures["menubackground"], 0f, 0f);
			DrawWrappers.DrawTextureHUD(Global.textures["cursor"], 70f, topLeft.y + (float)startYOff + (float)selectArrowPosY * 7f + (float)cursorYOff);
		}
		else
		{
			DrawWrappers.DrawTextureHUD(Global.textures["pausemenu"], 0f, 0f);
			//DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, Helpers.MenuBgColor, 0f, 1000200L, isWorldPos: false);
			Global.sprites["cursor"].drawToHUD(0, 70f, topLeft.y + (float)startYOff + (float)selectArrowPosY * 7f + (float)cursorYOff + 5f);
		}
		string subtitle = "GENERAL CONTROLS";
		if (charNum == 0)
		{
			subtitle = "X CONTROLS";
		}
		if (charNum == 1)
		{
			subtitle = "ZERO CONTROLS";
		}
		if (charNum == 2)
		{
			subtitle = "VILE CONTROLS";
		}
		if (charNum == 3)
		{
			if (axlAimMode == 0)
			{
				subtitle = "AXL CONTROLS (DIRECTIONAL)";
			}
			if (axlAimMode == 1)
			{
				subtitle = "AXL CONTROLS (ANGULAR)";
			}
			if (axlAimMode == 2)
			{
				subtitle = "AXL CONTROLS (CURSOR)";
			}
		}
		if (charNum == 4)
		{
			subtitle = "SIGMA CONTROLS";
		}
		Helpers.drawTextStd(TCat.Title, subtitle, Global.halfScreenW, 15f, Alignment.Center, outline: true, 32u);
		if (isController)
		{
			Helpers.drawTextStd("Setting controls for controller \"" + Control.getControllerName() + "\"", Global.halfScreenW, 32f, Alignment.Center, outline: true, 16u, Color.Yellow, null, Text.Styles.Italic);
		}
		else
		{
			Helpers.drawTextStd("Setting controls for keyboard", Global.halfScreenW, 32f, Alignment.Center, outline: true, 16u, Color.Yellow, null, Text.Styles.Italic);
		}
		for (int i = 0; i < bindableControls.Count; i++)
		{
			string[] bindableControl = bindableControls[i];
			string boundKeyDisplay = Control.getKeyOrButtonName(bindableControl[0], mappingClone, isController);
			if (string.IsNullOrEmpty(boundKeyDisplay) && charNum > -1)
			{
				boundKeyDisplay = "(Inherit)";
			}
			string textStr = bindableControl[1].ToUpperInvariant() + ": " + boundKeyDisplay;
			float x = topLeft.x;
			float y = topLeft.y + (float)startYOff + 7f * (float)(i + 1);
			bool selected = selectArrowPosY == i;
			Helpers.drawTextStd(TCat.Option, textStr, x, y, Alignment.Left, outline: true, 24u, null, null, Text.Styles.Regular, null, 1f, 2f, VAlignment.Top, selected, isWorldPos: false, 15);
		}
		if (!listenForKey)
		{
			Helpers.drawTextStd(Helpers.menuControlText("[X] = Bind, [C] = Unbind, [Z] = Save/Back"), Global.halfScreenW, 210f, Alignment.Center, outline: true, 24u);
		}
		else if (isController)
		{
			Helpers.drawTextStd(TCat.BotHelp, "Press desired controller button to bind", Global.halfScreenW, 205f, Alignment.Center, outline: true, 24u);
		}
		else
		{
			Helpers.drawTextStd(TCat.BotHelp, "Press desired key to bind", Global.halfScreenW, 205f, Alignment.Center, outline: true, 24u);
		}
		if (!string.IsNullOrEmpty(error))
		{
			float top = 89.6f;
			DrawWrappers.DrawRect(5f, 5f, 293f, 219f, filled: true, new Color(0, 0, 0, 224), 0f, 1000000L, isWorldPos: false);
			Helpers.drawTextStd(error, 149f, top, Alignment.Center);
			Helpers.drawTextStd(TCat.BotHelp, "Press [X] to continue", 149f, 20f + top, Alignment.Center);
		}
	}
}
