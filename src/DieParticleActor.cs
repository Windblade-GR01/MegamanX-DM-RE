namespace MMXOnline;

public class DieParticleActor : Actor
{
	public DieParticleActor(string spriteName, Point pos)
		: base(spriteName, pos, null, ownedByLocalPlayer: true, dontAddToLevel: false)
	{
	}

	public override void render(float x, float y)
	{
	}
}
