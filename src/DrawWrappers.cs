using System;
using System.Collections.Generic;
using System.Text;
using SFML.Graphics;
using SFML.System;

namespace MMXOnline;

public class DrawWrappers
{
	public static Dictionary<long, DrawLayer> walDrawObjects = new Dictionary<long, DrawLayer>();

	public static RenderTexture pixel = new RenderTexture(1u, 1u);

	public static string lastFrameString;

	public static StringBuilder currentFrameStringBuilder = new StringBuilder();

	public static List<Drawable> currentFrameDrawables = new List<Drawable>();

	public static RenderTexture hudRenderTexture;

	public static View hudView;

	public static uint windowScale;

	public static float windowScaleInverse;

	public static Font font;

	public static uint textQuality = 1u;

	public static List<Action> deferredTextDraws = new List<Action>();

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

	public static void DrawPolygon(List<Point> points, Color color, bool fill, long depth, bool isWorldPos = true)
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
		if (fill)
		{
			shape.FillColor = color;
		}
		else
		{
			shape.OutlineColor = color;
			shape.OutlineThickness = 1f;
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

	public static void DrawTexture(Texture texture, float sx, float sy, float sw, float sh, float dx, float dy, long depth, float cx = 0f, float cy = 0f, float xScale = 1f, float yScale = 1f, float angle = 0f, float alpha = 1f, List<Shader> shaders = null, bool isWorldPos = true)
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

	public static void DrawMapTiles(Texture[,] textureMDA, float x, float y, RenderTexture screenRenderTexture = null)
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
				if (rect.overlaps(camRect))
				{
					sprite.Position = new Vector2f(x + (float)xOffset, y + (float)yOffset);
					if (screenRenderTexture == null)
					{
						Global.window.Draw(sprite);
					}
					else
					{
						screenRenderTexture.Draw(sprite);
					}
				}
			}
		}
	}

	public static void SetBatchDrawableMap(Texture texture, float sx, float sy, float sw, float sh, float dx, float dy, float cx, float cy, ref Dictionary<Texture, BatchDrawable> batchDrawableMap)
	{
		dx -= cx;
		dy -= cy;
		if (!batchDrawableMap.ContainsKey(texture))
		{
			batchDrawableMap[texture] = new BatchDrawable(texture);
		}
		BatchDrawable batchDrawable = batchDrawableMap[texture];
		Vertex vertex1 = new Vertex(new Vector2f(dx, dy));
		Vertex vertex2 = new Vertex(new Vector2f(dx, dy + sh));
		Vertex vertex3 = new Vertex(new Vector2f(dx + sw, dy + sh));
		Vertex vertex4 = new Vertex(new Vector2f(dx + sw, dy));
		vertex1.TexCoords = new Vector2f(sx, sy);
		vertex2.TexCoords = new Vector2f(sx, sy + sh);
		vertex3.TexCoords = new Vector2f(sx + sw, sy + sh);
		vertex4.TexCoords = new Vector2f(sx + sw, sy);
		batchDrawable.vertices.Append(vertex1);
		batchDrawable.vertices.Append(vertex2);
		batchDrawable.vertices.Append(vertex3);
		batchDrawable.vertices.Append(vertex4);
	}

	public static bool shouldBatch()
	{
		return textQuality <= 1;
	}

	public static void initHUD()
	{
		textQuality = Options.main.getTextQuality();
		hudRenderTexture = new RenderTexture(298u, 224u);
		hudView = new View(new Vector2f(Global.halfScreenW, Global.halfScreenH), new Vector2f(298f, 224f));
		windowScale = Options.main.windowScale;
		windowScaleInverse = 1f / (float)windowScale;
		font = new Font(Global.assetPath + "assets/fonts/Mega Man X.ttf");
	}

	public static void renderHUD()
	{
		if (!shouldBatch())
		{
			return;
		}
		string currentFrameString = currentFrameStringBuilder.ToString();
		if (currentFrameString != lastFrameString)
		{
			hudRenderTexture.Clear(Color.Transparent);
			hudRenderTexture.Display();
			foreach (Drawable drawable in currentFrameDrawables)
			{
				hudRenderTexture.Draw(drawable);
			}
		}
		lastFrameString = currentFrameString;
		currentFrameStringBuilder.Clear();
		currentFrameDrawables.Clear();
		SFML.Graphics.Sprite renderTextureSprite = new SFML.Graphics.Sprite(hudRenderTexture.Texture);
		Global.window.SetView(hudView);
		Global.window.Draw(renderTextureSprite);
		Global.window.SetView(Global.view);
	}

	private static void drawToHUD(Drawable drawable)
	{
		if (!shouldBatch())
		{
			Global.window.SetView(hudView);
			Global.window.Draw(drawable);
			Global.window.SetView(Global.view);
			return;
		}
		string stringRep = drawable.ToString();
		if (drawable is SFML.Graphics.Sprite sprite)
		{
			stringRep += sprite.Position.ToString();
		}
		if (drawable is Text text)
		{
			stringRep += text.Position.ToString();
		}
		currentFrameStringBuilder.Append(stringRep);
		currentFrameDrawables.Add(drawable);
	}

	public static void DrawText(string textStr, float x, float y, Alignment alignment, bool outline, uint fontSize, Color? color, Color? outlineColor, Text.Styles style, float outlineThickness, bool isWorldPos, long depth)
	{
		bool deferred = false;
		if (isWorldPos)
		{
			fontSize = (uint)((float)fontSize / (float)Global.viewSize);
			outlineThickness /= (float)Global.viewSize;
			x = (x - Global.level.camX) / (float)Global.viewSize;
			y = (y - Global.level.camY) / (float)Global.viewSize;
			if (textQuality > 1)
			{
				isWorldPos = false;
				deferred = true;
			}
		}
		Vector2f scale = new Vector2f(1f, 1f);
		float boundsModifier = 1f;
		if (!isWorldPos)
		{
			fontSize *= textQuality;
			outlineThickness *= (float)textQuality;
			scale = new Vector2f(1f / (float)textQuality, 1f / (float)textQuality);
			boundsModifier = 1f / (float)textQuality;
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
		if (isWorldPos)
		{
			if (!walDrawObjects.ContainsKey(depth))
			{
				walDrawObjects[depth] = new DrawLayer();
			}
			walDrawObjects[depth].oneOffs.Add(new DrawableWrapper(null, text));
		}
		else if (!deferred)
		{
			drawToHUD(text);
		}
		else
		{
			deferredTextDraws.Add(delegate
			{
				drawToHUD(text);
			});
		}
	}

	public static Point measureTextStd(string textStr, bool outline, uint fontSize)
	{
		Text text = new Text(textStr, font, fontSize);
		if (outline)
		{
			text.OutlineColor = Helpers.DarkBlue;
			text.OutlineThickness = 1f;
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
}
