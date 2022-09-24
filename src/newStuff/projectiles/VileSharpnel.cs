namespace MMXOnline;

public class VileSharpnel : Projectile {

	public VileSharpnel(Point pos, Player player, int idOffset, ushort netProjId, bool sendRpc = false) :
		  base(VileSharpnelWP.obj, pos, 1, 0, 1, player, "vile_proj_sharpnel", 1, 16f / 60f, netProjId, player.ownedByLocalPlayer)
	{
		reflectable = false;
		maxTime = 16f / 60f;
		projId = (int)NewID.list.vileSharpnel;
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;

		if (sendRpc) {	
			byte[] extraData = new byte[] { (byte)projId };
			rpcCreate(pos, player, netProjId, xDir, extraData);
		}
		projId += 1000 + idOffset;
	}
}

public class VileSharpnelWP : Weapon {
	public static VileSharpnelWP obj = new VileSharpnelWP();

	private VileSharpnelWP() {
		killFeedIndex = (int)NewID.list.vileSharpnel;
	}
}