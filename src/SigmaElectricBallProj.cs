namespace MMXOnline;

public class SigmaElectricBallProj : Projectile
{
	public SigmaElectricBallProj(Weapon weapon, Point pos, float angle, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 3f, player, "sigma2_ball", 0, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 256;
		destroyOnHit = false;
		maxTime = 0.5f;
		vel = Point.createFromAngle(angle).times(200f);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
