namespace MMXOnline;

public class FakeZeroMeleeProj : Projectile {
	public FakeZeroMeleeProj(
		Weapon weapon, Point pos, int xDir,
		Player player, ushort netProjId, bool rpc = false
	) : base(
		weapon, pos, xDir, 0f, 2, player, "fakezero_run_sword",
		0, 0.5f, netProjId, player.ownedByLocalPlayer
	) {
		projId = 331;
		setIndestructableProperties();
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update() {
		base.update();
	}
}
