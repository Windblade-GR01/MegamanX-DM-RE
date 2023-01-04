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
	public GatorStomp(int type, Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
	: base(
		weapon,
		pos, xDir, 0,
		2, player,
		"wheelg_proj_stomp",
		26, 1, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 10f / 60f;
		projId = (int)NewProjIds.GatorStomp;
		if (type == 1) {
			projId = (int)ProjIds.SparkMStomp;
		} else if (type == 2) {
			projId = (int)ProjIds.FlameMStomp;
		}

		if (sendRpc) {
			rpcCreate(pos, player, netId.Value, xDir);
		}
	}
}

public class GatorStompWeapon : Weapon {
	public static GatorStompWeapon obj = new GatorStompWeapon();

	public GatorStompWeapon() {
		index = 46;
		weaponSlotIndex = 76;
		displayName = "Wheel Gator";
	}
}

public class MandrillLandStompWeapon : Weapon {
	public static MandrillLandStompWeapon obj = new MandrillLandStompWeapon();

	public MandrillLandStompWeapon() {
		index = 144;
		killFeedIndex = 94;
	}
}

public class MammothLandStompWeapon : Weapon {
	public static MammothLandStompWeapon obj = new MammothLandStompWeapon();

	public MammothLandStompWeapon() {
		index = 165;
		killFeedIndex = 100;
	}
}