namespace MMXOnline;

public class ElectricSparkProjCharged : Projectile
{
	public ElectricSparkProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 450f, 4f, player, "electric_spark_charge", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 20;
		maxTime = 0.3f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
