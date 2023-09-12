namespace MMXOnline;

public class StingProj : Projectile {
	public int type;

	public Point origVel;

	public int chargeLv;

	public StingProj(
		Weapon weapon, Point pos, int xDir, Player player, int type,
		ushort netProjId, Point? vel = null, bool rpc = false,
		int chargeLv = 0
	) : base(
		weapon, pos, xDir, 300f, 2f, player, "sting_start",
		0, 0.25f, netProjId, player.ownedByLocalPlayer
	) {
		this.chargeLv = chargeLv;
		projId = (int)ProjIds.Sting;
		maxTime = 0.6f;
		switch (type) {
			case 0:
				origVel = base.vel.clone();
				break;
			case 1: {
					string sprite2 = "sting_flat";
					changeSprite(sprite2, resetFrame: false);
					reflectable = true;
					break;
				}
			case 2:
			case 3: {
					string sprite = "sting_up";
					if (type == 3) {
						yDir = -1;
					}
					changeSprite(sprite, resetFrame: false);
					reflectable = true;
					damager.damage = 2f;
					projId = (int)ProjIds.StingDiag;
					break;
				}
		}
		if (vel.HasValue) {
			base.vel = vel.Value;
		}
		fadeSprite = "buster1_fade";
		this.type = type;
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update() {
		base.update();
		if (ownedByLocalPlayer) {
			if (type == 0 && (double)time > 0.05) {
				vel.x = 0f;
			}
			if (type == 0 && isAnimOver()) {
				if (chargeLv <= 0 || chargeLv >= 2) {
					var st1 = new StingProj(
						weapon, pos.addxy(15 * xDir, 0f), xDir, damager.owner,
						1, Global.level.mainPlayer.getNextActorNetId(), origVel, rpc: true
					);
					if (releasePlasma && !hasReleasedPlasma) {
						st1.releasePlasma = true;
					}
				}
				if (chargeLv >= 1) {
					new StingProj(
						weapon, pos.addxy(15 * xDir, -8f), xDir, damager.owner,
						2, Global.level.mainPlayer.getNextActorNetId(), origVel.addxy(0f, -150f), rpc: true
					);
					new StingProj(
						weapon, pos.addxy(15 * xDir, 8f), xDir, damager.owner,
						3, Global.level.mainPlayer.getNextActorNetId(), origVel.addxy(0f, 150f), rpc: true
					);
				}
				destroySelfNoEffect();
			}
		}
	}
}
