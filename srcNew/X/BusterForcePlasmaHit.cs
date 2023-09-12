using System;

namespace MMXOnline;

public class BusterForcePlasmaHit : Projectile {
	public int type = 0;
	public float xDest = 0;
	public Actor actorOwner = null;

	public BusterForcePlasmaHit(
		int type, Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false
	) : base(
		weapon, pos, xDir, 10, 0, player, "buster_plasma_hit", 4, 0.75f, netProjId, player.ownedByLocalPlayer
	) {
		zIndex -= 10;
		fadeSprite = "buster_plasma_hit_exhaust";
		fadeOnAutoDestroy = true;
		maxTime = 2f;
		projId = (int)NewProjIds.BusterForcePlasmaHit;
		destroyOnHit = false;
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir, new byte[] { (byte)type } );
		}
		netcodeOverride = NetcodeModel.FavorDefender;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		// Hunter
		if (type == 1) {
			maxTime = 6;
			vel.x *= 1.5f;
		}
		// Various
		if (type == 2) {
			maxTime = 2.5f;
			vel.x *= 3;
		}
		// Slicer
		if (type == 3) {
			maxTime = 1;
			xDest = pos.x + (xDir * 30);
			vel.x = 0f;
			vel.y = -500f;
			useGravity = true;
			damager.flinch = 13;
		}
		// Splasher
		if (type == 4) {
			maxTime = 4;
			vel.x = 0;
			vel.y = 0;
			if (player?.character != null) {
				actorOwner = player.character;
			}
		}
		// Gravity Well
		if (type == 5) {
			maxTime = 4;
			vel.x = 0;
			vel.y = 0;
		}
		this.type = type;
	}

	public override void update() {
		base.update();
		if (!ownedByLocalPlayer) {
			return;
		}
		// Slicer one.
		if (type == 3) {
			vel.y += Global.spf * Global.level.gravity;
			if (vel.y < 0) {
				float x = Helpers.lerp(pos.x, xDest, Global.spf * 10f);
				changePos(new Point(x, pos.y));
			}
		}
		// Splasher one.
		if (type == 4) {
			followOwner();
		}
		// Gravity one.
		if (type == 5) {
			if (time < 1) {
				move(new Point(0, -60));
			} else {
				followTarget();
			}
		}
	}

	public void followOwner() {
		if (actorOwner != null) {
			float targetPosX = (40 * -actorOwner.xDir + actorOwner.pos.x);
			float targetPosY = (-15 + actorOwner.pos.y + (2 - (Global.time % 2)));
			float moveSpeed = 1f * 60;

			// X axis follow.
			if (pos.x < targetPosX) {
				move(new Point(moveSpeed, 0));
				if (pos.x > targetPosX) { pos.x = targetPosX; }
			} else if (pos.x > targetPosX) {
				move(new Point(-moveSpeed, 0));
				if (pos.x < targetPosX) { pos.x = targetPosX; }
			}
			// Y axis follow.
			if (pos.y < targetPosY) {
				move(new Point(0, moveSpeed * 0.125f));
				if (pos.y > targetPosY) { pos.y = targetPosY; }
			} else if (pos.y > targetPosY) {
				move(new Point(0, -moveSpeed));
				if (pos.y < targetPosY) { pos.y = targetPosY; }
			}
		}
	}

	public void followTarget() {
		Actor closestEnemy = Global.level.getClosestTarget(
			new Point (pos.x, pos.y),
			damager.owner.alliance,
			false, 200
		);

		if (closestEnemy == null) {
			return;
		}
		Point enemyPos = closestEnemy.getCenterPos();
		float moveSpeed = 1 * 60;

		// X axis follow.
		if (pos.x < enemyPos.x) {
			move(new Point(moveSpeed, 0));
			if (pos.x > enemyPos.x) { pos.x = enemyPos.x; }
		} else if (pos.x > enemyPos.x) {
			move(new Point(-moveSpeed, 0));
			if (pos.x < enemyPos.x) { pos.x = enemyPos.x; }
		}
		// Y axis follow.
		if (pos.y < enemyPos.y) {
			move(new Point(0, moveSpeed));
			if (pos.y > enemyPos.y) { pos.y = enemyPos.y; }
		} else if (pos.y > enemyPos.y) {
			move(new Point(0, -moveSpeed));
			if (pos.y < enemyPos.y) { pos.y = enemyPos.y; }
		}
	}
}
