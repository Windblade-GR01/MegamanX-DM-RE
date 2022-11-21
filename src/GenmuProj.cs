namespace MMXOnline;

public class GenmuProj : Projectile
{
	public int type;

	public float initY;

	public GenmuProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 12f, player, "genmu_proj", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		this.type = type;
		initY = pos.y;
		maxTime = 0.5f;
		destroyOnHit = false;
		xScale = 0.75f;
		yScale = 0.75f;
		projId = 106;
		if (rpc)
		{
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
