namespace MMXOnline;

public class MagnaCMagnetMineProj : Projectile
{
	public float spinAngle;

	public Point originalOffset;

	public MagnaCMagnetMineProj(Weapon weapon, Point pos, Point originalOffset, float spinAngle, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, 1, 0f, 3f, player, "magnac_tail_part", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 322;
		setIndestructableProperties();
		this.spinAngle = spinAngle;
		this.originalOffset = originalOffset;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
