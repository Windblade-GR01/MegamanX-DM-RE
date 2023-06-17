using SFML.Graphics;

namespace MMXOnline;

public class GigaCrushEffect : Effect
{
	public Character character;

	private float frame1Time;

	private float frame2Time;

	private float time;

	Color colourLines = new(136, 184, 248, 200);

	public GigaCrushEffect(Character character, bool sendRpc = false) : base(character.pos) {
		this.character = character;
		if (sendRpc) {
			RPC.createEffect.sendRpc(EffectId.MegaCrushStart, character.player);
		}
	}

	public override void update()
	{
		base.update();
		pos = character.pos;
		time += Global.spf;
		if (time > 3f)
		{
			destroySelf();
		}
		else if (!(character.sprite.name != "mmx_gigacrush") && character.frameIndex <= 2)
		{
			if (character.frameIndex < 2)
			{
				frame1Time += Global.spf;
			}
			if (character.frameIndex == 2)
			{
				frame2Time += Global.spf;
			}
		}
	}

	public override void render(float offsetX, float offsetY)
	{
		base.render(offsetX, offsetY);
		if (character.sprite.name != "mmx_gigacrush" || character.frameIndex > 2)
		{
			return;
		}
		Point pos = character.getCenterPos();
		if (character.frameIndex < 2)
		{
			for (int i = 0; i < 8; i++)
			{
				float angle = i * 45;
				float ox = (float)Helpers.randomRange(10, 30) * Helpers.cosd(angle) * (float)(MathF.Round(25f * frame1Time / 1.5f) % 5);
				float oy = (float)Helpers.randomRange(10, 30) * Helpers.sind(angle) * (float)(MathF.Round(25f * frame1Time / 1.5f) % 5);
				DrawWrappers.DrawLine(pos.x + ox, pos.y + oy, pos.x + ox * 2f, pos.y + oy * 2f, colourLines, 1f, character.zIndex);
			}
		}
		else if (character.frameIndex == 2)
		{
			float radius = 150f - frame2Time * 150f / 0.5f;

			if (radius > 0f) {
					byte colour2 = (byte)(255.0 - 255.0 * ((radius-75) / 75.0));
					byte colour1 = 255;
					if (radius <= 75) {
					colour2 = 0;
					colour1 = (byte)(255.0 - 255.0 * (radius / 75.0));
				}

				Color colour = new(colour1, colour2, 255, 164);
				DrawWrappers.DrawCircle(pos.x, pos.y, radius, filled: true, colour, 0f, -2000001L);
			}
		}
	}
}
