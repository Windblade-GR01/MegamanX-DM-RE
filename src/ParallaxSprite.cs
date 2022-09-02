namespace MMXOnline;

public class ParallaxSprite
{
	public Sprite sprite;

	public Point pos;

	public int xDir;

	public int frameIndex;

	public float frameTime;

	public ParallaxSprite(string spriteName, Point pos, int xDir)
	{
		sprite = Global.sprites[spriteName].clone();
		this.pos = pos;
		this.xDir = xDir;
	}

	public void render(float x, float y)
	{
		sprite.update();
		sprite.draw(sprite.frameIndex, pos.x + x, pos.y + y, xDir, 1, null, 1f, 1f, 1f, -4999900L);
	}
}
