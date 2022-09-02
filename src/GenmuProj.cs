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
		projId = 105;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();

		float vTime = time;
		if (type != 0)
			vTime = -vTime;
		
		float y = initY + MathF.Sin(vTime * 8f) * 50f;
		changePos(new Point(y: y, x: pos.x));
	}
}
