namespace MMXOnline;

public class VileSharpnel : Projectile {

	public VileSharpnel(Point pos, byte type, byte hitTime, Player player, int idOffset, ushort netProjId, bool sendRpc = false) :
		  base(VileSharpnelWP.obj, pos, 1, 0, 1, player, getSpr(type), 4, 18.2f / 60f, netProjId, player.ownedByLocalPlayer)
	{
		if (type == 1) {
			damager.flinch = 0;
		} else if (type == 2) {
			if (hitTime > 4) {
				damager.flinch = hitTime;
			}
			damager.damage = 0;
		}
		reflectable = false;
		maxTime = 18f / 60f;
		projId = (int)NewProjIds.VileSharpnel;
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;

		if (sendRpc) {	
			byte[] extraData = new byte[] { (byte)idOffset, type, hitTime };
			rpcCreate(pos, player, netProjId, xDir, extraData);
		}
		projId = (int)NewProjIds.VileSharpnel + idOffset;
	}

	private static string getSpr(byte type) {
		return type switch {
			2 => "vile_proj_sharpnel_red",
			1 => "vile_proj_sharpnel_blue",
			_ => "vile_proj_sharpnel"
		};
	}
}

public class VileSharpnelWP : Weapon {
	public static VileSharpnelWP obj = new VileSharpnelWP();

	private VileSharpnelWP() {
		killFeedIndex = (int)NewWeaponIds.vileSharpnel;
	}
}