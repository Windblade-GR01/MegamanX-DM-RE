using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class DrawableWrapper
{
	public List<ShaderWrapper> shaders;

	public Drawable drawable;

	public DrawableWrapper(List<ShaderWrapper> shaders, Drawable drawable)
	{
		shaders?.RemoveAll((ShaderWrapper s) => s == null);
		this.shaders = shaders;
		this.drawable = drawable;
	}
}
