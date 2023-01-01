namespace MMXOnline;

public class GenmuProj : Projectile
{
	public int type;

	public float initY;

	public GenmuProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 3, player, "genmu_proj", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		this.type = type;
		initY = pos.y;
		maxTime = 0.5f;
		xScale = 0.6f;
		yScale = 0.6f;
		destroyOnHit = false;
		projId = 106;
		Character character = player.character;
		reflectable = true;

		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		float y = 0f;
		if (type != 0) {
			y = initY + MathF.Sin(-time * 8f) * 50f;
		} else {
			y = initY + MathF.Sin(time * 8f) * 50f;
		}
		changePos(new Point(pos.x, y));
	}
}
