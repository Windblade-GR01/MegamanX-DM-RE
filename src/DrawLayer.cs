using System.Collections.Generic;
using SFML.Graphics;
using SFML.System;

namespace MMXOnline;

public class DrawLayer : Transformable, Drawable
{
	public Dictionary<Texture, BatchDrawable> batchDrawables = new Dictionary<Texture, BatchDrawable>();

	public List<DrawableWrapper> oneOffs = new List<DrawableWrapper>();

	public void Draw(RenderTarget target, RenderStates states)
	{
		foreach (Texture texture in batchDrawables.Keys)
		{
			target.Draw(batchDrawables[texture]);
		}
		for (int i = 0; i < oneOffs.Count; i++)
		{
			DrawableWrapper oneOff = oneOffs[i];
			Global.window.SetView(Global.view);
			if (oneOff.shaders != null && oneOff.shaders.Count == 1)
			{
				RenderStates renderStates2 = new RenderStates(states);
				renderStates2.Shader = oneOff.shaders[0];
				target.Draw(oneOff.drawable, renderStates2);
			}
			else if (oneOff.shaders != null && oneOff.shaders.Count > 1)
			{
				if (oneOff.drawable is SFML.Graphics.Sprite sprite)
				{
					Global.renderTexture.Clear(new Color(0, 0, 0, 0));
					Global.renderTexture.Display();
					RenderStates renderStates = new RenderStates(states);
					Vector2f originalPosition = sprite.Position;
					Vector2f originalOrigin = sprite.Origin;
					float originalRotation = sprite.Rotation;
					Vector2f originalScale = sprite.Scale;
					sprite.Position = new Vector2f(0f, 0f);
					sprite.Origin = new Vector2f(0f, 0f);
					sprite.Scale = new Vector2f(1f, 1f);
					sprite.Rotation = 0f;
					renderStates.Shader = oneOff.shaders[0];
					Global.renderTexture.Draw(sprite, renderStates);
					SFML.Graphics.Sprite sprite2 = new SFML.Graphics.Sprite(Global.renderTexture.Texture);
					sprite2.Position = originalPosition;
					sprite2.Origin = originalOrigin;
					sprite2.Scale = originalScale;
					sprite2.Rotation = originalRotation;
					renderStates = new RenderStates(states);
					renderStates.Shader = oneOff.shaders[1];
					target.Draw(sprite2, renderStates);
				}
			}
			else
			{
				target.Draw(oneOff.drawable);
			}
		}
	}
}
