using System;

namespace MMXOnline;

public class CrystalSnailShell : Actor {
	private const float leeway = 500f;

	private int bounces;

	private CrystalSnail cs;

	public CrystalSnailShell(Point pos, int xDir, CrystalSnail cs, Player owner, ushort? netId, bool sendRpc = false, bool ownedByLocalPlayer = true)
		: base("csnail_shell_empty", pos, netId, ownedByLocalPlayer, dontAddToLevel: false) {
		base.xDir = xDir;
		this.cs = cs;
		base.frameSpeed = 0f;
		netOwner = owner;
		netActorCreateId = NetActorCreateId.CrystalSnailShell;
		if (sendRpc) {
			createActorRpc(owner.id);
		}
	}

	public override void update() {
		base.update();
		if (ownedByLocalPlayer) {
			if (grounded) {
				base.frameIndex = 1;
				stopMoving();
			}
			if (pos.x > (float)Global.level.width + 500f
				|| pos.x < -500f ||
				pos.y > (float)Global.level.height + 500f ||
				pos.y < -500f
			) {
				destroySelf();
			}
		}
	}

	public override void onCollision(CollideData other) {
		base.onCollision(other);
		if (!ownedByLocalPlayer) {
			return;
		}
		if (other.gameObject is Character || other.gameObject is Maverick || other.gameObject is RideArmor) {
			if (grounded && other.gameObject != cs) {
				Actor actor = other.gameObject as Actor;
				vel = actor.deltaPos.times(1f / Global.spf);
				if (System.MathF.Abs(vel.x) < 2) {
					return;
				}
				if (vel.y >= -50f) {
					vel.y = 0f - MathF.Abs(vel.x);
				}
				grounded = false;
				playSound("csnailShellBounce", forcePlay: false, sendRpc: true);
				bounces = 0;
			}
		} else {
			if (!(other.gameObject is Wall)) {
				return;
			}
			bounces++;
			if (bounces >= 3) {
				//bounces = 0;
				stopMoving();
				return;
			} else {
				playSound("csnailShellBounce", forcePlay: false, sendRpc: true);
			}
			if ((other.hitData.normal ?? new Point(0f, -1f)).isSideways()) {
				vel.x *= -0.5f;
				incPos(new Point(5 * MathF.Sign(vel.x), 0f));
			} else {
				vel.y *= -0.5f;
				if (vel.y < -300f) {
					vel.y = -300f;
				}
				incPos(new Point(0f, 5 * MathF.Sign(vel.y)));
			}
			
		}
	}
}
