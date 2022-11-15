namespace MMXOnline;

public class RideStompProj : Projectile {
	public RideStompProj(Point pos, int xDir, int raNum, Player player, ushort netProjId, bool sendRpc = false)
	: base(
		GetWeapon(raNum, player),
		pos, xDir, 0,
		0, player,
		"ridegeneric_proj_stomp",
		0, 12f / 60f, netProjId, player.ownedByLocalPlayer)
	{
		damager = weapon.damager;
		maxTime = 10f / 60f;
		projId = (int)NewProjIds.RideStomp;

		if (sendRpc) {
			byte[] extraData = new byte[] { (byte)raNum };
			rpcCreate(pos, player, netId.Value, xDir, extraData);
		}
	}

	static Weapon GetWeapon(int rideNum, Player player) {
		return rideNum switch {
			0 => player.mechStompWeapon,
			1 => player.mechKStompWeapon,
			2 => player.mechHStompWeapon,
			3 => player.mechFStompWeapon,
			4 => player.mechGStompWeapon,
			_ => player.mechStompWeapon
		};
	}
}