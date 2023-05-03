using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ProfanityFilter;
using ProtoBuf;
using SFML.Graphics;

namespace MMXOnline;

public class Helpers
{
	public static Color FadedIconColor = new Color(0, 0, 0, 164);

	public static Color LoadoutBorderColor = new Color(138, 192, byte.MaxValue);

	public static List<Type> wallTypeList = new List<Type> { typeof(Wall) };

	private static Random rnd = new Random();

	public static string[] openglversions = new string[13]
	{
		"#version 110", "#version 120", "#version 130", "#version 140", "#version 150", "#version 330", "#version 400", "#version 410", "#version 420", "#version 430",
		"#version 440", "#version 450", "#version 460"
	};

	public const string noShaderSupportMsg = "The system does not support shaders.";

	private static int autoInc = 0;

	private static global::ProfanityFilter.ProfanityFilter _profanityFilter;

	public static Color Gray => new Color(128, 128, 128);

	public static Color DarkRed => new Color(192, 0, 0);

	public static Color DarkBlue => new Color(0, 0, 192);

	public static Color MenuBgColor => new Color(0, 0, 0, 224);

	public static Color DarkGreen
	{
		get
		{
			if (Global.level == null)
			{
				return new Color(64, byte.MaxValue, 64);
			}
			return new Color(0, 209, 63);
		}
	}

	public static global::ProfanityFilter.ProfanityFilter profanityFilter
	{
		get
		{
			if (_profanityFilter == null)
			{
				_profanityFilter = new global::ProfanityFilter.ProfanityFilter(BadWords.badWords);
				_profanityFilter.AllowList.Add("azazel");
			}
			return _profanityFilter;
		}
	}

	public static void decrementTime(ref float num)
	{
		num = clampMin0(num - Global.spf);
	}

	public static float clampMin0(float num)
	{
		if (num < 0f)
		{
			return 0f;
		}
		return num;
	}

	public static int clamp(int val, int min, int max)
	{
		if (min > max)
		{
			return val;
		}
		if (val < min)
		{
			return min;
		}
		if (val > max)
		{
			return max;
		}
		return val;
	}

	public static float clamp(float val, float min, float max)
	{
		if (min > max)
		{
			return val;
		}
		if (val < min)
		{
			return min;
		}
		if (val > max)
		{
			return max;
		}
		return val;
	}

	public static float clampMin(float val, float min)
	{
		if (val < min)
		{
			return min;
		}
		return val;
	}

	public static float clampMax(float val, float max)
	{
		if (val > max)
		{
			return max;
		}
		return val;
	}

	public static string getTypedString(string str, int maxLength)
	{
		char? pressedChar = Global.input.getKeyCharPressed();
		if (pressedChar.HasValue)
		{
			if (pressedChar == '~')
			{
				if (str.Length > 0)
				{
					str = str.Substring(0, str.Length - 1);
				}
			}
			else if (str.Length < maxLength)
			{
				string text = str;
				char? c = pressedChar;
				str = text + c;
			}
		}
		return str;
	}

	public static float clamp01(float val)
	{
		return clamp(val, 0f, 1f);
	}

	public static Color getAllianceColor(Player player)
	{
		if (player == null)
		{
			return DarkBlue;
		}
		if (player.alliance == 0)
		{
			return DarkBlue;
		}
		if (player.alliance == 1)
		{
			return DarkRed;
		}
		return DarkBlue;
	}

	public static Color getAllianceColor()
	{
		return getAllianceColor(Global.level?.mainPlayer);
	}

	public static bool shouldUseVectorFont(TCat textCategory)
	{
		if ((textCategory == TCat.HUD || textCategory == TCat.Chat || textCategory == TCat.HUDColored) && Options.main.fontType != 0)
		{
			return true;
		}
		if (Options.main.fontType == 2)
		{
			return true;
		}
		return false;
	}

	public static bool shouldUseOutlineFont(TCat textCategory)
	{
		if (textCategory == TCat.HUD || textCategory == TCat.Chat)
		{
			return true;
		}
		return false;
	}

	public static float getWorldTextFontSize()
	{
		return 0.75f;
	}

	public static void drawTextStd(string textStr, float x, float y, Alignment alignment = Alignment.Left, bool outline = true, uint fontSize = 36u, Color? color = null, Color? outlineColor = null, Text.Styles style = Text.Styles.Regular, float? outlineThickness = null, float alpha = 1f, float lineMargin = 2f, VAlignment vAlignment = VAlignment.Top, bool selected = false, bool useVectorFont = false, bool isWorldPos = false)
	{
		drawTextStd(TCat.Default, textStr, x, y, alignment, outline, fontSize, color, outlineColor, style, outlineThickness, alpha, lineMargin, vAlignment, useVectorFont, isWorldPos);
	}

	public static void drawTextStd(TCat textCategory, string textStr,
		float x, float y, Alignment alignment = Alignment.Left,
		bool outline = true, uint fontSize = 36u, Color? color = null, Color? outlineColor = null,
		Text.Styles style = Text.Styles.Regular, float? outlineThickness = null, float alpha = 1f,
		float lineMargin = 2f, VAlignment vAlignment = VAlignment.Top, bool selected = false,
		bool isWorldPos = false, int optionPadding = 0, bool disableUpper = false
	) {
		if (shouldUseVectorFont(textCategory))
		{
			if (!color.HasValue)
			{
				color = new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue, toColorByte(alpha));
			}
			else if (alpha != 1f)
			{
				color = new Color(color.Value.R, color.Value.G, color.Value.B, toColorByte(alpha));
			}
			
			MMXFont tfont = textCategory switch {
				TCat.Option => MMXFont.Menu,
				TCat.BotHelp => MMXFont.White,
				TCat.Title => MMXFont.Title,
				TCat.HUD => MMXFont.Menu,
				TCat.Chat => MMXFont.Gray,
				_ => MMXFont.Outline
			};
			if (selected)
				tfont = MMXFont.Select;
			if (outlineColor == DarkBlue) {
				tfont = MMXFont.Blue;
				outlineColor = null;
			}
			if (outlineColor == DarkRed) {
				tfont = MMXFont.Red;
				outlineColor = null;
			}
			if (tfont != MMXFont.Outline) {
				outlineColor = fontColor.col[(int)tfont];
			} else {
				outlineColor = fontColor.col[7];
			}
			drawTextStdFont(textStr, x, y, alignment, outline, fontSize, color, outlineColor, style, outlineThickness, textCategory == TCat.HUD, null, isWorldPos, optionPadding: optionPadding);
			return;
		}
		if (!outlineThickness.HasValue)
		{
			switch (fontSize)
			{
			default:
				outlineThickness = 4f;
				break;
			case 24u:
			case 25u:
			case 26u:
			case 27u:
			case 28u:
			case 29u:
			case 30u:
			case 31u:
			case 32u:
			case 33u:
			case 34u:
			case 35u:
				outlineThickness = 3f;
				break;
			case 0u:
			case 1u:
			case 2u:
			case 3u:
			case 4u:
			case 5u:
			case 6u:
			case 7u:
			case 8u:
			case 9u:
			case 10u:
			case 11u:
			case 12u:
			case 13u:
			case 14u:
			case 15u:
			case 16u:
			case 17u:
			case 18u:
			case 19u:
			case 20u:
			case 21u:
			case 22u:
			case 23u:
				outlineThickness = 2f;
				break;
			}
		}
		fontSize = normalizeFontSize(fontSize);
		outlineThickness /= 4f;
		if (textCategory == TCat.HUD)
		{
			outlineColor = ((Global.level?.gameMode == null || !Global.level.gameMode.isTeamMode) ? new Color?(DarkBlue) : new Color?(getAllianceColor()));
		}
		MMXFont font = MMXFont.Gray;
		if (textCategory == TCat.Option)
		{
			font = MMXFont.Menu;
			string[] pieces = textStr.Split(": ");
			if (pieces.Length > 1)
			{
				string padding = "";
				if (optionPadding - pieces[0].Length > 0)
				{
					padding = new string(' ', optionPadding - pieces[0].Length);
				}
				if (!disableUpper) {
					textStr = pieces[0].ToUpperInvariant() + ": " + padding + pieces[1];
				} else {
					textStr = pieces[0] + ": " + padding + pieces[1];
				}
			}
			else
			{
				if (!disableUpper) {
					textStr = textStr.ToUpperInvariant();
				}
			}
		}
		if (textCategory == TCat.OptionNoSplit)
		{
			font = MMXFont.Menu;
			textStr = textStr.ToUpperInvariant();
		}
		if (textCategory == TCat.BotHelp)
		{
			textStr = menuControlText(textStr);
			font = MMXFont.Gray;
		}
		if (textCategory == TCat.Title)
		{
			font = MMXFont.Title;
			textStr = textStr.ToUpperInvariant();
		}
		if (textCategory == TCat.Default)
		{
			font = MMXFont.Gray;
		}
		if (textCategory == TCat.BotHelp)
		{
			font = MMXFont.Gray;
		}
		if (selected)
		{
			font = MMXFont.Select;
		}
		if (textCategory == TCat.Chat)
		{
			font = MMXFont.Gray;
		}
		if (outlineColor == DarkBlue)
		{
			font = MMXFont.Blue;
		}
		if (outlineColor == DarkRed)
		{
			font = MMXFont.Red;
		}
		DrawWrappers.DrawText(textStr, x, y, alignment, outline, (float)fontSize / 8f, color, outlineColor, style, outlineThickness.Value, isWorldPos, 0L, font, vAlignment, lineMargin, alpha);
	}

	public static string addPrefix(dynamic dStr, string prefix)
	{
		string str = dStr ?? "";
		if (!string.IsNullOrEmpty(str))
		{
			return prefix + str;
		}
		return str;
	}

	public static Point measureTextStd(TCat textCategory, string textStr, bool outline = true, uint fontSize = 36u, float outlineThickness = 0f)
	{
		fontSize = normalizeFontSize(fontSize);
		return DrawWrappers.measureTextStd(textStr, outline, fontSize);
	}

	public static uint normalizeFontSize(uint fontSize)
	{
		fontSize = (uint)((float)fontSize / 4f);
		return fontSize;
	}

	public static void drawTextStdFont(string textStr, float x, float y, Alignment alignment = Alignment.Left, bool outline = true, uint fontSize = 36u, Color? color = null, Color? outlineColor = null, Text.Styles style = Text.Styles.Regular, float? outlineThickness = null, bool matchAlliance = false, uint? lowQualityFontSize = null, bool isWorldPos = false, int optionPadding = 0)
	{
		if (optionPadding > 0) {
			string[] pieces = textStr.Split(": ");
			if (pieces.Length > 1) {
				string padding = "";
				if (optionPadding - pieces[0].Length > 0) {
					padding = new string(' ', optionPadding - pieces[0].Length);
				}
				textStr = pieces[0].ToUpperInvariant() + ": " + padding + pieces[1];
			}
		}

		if (!outlineThickness.HasValue)
		{
			switch (fontSize)
			{
			default:
				outlineThickness = 4f;
				break;
			case 24u:
			case 25u:
			case 26u:
			case 27u:
			case 28u:
			case 29u:
			case 30u:
			case 31u:
			case 32u:
			case 33u:
			case 34u:
			case 35u:
				outlineThickness = 3f;
				break;
			case 0u:
			case 1u:
			case 2u:
			case 3u:
			case 4u:
			case 5u:
			case 6u:
			case 7u:
			case 8u:
			case 9u:
			case 10u:
			case 11u:
			case 12u:
			case 13u:
			case 14u:
			case 15u:
			case 16u:
			case 17u:
			case 18u:
			case 19u:
			case 20u:
			case 21u:
			case 22u:
			case 23u:
				outlineThickness = 2f;
				break;
			}
		}
		fontSize = normalizeFontSizeFont(fontSize);
		outlineThickness /= 4f;
		if (matchAlliance && Global.level?.gameMode != null && Global.level.gameMode.isTeamMode)
		{
			outlineColor = getAllianceColor();
		}
		DrawWrappers.DrawTextFont(textStr, x, y, alignment, outline, fontSize, color, outlineColor, style, outlineThickness.Value, isWorldPos, 0L);
	}

	public static uint normalizeFontSizeFont(uint fontSize)
	{
		fontSize = (uint)((float)fontSize / 4f);
		return fontSize;
	}

	public static void drawWeaponSlotSymbol(float topLeftSlotX, float topLeftSlotY, string symbol)
	{
		drawTextStd(symbol, topLeftSlotX + 16f, topLeftSlotY + 12f, Alignment.Right, outline: true, 12u);
	}

	public static int randomRange(int start, int end)
	{
		return rnd.Next(start, end + 1);
	}

	public static float randomRange(float start, float end)
	{
		return (float)(rnd.NextDouble() * (double)(end - start) + (double)start);
	}

	public static void tryWrap(Action action, bool isServer)
	{
		try
		{
			action();
		}
		catch (AccessViolationException)
		{
			throw;
		}
		catch (StackOverflowException)
		{
			throw;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			//Logger.logException(ex4, isServer);
			//Logger.LogFatalException(ex4);
			//System.Threading.Thread.Sleep(1000);
			throw;
		}
	}

	public static List<T> getRandomSubarray<T>(List<T> list, int count)
	{
		if (count >= list.Count)
		{
			count = list.Count - 1;
		}
		int[] indexes = Enumerable.Range(0, list.Count).ToArray();
		List<T> results = new List<T>();
		for (int i = 0; i < count; i++)
		{
			int j = randomRange(i, list.Count - 1);
			int temp = indexes[i];
			indexes[i] = indexes[j];
			indexes[j] = temp;
			results.Add(list[indexes[i]]);
		}
		return results;
	}

	public static Shader createShader(string shaderName)
	{
		Shader result = createShaderHelper(Global.shaderCodes[shaderName], "");
		if (result != null)
		{
			return result;
		}
		if (!Shader.IsAvailable)
		{
			throw new Exception("The system does not support shaders.");
		}
		throw new Exception("Could not load shaders after trying all possible opengl versions.");
	}

	private static Shader createShaderHelper(string shaderCode, string header)
	{
		if (!string.IsNullOrEmpty(header))
		{
			header += Environment.NewLine;
		}
		MemoryStream stream = new MemoryStream(Encoding.ASCII.GetBytes(header + shaderCode));
		try
		{
			return new Shader(null, null, stream);
		}
		catch
		{
			stream.Dispose();
			return null;
		}
	}

	public static ShaderWrapper cloneShaderSafe(string shaderName)
	{
		if (!Global.shaders.ContainsKey(shaderName))
		{
			return null;
		}
		return new ShaderWrapper(shaderName);
	}

	public static ShaderWrapper cloneGenericPaletteShader(string textureName)
	{
		Texture texture = Global.textures[textureName];
		ShaderWrapper shaderWrapper = cloneShaderSafe("genericPalette");
		shaderWrapper?.SetUniform("paletteTexture", texture);
		shaderWrapper?.SetUniform("palette", 1);
		shaderWrapper?.SetUniform("rows", texture.Size.Y);
		if (shaderWrapper != null)
		{
			shaderWrapper.SetUniform("cols", texture.Size.X);
			return shaderWrapper;
		}
		return shaderWrapper;
	}

	public static ShaderWrapper cloneNightmareZeroPaletteShader(string textureName)
	{
		Texture texture = Global.textures[textureName];
		ShaderWrapper shaderWrapper = cloneShaderSafe("nightmareZero");
		shaderWrapper?.SetUniform("paletteTexture", texture);
		shaderWrapper?.SetUniform("palette", 1);
		shaderWrapper?.SetUniform("rows", texture.Size.Y);
		if (shaderWrapper != null)
		{
			shaderWrapper.SetUniform("cols", texture.Size.X);
			return shaderWrapper;
		}
		return shaderWrapper;
	}

	public static float toZero(float num, float inc, int dir)
	{
		switch (dir)
		{
		case 1:
			num -= inc;
			if (num < 0f)
			{
				num = 0f;
			}
			return num;
		case -1:
			num += inc;
			if (num > 0f)
			{
				num = 0f;
			}
			return num;
		default:
			throw new Exception("Must pass in -1 or 1 for dir");
		}
	}

	public static float sind(float degrees)
	{
		return MathF.Sin(degrees * (float)Math.PI / 180f);
	}

	public static float cosd(float degrees)
	{
		return MathF.Cos(degrees * (float)Math.PI / 180f);
	}

	public static float moveTo(float num, float dest, float inc, bool snap = false)
	{
		float diff = dest - num;
		inc *= (float)MathF.Sign(diff);
		if (snap && MathF.Abs(diff) < MathF.Abs(inc * 2f))
		{
			return dest;
		}
		num += inc;
		return num;
	}

	public static float RoundEpsilon(float num)
	{
		int numRound = MathF.Round(num);
		if (MathF.Abs((float)numRound - num) < 0.0001f)
		{
			return numRound;
		}
		return num;
	}

	public static int getAutoIncId()
	{
		autoInc++;
		return autoInc;
	}

	public static float lerpAngle(float angle, float destAngle, float timeScale)
	{
		int dir = 1;
		if (MathF.Abs(destAngle - angle) > 180f)
		{
			dir = -1;
		}
		angle += (float)dir * (destAngle - angle) * timeScale;
		return to360(angle);
	}

	public static float lerp(float num, float dest, float timeScale)
	{
		return num + (dest - num) * timeScale;
	}

	public static float moveAngle(float angle, float destAngle, float timeScale, bool snap = false)
	{
		int dir = 1;
		if (MathF.Abs(destAngle - angle) > 180f)
		{
			dir = -1;
		}
		angle += (float)(dir * MathF.Sign(destAngle - angle)) * timeScale;
		if (snap && MathF.Abs(destAngle - angle) < timeScale * 2f)
		{
			angle = destAngle;
		}
		return to360(angle);
	}

	public static float to360(float angle)
	{
		if (angle < 0f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return angle;
	}

	public static float getClosestAngleDiff(float angle1, float angle2)
	{
		angle1 = to360(angle1);
		angle2 = to360(angle2);
		float diff = Math.Abs(angle1 - angle2);
		if (diff > 180f)
		{
			return 360f - diff;
		}
		return diff;
	}

	public static int incrementRange(int num, int min, int max)
	{
		num++;
		if (num >= max)
		{
			num = min;
		}
		return num;
	}

	public static int decrementRange(int num, int min, int max)
	{
		num--;
		if (num < min)
		{
			num = max - 1;
		}
		return num;
	}

	public static byte[] convertToBytes(short networkId)
	{
		return BitConverter.GetBytes(networkId);
	}

	public static byte[] convertToBytes(ushort networkId)
	{
		return BitConverter.GetBytes(networkId);
	}

	public static byte toColorByte(float value)
	{
		return (byte)(int)(255f * clamp01(value));
	}

	public static byte toByte(float value)
	{
		return (byte)(int)value;
	}

	public static byte angleToByte(float netArmAngle)
	{
		float newAngle = netArmAngle;
		if (newAngle < 0f)
		{
			newAngle += 360f;
		}
		if (newAngle > 360f)
		{
			newAngle -= 360f;
		}
		newAngle /= 2f;
		return (byte)(int)newAngle;
	}

	public static float byteToAngle(byte angleByte)
	{
		return (float)(int)angleByte * 2f;
	}

	public static byte dirToByte(int dir)
	{
		return (byte)(dir + 128);
	}

	public static int byteToDir(byte dirByte)
	{
		return dirByte - 128;
	}

	public static string menuControlText(string text, bool isController = false)
	{
		return "(" + controlText(text, isController) + ")";
	}

	public static string controlText(string text, bool isController = false)
	{
		if (isController)
		{
			isController = Control.isJoystick();
		}
		text = text.Replace("[X]", Control.getKeyOrButtonName("menuselectprimary", isController));
		text = text.Replace("[C]", Control.getKeyOrButtonName("menuselectsecondary", isController));
		text = text.Replace("[ATTACK]", Control.getKeyOrButtonName("shoot", isController));
		text = text.Replace("[Z]", Control.getKeyOrButtonName("menuback", isController));
		text = text.Replace("[D]", Control.getKeyOrButtonName("special1", isController));
		text = text.Replace("[ESC]", Control.getKeyOrButtonName("menuenter", isController));
		text = text.Replace("[TAB]", Control.getKeyOrButtonName("scoreboard", isController));
		text = text.Replace("[JUMP]", Control.getKeyOrButtonName("jump", isController));
		text = text.Replace("[DASH]", Control.getKeyOrButtonName("dash", isController));
		text = text.Replace("[WeaponL]", Control.getKeyOrButtonName("weaponleft", isController));
		text = text.Replace("[WeaponR]", Control.getKeyOrButtonName("weaponright", isController));
		text = text.Replace("[CMD]", Control.getKeyOrButtonName("special2", isController));
		return text;
	}

	public static string removeMapSuffix(string mapName)
	{
		return mapName.Replace("_md", "").Replace("_1v1", "");
	}

	public static int getGridCoordKey(ushort x, ushort y)
	{
		return (x << 16) | y;
	}

	public static void showMessageBox(string message, string caption)
	{
		if (Global.window != null)
		{
			Global.window.SetMouseCursorVisible(visible: true);
		}
		MessageBox.Show(message, caption);
		if (Global.window != null && Options.main != null)
		{
			Global.window.SetMouseCursorVisible(!Options.main.fullScreen);
		}
	}

	public static bool showMessageBoxYesNo(string message, string caption)
	{
		if (Global.window != null)
		{
			Global.window.SetMouseCursorVisible(visible: true);
		}
		DialogResult num = MessageBox.Show(message, caption, MessageBoxButtons.YesNo);
		if (Global.window != null && Options.main != null)
		{
			Global.window.SetMouseCursorVisible(!Options.main.fullScreen);
		}
		if (num == DialogResult.Yes)
		{
			return true;
		}
		return false;
	}

	public static void menuUpDown(ref int val, int minVal, int maxVal, bool wrap = true, bool playSound = true)
	{
		if (Global.input.isPressedMenu("menuup"))
		{
			menuDec(ref val, minVal, maxVal, wrap, playSound);
		}
		else if (Global.input.isPressedMenu("menudown"))
		{
			menuInc(ref val, minVal, maxVal, wrap, playSound);
		}
	}

	public static void menuDec(ref int val, int minVal, int maxVal, bool wrap = true, bool playSound = true)
	{
		val--;
		if (val < minVal)
		{
			val = (wrap ? maxVal : minVal);
			if (wrap)
			{
				Global.playSound("menu");
			}
		}
		else
		{
			Global.playSound("menu");
		}
	}

	public static void menuInc(ref int val, int minVal, int maxVal, bool wrap = true, bool playSound = true)
	{
		val++;
		if (val > maxVal)
		{
			val = (wrap ? minVal : maxVal);
			if (wrap)
			{
				Global.playSound("menu");
			}
		}
		else
		{
			Global.playSound("menu");
		}
	}

	public static void menuLeftRightInc(ref int val, int min, int max, bool wrap = false, bool playSound = false)
	{
		if (min == max)
		{
			return;
		}
		if (Global.input.isPressedMenu("menuleft"))
		{
			val--;
			if (val < min)
			{
				val = (wrap ? max : min);
				if (wrap && playSound)
				{
					Global.playSound("menuX2");
				}
			}
			else if (playSound)
			{
				Global.playSound("menuX2");
			}
		}
		else
		{
			if (!Global.input.isPressedMenu("menuright"))
			{
				return;
			}
			val++;
			if (val > max)
			{
				val = (wrap ? min : max);
				if (wrap && playSound)
				{
					Global.playSound("menuX2");
				}
			}
			else if (playSound)
			{
				Global.playSound("menuX2");
			}
		}
	}

	public static void menuLeftRightBool(ref bool val)
	{
		if (Global.input.isPressedMenu("menuleft"))
		{
			val = false;
		}
		else if (Global.input.isPressedMenu("menuright"))
		{
			val = true;
		}
	}

	public static List<Weapon> sortWeapons(List<Weapon> weapons, int weaponOrdering)
	{
		if (weaponOrdering == 1)
		{
			if (weapons.Count == 3)
			{
				return new List<Weapon>
				{
					weapons[1],
					weapons[0],
					weapons[2]
				};
			}
			if (weapons.Count == 2)
			{
				return new List<Weapon>
				{
					weapons[1],
					weapons[0]
				};
			}
		}
		return weapons;
	}

	public static string boolYesNo(bool b)
	{
		if (!b)
		{
			return "No";
		}
		return "Yes";
	}

	public static void debugLog(string message)
	{
		if (Global.debug)
		{
			Console.WriteLine(message);
		}
	}

	public static string censor(string text)
	{
		return text;//profanityFilter.CensorString(text);
	}

	public static List<string> getFiles(string path, bool recursive, params string[] filters)
	{
		List<string> files = new List<string>();
		if (Directory.Exists(path))
		{
			files = Directory.GetFiles(path, "*", recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly).ToList();
		}
		return (from f in files.Where(delegate(string f)
			{
				if (filters == null)
				{
					return true;
				}
				string[] array = filters;
				foreach (string value in array)
				{
					if (f.EndsWith(value, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
				return false;
			})
			select normalizePath(f)).ToList();
	}

	public static string getBaseDocumentsPath()
	{
		try
		{
			return normalizePath(Environment.GetFolderPath(Environment.SpecialFolder.Personal));
		}
		catch
		{
			return null;
		}
	}

	public static string getMMXODDocumentsPath()
	{
		string myDocumentsPath = getBaseDocumentsPath();
		if (!string.IsNullOrEmpty(myDocumentsPath))
		{
			string fullPath = myDocumentsPath + "/MMXOD_HDM/";
			if (Directory.Exists(fullPath))
			{
				return fullPath;
			}
		}
		return "";
	}

	public static string normalizePath(string path)
	{
		return path.Replace('\\', '/').Replace("\\\\", "/");
	}

	public static string ReadFromFile(string filePath)
	{
		filePath = Global.writePath + filePath;
		string text = "";
		if (File.Exists(filePath))
		{
			text = File.ReadAllText(filePath);
		}
		return text;
	}

	public static string WriteToFile(string filePath, string text)
	{
		filePath = Global.writePath + filePath;
		try
		{
			if (File.Exists(filePath))
			{
				File.SetAttributes(filePath, FileAttributes.Normal);
			}
			File.WriteAllText(filePath, text);
			return null;
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	public void CreateFileWithDirectory(string filePath)
	{
		if (!File.Exists(filePath))
		{
			Directory.CreateDirectory(Directory.GetParent(filePath).FullName);
			File.Create(filePath).Dispose();
		}
	}

	public static T deserialize<T>(byte[] bytes)
	{
		using MemoryStream stream = new MemoryStream(bytes);
		return Serializer.Deserialize<T>((Stream)stream);
	}

	public static byte[] serialize<T>(T obj)
	{
		using MemoryStream stream = new MemoryStream();
		Serializer.Serialize((Stream)stream, obj);
		return stream.ToArray();
	}

	public static T cloneProtobuf<T>(T obj)
	{
		return deserialize<T>(serialize(obj));
	}

	public static bool getByteValue(byte byteValue, int index)
	{
		List<bool> bits = (from s in Convert.ToString(byteValue, 2)
			select s != '0').ToList();
		while (bits.Count < 8)
		{
			bits.Insert(0, item: false);
		}
		return bits[index];
	}

	public static void setByteValue(ref byte byteValue, int index, bool value)
	{
		List<char> bits = Convert.ToString(byteValue, 2).ToList();
		while (bits.Count < 8)
		{
			bits.Insert(0, '0');
		}
		bits[index] = (value ? '1' : '0');
		byteValue = Convert.ToByte(string.Join("", bits), 2);
	}

	public static byte boolArrayToByte(bool[] boolArray)
	{
		string bitString = "";
		for (int i = 0; i < 8; i++)
		{
			bitString += (boolArray[i] ? '1' : '0');
		}
		return Convert.ToByte(string.Join("", bitString), 2);
	}

	public static bool[] byteToBoolArray(byte byteValue)
	{
		List<bool> bits = (from s in Convert.ToString(byteValue, 2)
			select s != '0').ToList();
		while (bits.Count < 8)
		{
			bits.Insert(0, item: false);
		}
		return bits.ToArray();
	}

	public static Point? getClosestHitPoint(List<CollideData> hits, Point pos, params Type[] types)
	{
		hits.RemoveAll((CollideData h) => !isOfClass(h.gameObject, types.ToList()));
		List<Point> points = new List<Point>();
		foreach (CollideData hit in hits)
		{
			if (hit.hitData?.hitPoints != null)
			{
				points.AddRange(hit.hitData.hitPoints);
			}
		}
		Point? bestPoint = null;
		float minDist = float.MaxValue;
		foreach (Point point in points)
		{
			float dist = point.distanceTo(pos);
			if (dist < minDist)
			{
				minDist = dist;
				bestPoint = point;
			}
		}
		return bestPoint;
	}

	public static bool isOfClass(object go, Type type)
	{
		if (go == null)
		{
			return false;
		}
		if (go.GetType() == type || go.GetType().IsSubclassOf(type))
		{
			return true;
		}
		return false;
	}

	public static bool isOfClass(object go, List<Type> classNames)
	{
		if (classNames == null || classNames.Count == 0)
		{
			return true;
		}
		bool found = false;
		foreach (Type className in classNames)
		{
			if (go.GetType() == className || go.GetType().IsSubclassOf(className))
			{
				return true;
			}
		}
		return found;
	}

	public static string getNetcodeModelString(NetcodeModel netcodeModel)
	{
		return netcodeModel switch
		{
			NetcodeModel.FavorAttacker => "Favor Attacker", 
			NetcodeModel.FavorDefender => "Favor Defender", 
			_ => "", 
		};
	}

	public static Color getPingColor(int? ping, int thresholdPing)
	{
		if (!ping.HasValue)
		{
			return Color.White;
		}
		if (ping >= thresholdPing)
		{
			return Color.Red;
		}
		if (ping < thresholdPing && (float?)ping > (float)thresholdPing * 0.5f)
		{
			return Color.Yellow;
		}
		return Color.Green;
	}

	public static byte boolToByte(bool boolean)
	{
		if (boolean)
		{
			return 1;
		}
		return 0;
	}

	public static bool byteToBool(byte value)
	{
		if (value == 1)
		{
			return true;
		}
		return false;
	}

	public static string getNthString(int place)
	{
		//string placeStr = "";
		return place switch
		{
			1 => "1st", 
			2 => "2nd", 
			3 => "3rd", 
			_ => place + "th", 
		};
	}

	public static SoundBufferWrapper getRandomMatchingVoice(Dictionary<string, SoundBufferWrapper> buffers, string soundKey, int charNum)
	{
		return buffers.Values.ToList().FindAll((SoundBufferWrapper v) => v.soundKey.Split('.')[0] == soundKey && (!v.charNum.HasValue || v.charNum.Value == charNum)).GetRandomItem();
	}

	public static bool parseFileDotParam(string piece, char c, out int val)
	{
		val = 0;
		if (piece.Length == 0)
		{
			return false;
		}
		if (piece[0] != c)
		{
			return false;
		}
		if (piece == c.ToString())
		{
			val = 0;
			return true;
		}
		if (int.TryParse(piece.Substring(1), out var result))
		{
			val = result;
			return true;
		}
		return false;
	}

	public static Point getTextureArraySize(Texture[,] textures)
	{
		uint w = 0u;
		uint h = 0u;
		for (int j = 0; j < textures.GetLength(0); j++)
		{
			if (textures[j, 0] != null)
			{
				h += textures[j, 0].Size.Y;
			}
		}
		for (int i = 0; i < textures.GetLength(1); i++)
		{
			if (textures[0, i] != null)
			{
				w += textures[0, i].Size.X;
			}
		}
		return new Point(w, h);
	}

	public static int convertDynamicToDir(dynamic dirDynamic)
	{
		return (string)dirDynamic switch
		{
			"left" => -1, 
			"right" => 1, 
			"up" => -1, 
			"down" => 1, 
			_ => 0, 
		};
	}

	public static int invariantStringCompare(string a, string b)
	{
		return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
	}

	public static float progress(float done, float total)
	{
		return 1f - done / total;
	}

	public static float twave(float time, float amplitude = 1f, float period = 1f)
	{
		return 4f * amplitude / period * MathF.Abs(((time - period / 4f) % period + period) % period - period / 2f) - amplitude;
	}

	public static int SignOr1(float val)
	{
		int sign = MathF.Sign(val);
		if (sign == 0)
		{
			sign = 1;
		}
		return sign;
	}

	public static int compareVersions(decimal versionA, decimal versionB)
	{
		string text = versionA.ToString(CultureInfo.InvariantCulture);
		string strB = versionB.ToString(CultureInfo.InvariantCulture);
		int rightOfDotNumA = 0;
		string[] piecesA = text.Split('.');
		if (piecesA.Length >= 2)
		{
			int.TryParse(piecesA[1], out rightOfDotNumA);
		}
		int rightOfDotNumB = 0;
		string[] piecesB = strB.Split('.');
		if (piecesB.Length >= 2)
		{
			int.TryParse(piecesB[1], out rightOfDotNumB);
		}
		if (rightOfDotNumA < rightOfDotNumB)
		{
			return -1;
		}
		if (rightOfDotNumA > rightOfDotNumB)
		{
			return 1;
		}
		return 0;
	}
}
