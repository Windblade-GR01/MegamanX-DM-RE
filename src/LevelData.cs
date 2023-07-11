using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using SFML.Graphics;

namespace MMXOnline;

public class LevelData
{
	public dynamic levelJson;

	public string name;

	public string path;

	public bool fixedCam;

	public float? killY;

	public int maxPlayers = 12;

	public double playToMultiplier;

	public int width;

	public int height;

	public List<string> supportedGameModes;

	public Dictionary<string, GameModeMirrorSupport> supportedGameModesToMirrorSupport = new Dictionary<string, GameModeMirrorSupport>();

	public bool supportsLargeCam;

	public bool defaultLargeCam;

	public Color bgColor;

	public string shortName;

	public string displayName;

	public List<string> mapSpritePaths = new List<string>();

	public string backgroundPath;

	public string backwallPath;

	public string foregroundPath;

	private List<Parallax> rawParallaxes = new List<Parallax>();

	public string thumbnailPath;

	public int mirrorX;

	public bool isMirrored;

	public bool supportsMirrored;

	public bool mirroredOnly;

	public bool mirrorMapImages;

	public bool isCustomMap;

	private string prChecksum;

	public string checksum {
		get { return Global.exeModName + prChecksum;}
		set { prChecksum = value.Replace(Global.exeModName, ""); }
	}

	public string customMapUrl;

	public List<WallPathNode> wallPathNodes = new List<WallPathNode>();

	public List<WallPathNode> wallPathNodesInverted = new List<WallPathNode>();

	public string parallaxShader;

	public string parallaxShaderImage;

	public string backgroundShader;

	public string backgroundShaderImage;

	public bool supportsVehicles;

	public bool raceOnly;

	public List<string> gameModeSortOrder = new List<string> {
		"deathmatch",
		"team deathmatch",
		"ctf",
		"king of the hill",
		"control point",
		"elimination",
		"team elimination",
		"race",
		GameMode.RaidBossStr
	};

	// Part of character based win themes.
	public GameMode gamemode;

	public LevelData()
	{
	}

	public LevelData(string levelJsonStr, bool isCustomMap)
	{
		levelJson = JsonConvert.DeserializeObject<object>(levelJsonStr);
		name = levelJson.name;
		this.path = levelJson.path;
		width = levelJson.width;
		height = levelJson.height;
		maxPlayers = levelJson.maxPlayers ?? 12;
		killY = levelJson.killY;
		mirrorMapImages = levelJson.mirrorMapImages ?? ((object)true);
		this.isCustomMap = isCustomMap;
		mirrorX = levelJson.mirrorX ?? ((object)0);
		isMirrored = name.EndsWith("_mirrored");
		supportsMirrored = mirrorX > 0;
		mirroredOnly = levelJson.mirroredOnly ?? ((object)false);
		supportsVehicles = levelJson.supportsVehicles ?? ((object)true);
		supportsLargeCam = levelJson.supportsLargeCam ?? ((object)false);
		//defaultLargeCam = levelJson.defaultLargeCam ?? ((object)false);
		shortName = levelJson.shortName ?? name;
		displayName = levelJson.displayName ?? name;
		string bgColorHex = levelJson.bgColorHex ?? null;
		if (!string.IsNullOrEmpty(bgColorHex))
		{
			bgColorHex += "FF";
			uint argb = uint.Parse(bgColorHex.Replace("#", ""), NumberStyles.HexNumber);
			bgColor = new Color(argb);
		}
		else
		{
			bgColor = Color.Black;
		}
		if (levelJson.mapSpritePaths != null)
		{
			foreach (object item in levelJson.mapSpritePaths)
			{
				string path = (string)(dynamic)item;
				mapSpritePaths.Add(path);
			}
		}
		string shaderPrefix = "";
		if (isCustomMap)
		{
			shaderPrefix = name + ":";
		}
		parallaxShader = Helpers.addPrefix(levelJson.parallaxShader, shaderPrefix);
		parallaxShaderImage = Helpers.addPrefix(levelJson.parallaxShaderImage, shaderPrefix);
		backgroundShader = Helpers.addPrefix(levelJson.backgroundShader, shaderPrefix);
		backgroundShaderImage = Helpers.addPrefix(levelJson.backgroundShaderImage, shaderPrefix);
		backgroundPath = levelJson.backgroundPath ?? "";
		backwallPath = levelJson.backwallPath ?? "";
		foregroundPath = levelJson.foregroundPath ?? "";
		if (levelJson.parallaxes != null)
		{
			foreach (dynamic parallaxJson in levelJson.parallaxes)
			{
				Parallax parallax = new Parallax
				{
					path = (parallaxJson.path ?? ""),
					startX = (parallaxJson.startX ?? ((object)0)),
					startY = (parallaxJson.startY ?? ((object)0)),
					speedX = (parallaxJson.speedX ?? ((object)0.5f)),
					speedY = (parallaxJson.speedY ?? ((object)0.5f)),
					mirrorX = (parallaxJson.mirrorX ?? ((object)0)),
					scrollSpeedX = (parallaxJson.scrollSpeedX ?? ((object)0)),
					scrollSpeedY = (parallaxJson.scrollSpeedY ?? ((object)0)),
					isLargeCamOverride = (parallaxJson.isLargeCamOverride ?? ((object)false))
				};
				rawParallaxes.Add(parallax);
			}
		}
		wallPathNodes.Clear();
		wallPathNodesInverted.Clear();
		if (levelJson.mergedWalls != null)
		{
			foreach (dynamic mergedWall2 in levelJson.mergedWalls)
			{
				List<WallPathNode> currentShapeNodes2 = new List<WallPathNode>();
				foreach (dynamic point2 in mergedWall2)
				{
					float x2 = Convert.ToSingle(point2[0]);
					float y2 = Convert.ToSingle(point2[1]);
					currentShapeNodes2.Add(new WallPathNode(new Point(x2, y2)));
				}
				for (int j = 0; j < currentShapeNodes2.Count; j++)
				{
					WallPathNode current2 = currentShapeNodes2[j];
					WallPathNode next2 = ((j + 1 < currentShapeNodes2.Count) ? currentShapeNodes2[j + 1] : currentShapeNodes2[0]);
					current2.next = next2;
					wallPathNodes.Add(current2);
				}
			}
			foreach (dynamic mergedWall in levelJson.mergedWalls)
			{
				List<WallPathNode> currentShapeNodes = new List<WallPathNode>();
				foreach (dynamic point in mergedWall)
				{
					float x = Convert.ToSingle(point[0]);
					float y = Convert.ToSingle(point[1]);
					currentShapeNodes.Add(new WallPathNode(new Point(x, y)));
				}
				for (int i = currentShapeNodes.Count - 1; i >= 0; i--)
				{
					WallPathNode current = currentShapeNodes[i];
					WallPathNode next = ((i - 1 >= 0) ? currentShapeNodes[i - 1] : currentShapeNodes[currentShapeNodes.Count - 1]);
					current.next = next;
					wallPathNodesInverted.Add(current);
				}
			}
		}
		HashSet<string> supportedGameModesSet = new HashSet<string>();
		if (is1v1())
		{
			maxPlayers = 4;
			supportedGameModesSet.Add("elimination");
			supportedGameModesSet.Add("team elimination");
			supportedGameModesSet.Add("deathmatch");
			supportedGameModesSet.Add("team deathmatch");
		}
		else if (isMedium())
		{
			maxPlayers = 12;
			supportedGameModesSet.Add("deathmatch");
			supportedGameModesSet.Add("team deathmatch");
		}
		else
		{
			maxPlayers = 12;
			supportedGameModesSet.Add("deathmatch");
			supportedGameModesSet.Add("team deathmatch");
			//supportedGameModesSet.Add(GameMode.TripleTeamsStr);
			supportedGameModesSet.Add(GameMode.RaidBossStr);
		}
		if (levelJson.supportsCTF == true)
		{
			supportedGameModesSet.Add("ctf");
		}
		if (levelJson.supportsKOTH == true)
		{
			supportedGameModesSet.Add("king of the hill");
		}
		if (levelJson.supportsCP == true)
		{
			supportedGameModesSet.Add("control point");
		}
		if (levelJson.supportsRace == true)
		{
			supportedGameModesSet.Add("race");
		}
		if (!is1v1())
		{
			supportedGameModesSet.Add("elimination");
			supportedGameModesSet.Add("team elimination");
		}
		if (levelJson.raceOnly == true)
		{
			raceOnly = true;
			supportedGameModesSet.Clear();
			supportedGameModesSet.Add("race");
		}
		supportedGameModes = supportedGameModesSet.ToList();
		supportedGameModes.Sort(gameModeSortFunc);
		foreach (string gameMode in supportedGameModes)
		{
			supportedGameModesToMirrorSupport[gameMode] = new GameModeMirrorSupport(nonMirrored: true, mirrored: false);
		}
		if (isCustomMap)
		{
			string tryPath = Global.assetPath + "assets/" + getFolderPath() + "/thumbnail.png";
			if (File.Exists(tryPath))
			{
				thumbnailPath = tryPath;
			}
			else
			{
				thumbnailPath = getThumbnailPath("placeholder");
			}
		}
		else
		{
			string thumbnailName = name;
			if (!File.Exists(getThumbnailPath(thumbnailName)))
			{
				thumbnailName = name.Replace("_md", "").Replace("_1v1", "");
			}
			if (!File.Exists(getThumbnailPath(thumbnailName)))
			{
				thumbnailName = name.Replace("_md", "").Replace("_1v1", "").TrimEnd('1')
					.TrimEnd('2')
					.TrimEnd('3')
					.TrimEnd('4');
			}
			if (!File.Exists(getThumbnailPath(thumbnailName)))
			{
				thumbnailName = "placeholder";
			}
			thumbnailPath = getThumbnailPath(thumbnailName);
		}
		if (isCustomMap)
		{
			string rawMapSpriteChecksumString = loadCustomMapSprites();
			string rawChecksumString = levelJsonStr + "|" + rawMapSpriteChecksumString;
			using (MD5 md5 = MD5.Create())
			{
				checksum = BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(rawChecksumString))).Replace("-", string.Empty);
			}
			customMapUrl = levelJson.customMapUrl ?? null;
		}
		validate();
	}

	public string loadCustomMapSprites()
	{
		List<string> files = Helpers.getFiles(Global.assetPath + "assets/maps_custom/" + name + "/sprites", true, "json");
		SortedDictionary<string, string> fileChecksumDict = new SortedDictionary<string, string>();
		foreach (string item in files)
		{
			string spriteName = string.Concat(str2: Path.GetFileNameWithoutExtension(item), str0: name, str1: ":");
			string json = (fileChecksumDict[spriteName] = File.ReadAllText(item));
			Sprite sprite = new Sprite(json, spriteName, name);
			Global.sprites[spriteName] = sprite;
		}
		string spritesChecksum = "";
		foreach (KeyValuePair<string, string> kvp in fileChecksumDict)
		{
			spritesChecksum = spritesChecksum + kvp.Key + " " + kvp.Value;
		}
		return spritesChecksum;
	}

	public void validate()
	{
		if (!isMirrored && !name.EndsWith("inverted"))
		{
			if (width > 35000 || height > 35000)
			{
				throw new Exception("Map too big.");
			}
			string text = customMapUrl;
			if (text != null && text.Length > 128)
			{
				throw new Exception("Map URL too long.");
			}
			string text2 = name;
			if (text2 != null && text2.Length > 40)
			{
				throw new Exception("Map name too long.");
			}
			string text3 = shortName;
			if (text3 != null && text3.Length > 14)
			{
				throw new Exception("Short name too long.");
			}
			string text4 = displayName;
			if (text4 != null && text4.Length > 25)
			{
				throw new Exception("Display name too long.");
			}
			if (maxPlayers > 12)
			{
				throw new Exception("Max Players too high.");
			}
		}
	}

	public void populateMirrorMetadata()
	{
		if (isMirrored)
		{
			return;
		}
		LevelData mirroredVersion = Global.levelDatas.GetValueOrDefault(name + "_mirrored");
		if (mirroredVersion == null)
		{
			return;
		}
		foreach (string otherGameMode in mirroredVersion.supportedGameModes)
		{
			if (!supportedGameModes.Contains(otherGameMode))
			{
				supportedGameModes.Add(otherGameMode);
			}
			if (!supportedGameModesToMirrorSupport.ContainsKey(otherGameMode))
			{
				supportedGameModesToMirrorSupport[otherGameMode] = new GameModeMirrorSupport(nonMirrored: false, mirrored: true);
			}
			else
			{
				supportedGameModesToMirrorSupport[otherGameMode].mirrored = true;
			}
		}
		supportedGameModes.Sort(gameModeSortFunc);
	}

	public static string getChecksumFromName(string level)
	{
		if (!Global.levelDatas.ContainsKey(level))
		{
			return null;
		}
		return Global.levelDatas[level].checksum;
	}

	public static string getCustomMapUrlFromName(string level)
	{
		if (!Global.levelDatas.ContainsKey(level))
		{
			return null;
		}
		return Global.levelDatas[level].customMapUrl;
	}

	public int gameModeSortFunc(string a, string b)
	{
		int aIndex = gameModeSortOrder.IndexOf(a);
		int bIndex = gameModeSortOrder.IndexOf(b);
		if (aIndex < bIndex)
		{
			return -1;
		}
		if (aIndex > bIndex)
		{
			return 1;
		}
		return 0;
	}

	public List<Parallax> getParallaxes()
	{
		return rawParallaxes.Where((Parallax p) => !p.isLargeCamOverride).ToList();
	}

	public List<Parallax> getLargeCamParallaxes()
	{
		List<Parallax> retParallaxes = new List<Parallax>();
		for (int i = 0; i < rawParallaxes.Count; i++)
		{
			if (i < rawParallaxes.Count - 1 && rawParallaxes[i + 1].isLargeCamOverride)
			{
				retParallaxes.Add(rawParallaxes[i + 1]);
				i++;
			}
			else
			{
				retParallaxes.Add(rawParallaxes[i]);
			}
		}
		return retParallaxes;
	}

	public Texture[,] getBackgroundTextures()
	{
		return Global.mapTextures.GetValueOrDefault(backgroundPath);
	}

	public Texture[,] getBackwallTextures()
	{
		return Global.mapTextures.GetValueOrDefault(backwallPath);
	}

	public Texture[,] getForegroundTextures()
	{
		return Global.mapTextures.GetValueOrDefault(foregroundPath);
	}

	public Texture[,] getParallaxTextures(string path)
	{
		return Global.mapTextures.GetValueOrDefault(path);
	}

	public void loadLevelImages()
	{
		loadImage(backgroundPath, mirrorX);
		loadImage(backwallPath, mirrorX);
		loadImage(foregroundPath, mirrorX);
		foreach (Parallax parallax in rawParallaxes)
		{
			loadImage(parallax.path, parallax.mirrorX);
		}
	}

	public void unloadLevelImages()
	{
		unloadImage(backgroundPath);
		unloadImage(backwallPath);
		unloadImage(foregroundPath);
		foreach (Parallax parallax in rawParallaxes)
		{
			unloadImage(parallax.path);
		}
	}

	private void loadImage(string relativeImagePath, int mirrorX)
	{
		if (string.IsNullOrEmpty(relativeImagePath))
		{
			return;
		}
		string fullImagePath = Global.assetPath + "assets/" + relativeImagePath;
		if (!File.Exists(fullImagePath))
		{
			return;
		}
		Texture[,] tempTextureMDA = new Texture[50, 50];
		int maxJ = 0;
		int maxI = 0;
		Image image = new Image(fullImagePath);
		if (isMirrored && mirrorX != 0 && mirrorMapImages)
		{
			Image image2 = new Image((uint)(1 + mirrorX * 2), image.Size.Y);
			image2.Copy(image, 0u, 0u, new IntRect(0, 0, mirrorX, this.height));
			image.FlipHorizontally();
			int a = (int)image.Size.X - mirrorX;
			uint b = 0u;
			if (a < 0)
			{
				b = (uint)Math.Abs(a);
				a = 0;
			}
			image2.Copy(image, (uint)mirrorX + b, 0u, new IntRect(a, 0, mirrorX, this.height));
			image.Dispose();
			image = image2;
		}
		for (int j = 0; j <= image.Size.Y / 1024u; j++)
		{
			for (int k = 0; k <= image.Size.X / 1024u; k++)
			{
				int height = Math.Min(1024, (int)image.Size.Y - j * 1024);
				int width = Math.Min(1024, (int)image.Size.X - k * 1024);
				if (width != 0 && height != 0)
				{
					Image image3 = new Image((uint)width, (uint)height);
					image3.Copy(image, 0u, 0u, new IntRect(k * 1024, j * 1024, width, height));
					Texture texture = new Texture(image3);
					tempTextureMDA[j, k] = texture;
					maxI = Math.Max(j + 1, maxI);
					maxJ = Math.Max(k + 1, maxJ);
				}
			}
		}
		image.Dispose();
		if (maxI <= 0 || maxJ <= 0)
		{
			return;
		}
		Texture[,] textureMDA = new Texture[maxI, maxJ];
		for (int i = 0; i < maxI; i++)
		{
			for (int l = 0; l < maxJ; l++)
			{
				textureMDA[i, l] = tempTextureMDA[i, l];
			}
		}
		Global.mapTextures[relativeImagePath] = tempTextureMDA;
	}

	private void unloadImage(string name)
	{
		if (!string.IsNullOrEmpty(name) && Global.mapTextures.ContainsKey(name))
		{
			Global.mapTextures.Remove(name);
		}
	}

	public string getFolderPath()
	{
		List<string> pieces = path.Split('/').ToList();
		pieces.Pop();
		return string.Join('/', pieces);
	}

	public bool is1v1()
	{
		return name.EndsWith("1v1");
	}

	public bool isTraining()
	{
		return name == "training";
	}

	public bool isMedium()
	{
		return name.EndsWith("_md");
	}

	public string getMusicKey(List<Player> players)
	{
		if (name == "japetribute_1v1")
		{
			return "japetribute_1v1";
		}
		if (isCustomMap)
		{
			return name;
		}
		if (name == "dopplerlab_1v1")
		{
			return "goliath";
		}
		if (name == "zerovirus_1v1")
		{
			return "x_vs_zero_x5";
		}
		if (players.Count == 2 && is1v1() && ((players[0].isZero && players[1].isX) || (players[0].isX && players[1].isZero)))
		{
			return "x_vs_zero_x5";
		}
		if (players.Count == 2 && is1v1() && (players[0].is1v1MaverickFakeZero() || players[1].is1v1MaverickFakeZero()))
		{
			return "x_vs_zero";
		}
		if (players.Count == 2 && is1v1() && (players[0].isNon1v1MaverickSigma() || players[1].isNon1v1MaverickSigma()))
		{
			if (players[0].isSigma1AndSigma() || players[1].isSigma1AndSigma())
			{
				return "sigmabattle";
			}
			if (players[0].isSigma2AndSigma() || players[1].isSigma2AndSigma())
			{
				return "sigmabattle2";
			}
			return "sigmabattle3";
		}
		if (players.Count == 2 && is1v1() && (players[0].is1v1MaverickX1() || players[1].is1v1MaverickX1()))
		{
			return "bossroom";
		}
		if (players.Count == 2 && is1v1() && (players[0].is1v1MaverickX2() || players[1].is1v1MaverickX2()))
		{
			return "boss2";
		}
		if (players.Count == 2 && is1v1() && (players[0].is1v1MaverickX3() || players[1].is1v1MaverickX3()))
		{
			return "boss3";
		}
		if (players.Count == 2 && name == "highway_1v1" && (players[0].isVile || players[1].isVile))
		{
			return "vile";
		}
		if (name == "centralcomputer_1v1")
		{
			return "boss2";
		}
		if (name == "forest2" || name == "forest3")
		{
			return "forest";
		}
		if (name == "powerplant2")
		{
			return "powerplant";
		}
		if (name == "giantdam2")
		{
			return "giantdam";
		}
		if (name.Contains("sigma4"))
		{
			return "bossroom";
		}
		return Helpers.removeMapSuffix(name);
	}

	// This code is for character based win themes, very old, can be improved, uses placeholder names.

	/*
	public string getWinTheme(bool isTeamMode, Player player)
	{
		String winTheme = "win";

		// General win themes used only for team modes.

		if (isTeamMode) 
		{
			if (name.Contains("xhunter1") || name.Contains("deepseabase") || name.Contains("maverickfactory") || name.Contains("robotjunkyard") || name.Contains("volcaniczone") || name.Contains("dinosaurtank") || name.Contains("centralcomputer") || name.Contains("crystalmine") || name.Contains("desertbase") || name.Contains("weathercontrol"))
			{
				winTheme = "win_x2";
			}
			if (name.Contains("hunterbase") || name.Contains("giantdam") || name.Contains("weaponsfactory") || name.Contains("frozentown") || name.Contains("aircraftcarrier") || name.Contains("powercenter") || name.Contains("shipyard") || name.Contains("quarry") || name.Contains("safaripark") || name.Contains("dopplerlab"))
			{
				winTheme = "win_x3";
			}
		}
		else 
		{
			if (player.isX) 
			{
				winTheme = "win_x";
			}
			else if (player.isZero) 
			{
				winTheme = "win_zero";
			}
			else if (player.isVile) 
			{
				winTheme = "win_vile";
			}
			else if (player.isAxl) 
			{
				winTheme = "win_axl";
			}
			else if (player.isSigma) 
			{
				winTheme = "win_sigma";
			}
		}
		return winTheme;
	}
	*/

	public string getWinTheme()
	{
		if (name.Contains("xhunter1") || name.Contains("deepseabase") || name.Contains("maverickfactory") || name.Contains("robotjunkyard") || name.Contains("volcaniczone") || name.Contains("dinosaurtank") || name.Contains("centralcomputer") || name.Contains("crystalmine") || name.Contains("desertbase") || name.Contains("weathercontrol"))
		{
			return "win_x2";
		}
		if (name.Contains("hunterbase") || name.Contains("giantdam") || name.Contains("weaponsfactory") || name.Contains("frozentown") || name.Contains("aircraftcarrier") || name.Contains("powercenter") || name.Contains("shipyard") || name.Contains("quarry") || name.Contains("safaripark") || name.Contains("dopplerlab"))
		{
			return "win_x3";
		}

		return "win";
	}

	public Texture getMapThumbnail()
	{
		if (!Global.textures.ContainsKey(thumbnailPath))
		{
			Global.textures[thumbnailPath] = new Texture(thumbnailPath);
		}
		return Global.textures[thumbnailPath];
	}

	public string getThumbnailPath(string name)
	{
		return Global.assetPath + "assets/maps_shared/thumbnails/" + name + ".png";
	}

	public bool canChangeMirror(string gameMode)
	{
		if (supportedGameModesToMirrorSupport[gameMode].mirrored != supportedGameModesToMirrorSupport[gameMode].nonMirrored)
		{
			return false;
		}
		if (supportsMirrored)
		{
			return !mirroredOnly;
		}
		return false;
	}
}
