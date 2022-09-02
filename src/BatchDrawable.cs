using SFML.Graphics;

namespace MMXOnline;

public class BatchDrawable : Transformable, Drawable
{
	public VertexArray vertices;

	public Texture texture;

	public BatchDrawable(Texture texture)
	{
		vertices = new VertexArray();
		vertices.PrimitiveType = PrimitiveType.Quads;
		this.texture = texture;
	}

	public void Draw(RenderTarget target, RenderStates states)
	{
		states.Transform *= base.Transform;
		states.Texture = texture;
		target.Draw(vertices, states);
	}
}
