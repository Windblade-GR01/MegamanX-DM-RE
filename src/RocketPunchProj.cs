using System.Collections.Generic;

namespace MMXOnline;

public class RocketPunchProj : Projectile {
	public bool reversed;

	public bool returned;

	private Character shooter;

	private Player player;

	public float maxReverseTime;

	public float minTime;

	public float smokeTime;

	public Actor target;

	public RocketPunch rocketPunchWeapon;

	public int pushDir;

	public bool isGrappler;

	public float pushSpeed;

	public static float getSpeed(int type) {
		if (1 == type) {
			return 800;
		}
		return 500;
	}

	public RocketPunchProj(
		RocketPunch weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false,
		bool? grapplerRPC = null
	) : base(
		weapon, pos, xDir, getSpeed(weapon.type), 2, player, weapon.projSprite,
		4, 0.5f, netProjId, player.ownedByLocalPlayer
	) {
		projId = (int)ProjIds.RocketPunch;
		this.player = player;
		shooter = player.character;
		if (grapplerRPC != null) {
			isGrappler = grapplerRPC.Value;
		} else if (
			ownedByLocalPlayer &&
			player?.character != null &&
			player.isVile && player.isGrapplerVile()
		) {
			isGrappler = true;
		}
		destroyOnHit = false;
		shouldShieldBlock = false;
		if (player.character != null) {
			setzIndex(player.character.zIndex - 100);
		}
		minTime = 0.27f;
		maxReverseTime = 0.225f;
		rocketPunchWeapon = weapon;
		pushSpeed = 0;
		if (weapon.type == 0) {
			damager.damage = 2;
			damager.flinch = 13;
		}
		if (weapon.type == 1) {
			damager.damage = 2;
			damager.flinch = 0;
			maxReverseTime = 0.1f;
			projId = (int)ProjIds.SpoiledBrat;
			pushSpeed = -200;
			damager.noFlinchPush = true;
		} else if (weapon.type == 2) {
			damager.hitCooldown = 0.5f;
			damager.damage = 1;
			damager.flinch = 4;
			maxReverseTime = 0.125f;
			pushSpeed = 400;
			projId = (int)ProjIds.InfinityGig;
			damager.noFlinchPush = true;
		}
		pushDir = xDir;
		if (isGrappler) {
			isGrappler = true;
		}
		// Send netcode RPC.
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir, new byte[] { isGrappler ? (byte)1 : (byte)0 });
		}
	}

	public override void update() {
		base.update();
		if (!ownedByLocalPlayer) {
			return;
		}
		if (shooter == null || shooter.destroyed) {
			destroySelf("explosion", "explosion", disableRpc: true);
			return;
		}
		smokeTime += Global.spf;
		if (smokeTime > 0.08f) {
			smokeTime = 0f;
			new Anim(pos, "torpedo_smoke", xDir, null, destroyOnEnd: true).setzIndex(zIndex - 100);
		}
		if (rocketPunchWeapon.type == 2 && target == null) {
			if (weapon.type == 2) {
				foreach (Actor t in Global.level.getTargets(shooter.pos, player.alliance, checkWalls: true)) {
					if (shooter.isFacing(t) && MathF.Abs(t.pos.y - shooter.pos.y) < 120f) {
						target = t;
						break;
					}
				}
			}
		}
		if (!reversed && target != null) {
			if (pos.x > target.pos.x) {
				xDir = -1;
			} else {
				xDir = 1;
			}
			Point targetPos = target.getCenterPos();
			move(new Point(0, pos.directionToNorm(targetPos).times(speed).y));
		}
		if (!reversed && time > maxReverseTime) {
			reversed = true;
		}
		if (!reversed) {
			return;
		}
		vel = new Point(0f, 0f);
		if (pos.x > shooter.pos.x) {
			xDir = -1;
		} else {
			xDir = 1;
		}
		Point returnPos = shooter.getCenterPos();
		if (shooter.sprite.name == "vile_rocket_punch") {
			Point poi = shooter.pos;
			List<Point> pois = shooter.sprite.getCurrentFrame()?.POIs;
			if (pois != null && pois.Count > 0) {
				poi = pois[0];
			}
			returnPos = shooter.pos.addxy(poi.x * (float)shooter.xDir, poi.y);
		}
		move(pos.directionToNorm(returnPos).times(speed));
		if (pos.distanceTo(returnPos) < 10f) {
			returned = true;
			destroySelf();
		}
	}

	public override void onHitDamagable(IDamagable damagable) {
		base.onHitDamagable(damagable);
		if (isRunByLocalPlayer()) {
			reversed = true;
			RPC.actorToggle.sendRpc(netId, RPCActorToggleType.ReverseRocketPunch);
		}
	}

	public override void onDamageHit(IDamagable damagable, bool didDamage) {
		base.onDamageHit(damagable, didDamage);
		if (!didDamage) {
			return;
		}
		if (damagable is Character character && pushSpeed != 0) {
			if (isGrappler) {
				character.xFlinchPushVel += pushDir * pushSpeed;
			} else {
				character.xFlinchPushVel += pushDir * pushSpeed;
			}
		}
	}
}

