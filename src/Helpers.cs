using System;
using System.Collections.Generic;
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
	private static Random rnd = new Random();

	public static string[] openglversions = new string[13]
	{
		"#version 110", "#version 120", "#version 130", "#version 140", "#version 150", "#version 330", "#version 400", "#version 410", "#version 420", "#version 430",
		"#version 440", "#version 450", "#version 460"
	};

	public const string noShaderSupportMsg = "The system does not support shaders.";

	private static int autoInc = 0;

	public static global::ProfanityFilter.ProfanityFilter profanityFilter = new global::ProfanityFilter.ProfanityFilter(BadWords.badWords);

	public static Color Gray => new Color(128, 128, 128);

	public static Color DarkRed => new Color(192, 0, 0);

	public static Color DarkBlue => new Color(0, 0, 192);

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

	public static void drawTextStd(string textStr, float x, float y, Alignment alignment = Alignment.Left, bool outline = true, uint fontSize = 36u, Color? color = null, Color? outlineColor = null, Text.Styles style = Text.Styles.Regular, float? outlineThickness = null, bool matchAlliance = false, uint? lowQualityFontSize = null)
	{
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
		fontSize = normalizeFontSize(fontSize, lowQualityFontSize);
		outlineThickness /= 4f;
		if (matchAlliance && Global.level?.gameMode != null && Global.level.gameMode.isTeamMode)
		{
			outlineColor = getAllianceColor();
		}
		DrawWrappers.DrawText(textStr, x, y, alignment, outline, fontSize, color, outlineColor, style, outlineThickness.Value, isWorldPos: false, 0L);
	}

	public static Point measureTextStd(string textStr, bool outline = true, uint fontSize = 36u, uint? lowQualityFontSize = null)
	{
		fontSize = normalizeFontSize(fontSize, lowQualityFontSize);
		return DrawWrappers.measureTextStd(textStr, outline, fontSize);
	}

	public static uint normalizeFontSize(uint fontSize, uint? lowQualityFontSize)
	{
		fontSize = ((DrawWrappers.textQuality != 1 || !lowQualityFontSize.HasValue) ? ((uint)((float)fontSize / 4f)) : ((uint)((float)lowQualityFontSize.Value / 4f)));
		if (DrawWrappers.textQuality == 1 && !lowQualityFontSize.HasValue)
		{
			if (Math.Abs(fontSize - 8) < 3)
			{
				fontSize = 8u;
			}
			if (fontSize < 8)
			{
				fontSize = 8u;
			}
		}
		return fontSize;
	}

	public static void drawWeaponSlotSymbol(float topLeftSlotX, float topLeftSlotY, string symbol)
	{
		float x = topLeftSlotX + 16f;
		float y = topLeftSlotY + 12f;
		Color? outlineColor = Color.Black;
		drawTextStd(symbol, x, y, Alignment.Right, outline: true, 12u, null, outlineColor);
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
			Logger.logException(ex4, isServer);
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

	public static Shader cloneShader(string shaderName)
	{
		Shader result = cloneShaderHelper(Global.shaderCodes[shaderName], "");
		if (result != null)
		{
			return result;
		}
		if (!Shader.IsAvailable)
		{
			throw new Exception("The system does not support shaders.");
		}
		result = cloneShaderHelper(Global.shaderFallbackCodes[shaderName], "");
		if (result != null)
		{
			return result;
		}
		throw new Exception("Could not load shaders after trying all possible opengl versions.");
	}

	public static Shader cloneShaderSafe(string shaderName)
	{
		if (!Global.shaderCodes.ContainsKey(shaderName))
		{
			return null;
		}
		try
		{
			return cloneShader(shaderName);
		}
		catch
		{
			return null;
		}
	}

	public static Shader cloneShaderHelper(string shaderCode, string header)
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

	public static float moveTo(float num, float dest, float inc)
	{
		inc *= (float)MathF.Sign(dest - num);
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

	public static float moveAngle(float angle, float destAngle, float timeScale)
	{
		int dir = 1;
		if (MathF.Abs(destAngle - angle) > 180f)
		{
			dir = -1;
		}
		angle += (float)(dir * MathF.Sign(destAngle - angle)) * timeScale;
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

	public static string controlText(string text, bool isController = false)
	{
		if (isController)
		{
			isController = Control.isJoystick();
		}
		text = text.Replace("[X]", Control.getKeyOrButtonName("menuselectprimary", isController));
		text = text.Replace("[C]", Control.getKeyOrButtonName("menuselectsecondary", isController));
		text = text.Replace("[Z]", Control.getKeyOrButtonName("menuback", isController));
		text = text.Replace("[D]", Control.getKeyOrButtonName("special1", isController));
		text = text.Replace("[ESC]", Control.getKeyOrButtonName("menuenter", isController));
		text = text.Replace("[TAB]", Control.getKeyOrButtonName("scoreboard", isController));
		text = text.Replace("[WeaponL]", Control.getKeyOrButtonName("weaponleft", isController));
		text = text.Replace("[WeaponR]", Control.getKeyOrButtonName("weaponright", isController));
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

	public static void menuLeftRightInc(ref int val, int min, int max, bool wrap = false)
	{
		if (Global.input.isPressedMenu("menuleft"))
		{
			val--;
			if (val < min)
			{
				val = (wrap ? max : min);
			}
		}
		else if (Global.input.isPressedMenu("menuright"))
		{
			val++;
			if (val > max)
			{
				val = (wrap ? min : max);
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
			return new List<Weapon>
			{
				weapons[1],
				weapons[0],
				weapons[2]
			};
		}
		return weapons;
	}

	public static string boolYesNo(bool b)
	{
		if (!b)
		{
			return "no";
		}
		return "yes";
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
		return profanityFilter.CensorString(text);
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

	public static string getMyDocumentsPath()
	{
		string myDocumentsPath = "";
		try
		{
			myDocumentsPath = normalizePath(Environment.GetFolderPath(Environment.SpecialFolder.Personal));
		}
		catch
		{
		}
		if (!string.IsNullOrEmpty(myDocumentsPath))
		{
			string fullPath = myDocumentsPath + "/MMXOD/";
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
}
