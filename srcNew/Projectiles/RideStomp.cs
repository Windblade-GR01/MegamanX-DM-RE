namespace MMXOnline;

public class RideStompProj : Projectile {
	public RideStompProj(Point pos, int xDir, int raNum, Player player, ushort netProjId, bool sendRpc = false)
	: base(
		GetWeapon(raNum, player),
		pos, xDir, 0,
		0, player,
		"ridegeneric_proj_stomp",
		26, 12f / 60f, netProjId, player.ownedByLocalPlayer)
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
			0 => new MechStompWeapon(player),
			1 => new MechKangarooStompWeapon(player),
			2 => new MechHawkStompWeapon(player),
			3 => new MechFrogStompWeapon(player),
			4 => new MechGoliathStompWeapon(player),
			5 => new MechDevilBearStompWeapon(player),
			_ => new MechStompWeapon(player),
		};
	}
}

public class GatorStomp : Projectile {
	public GatorStomp(
		bool isHeavy, MvrkStompWpId type, Weapon weapon,
		Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false
	) : base(
		weapon, pos, xDir,
		0, 2, player,
		"wheelg_proj_stomp",
		26, 1.25f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 10f / 60f;
		projId = (int)ProjIds.WheelGStomp;

		if (type == MvrkStompWpId.Mandrill) {
			projId = (int)ProjIds.SparkMStomp;
		}
		else if (type == MvrkStompWpId.Mammoth) {
			projId = (int)ProjIds.FlameMStomp;
		}
		else if (type == MvrkStompWpId.Buffalo) {
			projId = (int)ProjIds.BBuffaloStomp;
		}
		else if (type == MvrkStompWpId.Rhino) {
			projId = (int)ProjIds.TunnelRStomp;
		}
		else if (type == MvrkStompWpId.Beetle) {
			projId = (int)ProjIds.GBeetleStomp;
		}

		if (!isHeavy) {
			damager.damage = 1;
		}

		if (sendRpc) {
			rpcCreate(pos, player, netId.Value, xDir, new byte[] { isHeavy ? (byte)1 : (byte)0 });
		}
	}
}

public enum MvrkStompWpId {
	Gator,
	Mandrill,
	Mammoth,
	Buffalo,
	Rhino,
	Beetle
}
