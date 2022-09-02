using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class DrawableWrapper
{
	public List<Shader> shaders;

	public Drawable drawable;

	public DrawableWrapper(List<Shader> shaders, Drawable drawable)
	{
		this.shaders = shaders;
		this.drawable = drawable;
	}
}
