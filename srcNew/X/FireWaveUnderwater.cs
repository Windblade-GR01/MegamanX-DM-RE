using System.Collections.Generic;

namespace MMXOnline;

public class FireWaveWaterProj : Projectile {
	public FireWaveWaterProj(
		Weapon weapon, Point pos, int xDir,
		Player player, ushort netProjId
	) : base(
		weapon, pos, xDir, 360, 1,
		player, "dust", 0, 0.18f,
		netProjId, player.ownedByLocalPlayer
	) {
		projId = (int)NewProjIds.FireWaveWater;
		maxTime = 0.18f;
		destroyOnHitWall = true;
		destroyOnHit = false;
		sprite.wrapMode = "loop";
	}

	public override List<Collider> getAllColliders() {
		return new List<Collider> {
			new Collider(
				new Rect(-2, 2, 2, 2).getPoints(),
				false, this, false, false,
				HitboxFlag.Hitbox,
				new Point(0, 0)
			)
		};
	}
}

public class FireWaveWaterChargedProj : Projectile {
	public float smokeTime = 0;

	public FireWaveWaterChargedProj(
		Weapon weapon, Point pos, int xDir,
		Player player, ushort netProjId
	) : base(
		weapon, pos, xDir, 300, 3f,
		player, "dust", 0, 0.2f,
		netProjId, player.ownedByLocalPlayer
	) {
		projId = (int)NewProjIds.FireWaveWaterCharged;
		fadeSprite = "dust";
		sprite.wrapMode = "loop";
		destroyOnHit = false;
		destroyOnHitWall = true;
		maxTime = 0.9f;
	}

	public override void update() {
		base.update();
		smokeTime += Global.spf;
		if (smokeTime > 0.1f) {
			smokeTime = 0f;
			new Anim(pos, "dust", xDir, null, destroyOnEnd: true);
		}
	}

	public override List<Collider> getAllColliders() {
		return new List<Collider> {
			new Collider(
				new Rect(-2, 2, 2, 2).getPoints(),
				false, this, false, false,
				HitboxFlag.Hitbox,
				new Point(0, 0)
			)
		};
	}
}

