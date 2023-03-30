using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SFML.Window;

namespace MMXOnline;

public class Input
{
	public Dictionary<Keyboard.Key, bool> keyHeld = new Dictionary<Keyboard.Key, bool>();

	public Dictionary<Keyboard.Key, bool> keyPressed = new Dictionary<Keyboard.Key, bool>();

	public Dictionary<int, bool> buttonHeld = new Dictionary<int, bool>();

	public Dictionary<int, bool> buttonPressed = new Dictionary<int, bool>();

	public Dictionary<string, bool> possessedControlHeld = new Dictionary<string, bool>();

	public Dictionary<string, bool> possessedControlPressed = new Dictionary<string, bool>();

	public List<List<string>> frameToHeldControls = new List<List<string>>();

	public List<List<string>> frameToPressedControls = new List<List<string>>();

	public float lastUpdateTime;

	public static readonly List<string> frameControls = new List<string> { "left", "right", "up", "down", "special1", "shoot", "dash" };

	public Dictionary<Keyboard.Key, char> capsLockMapping = new Dictionary<Keyboard.Key, char>
	{
		{
			Keyboard.Key.A,
			'A'
		},
		{
			Keyboard.Key.B,
			'B'
		},
		{
			Keyboard.Key.C,
			'C'
		},
		{
			Keyboard.Key.D,
			'D'
		},
		{
			Keyboard.Key.E,
			'E'
		},
		{
			Keyboard.Key.F,
			'F'
		},
		{
			Keyboard.Key.G,
			'G'
		},
		{
			Keyboard.Key.H,
			'H'
		},
		{
			Keyboard.Key.I,
			'I'
		},
		{
			Keyboard.Key.J,
			'J'
		},
		{
			Keyboard.Key.K,
			'K'
		},
		{
			Keyboard.Key.L,
			'L'
		},
		{
			Keyboard.Key.M,
			'M'
		},
		{
			Keyboard.Key.N,
			'N'
		},
		{
			Keyboard.Key.O,
			'O'
		},
		{
			Keyboard.Key.P,
			'P'
		},
		{
			Keyboard.Key.Q,
			'Q'
		},
		{
			Keyboard.Key.R,
			'R'
		},
		{
			Keyboard.Key.S,
			'S'
		},
		{
			Keyboard.Key.T,
			'T'
		},
		{
			Keyboard.Key.U,
			'U'
		},
		{
			Keyboard.Key.V,
			'V'
		},
		{
			Keyboard.Key.W,
			'W'
		},
		{
			Keyboard.Key.X,
			'X'
		},
		{
			Keyboard.Key.Y,
			'Y'
		},
		{
			Keyboard.Key.Z,
			'Z'
		}
	};

	public Dictionary<Keyboard.Key, char> keyToCharMappingShift = new Dictionary<Keyboard.Key, char>
	{
		{
			Keyboard.Key.A,
			'A'
		},
		{
			Keyboard.Key.B,
			'B'
		},
		{
			Keyboard.Key.C,
			'C'
		},
		{
			Keyboard.Key.D,
			'D'
		},
		{
			Keyboard.Key.E,
			'E'
		},
		{
			Keyboard.Key.F,
			'F'
		},
		{
			Keyboard.Key.G,
			'G'
		},
		{
			Keyboard.Key.H,
			'H'
		},
		{
			Keyboard.Key.I,
			'I'
		},
		{
			Keyboard.Key.J,
			'J'
		},
		{
			Keyboard.Key.K,
			'K'
		},
		{
			Keyboard.Key.L,
			'L'
		},
		{
			Keyboard.Key.M,
			'M'
		},
		{
			Keyboard.Key.N,
			'N'
		},
		{
			Keyboard.Key.O,
			'O'
		},
		{
			Keyboard.Key.P,
			'P'
		},
		{
			Keyboard.Key.Q,
			'Q'
		},
		{
			Keyboard.Key.R,
			'R'
		},
		{
			Keyboard.Key.S,
			'S'
		},
		{
			Keyboard.Key.T,
			'T'
		},
		{
			Keyboard.Key.U,
			'U'
		},
		{
			Keyboard.Key.V,
			'V'
		},
		{
			Keyboard.Key.W,
			'W'
		},
		{
			Keyboard.Key.X,
			'X'
		},
		{
			Keyboard.Key.Y,
			'Y'
		},
		{
			Keyboard.Key.Z,
			'Z'
		},
		{
			Keyboard.Key.Num1,
			'!'
		},
		{
			Keyboard.Key.Num2,
			'@'
		},
		{
			Keyboard.Key.Num3,
			'#'
		},
		{
			Keyboard.Key.Num4,
			'$'
		},
		{
			Keyboard.Key.Num5,
			'%'
		},
		{
			Keyboard.Key.Num6,
			'^'
		},
		{
			Keyboard.Key.Num7,
			'&'
		},
		{
			Keyboard.Key.Num8,
			'*'
		},
		{
			Keyboard.Key.Num9,
			'('
		},
		{
			Keyboard.Key.Num0,
			')'
		},
		{
			Keyboard.Key.Hyphen,
			'_'
		},
		{
			Keyboard.Key.Equal,
			'+'
		},
		{
			Keyboard.Key.LBracket,
			'['
		},
		{
			Keyboard.Key.RBracket,
			']'
		},
		{
			Keyboard.Key.Semicolon,
			':'
		},
		{
			Keyboard.Key.Quote,
			'"'
		},
		{
			Keyboard.Key.Comma,
			'<'
		},
		{
			Keyboard.Key.Period,
			'>'
		},
		{
			Keyboard.Key.Slash,
			'?'
		},
		{
			Keyboard.Key.Backspace,
			'~'
		}
	};

	public Dictionary<Keyboard.Key, char> keyToCharMapping = new Dictionary<Keyboard.Key, char>
	{
		{
			Keyboard.Key.A,
			'a'
		},
		{
			Keyboard.Key.B,
			'b'
		},
		{
			Keyboard.Key.C,
			'c'
		},
		{
			Keyboard.Key.D,
			'd'
		},
		{
			Keyboard.Key.E,
			'e'
		},
		{
			Keyboard.Key.F,
			'f'
		},
		{
			Keyboard.Key.G,
			'g'
		},
		{
			Keyboard.Key.H,
			'h'
		},
		{
			Keyboard.Key.I,
			'i'
		},
		{
			Keyboard.Key.J,
			'j'
		},
		{
			Keyboard.Key.K,
			'k'
		},
		{
			Keyboard.Key.L,
			'l'
		},
		{
			Keyboard.Key.M,
			'm'
		},
		{
			Keyboard.Key.N,
			'n'
		},
		{
			Keyboard.Key.O,
			'o'
		},
		{
			Keyboard.Key.P,
			'p'
		},
		{
			Keyboard.Key.Q,
			'q'
		},
		{
			Keyboard.Key.R,
			'r'
		},
		{
			Keyboard.Key.S,
			's'
		},
		{
			Keyboard.Key.T,
			't'
		},
		{
			Keyboard.Key.U,
			'u'
		},
		{
			Keyboard.Key.V,
			'v'
		},
		{
			Keyboard.Key.W,
			'w'
		},
		{
			Keyboard.Key.X,
			'x'
		},
		{
			Keyboard.Key.Y,
			'y'
		},
		{
			Keyboard.Key.Z,
			'z'
		},
		{
			Keyboard.Key.Num0,
			'0'
		},
		{
			Keyboard.Key.Num1,
			'1'
		},
		{
			Keyboard.Key.Num2,
			'2'
		},
		{
			Keyboard.Key.Num3,
			'3'
		},
		{
			Keyboard.Key.Num4,
			'4'
		},
		{
			Keyboard.Key.Num5,
			'5'
		},
		{
			Keyboard.Key.Num6,
			'6'
		},
		{
			Keyboard.Key.Num7,
			'7'
		},
		{
			Keyboard.Key.Num8,
			'8'
		},
		{
			Keyboard.Key.Num9,
			'9'
		},
		{
			Keyboard.Key.Space,
			' '
		},
		{
			Keyboard.Key.Hyphen,
			'-'
		},
		{
			Keyboard.Key.Equal,
			'='
		},
		{
			Keyboard.Key.LBracket,
			'['
		},
		{
			Keyboard.Key.RBracket,
			']'
		},
		{
			Keyboard.Key.Semicolon,
			';'
		},
		{
			Keyboard.Key.Quote,
			'\''
		},
		{
			Keyboard.Key.Comma,
			','
		},
		{
			Keyboard.Key.Period,
			'.'
		},
		{
			Keyboard.Key.Slash,
			'/'
		},
		{
			Keyboard.Key.Backspace,
			'~'
		}
	};

	public int mashCount;

	public const char backspaceChar = '~';

	public static float mouseX;

	public static float mouseY;

	public static float mouseDeltaX;

	public static float mouseDeltaY;

	public static bool mouseScrollUp;

	public static bool mouseScrollDown;

	public static float aimX;

	public static float aimY;

	public static float lastAimX;

	public static float lastAimY;

	public static float aimX2;

	public static float aimY2;

	public bool isAI;

	public Dictionary<string, int> heldFrames = new Dictionary<string, int>();

	public static Dictionary<Mouse.Button, bool> mousePressed = new Dictionary<Mouse.Button, bool>();

	public static Dictionary<Mouse.Button, bool> mouseHeld = new Dictionary<Mouse.Button, bool>();

	public Input(bool isAI)
	{
		this.isAI = isAI;
		for (int i = 0; i < 60; i++)
		{
			frameToHeldControls.Add(new List<string>());
			frameToPressedControls.Add(new List<string>());
		}
	}

	public void updateFrameToPressedControls(Player player)
	{
		for (int i = 59; i > 0; i--)
		{
			frameToHeldControls[i] = frameToHeldControls[i - 1];
			frameToPressedControls[i] = frameToPressedControls[i - 1];
		}
		List<string> pressedControls = new List<string>();
		List<string> heldControls = new List<string>();
		foreach (string frameControl2 in frameControls)
		{
			if (isPressed(frameControl2, player))
			{
				pressedControls.Add(frameControl2);
			}
		}
		frameToPressedControls[0] = pressedControls;
		foreach (string frameControl in frameControls)
		{
			if (isHeld(frameControl, player))
			{
				heldControls.Add(frameControl);
			}
		}
		frameToHeldControls[0] = heldControls;
	}

	public bool checkDoubleTap(string control)
	{
		if (frameToPressedControls[1].Contains(control))
		{
			return false;
		}
		for (int i = 2; i < 13; i++)
		{
			if (frameToPressedControls[i].Contains("up") || frameToPressedControls[i].Contains("down"))
			{
				return false;
			}
			if (frameToPressedControls[i].Contains(control))
			{
				return true;
			}
		}
		return false;
	}

	public bool checkQCF(Player player, int xDir, string triggerBtn)
	{
		if (xDir == 1) {
			return checkHadokenHelper("right", player, triggerBtn);
		} else if (xDir == -1) {
			return checkHadokenHelper("left", player, triggerBtn);
		}
		return false;
	}

	public bool checkDragonPunch(Player player, int xDir, string triggerBtn)
	{
		if (xDir == 1) {
			return checkShoryukenHelper("right", player, triggerBtn);
		} else if (xDir == -1) {
			return checkShoryukenHelper("left", player, triggerBtn);
		}
		return false;
	}

	private int[][] commandList = {
		new int[3],
		new int[3]
	};

	// TODO: Un-hardcode the input check.
	private bool checkHadokenHelper(string forwardDir, Player player, string triggerBtn)
	{
		int[] command = commandList[0];
		int time = 30;
		bool completed = false;

		if (command[2] > 0) {
			if (isPressed(triggerBtn, player)) {
				command[2] = 0;
				completed = true;
			}
			else {
				command[2]--;
			}
		}
		if (command[1] > 0) {
			if (!isHeld("down", player) && isHeld(forwardDir, player)) {
				command[2] = command[1];
				command[1] = 0;
			}
			else {
				command[1]--;
			}
		}
		if (command[0] > 0) {
			if (isHeld("down", player) && isHeld(forwardDir, player)) {
				command[1] = command[0];
				command[0] = 0;
			}
			else {
				command[0]--;
			}
		}
		if (isHeld("down", player) && !isHeld(forwardDir, player)) {
			command[0] = time;
		}

		return completed;
	}

	private bool checkShoryukenHelper(string forwardDir, Player player, string triggerBtn)
	{
		int[] command = commandList[1];
		int time = 30;
		bool completed = false;

		if (command[2] > 0)	{
			if (isPressed(triggerBtn, player)) {
				command[2] = 0;
				completed = true;
			}
			else {
				command[2]--;
			}
		}
		if (command[1] > 0) {
			if (isHeld("down", player) && isHeld(forwardDir, player)) {
				command[2] = command[1];
				command[1] = 0;
			}
			else {
				command[1]--;
			}
		}
		if (command[0] > 0) {
			if (isHeld("down", player) && !isHeld(forwardDir, player)) {
				command[1] = command[0];
				command[0] = 0;
			}
			else {
				command[0]--;
			}
		}
		if (!isHeld("down", player) && isHeld(forwardDir, player)) {
			command[0] = time;
		}

		return completed;
	}

	public bool checkDoubleTap2(string control)
	{
		bool gapFound = false;
		bool afterGapFound = false;
		for (int i = 2; i < 13; i++)
		{
			if (!frameToHeldControls[i].Contains(control))
			{
				gapFound = true;
			}
			else if (gapFound)
			{
				afterGapFound = true;
			}
		}
		return afterGapFound;
	}

	private bool checkQCFHelper(string forwardDir, Player player, string triggerBtn)
	{
		List<int> downIndices = new List<int>();
		List<int> downForwardIndices = new List<int>();
		List<int> shootIndices = new List<int>();
		for (int i = 20; i >= 0; i--)
		{
			if (frameToHeldControls[i].Contains("down") && !frameToHeldControls[i].Contains(forwardDir))
			{
				downIndices.Add(i);
			}
			if (frameToHeldControls[i].Contains("down") && frameToHeldControls[i].Contains(forwardDir))
			{
				downForwardIndices.Add(i);
			}
			if (frameToPressedControls[i].Contains(triggerBtn))
			{
				shootIndices.Add(i);
			}
		}
		bool detected = false;
		foreach (int downIndex in downIndices)
		{
			if (downForwardIndices.Any((int dfi) => dfi < downIndex))
			{
				detected = true;
			}
		}
		if (!detected)
		{
			return false;
		}
		if (!shootIndices.Any((int si) => si < 10))
		{
			return false;
		}
		if (shootIndices.Any((int si) => si > 10))
		{
			return false;
		}
		if (isHeld(forwardDir, player) && !isHeld("down", player))
		{
			return true;
		}
		return false;
	}

	private bool checkDragonPunchHelper(string forwardDir, Player player, string triggerBtn)
	{
		List<int> downIndices = new List<int>();
		List<int> downForwardIndices = new List<int>();
		List<int> shootIndices = new List<int>();
		for (int i = 20; i >= 0; i--)
		{
			if (frameToHeldControls[i].Contains(forwardDir) && !frameToHeldControls[i].Contains("down"))
			{
				downIndices.Add(i);
			}
			if (frameToHeldControls[i].Contains("down") && !frameToHeldControls[i].Contains(forwardDir))
			{
				downForwardIndices.Add(i);
			}
			if (frameToPressedControls[i].Contains(triggerBtn))
			{
				shootIndices.Add(i);
			}
		}
		bool detected = false;
		foreach (int downIndex in downIndices)
		{
			if (downForwardIndices.Any((int dfi) => dfi < downIndex))
			{
				detected = true;
			}
		}
		if (!detected)
		{
			return false;
		}
		if (!shootIndices.Any((int si) => si < 10))
		{
			return false;
		}
		if (shootIndices.Any((int si) => si > 10))
		{
			return false;
		}
		if (isHeld(forwardDir, player) && isHeld("down", player))
		{
			return true;
		}
		return false;
	}

	public bool isPressedMenu(string inputName)
	{
		return isPressed(inputName, null);
	}

	public bool isHeldMenu(string inputName)
	{
		return isHeld(inputName, null);
	}

	public bool isPressedOrHeldMenu(string inputName)
	{
		if (!heldFrames.ContainsKey(inputName))
		{
			heldFrames[inputName] = 0;
		}
		if (isPressedMenu(inputName))
		{
			return true;
		}
		if (isHeldMenu(inputName))
		{
			if (heldFrames[inputName] > 20)
			{
				return true;
			}
			heldFrames[inputName]++;
			return false;
		}
		heldFrames[inputName] = 0;
		return false;
	}

	public bool useAxlCursorControls(Player player)
	{
		if (player != Global.level.mainPlayer)
		{
			return false;
		}
		if (Global.level.mainPlayer.isAxl || Global.level.mainPlayer.isDisguisedAxl)
		{
			return Options.main.useMouseAim;
		}
		return false;
	}

	public bool isAimingBackwards(Player player)
	{
		Character character = player.character;
		if (character != null && character.aimBackwardsToggle)
		{
			return true;
		}
		if (Options.main.aimKeyFunction == 0)
		{
			return isHeld("axlaimbackwards", player);
		}
		return false;
	}

	public bool isPositionLocked(Player player)
	{
		Character character = player.character;
		if (character != null && character.positionLockToggle)
		{
			return true;
		}
		if (Options.main.aimKeyFunction == 1)
		{
			return isHeld("axlaimbackwards", player);
		}
		return false;
	}

	public bool isCursorLocked(Player player)
	{
		Character character = player.character;
		if (character != null && character.cursorLockToggle)
		{
			return true;
		}
		if (Options.main.aimKeyFunction == 2)
		{
			return isHeld("axlaimbackwards", player);
		}
		return false;
	}

	public void updateAimToggle(Player player)
	{
		if (player.character == null)
		{
			return;
		}
		if (!Options.main.aimKeyToggle || Options.main.axlAimMode == 2)
		{
			player.character.resetToggle();
		}
		else if (isPressed("axlaimbackwards", player))
		{
			if (Options.main.aimKeyFunction == 0)
			{
				player.character.aimBackwardsToggle = !player.character.aimBackwardsToggle;
			}
			else if (Options.main.aimKeyFunction == 1)
			{
				player.character.positionLockToggle = !player.character.positionLockToggle;
			}
			else if (Options.main.aimKeyFunction == 2)
			{
				player.character.cursorLockToggle = !player.character.cursorLockToggle;
			}
		}
	}

	public bool allowInput(Player player, string inputName)
	{
		if (player != null && player.isVile && player.weapon is MechMenuWeapon mmw && mmw.isMenuOpened && (inputName == "up" || inputName == "down"))
		{
			return false;
		}
		if (player != null && player.isSigma && player.isSelectingCommand() && (inputName == "up" || inputName == "down"))
		{
			return false;
		}
		return true;
	}

	public bool isHeld(string inputName, Player player)
	{
		if (possessedControlHeld.ContainsKey(inputName))
		{
			return possessedControlHeld[inputName];
		}
		if (player != null && !player.canControl)
		{
			return false;
		}
		if (player == null || player.isAI)
		{
			int? keyboardKey2 = Control.getKeyboardMapping(-1, 0).GetValueOrDefault(inputName);
			if (keyboardKey2.HasValue && isHeld((Keyboard.Key)keyboardKey2.Value))
			{
				return true;
			}
			if (Control.isJoystick())
			{
				Dictionary<string, int?> controllerMapping2 = Control.getControllerMapping(-1, 0);
				if (!controllerMapping2.ContainsKey(inputName))
				{
					return false;
				}
				int? buttonKey = controllerMapping2[inputName];
				return isHeld(buttonKey);
			}
			return false;
		}
		if (!allowInput(player, inputName))
		{
			return false;
		}
		if (player?.character != null && player.gridModeHeld)
		{
			switch (inputName)
			{
			case "left":
			case "right":
			case "up":
			case "down":
				return false;
			}
		}
		if (useAxlCursorControls(player))
		{
			if (inputName == "shoot")
			{
				if (isMouseHeld(Mouse.Button.Left, canControl: true))
				{
					return true;
				}
			}
			else if (inputName == "special1" && isMouseHeld(Mouse.Button.Right, canControl: true))
			{
				return true;
			}
		}
		int? keyboardKey = Control.getKeyboardMapping(player?.realCharNum ?? (-1), Options.main.axlAimMode).GetValueOrDefault(inputName);
		if (keyboardKey.HasValue && isHeld((Keyboard.Key)keyboardKey.Value))
		{
			return true;
		}
		if (Control.isJoystick())
		{
			Dictionary<string, int?> controllerMapping = Control.getControllerMapping(player?.realCharNum ?? (-1), Options.main.axlAimMode);
			if (!controllerMapping.ContainsKey(inputName))
			{
				return false;
			}
			int? buttonKey2 = controllerMapping[inputName];
			return isHeld(buttonKey2);
		}
		return false;
	}

	public bool isPressed(string inputName, Player player)
	{
		if (possessedControlPressed.ContainsKey(inputName))
		{
			return possessedControlPressed[inputName];
		}
		if (player != null && !player.canControl)
		{
			return false;
		}
		if (player == null || player.isAI)
		{
			int? keyboardKey2 = Control.getKeyboardMapping(-1, 0).GetValueOrDefault(inputName);
			if (keyboardKey2.HasValue && isPressed((Keyboard.Key)keyboardKey2.Value))
			{
				return true;
			}
			if (Control.isJoystick())
			{
				int? buttonKey = Control.getControllerMapping(-1, 0).GetValueOrDefault(inputName);
				return isPressed(buttonKey);
			}
			return false;
		}
		if (!allowInput(player, inputName))
		{
			return false;
		}
		if (useAxlCursorControls(player))
		{
			if (inputName == "shoot")
			{
				if (isMousePressed(Mouse.Button.Left, canControl: true))
				{
					return true;
				}
			}
			else if (inputName == "special1" && isMousePressed(Mouse.Button.Right, canControl: true))
			{
				return true;
			}
		}
		int? keyboardKey = Control.getKeyboardMapping(player?.realCharNum ?? (-1), Options.main.axlAimMode).GetValueOrDefault(inputName);
		if (player?.character != null && player.gridModeHeld)
		{
			switch (inputName)
			{
			case "left":
			case "right":
			case "up":
			case "down":
				return false;
			}
		}
		if (keyboardKey.HasValue && isPressed((Keyboard.Key)keyboardKey.Value))
		{
			return true;
		}
		if (Control.isJoystick())
		{
			int? buttonKey2 = Control.getControllerMapping(player?.realCharNum ?? (-1), Options.main.axlAimMode).GetValueOrDefault(inputName);
			return isPressed(buttonKey2);
		}
		return false;
	}

	public void setLastUpdateTime()
	{
		if (Global.level != null)
		{
			lastUpdateTime = Global.level.time;
		}
		else
		{
			lastUpdateTime = 0f;
		}
	}

	public bool isHeld(Keyboard.Key key, bool canControl = true)
	{
		if (!canControl)
		{
			return false;
		}
		if (!keyHeld.ContainsKey(key))
		{
			return false;
		}
		return keyHeld[key];
	}

	public bool isPressed(Keyboard.Key key, bool canControl = true)
	{
		if (!canControl)
		{
			return false;
		}
		if (Global.autoFire == true)
		{
			return isHeld(key, canControl);
		}
		if (!keyPressed.ContainsKey(key))
		{
			return false;
		}
		return keyPressed[key];
	}

	private bool isHeld(int? button)
	{
		if (!button.HasValue)
		{
			return false;
		}
		int buttonInt = button.Value;
		if (!buttonHeld.ContainsKey(buttonInt))
		{
			return false;
		}
		return buttonHeld[buttonInt];
	}

	private bool isPressed(int? button)
	{
		if (!button.HasValue)
		{
			return false;
		}
		int buttonInt = button.Value;
		if (!buttonPressed.ContainsKey(buttonInt))
		{
			return false;
		}
		return buttonPressed[buttonInt];
	}

	public static bool isMousePressed(Mouse.Button button, bool canControl)
	{
		if (!canControl)
		{
			return false;
		}
		if (mousePressed.ContainsKey(button))
		{
			return mousePressed[button];
		}
		return false;
	}

	public static bool isMouseHeld(Mouse.Button button, bool canControl)
	{
		if (!canControl)
		{
			return false;
		}
		if (mouseHeld.ContainsKey(button))
		{
			return mouseHeld[button];
		}
		return false;
	}

	public bool isXDirHeld(int xDir, Player player)
	{
		if (xDir == 1 && isHeld("right", player))
		{
			return true;
		}
		if (xDir == -1 && isHeld("left", player))
		{
			return true;
		}
		return false;
	}

	public bool isWeaponLeftOrRightPressed(Player player)
	{
		if (!isPressed("weaponleft", player))
		{
			return isPressed("weaponright", player);
		}
		return true;
	}

	public bool isWeaponLeftOrRightHeld(Player player)
	{
		if (!isHeld("weaponleft", player))
		{
			return isHeld("weaponright", player);
		}
		return true;
	}

	public bool isLeftOrRightHeld(Player player)
	{
		if (!isHeld("left", player))
		{
			return isHeld("right", player);
		}
		return true;
	}

	public bool isCommandButtonPressed(Player player)
	{
		return isPressed("sigmacommand", player);
	}

	public Point getInputDir(Player player)
	{
		Point dir = default(Point);
		if (isHeld("left", player))
		{
			dir.x = -1f;
		}
		else if (isHeld("right", player))
		{
			dir.x = 1f;
		}
		if (isHeld("up", player))
		{
			dir.y = -1f;
		}
		else if (isHeld("down", player))
		{
			dir.y = 1f;
		}
		return dir;
	}

	public char? getKeyCharPressed()
	{
		foreach (KeyValuePair<Keyboard.Key, char> kvp in keyToCharMapping)
		{
			if (!keyPressed.ContainsKey(kvp.Key) || !keyPressed[kvp.Key])
			{
				continue;
			}
			if (System.Windows.Forms.Control.IsKeyLocked(Keys.Capital) && capsLockMapping.ContainsKey(kvp.Key))
			{
				return capsLockMapping[kvp.Key];
			}
			if (keyHeld.ContainsKey(Keyboard.Key.LShift) && keyHeld[Keyboard.Key.LShift])
			{
				if (keyToCharMappingShift.ContainsKey(kvp.Key))
				{
					return keyToCharMappingShift[kvp.Key];
				}
				return null;
			}
			return keyToCharMapping[kvp.Key];
		}
		return null;
	}

	public void clearMashCount()
	{
		mashCount = 0;
	}

	public void clearInput()
	{
		foreach (Keyboard.Key key2 in keyPressed.Keys.ToList())
		{
			if (keyPressed[key2])
			{
				keyPressed[key2] = false;
			}
		}
		foreach (Mouse.Button key in mousePressed.Keys.ToList())
		{
			if (mousePressed[key])
			{
				mousePressed[key] = false;
			}
		}
		if (Control.isJoystick())
		{
			foreach (int button in buttonPressed.Keys.ToList())
			{
				if (buttonPressed[button])
				{
					buttonPressed[button] = false;
				}
			}
		}
		mouseScrollUp = false;
		mouseScrollDown = false;
	}
}
