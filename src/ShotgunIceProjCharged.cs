namespace MMXOnline;

public class ShotgunIceProjCharged : Projectile
{
	public ShotgunIceProjCharged(Weapon weapon, Point pos, int xDir, Player player, int type, bool isChillP, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 150f, 1f, player, (type == 0) ? "shotgun_ice_charge_wind2" : "shotgun_ice_charge_wind", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = (isChillP ? 242 : 26);
		shouldShieldBlock = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (time > 0.5f)
		{
			destroySelf();
		}
	}
}
