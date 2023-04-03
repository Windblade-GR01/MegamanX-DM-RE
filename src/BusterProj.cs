namespace MMXOnline;

public class BusterProj : Projectile
{
	public BusterProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 1f, player, "buster1", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster1_fade";
		reflectable = true;
		reflectableByFlameBurner = true;
		maxTime = 0.5f;
		switch (type)
		{
		case 0:
			projId = 0;
			break;
		case 1:
			projId = 91;
			break;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
