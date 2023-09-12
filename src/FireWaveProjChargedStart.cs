namespace MMXOnline;

public class FireWaveProjChargedStart : Projectile {
	public FireWaveProjChargedStart(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 150f, 2f, player, "fire_wave_charge", 0, 1f, netProjId, player.ownedByLocalPlayer) {
		projId = (int)ProjIds.FireWaveChargedStart;
		maxTime = 60;
		base.collider.wallOnly = true;
		destroyOnHit = false;
		shouldShieldBlock = false;
	}

	public override void update() {
		base.update();
		if (!ownedByLocalPlayer) {
			return;
		}
		if (isUnderwater()) {
			destroySelf();
			return;
		}
		incPos(new Point(0f, Global.spf * 100f));
		if (grounded) {
			destroySelf();
			var proj = new FireWaveProjCharged(
				weapon, pos, xDir, damager.owner, 0f,
				Global.level.mainPlayer.getNextActorNetId(), 0, rpc: true
			);
			if (releasePlasma && !hasReleasedPlasma) {
				proj.releasePlasma = true;
			}
			playSound("fireWave");
		}
	}

	public override void onHitDamagable(IDamagable damagable) {
		base.onHitDamagable(damagable);
		(damagable as Character)?.unfreezeIfFrozen();
	}

	// Handles wall bouncing
	public override void onHitWall(CollideData other) {
		if (!ownedByLocalPlayer) {
			return;
		}
		if ((other.hitData.normal ?? new Point(0f, -1f)).isSideways()) {
			vel.x *= -1f;
			xDir *= -1;
			incPos(new Point(5 * MathF.Sign(vel.x), 0f));
		}
	}

	public void putOutFire() {
		destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
	}
}
