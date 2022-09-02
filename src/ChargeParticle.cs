namespace MMXOnline;

public class ChargeParticle : Actor
{
	public float time;

	public ChargeParticle(Point pos, float time, ushort? netId)
		: base("charge_part_1", new Point(pos.x, pos.y), netId, ownedByLocalPlayer: true, dontAddToLevel: true)
	{
		this.time = time;
	}

	public override void update()
	{
		base.update();
	}

	public override void render(float x, float y)
	{
	}
}
