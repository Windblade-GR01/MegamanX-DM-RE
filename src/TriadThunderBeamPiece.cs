namespace MMXOnline;

public class TriadThunderBeamPiece : Projectile
{
	private int type;

	public TriadThunderBeamPiece(Weapon weapon, Point pos, int xDir, int yDir, Player player, int type, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, (type == 0) ? "triadthunder_beam_up" : "triadthunder_beam_diag", 4, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		this.type = type;
		base.yDir = yDir;
		maxTime = 0.125f;
		projId = 56;
		destroyOnHit = false;
		shouldShieldBlock = false;
		if (type == 0)
		{
			vel = new Point(0f, -300 * yDir);
		}
		else
		{
			vel = new Point(212 * xDir, 212 * yDir);
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
	}
}
