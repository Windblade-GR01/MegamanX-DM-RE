namespace MMXOnline;

public class ParallaxSprite
{
	public Sprite sprite;

	public Point pos;

	public int xDir;

	public int yDir;

	public int frameIndex;

	public float frameTime;

	public ParallaxSprite(string spriteName, Point pos, int xDir, int yDir)
	{
		sprite = Global.sprites[spriteName].clone();
		this.pos = pos;
		this.xDir = xDir;
		this.yDir = yDir;
	}

	public void render(float x, float y)
	{
		sprite.update();
		Frame currentFrame = sprite.frames[frameIndex];
		float offsetX = (float)xDir * currentFrame.offset.x;
		float offsetY = (float)yDir * currentFrame.offset.y;
		Point alignOffset = sprite.getAlignOffset(frameIndex, xDir, yDir);
		float rx = pos.x + x + offsetX + alignOffset.x;
		float ry = pos.y + y + offsetY + alignOffset.y;
		Rect rect = new Rect(rx, ry, rx + currentFrame.rect.w(), ry + currentFrame.rect.h());
		Rect camRect = new Rect(Global.level.camX, Global.level.camY, Global.level.camX + (float)Global.viewScreenW, Global.level.camY + (float)Global.viewScreenH);
		if (rect.overlaps(camRect))
		{
			sprite.draw(sprite.frameIndex, pos.x + x, pos.y + y, xDir, yDir, null, 1f, 1f, 1f, -4999900L);
		}
	}
}
