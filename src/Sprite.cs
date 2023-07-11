using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SFML.Graphics;

namespace MMXOnline;

public class Sprite
{
	public string name;

	public string customMapName;

	public List<Collider> hitboxes;

	public int loopStartFrame;

	public List<Frame> frames;

	public string alignment;

	public float alignOffX;

	public float alignOffY;

	public string spritesheetPath;

	public string wrapMode;

	public bool freeForPool;

	public Texture bitmap;

	public Texture[][]xArmorBitmap;

	public Texture[][]xArmorBitmapAlt;

	public Texture axlArmBitmap;

	public bool isXSprite;

	public float time;

	public int frameIndex;

	public float frameSpeed = 1f;

	public float frameTime;

	public float animTime;

	public int loopCount;

	public bool visible = true;

	public bool reversed;

	public List<Trail> lastFiveTrailDraws = new List<Trail>();

	public List<Trail> lastTwoBkTrailDraws = new List<Trail>();

	public Sprite(Texture texture)
	{
		bitmap = texture;
		frames = new List<Frame>();
		hitboxes = new List<Collider>();
	}

	public Sprite(string spriteJsonStr, string name, string customMapName)
	{
		dynamic spriteJson = JsonConvert.DeserializeObject(spriteJsonStr);
		this.name = name;
		this.customMapName = customMapName;
		alignment = Convert.ToString(spriteJson.alignment);
		alignOffX = Convert.ToInt32(spriteJson.alignOffX);
		alignOffY = Convert.ToInt32(spriteJson.alignOffY);
		wrapMode = Convert.ToString(spriteJson.wrapMode);
		loopStartFrame = Convert.ToInt32(spriteJson.loopStartFrame);
		spritesheetPath = Path.GetFileName(Convert.ToString(spriteJson.spritesheetPath));
		if (!string.IsNullOrEmpty(customMapName))
		{
			spritesheetPath = customMapName + ":" + spritesheetPath;
		}
		string textureName = Path.GetFileNameWithoutExtension(spritesheetPath);
		try {
			bitmap = Global.textures[textureName];
		} catch (Exception exception) {
			exception.Data["UserMessage"] += "Error loading sprite file.";
			exception.Data["UserMessage"] += "\nTexture file '" + textureName + "' not found.";

			exception.Data["UserMessage"] += "\n\nSprite JSON name: '" + name + "'";

			throw;
		}
		if (textureName == "XDefault") {
			isXSprite = true;

			xArmorBitmap = new Texture[][]{
				new Texture[14],
				new Texture[14],
				new Texture[14],
				new Texture[14]
			};
			xArmorBitmapAlt = new Texture[][]{
				new Texture[14],
				new Texture[14],
				new Texture[14],
				new Texture[14]
			};
			// Light Armor
			xArmorBitmap[(int)ArmorP.Boots][0] = Global.textures["XBoots"];
			xArmorBitmap[(int)ArmorP.Body][0] = Global.textures["XBody"];
			xArmorBitmap[(int)ArmorP.Helm][0] = Global.textures["XHelmet"];
			xArmorBitmap[(int)ArmorP.Arm][0] = Global.textures["XArm"];
			// Giga Armor
			xArmorBitmap[(int)ArmorP.Boots][1] = Global.textures["XBoots2"];
			xArmorBitmap[(int)ArmorP.Body][1] = Global.textures["XBody2"];
			xArmorBitmap[(int)ArmorP.Helm][1] = Global.textures["XHelmet2"];
			xArmorBitmap[(int)ArmorP.Arm][1] = Global.textures["XArm2"];
			// Max Armor
			xArmorBitmap[(int)ArmorP.Boots][2] = Global.textures["XBoots3"];
			xArmorBitmap[(int)ArmorP.Body][2] = Global.textures["XBody3"];
			xArmorBitmap[(int)ArmorP.Helm][2] = Global.textures["XHelmet3"];
			xArmorBitmap[(int)ArmorP.Arm][2] = Global.textures["XArm3"];
			// Xtreme Armor
			xArmorBitmap[(int)ArmorP.Boots][13] = Global.textures["XBoots14"];
			xArmorBitmap[(int)ArmorP.Body][13] = Global.textures["XBody14"];
			xArmorBitmap[(int)ArmorP.Helm][13] = Global.textures["XHelmet14"];
			xArmorBitmap[(int)ArmorP.Arm][13] = Global.textures["XArm14"];
			// Force Armor
			xArmorBitmap[(int)ArmorP.Boots][3] = Global.textures["XBoots4"];
			xArmorBitmap[(int)ArmorP.Body][3] = Global.textures["XBody4"];
			xArmorBitmap[(int)ArmorP.Helm][3] = Global.textures["XHelmet4"];
			xArmorBitmap[(int)ArmorP.Arm][3] = Global.textures["XArm4"];
			// Force Armor alt
			//xArmorBitmapAlt[(int)ArmorP.Arm][3] = Global.textures["XArm4Alt"];
		}
		if (textureName == "axl")
		{
			axlArmBitmap = Global.textures["axlArm"];
		}
		frames = new List<Frame>();
		hitboxes = new List<Collider>();
		foreach (dynamic hitboxJson in (JArray)spriteJson["hitboxes"])
		{
			float width2 = (float)Convert.ToDouble(hitboxJson["width"]);
			float height2 = (float)Convert.ToDouble(hitboxJson["height"]);
			float offsetX2 = (float)Convert.ToDouble(hitboxJson["offset"]["x"]);
			float offsetY2 = (float)Convert.ToDouble(hitboxJson["offset"]["y"]);
			bool isTrigger2 = Convert.ToBoolean(hitboxJson["isTrigger"]);
			int flag2 = Convert.ToInt32(hitboxJson["flag"]);
			string hitboxName2 = Convert.ToString(hitboxJson["name"]);
			Collider hitbox2 = new Collider(new List<Point>
			{
				new Point(0f, 0f),
				new Point(0f + width2, 0f),
				new Point(0f + width2, 0f + height2),
				new Point(0f, 0f + height2)
			}, isTrigger2 ? true : false, null, isClimbable: false, isStatic: false, (HitboxFlag)flag2, new Point(offsetX2, offsetY2))
			{
				name = hitboxName2,
				originalSprite = this.name
			};
			hitboxes.Add(hitbox2);
		}
		foreach (dynamic frameJson in (JArray)spriteJson["frames"])
		{
			float x1 = (float)Convert.ToDouble(frameJson["rect"]["topLeftPoint"]["x"]);
			float y1 = (float)Convert.ToDouble(frameJson["rect"]["topLeftPoint"]["y"]);
			float x2 = (float)Convert.ToDouble(frameJson["rect"]["botRightPoint"]["x"]);
			float y2 = (float)Convert.ToDouble(frameJson["rect"]["botRightPoint"]["y"]);
			float duration = (float)Convert.ToDouble(frameJson["duration"]);
			float offsetX = (float)Convert.ToDouble(frameJson["offset"]["x"]);
			float offsetY = (float)Convert.ToDouble(frameJson["offset"]["y"]);
			Frame frame = new Frame(new Rect(x1, y1, x2, y2), duration, new Point(offsetX, offsetY));
			if (frameJson["POIs"] != null)
			{
				dynamic poisJson = frameJson["POIs"];
				for (int j = 0; j < poisJson.Count; j++)
				{
					float poiX = (float)Convert.ToDouble(poisJson[j]["x"]);
					float poiY = (float)Convert.ToDouble(poisJson[j]["y"]);
					string tags = Convert.ToString(poisJson[j]["tags"]);
					if (tags == "h" || (name.Contains("zero_") && string.IsNullOrEmpty(tags)))
					{
						frame.headPos = new Point(poiX, poiY);
						continue;
					}
					frame.POIs.Add(new Point(poiX, poiY));
					frame.POITags.Add(tags);
				}
			}
			if (frameJson["hitboxes"] != null)
			{
				JArray hitboxFramesJson = frameJson["hitboxes"];
				for (int i = 0; i < hitboxFramesJson.Count; i++)
				{
					dynamic hitboxFrameJson = hitboxFramesJson[i];
					float width = (float)Convert.ToDouble(hitboxFrameJson["width"]);
					float height = (float)Convert.ToDouble(hitboxFrameJson["height"]);
					bool isTrigger = Convert.ToBoolean(hitboxFrameJson["isTrigger"]);
					int flag = Convert.ToInt32(hitboxFrameJson["flag"]);
					float offsetX3 = (float)Convert.ToDouble(hitboxFrameJson["offset"]["x"]);
					float offsetY3 = (float)Convert.ToDouble(hitboxFrameJson["offset"]["y"]);
					string hitboxName = Convert.ToString(hitboxFrameJson["name"]);
					Collider hitbox = new Collider(new List<Point>
					{
						new Point(0f, 0f),
						new Point(0f + width, 0f),
						new Point(0f + width, 0f + height),
						new Point(0f, 0f + height)
					}, isTrigger ? true : false, null, isClimbable: false, isStatic: false, (HitboxFlag)flag, new Point(offsetX3, offsetY3))
					{
						name = hitboxName,
						originalSprite = this.name
					};
					frame.hitboxes.Add(hitbox);
				}
			}
			frames.Add(frame);
		}
	}

	public bool update()
	{
		frameTime += Global.spf * frameSpeed;
		animTime += Global.spf * frameSpeed;
		time += Global.spf;
		Frame currentFrame = getCurrentFrame();
		if (currentFrame != null && frameTime >= currentFrame.duration && (!(wrapMode == "once") || frameIndex != frames.Count - 1))
		{
			frameTime = 0f;
			frameIndex++;
			if (frameIndex >= frames.Count)
			{
				frameIndex = loopStartFrame;
				animTime = 0f;
				loopCount++;
			}
			return true;
		}
		return false;
	}

	public void overrideSprite(Sprite overrideSprite) {
		try {
			for (int i = 0; i < overrideSprite.frames.Count; i++) {
				frames[i].rect = overrideSprite.frames[i].rect;
				frames[i].offset = overrideSprite.frames[i].offset;
			} 
			spritesheetPath = overrideSprite.spritesheetPath;
			string textureName = Path.GetFileNameWithoutExtension(spritesheetPath);
			bitmap = Global.textures[textureName];
		} catch (Exception exception) {
			exception.Data["UserMessage"] += "Error replacing sprite file.";
			exception.Data["UserMessage"] += "\nData mismatch between original sprite and override one.";

			exception.Data["UserMessage"] += "\n\nSprite JSON name: '" + overrideSprite.name + "'";

			throw;
		}
	}

	public void restart()
	{
		frameIndex = 0;
		frameTime = 0f;
		animTime = 0f;
	}

	public Point getAlignOffset(int frameIndex, int flipX, int flipY)
	{
		Frame frame = frames[frameIndex];
		Rect rect = frame.rect;
		Point offset = frame.offset;
		return getAlignOffsetHelper(rect, offset, flipX, flipY);
	}

	public void drawToHUD(int frameIndex, float x, float y, float alpha = 1f)
	{
		if (frames.InRange(frameIndex))
		{
			Frame currentFrame = frames[frameIndex];
			frameTime = 0f;
			float cx = 0f;
			float cy = 0f;
			if (alignment == "topleft")
			{
				cx = 0f;
				cy = 0f;
			}
			else if (alignment == "topmid")
			{
				cx = 0.5f;
				cy = 0f;
			}
			else if (alignment == "topright")
			{
				cx = 1f;
				cy = 0f;
			}
			else if (alignment == "midleft")
			{
				cx = 0f;
				cy = 0.5f;
			}
			else if (alignment == "center")
			{
				cx = 0.5f;
				cy = 0.5f;
			}
			else if (alignment == "midright")
			{
				cx = 1f;
				cy = 0.5f;
			}
			else if (alignment == "botleft")
			{
				cx = 0f;
				cy = 1f;
			}
			else if (alignment == "botmid")
			{
				cx = 0.5f;
				cy = 1f;
			}
			else if (alignment == "botright")
			{
				cx = 1f;
				cy = 1f;
			}
			cx *= currentFrame.rect.w();
			cy *= currentFrame.rect.h();
			cx += alignOffX - currentFrame.offset.x;
			cy += alignOffY - currentFrame.offset.y;
			DrawWrappers.DrawTextureHUD(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x - cx, y - cy, alpha);
		}
	}

	public void draw(
		int frameIndex,
		float x, float y,
		int flipX, int flipY,
		HashSet<RenderEffectType> renderEffects,
		float alpha, float scaleX, float scaleY, long zIndex,
		List<ShaderWrapper> shaders = null, float angle = 0f,
		Actor actor = null, bool useFrameOffsets = false,
		List<ShaderWrapper>[] armorShaders = null
	) {
		if (!visible || (actor != null && !actor.shouldDraw()))
		{
			return;
		}
		int[] armors = null;
		bool drawAxlArms = true;
		bool hyperBusterReady = false;
		bool isUPX = false;
		bool isUltX = false;
		Character character = actor as Character;
		if (character != null)
		{
			if (character.isInvisibleBS.getValue() && !Global.shaderWrappers.ContainsKey("invisible"))
			{
				alpha = 0.25f;
			}
			if (character.player.isX)
			{
				armors = new int[4]
				{
					character.player.bootsArmorNum,
					character.player.bodyArmorNum,
					character.player.helmetArmorNum,
					character.player.armArmorNum
				};
			}
			if (character.flattenedTime > 0f)
			{
				scaleY = 0.5f;
			}
			if (character.player.isAxl && character.player.axlWeapon != null)
			{
				drawAxlArms = !character.player.axlWeapon.isTwoHanded(includeDoubleBullet: true);
			}
			isUPX = character.player.isX && (character.isHyperXBS.getValue() || (character.sprite.name == "mmx_revive" && character.frameIndex > 3));
			isUltX = character.player.isX && character.hasUltimateArmorBS.getValue();
		}
		if (name == "mmx_unpo_grab" || name == "mmx_unpo_grab2")
		{
			zIndex = -1000000L;
		}
		Frame currentFrame = getCurrentFrame(frameIndex);
		if (currentFrame == null)
		{
			return;
		}
		float cx = 0f;
		float cy = 0f;
		if (alignment == "topleft")
		{
			cx = 0f;
			cy = 0f;
		}
		else if (alignment == "topmid")
		{
			cx = 0.5f;
			cy = 0f;
		}
		else if (alignment == "topright")
		{
			cx = 1f;
			cy = 0f;
		}
		else if (alignment == "midleft")
		{
			cx = 0f;
			cy = 0.5f;
		}
		else if (alignment == "center")
		{
			cx = 0.5f;
			cy = 0.5f;
		}
		else if (alignment == "midright")
		{
			cx = 1f;
			cy = 0.5f;
		}
		else if (alignment == "botleft")
		{
			cx = 0f;
			cy = 1f;
		}
		else if (alignment == "botmid")
		{
			cx = 0.5f;
			cy = 1f;
		}
		else if (alignment == "botright")
		{
			cx = 1f;
			cy = 1f;
		}
		cx *= currentFrame.rect.w();
		cy *= currentFrame.rect.h();
		cx += alignOffX;
		cy += alignOffY;
		if (scaleY == -1f && (actor is MagnaCentipede || name.Contains("magnac_teleport") || name.Contains("magnac_notail_teleport")))
		{
			cy -= 50f;
		}
		if (flipY == -1 && actor is Character chara && chara.player != null && chara.player.isZero) {
			cy -= chara.reversedGravityOffset;
		}
		cx = MathF.Floor(cx);
		cy = MathF.Floor(cy);
		float frameOffsetX = 0f;
		float frameOffsetY = 0f;
		if (useFrameOffsets)
		{
			frameOffsetX = currentFrame.offset.x * (float)flipX;
			frameOffsetY = currentFrame.offset.y * (float)flipY;
		}
		if (shaders == null)
		{
			shaders = new List<ShaderWrapper>();
		}

		if (armorShaders == null) armorShaders = new List<ShaderWrapper>[4];
		for (int i = 0; i < 4; i++) {
			if (armorShaders[i] == null) armorShaders[i] = new List<ShaderWrapper>();
		}

		if (renderEffects != null)
		{
			ShaderWrapper shader = null;
			if (renderEffects.Contains(RenderEffectType.Hit))
			{
				shader = Global.shaderWrappers.GetValueOrDefault("hit");
				if (shaders.Count > 1)
				{
					shaders.RemoveAt(1);
				}
				for (int i = 0; i < 4; i++) {
					if (armorShaders[i].Count > 1) armorShaders[i].RemoveAt(1);
				}
			}
			else if (renderEffects.Contains(RenderEffectType.BlueCharge))
			{
				shader = Global.shaderWrappers.GetValueOrDefault("bluecharge");
			}
			else if (renderEffects.Contains(RenderEffectType.YellowCharge))
			{
				shader = Global.shaderWrappers.GetValueOrDefault("yellowcharge");
			}
			else if (renderEffects.Contains(RenderEffectType.Flash))
			{
				shader = Global.shaderWrappers.GetValueOrDefault("flash");
			}
			else if (renderEffects.Contains(RenderEffectType.StockedCharge))
			{
				shader = Global.shaderWrappers.GetValueOrDefault("stockedcharge");
			}
			else if (renderEffects.Contains(RenderEffectType.StockedChargeLv2))
			{
				shader = Global.shaderWrappers.GetValueOrDefault("stockedchargelv2");
			}
			else if (renderEffects.Contains(RenderEffectType.StockedSaber))
			{
				shader = Global.shaderWrappers.GetValueOrDefault("stockedsaber");
			}
			else if (renderEffects.Contains(RenderEffectType.InvisibleFlash) && alpha == 1f)
			{
				shader = Global.shaderWrappers.GetValueOrDefault("invisible");
				shader?.SetUniform("alpha", 0.5f - MathF.Sin(Global.level.time * 5f) * 0.25f);
			}
			else if (renderEffects.Contains(RenderEffectType.StealthModeBlue))
			{
				shader = Global.shaderWrappers.GetValueOrDefault("stealthmode_blue");
			}
			else if (renderEffects.Contains(RenderEffectType.StealthModeRed))
			{
				shader = Global.shaderWrappers.GetValueOrDefault("stealthmode_red");
			}
			if (shader != null)
			{
				shaders.Add(shader);
				for (int i = 0; i < 4; i++) {
					armorShaders[i].Add(shader);
				}
			}
			if (renderEffects.Contains(RenderEffectType.Shake))
			{
				frameOffsetX += Helpers.randomRange(-1, 1);
				frameOffsetY += Helpers.randomRange(-1, 1);
			}
		}
		float xDirArg = (float)flipX * scaleX;
		float yDirArg = (float)flipY * scaleY;
		Texture bitmap = this.bitmap;
		if (renderEffects != null && !renderEffects.Contains(RenderEffectType.Invisible))
		{
			if (renderEffects.Contains(RenderEffectType.BlueShadow) && alpha >= 1f)
			{
				ShaderWrapper blueShader = Global.shaderWrappers.GetValueOrDefault("outline_blue");
				if (blueShader != null)
				{
					DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX - 1f, y + frameOffsetY, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, new List<ShaderWrapper> { blueShader });
					DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX + 1f, y + frameOffsetY, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, new List<ShaderWrapper> { blueShader });
					DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX, y + frameOffsetY - 1f, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, new List<ShaderWrapper> { blueShader });
					DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX, y + frameOffsetY + 1f, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, new List<ShaderWrapper> { blueShader });
				}
			}
			else if (renderEffects.Contains(RenderEffectType.RedShadow) && alpha >= 1f)
			{
				ShaderWrapper redShader = Global.shaderWrappers.GetValueOrDefault("outline_red");
				if (redShader != null)
				{
					DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX - 1f, y + frameOffsetY, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, new List<ShaderWrapper> { redShader });
					DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX + 1f, y + frameOffsetY, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, new List<ShaderWrapper> { redShader });
					DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX, y + frameOffsetY - 1f, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, new List<ShaderWrapper> { redShader });
					DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX, y + frameOffsetY + 1f, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, new List<ShaderWrapper> { redShader });
				}
			}
			else if (renderEffects.Contains(RenderEffectType.GreenShadow) && alpha >= 1f)
			{
				ShaderWrapper greenShader = Global.shaderWrappers.GetValueOrDefault("outline_green");
				if (greenShader != null)
				{
					DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX - 1f, y + frameOffsetY, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, new List<ShaderWrapper> { greenShader });
					DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX + 1f, y + frameOffsetY, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, new List<ShaderWrapper> { greenShader });
					DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX, y + frameOffsetY - 1f, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, new List<ShaderWrapper> { greenShader });
					DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX, y + frameOffsetY + 1f, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, new List<ShaderWrapper> { greenShader });
				}
			}
			if ((name == "boomerk_dash" || name == "boomerk_bald_dash") && (animTime > 0.01f || frameIndex > 0))
			{
				if (Global.isOnFrameCycle(4))
				{
					Trail trail4 = lastTwoBkTrailDraws.ElementAtOrDefault(5);
					if (trail4 != null)
					{
						trail4.action(trail4.time);
						trail4.time -= Global.spf;
					}
				}
				else
				{
					Trail trail3 = lastTwoBkTrailDraws.ElementAtOrDefault(9);
					if (trail3 != null)
					{
						trail3.action(trail3.time);
						trail3.time -= Global.spf;
					}
				}
				List<ShaderWrapper> shaderList3 = new List<ShaderWrapper>();
				if (Global.shaderWrappers.ContainsKey("boomerkTrail"))
				{
					ShaderWrapper boomerkTrail = Global.shaderWrappers["boomerkTrail"];
					boomerkTrail.SetUniform("paletteTexture", Global.textures["boomerkTrailPalette"]);
					shaderList3.Add(boomerkTrail);
				}
				if (lastTwoBkTrailDraws.Count > 10)
				{
					lastTwoBkTrailDraws.PopFirst();
				}
				lastTwoBkTrailDraws.Add(new Trail
				{
					action = delegate
					{
						DrawWrappers.DrawTexture(bitmap, frames[1].rect.x1, frames[1].rect.y1, frames[1].rect.w(), frames[1].rect.h(), x + frameOffsetX, y + frameOffsetY, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, shaderList3);
					},
					time = 0.25f
				});
			}
			else
			{
				lastTwoBkTrailDraws.Clear();
			}
			if (renderEffects.Contains(RenderEffectType.Trail))
			{
				for (int j = lastFiveTrailDraws.Count - 1; j >= 0; j--) {
					Trail trail2 = lastFiveTrailDraws[j];
					trail2.action(trail2.time);
					trail2.time -= Global.spf;
				}
				List<ShaderWrapper> shaderList2 = new List<ShaderWrapper>();
				if (Global.shaderWrappers.ContainsKey("trail")) {
					shaderList2.Add(Global.shaderWrappers["trail"]);
				}
				if (lastFiveTrailDraws.Count > 5) {
					lastFiveTrailDraws.PopFirst();
				}
				lastFiveTrailDraws.Add(new Trail {
					action = delegate {
						DrawWrappers.DrawTexture(
							bitmap,
							currentFrame.rect.x1, currentFrame.rect.y1,
							currentFrame.rect.w(), currentFrame.rect.h(),
							x + frameOffsetX, y + frameOffsetY,
							zIndex, cx, cy, xDirArg, yDirArg,
							angle, alpha, shaderList2
						);
					},
					time = 0.5f
				});
			}
			if (renderEffects.Contains(RenderEffectType.SpeedDevilTrail) && character != null && Global.shaderWrappers.ContainsKey("speedDevilTrail"))
			{
				for (int i = character.lastFiveTrailDraws.Count - 1; i >= 0; i--)
				{
					Trail trail = character.lastFiveTrailDraws[i];
					if (character.isDashing)
					{
						trail.action(trail.time);
					}
					trail.time -= Global.spf;
					if (trail.time <= 0f)
					{
						character.lastFiveTrailDraws.RemoveAt(i);
					}
				}
				List<ShaderWrapper> shaderList = new List<ShaderWrapper>();
				ShaderWrapper speedDevilShader = character.player.speedDevilShader;//Helpers.cloneShaderSafe("speedDevilTrail");
				shaderList.Add(speedDevilShader);
				if (character.lastFiveTrailDraws.Count > 1)
				{
					character.lastFiveTrailDraws.PopFirst();
				}
				character.lastFiveTrailDraws.Add(new Trail
				{
					action = delegate(float time)
					{
						speedDevilShader?.SetUniform("alpha", time * 2f);
						DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX, y + frameOffsetY, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, shaderList);
					},
					time = 0.125f
				});
			}
		}
		float extraYOff = 0f;
		if (isUltX)
		{
			bitmap = Global.textures["XUltimate"];
			extraYOff = 3f;
			armors = null;
		}
		if (isUPX)
		{
			bitmap = Global.textures["XUP"];
		}
		DrawWrappers.DrawTexture(bitmap, currentFrame.rect.x1, currentFrame.rect.y1 - extraYOff, currentFrame.rect.w(), currentFrame.rect.h() + extraYOff, x + frameOffsetX, y + frameOffsetY - extraYOff, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, shaders);
		if (isUPX)
		{
			List<ShaderWrapper> upShaders = new List<ShaderWrapper>(shaders);
			if (Global.isOnFrameCycle(5) && Global.shaderWrappers.ContainsKey("hit"))
			{
				upShaders.Add(Global.shaderWrappers["hit"]);
			}
			DrawWrappers.DrawTexture(Global.textures["XUPGlow"], currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX, y + frameOffsetY, zIndex, cx, cy, xDirArg, yDirArg, angle, alpha, upShaders);
		}
		if (armors != null && isXSprite)
		{
			bool num = needsX3BusterCorrection();
			float xOff = 0f;
			float extraW = 0f;
			float flippedExtraW = 0f;
			if (num)
			{
				if (name.Contains("mmx_wall_slide_shoot"))
				{
					flippedExtraW = 5f;
					extraW = flippedExtraW;
					xOff = (0f - flippedExtraW) * (float)flipX;
				}
				else
				{
					extraW = 5f;
				}
			}
			if (hyperBusterReady && Global.isOnFrameCycle(5) && Global.shaderWrappers.ContainsKey("hit"))
			{
				armorShaders[(int)ArmorP.Arm].Add(Global.shaderWrappers["hit"]);
			}
			if (armors[2] > 0 && armors[2] < 15) {
				DrawWrappers.DrawTexture(
					xArmorBitmap[2][armors[2]-1],
					currentFrame.rect.x1, currentFrame.rect.y1-1,
					currentFrame.rect.w(), currentFrame.rect.h()+1,
					x + frameOffsetX, y + frameOffsetY - 1,
					zIndex, cx, cy, xDirArg, yDirArg,
					angle, alpha,
					armorShaders[2]
				);
			}
			if (armors[0] > 0 && armors[0] < 15) {
				DrawWrappers.DrawTexture(
					xArmorBitmap[0][armors[0]-1],
					currentFrame.rect.x1, currentFrame.rect.y1,
					currentFrame.rect.w(), currentFrame.rect.h(),
					x + frameOffsetX, y + frameOffsetY,
					zIndex, cx, cy, xDirArg, yDirArg,
					angle, alpha,
					armorShaders[0]
				);
			}
			if (armors[1] > 0 && armors[1] < 15) {
				DrawWrappers.DrawTexture(
					xArmorBitmap[1][armors[1]-1],
					currentFrame.rect.x1, currentFrame.rect.y1,
					currentFrame.rect.w(), currentFrame.rect.h(),
					x + frameOffsetX, y + frameOffsetY,
					zIndex, cx, cy,
					xDirArg, yDirArg,
					angle, alpha,
					armorShaders[1]
				);
			}
			if (armors[3] > 0 && armors[3] < 15) {
				DrawWrappers.DrawTexture(
					xArmorBitmap[3][armors[3]-1],
					currentFrame.rect.x1 - flippedExtraW, currentFrame.rect.y1,
					currentFrame.rect.w() + extraW,
					currentFrame.rect.h(), x + frameOffsetX + xOff, y + frameOffsetY,
					zIndex, cx, cy,
					xDirArg, yDirArg,
					angle, alpha,
					armorShaders[3]
				);
			}
		}
		if (axlArmBitmap != null && drawAxlArms)
		{
			DrawWrappers.DrawTexture(axlArmBitmap, currentFrame.rect.x1, currentFrame.rect.y1, currentFrame.rect.w(), currentFrame.rect.h(), x + frameOffsetX, y + frameOffsetY, zIndex, cx, cy, xDirArg, yDirArg, 0f, alpha, shaders);
		}
	}

	public bool needsX3BusterCorrection()
	{
		if (!name.Contains("mmx_shoot") && !name.Contains("mmx_run_shoot") && !name.Contains("mmx_fall_shoot") && !name.Contains("mmx_jump_shoot") && !name.Contains("mmx_dash_shoot") && !name.Contains("mmx_ladder_shoot") && !name.Contains("mmx_wall_slide_shoot") && !name.Contains("mmx_up_dash_shoot"))
		{
			return name.Contains("mmx_wall_kick_shoot");
		}
		return true;
	}

	public Frame getCurrentFrame(int frameIndex = -1)
	{
		if (frameIndex == -1)
		{
			frameIndex = this.frameIndex;
		}
		if (reversed)
		{
			frameIndex = frames.Count - 1 - frameIndex;
		}
		if (frameIndex < 0 || frameIndex >= frames.Count)
		{
			return null;
		}
		return frames[frameIndex];
	}

	public bool isAnimOver()
	{
		if (frameIndex != frames.Count - 1 || !(frameTime >= getCurrentFrame().duration))
		{
			return loopCount > 0;
		}
		return true;
	}

	public float getAnimLength()
	{
		float total = 0f;
		foreach (Frame frame in frames)
		{
			total += frame.duration;
		}
		return total;
	}

	public Sprite clone()
	{
		Sprite clonedSprite = (Sprite)MemberwiseClone();
		clonedSprite.lastFiveTrailDraws = new List<Trail>();
		clonedSprite.hitboxes = new List<Collider>();
		foreach (Collider collider in hitboxes)
		{
			clonedSprite.hitboxes.Add(collider.clone());
		}
		clonedSprite.frames = new List<Frame>();
		foreach (Frame frame in frames)
		{
			clonedSprite.frames.Add(frame.clone());
		}
		return clonedSprite;
	}

	public Point getAlignOffsetHelper(Rect rect, Point offset, int? flipX, int? flipY)
	{
		flipX = flipX ?? 1;
		flipY = flipY ?? 1;
		float w = rect.w();
		float h = rect.h();
		float halfW = w * 0.5f;
		float halfH = h * 0.5f;
		halfW = ((!(flipX > 0)) ? ((float)MathF.Ceiling(halfW)) : ((float)MathF.Floor(halfW)));
		halfH = ((!(flipY > 0)) ? ((float)MathF.Ceiling(halfH)) : ((float)MathF.Floor(halfH)));
		float x = 0f;
		float y = 0f;
		if (alignment == "topleft")
		{
			x = ((flipX == -1) ? (0f - w) : 0f);
			y = 0f;
		}
		else if (alignment == "topmid")
		{
			x = 0f - halfW;
			y = 0f;
		}
		else if (alignment == "topright")
		{
			x = ((flipX == -1) ? 0f : (0f - w));
			y = 0f;
		}
		else if (alignment == "midleft")
		{
			x = ((flipX == -1) ? (0f - w) : 0f);
			y = 0f - halfH;
		}
		else if (alignment == "center")
		{
			x = 0f - halfW;
			y = 0f - halfH;
		}
		else if (alignment == "midright")
		{
			x = ((flipX == -1) ? 0f : (0f - w));
			y = 0f - halfH;
		}
		else if (alignment == "botleft")
		{
			x = ((flipX == -1) ? (0f - w) : 0f);
			y = 0f - h;
		}
		else if (alignment == "botmid")
		{
			x = 0f - halfW;
			y = 0f - h;
		}
		else if (alignment == "botright")
		{
			x = ((flipX == -1) ? 0f : (0f - w));
			y = 0f - h;
		}
		x += alignOffX;
		y += alignOffY;
		return new Point(x + offset.x * (float)flipX.Value, y + offset.y * (float)flipY.Value);
	}
}
