using System;
using System.Collections.Generic;
using SFML.Graphics;
using SFML.System;

namespace MMXOnline;

public static class DrawWrappers
{
	public static Dictionary<long, DrawLayer> walDrawObjects = new Dictionary<long, DrawLayer>();

	public static RenderTexture pixel = new RenderTexture(1u, 1u);

	public static View hudView;

	public static Font font;

	public static List<Action> deferredTextDraws = new List<Action>();

	public const float defaultLineMargin = 2f;

	private static DrawLayer getDrawLayer(long depth)
	{
		if (!walDrawObjects.ContainsKey(depth))
		{
			walDrawObjects[depth] = new DrawLayer();
		}
		return walDrawObjects[depth];
	}

	public static void DrawLine(float x1, float y1, float x2, float y2, Color color, float thickness, long depth, bool isWorldPos = true)
	{
		if (isWorldPos && Options.main.enablePostProcessing)
		{
			x1 -= Global.level.camX;
			x2 -= Global.level.camX;
			y1 -= Global.level.camY;
			y2 -= Global.level.camY;
		}
		LineShape line = new LineShape(new Vector2f(x1, y1), new Vector2f(x2, y2), color, thickness);
		if (isWorldPos)
		{
			getDrawLayer(depth).oneOffs.Add(new DrawableWrapper(null, line));
		}
		else
		{
			drawToHUD(line);
		}
	}

	public static void DrawDebugLine(float x1, float y1, float x2, float y2, Color? color = null, float thickness = 2f)
	{
		DrawLine(x1, y1, x2, y2, color ?? Color.Red, thickness, 1000000L);
	}

	public static void DrawDebugDot(float x, float y, Color? color = null, float radius = 2f)
	{
		DrawCircle(x, y, radius, filled: true, color ?? Color.Red, 1f, 1000000L);
	}

	public static void DrawCircle(float x, float y, float radius, bool filled, Color color, float thickness, long depth, bool isWorldPos = true, Color? outlineColor = null, uint? pointCount = null)
	{
		if (isWorldPos && Options.main.enablePostProcessing)
		{
			x -= Global.level.camX;
			y -= Global.level.camY;
		}
		CircleShape circle = new CircleShape(radius);
		circle.Position = new Vector2f(x, y);
		circle.Origin = new Vector2f(radius, radius);
		if (filled)
		{
			circle.FillColor = color;
			if (outlineColor.HasValue)
			{
				circle.OutlineColor = outlineColor.Value;
				circle.OutlineThickness = thickness;
			}
		}
		else
		{
			circle.FillColor = Color.Transparent;
			circle.OutlineColor = color;
			circle.OutlineThickness = thickness;
		}
		if (pointCount.HasValue)
		{
			circle.SetPointCount(pointCount.Value);
		}
		if (isWorldPos)
		{
			getDrawLayer(depth).oneOffs.Add(new DrawableWrapper(null, circle));
		}
		else
		{
			drawToHUD(circle);
		}
	}

	public static void DrawPixel(float x, float y, Color color, long depth, bool isWorldPos = true)
	{
		if (isWorldPos && Options.main.enablePostProcessing)
		{
			x -= Global.level.camX;
			y -= Global.level.camY;
		}
		pixel.Clear(color);
		pixel.Display();
		SFML.Graphics.Sprite pixelSprite = new SFML.Graphics.Sprite(pixel.Texture);
		pixelSprite.Position = new Vector2f(x, y);
		if (isWorldPos)
		{
			getDrawLayer(depth).oneOffs.Add(new DrawableWrapper(null, pixelSprite));
		}
		else
		{
			drawToHUD(pixelSprite);
		}
	}

	public static void DrawRect(float x1, float y1, float x2, float y2, bool filled, Color color, float thickness, long depth, bool isWorldPos = true, Color? outlineColor = null)
	{
		if (isWorldPos && Options.main.enablePostProcessing)
		{
			x1 -= Global.level.camX;
			x2 -= Global.level.camX;
			y1 -= Global.level.camY;
			y2 -= Global.level.camY;
		}
		RectangleShape rect = new RectangleShape(new Vector2f(x2 - x1, y2 - y1));
		rect.Position = new Vector2f(x1, y1);
		if (filled)
		{
			rect.FillColor = color;
			if (outlineColor.HasValue)
			{
				rect.OutlineColor = outlineColor.Value;
				rect.OutlineThickness = thickness;
			}
		}
		else
		{
			rect.FillColor = Color.Transparent;
			rect.OutlineColor = color;
			rect.OutlineThickness = thickness;
		}
		if (isWorldPos)
		{
			getDrawLayer(depth).oneOffs.Add(new DrawableWrapper(null, rect));
		}
		else
		{
			drawToHUD(rect);
		}
	}

	public static void DrawRectWH(float x1, float y1, float w, float h, bool filled, Color color, int thickness, long depth, bool isWorldPos = true, Color? outlineColor = null)
	{
		DrawRect(x1, y1, x1 + w, y1 + h, filled, color, thickness, depth, isWorldPos, outlineColor);
	}

	public static void DrawPolygon(List<Point> points, Color color, bool fill, long depth, bool isWorldPos = true, Color? outlineColor = null, int thickness = 1)
	{
		if (isWorldPos && Options.main.enablePostProcessing)
		{
			for (int j = 0; j < points.Count; j++)
			{
				points[j] = new Point(points[j].x - Global.level.camX, points[j].y - Global.level.camY);
			}
		}
		ConvexShape shape = new ConvexShape((uint)points.Count);
		for (int i = 0; i < points.Count; i++)
		{
			shape.SetPoint((uint)i, new Vector2f(points[i].x, points[i].y));
		}
		if (fill || outlineColor != null)
		{
			shape.FillColor = color;
		}
		else
		{
			shape.OutlineColor = color;
			shape.OutlineThickness = thickness;
			shape.FillColor = Color.Transparent;
		}
		if (outlineColor != null) {
			shape.OutlineColor = outlineColor.Value;
			shape.OutlineThickness = thickness;
		}
		if (isWorldPos)
		{
			getDrawLayer(depth).oneOffs.Add(new DrawableWrapper(null, shape));
		}
		else
		{
			drawToHUD(shape);
		}
	}

	public static void DrawTexture(Texture texture, float sx, float sy, float sw, float sh, float dx, float dy, long depth, float cx = 0f, float cy = 0f, float xScale = 1f, float yScale = 1f, float angle = 0f, float alpha = 1f, List<ShaderWrapper> shaders = null, bool isWorldPos = true)
	{
		if (texture != null)
		{
			if (isWorldPos && Options.main.enablePostProcessing)
			{
				dx -= Global.level.camX;
				dy -= Global.level.camY;
				dx = MathF.Round(dx);
				dy = MathF.Round(dy);
			}
			SFML.Graphics.Sprite sprite = new SFML.Graphics.Sprite(texture, new IntRect((int)sx, (int)sy, (int)sw, (int)sh));
			sprite.Position = new Vector2f(dx, dy);
			sprite.Origin = new Vector2f(cx, cy);
			sprite.Scale = new Vector2f(xScale, yScale);
			sprite.Color = new Color(sprite.Color.R, sprite.Color.G, sprite.Color.B, (byte)(int)(alpha * 255f));
			sprite.Rotation = angle;
			if (isWorldPos)
			{
				getDrawLayer(depth).oneOffs.Add(new DrawableWrapper(shaders, sprite));
			}
			else
			{
				drawToHUD(sprite);
			}
		}
	}

	public static void DrawMapTiles(Texture[,] textureMDA, float x, float y, RenderTexture screenRenderTexture = null, ShaderWrapper shaderWrapper = null)
	{
		float origX = x;
		float origY = y;
		if (textureMDA == null)
		{
			return;
		}
		if (screenRenderTexture == null)
		{
			Global.window.SetView(Global.view);
		}
		else
		{
			x -= Global.level.camX;
			y -= Global.level.camY;
			if (Global.level?.gameMode is Race)
			{
				x = MathF.Floor(x);
				y = MathF.Floor(y);
			}
		}
		for (int i = 0; i < textureMDA.GetLength(0); i++)
		{
			for (int j = 0; j < textureMDA.GetLength(1); j++)
			{
				Texture texture = textureMDA[i, j];
				if (texture == null)
				{
					continue;
				}
				SFML.Graphics.Sprite sprite = new SFML.Graphics.Sprite(texture);
				int xOffset = 0;
				int yOffset = 0;
				int tileW = (int)texture.Size.X;
				int tileH = (int)texture.Size.Y;
				if (j > 0)
				{
					xOffset = j * (int)textureMDA[i, j - 1].Size.X;
				}
				if (i > 0)
				{
					yOffset = i * (int)textureMDA[i - 1, j].Size.Y;
				}
				Rect rect = Rect.createFromWH(origX + (float)xOffset, origY + (float)yOffset, tileW, tileH);
				Rect camRect = new Rect(Global.level.camX, Global.level.camY, Global.level.camX + (float)Global.viewScreenW, Global.level.camY + (float)Global.viewScreenH);
				if (!rect.overlaps(camRect))
				{
					continue;
				}
				RenderStates? renderStates = null;
				Shader shader = shaderWrapper?.getShader();
				if (shader != null)
				{
					renderStates = new RenderStates(shader);
				}
				sprite.Position = new Vector2f(x + (float)xOffset, y + (float)yOffset);
				if (screenRenderTexture == null)
				{
					if (!renderStates.HasValue)
					{
						Global.window.Draw(sprite);
					}
					else
					{
						Global.window.Draw(sprite, renderStates.Value);
					}
				}
				else if (!renderStates.HasValue)
				{
					screenRenderTexture.Draw(sprite);
				}
				else
				{
					screenRenderTexture.Draw(sprite, renderStates.Value);
				}
			}
		}
	}

	public static void initHUD()
	{
		hudView = new View(new Vector2f(Global.halfScreenW, Global.halfScreenH), new Vector2f(Global.screenW, Global.screenH));
		font = new Font(Global.assetPath + "assets/fonts/Mega Man X.ttf");
	}

	private static void drawToHUD(Drawable drawable)
	{
		Global.window.SetView(hudView);
		Global.window.Draw(drawable);
		Global.window.SetView(Global.view);
	}

	public static void addToVertexArray(BatchDrawable bd, SFML.Graphics.Sprite sprite)
	{
		float sx = sprite.TextureRect.Left;
		float sy = sprite.TextureRect.Top;
		float sw = sprite.TextureRect.Width;
		float sh = sprite.TextureRect.Height;
		float dx = sprite.Position.X;
		float dy = sprite.Position.Y;
		float scale = sprite.Scale.X;
		Color color = sprite.Color;
		float width = sw * scale;
		float height = sh * scale;
		Vertex vertex1 = new Vertex(new Vector2f(dx, dy), color);
		Vertex vertex2 = new Vertex(new Vector2f(dx, dy + height), color);
		Vertex vertex3 = new Vertex(new Vector2f(dx + width, dy + height), color);
		Vertex vertex4 = new Vertex(new Vector2f(dx + width, dy), color);
		vertex1.TexCoords = new Vector2f(sx, sy);
		vertex2.TexCoords = new Vector2f(sx, sy + sh);
		vertex3.TexCoords = new Vector2f(sx + sw, sy + sh);
		vertex4.TexCoords = new Vector2f(sx + sw, sy);
		bd.vertices.Append(vertex1);
		bd.vertices.Append(vertex2);
		bd.vertices.Append(vertex3);
		bd.vertices.Append(vertex4);
	}

	public static void DrawText(string textStr, float x, float y, Alignment alignment, bool outline, float fontSize, Color? color, Color? outlineColor, Text.Styles style, float outlineThickness, bool isWorldPos, long depth, MMXFont font = MMXFont.Menu, VAlignment vAlignment = VAlignment.Top, float lineMargin = 2f, float alpha = 1f)
	{
		if (string.IsNullOrEmpty(textStr))
		{
			return;
		}
		bool deferred = false;
		if (isWorldPos)
		{
			if (Options.main.fontType != 0)
			{
				DrawTextFont(textStr, x, y, alignment, outline, (uint)(fontSize * 8f), color, outlineColor, style, outlineThickness, isWorldPos, depth);
				return;
			}
			Level level = Global.level;
			if (level != null && level.server?.fixedCamera == true)
			{
				fontSize *= 0.5f;
			}
			Color? color2 = color;
			Color white = Color.White;
			if (color2.HasValue && (!color2.HasValue || color2.GetValueOrDefault() == white) && outlineColor == Helpers.DarkBlue)
			{
				font = MMXFont.Blue;
			}
			color2 = color;
			white = Color.White;
			if (color2.HasValue && (!color2.HasValue || color2.GetValueOrDefault() == white) && outlineColor == Helpers.DarkRed)
			{
				font = MMXFont.Red;
			}
		}
		if (font == MMXFont.White)
		{
			DrawText(textStr, x, y, alignment, outline: false, fontSize, outlineColor, null, style, 1f, isWorldPos, depth, MMXFont.Outline, vAlignment, lineMargin, alpha);
			return;
		}
		if (isWorldPos)
		{
			x = (x - Global.level.camX) / (float)Global.viewSize;
			y = (y - Global.level.camY) / (float)Global.viewSize;
			isWorldPos = false;
			deferred = true;
		}
		List<float> twoMarks = new List<float> { 0.33f, 0.66f };
		List<float> threeMarks = new List<float> { 0.25f, 0.5f, 0.75f };
		string[] textLines = textStr.Split('\n');
		string fontStr = "FontMenu";
		if (font == MMXFont.Select)
		{
			fontStr = "FontMenuSelected";
		}
		if (font == MMXFont.Blue)
		{
			fontStr = "FontBlue";
		}
		if (font == MMXFont.Red)
		{
			fontStr = "FontRed";
		}
		if (font == MMXFont.Title)
		{
			fontStr = "FontTitle";
		}
		if (font == MMXFont.Gray)
		{
			fontStr = "FontGrayscale";
		}
		if (color.HasValue && color != Color.White && fontStr != "FontMenuSelected")
		{
			fontStr = "FontGrayscale";
		}
		if (font == MMXFont.White)
		{
			fontStr = "FontWhite";
		}
		if (font == MMXFont.Outline)
		{
			fontStr = "FontOutline";
		}
		Texture bitmapFontTexture = Global.textures[fontStr];
		BatchDrawable batchDrawable = new BatchDrawable(bitmapFontTexture);
		for (int j = 0; j < textLines.Length; j++)
		{
			string textLine = textLines[j];
			for (int i = 0; i < textLine.Length; i++)
			{
				char num = textLine[i];
				int padding = 2;
				int whPadding = 11 + padding;
				int rx = (int)num % 16;
				int ry = (int)num / 16;
				SFML.Graphics.Sprite textSprite = new SFML.Graphics.Sprite(bitmapFontTexture, new IntRect(rx * whPadding, ry * whPadding, 11, 11));
				float xPos = (float)MathF.Round(x) + (float)i * fontSize * 8f - 1f;
				float yPos = (float)MathF.Round(y) + (float)j * fontSize * (8f + lineMargin) - 1f;
				textSprite.Position = new Vector2f(xPos, yPos);
				textSprite.Color = color ?? Color.White;
				if (alpha != 1f)
				{
					textSprite.Color = new Color(textSprite.Color.R, textSprite.Color.G, textSprite.Color.B, Helpers.toColorByte(alpha));
				}
				textSprite.Scale = new Vector2f(fontSize, fontSize);
				float fontSize2 = fontSize * 8f;
				int index = j;
				Point textSize = measureTextStd(textStr, outline: false, fontSize2, lineMargin, index);
				switch (alignment)
				{
				case Alignment.Center:
					textSprite.Position = new Vector2f(textSprite.Position.X - textSize.x * 0.5f, textSprite.Position.Y);
					break;
				case Alignment.Right:
					textSprite.Position = new Vector2f(textSprite.Position.X - textSize.x, textSprite.Position.Y);
					break;
				}
				float yOff = -3f;
				if (vAlignment == VAlignment.Center)
				{
					float percent = 0f;
					if (textLines.Length == 2)
					{
						percent = twoMarks[j];
					}
					if (textLines.Length == 3)
					{
						percent = threeMarks[j];
					}
					textSprite.Position = new Vector2f(textSprite.Position.X, yOff + y - textSize.y * 0.5f + textSize.y * percent);
				}
				addToVertexArray(batchDrawable, textSprite);
			}
		}
		if (isWorldPos)
		{
			if (!walDrawObjects.ContainsKey(depth))
			{
				walDrawObjects[depth] = new DrawLayer();
			}
			walDrawObjects[depth].oneOffs.Add(new DrawableWrapper(null, batchDrawable));
		}
		else if (!deferred)
		{
			drawToHUD(batchDrawable);
		}
		else
		{
			deferredTextDraws.Add(delegate
			{
				drawToHUD(batchDrawable);
			});
		}
	}

	public static Point measureTextStd(string textStr, bool outline, float fontSize, float lineMargin = 2f, int index = 0)
	{
		string[] lines = textStr.Split('\n');
		return new Point((float)lines[index].Length * fontSize, (float)lines.Length * fontSize + (float)(lines.Length - 1) * lineMargin);
	}

	public static void DrawTextFont(string textStr, float x, float y, Alignment alignment, bool outline, uint fontSize, Color? color, Color? outlineColor, Text.Styles style, float outlineThickness, bool isWorldPos, long depth)
	{
		if (!string.IsNullOrEmpty(textStr) && textStr.Contains("\n"))
		{
			textStr = textStr.Replace("\n", "\n\n");
		}
		bool deferred = false;
		if (isWorldPos)
		{
			fontSize = (uint)((float)fontSize / (float)Global.viewSize);
			outlineThickness /= (float)Global.viewSize;
			x = (x - Global.level.camX) / (float)Global.viewSize;
			y = (y - Global.level.camY) / (float)Global.viewSize;
			isWorldPos = false;
			deferred = true;
		}
		Vector2f scale = new Vector2f(0.25f, 0.25f);
		float boundsModifier = 1f;
		if (!isWorldPos)
		{
			fontSize *= 4;
			outlineThickness *= 4f;
			scale = new Vector2f(0.25f, 0.25f);
			boundsModifier = 0.25f;
		}
		Text text = new Text(textStr, font, fontSize);
		text.Position = new Vector2f(MathF.Round(x), MathF.Round(y));
		text.FillColor = color ?? Color.White;
		text.Style = style;
		text.Scale = scale;
		if (outline)
		{
			text.OutlineColor = outlineColor ?? Helpers.DarkBlue;
			text.OutlineThickness = outlineThickness;
		}
		FloatRect bounds = text.GetLocalBounds();
		switch (alignment)
		{
		case Alignment.Center:
			text.Position = new Vector2f(MathF.Round(x - bounds.Width * 0.5f * boundsModifier), MathF.Round(y));
			break;
		case Alignment.Right:
			text.Position = new Vector2f(MathF.Round(x - bounds.Width * boundsModifier), MathF.Round(y));
			break;
		}
		if (!deferred)
		{
			drawToHUD(text);
			return;
		}
		deferredTextDraws.Add(delegate
		{
			drawToHUD(text);
		});
	}

	public static Point measureTextStdFont(string textStr, float outlineThickness, uint fontSize)
	{
		Text text = new Text(textStr, font, fontSize);
		if (outlineThickness > 0f)
		{
			text.OutlineColor = Helpers.DarkBlue;
			text.OutlineThickness = outlineThickness;
		}
		FloatRect bounds = text.GetLocalBounds();
		return new Point(bounds.Width, bounds.Height);
	}

	public static void DrawTextureHUD(Texture texture, float sx, float sy, float sw, float sh, float dx, float dy, float alpha = 1f)
	{
		if (texture != null)
		{
			drawToHUD(new SFML.Graphics.Sprite(texture, new IntRect((int)sx, (int)sy, (int)sw, (int)sh))
			{
				Position = new Vector2f(dx, dy),
				Color = new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(int)(alpha * 255f))
			});
		}
	}

	public static void DrawTextureHUD(Texture texture, float x, float y)
	{
		if (texture != null)
		{
			drawToHUD(new SFML.Graphics.Sprite(texture)
			{
				Position = new Vector2f(x, y)
			});
		}
	}

	public static void DrawTitleTexture(Texture texture)
	{
		if (texture != null)
		{
			drawToHUD(new SFML.Graphics.Sprite(texture)
			{
				Position = new Vector2f(0, 0f),
				Scale = new Vector2f(1f, 1f)
			});
		}
	}
}
