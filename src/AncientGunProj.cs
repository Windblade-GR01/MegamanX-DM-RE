namespace MMXOnline;

public class AncientGunProj : Projectile {
	public float sparkleTime;

	public AncientGunProj(
		Weapon weapon, Point pos, Player player,
		Point bulletDir, ushort netProjId, bool sendRpc = false
	) : base(
		weapon, pos, 1, 600f, 3, player, "ancientgun_proj",
		4, 0.15f, netProjId, player.ownedByLocalPlayer
	) {
		fadeSprite = "ancientgun_proj_fade";
		fadeSound = "ancientGunFade";
		projId = 199;
		base.angle = bulletDir.angle;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 0.14f;
		destroyOnHit = false;
		if (sendRpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update() {
		sparkleTime += Global.spf;
		if ((double)sparkleTime > 0.05) {
			sparkleTime = 0f;
			new Anim(pos, "ancient_gun_sparkles", 1, null, destroyOnEnd: true);
		}
		if (ownedByLocalPlayer && getHeadshotVictim(base.owner, out var victim, out var _)) {
			damager.applyDamage(victim, weakness: false, weapon, this, projId, damager.damage, 26);
			playSound("agheadShot", sendRpc: true);
		}
		base.update();
	}

	public override void onHitWall(CollideData other) {
		base.onHitWall(other);
		destroySelf();
	}

	public override void onHitDamagable(IDamagable damagable) {
		if (damagable is not Actor actor || !actor.ownedByLocalPlayer) {
			return;
		}
		if (damagable is Character character &&
			!character.isInvincible(damager.owner, projId) &&
			!character.charState.immuneToWind &&
			!character.isCCImmune()
		) {
			if (character.isClimbingLadder()) {
				character.setFall();
				return;
			}
			float modifier = 1.33f;
			Point pushVel = getPushVel();
			character.vel.y = pushVel.y * modifier;
			character.xDamagerPushVel = pushVel.x * modifier;
		}
		if (damagable is Maverick maverick && !maverick.state.superArmor &&
			!maverick.isInvincible(damager.owner, projId)
		) {
			float modifier = 1.33f;
			Point pushVel = getPushVel();
			maverick.vel.y = pushVel.y * modifier;
			maverick.xDamagerPushVel = pushVel.x * modifier;
		}
		if (damagable is RideArmor rideArmor && !rideArmor.isInvincible(damager.owner, projId)) {
			float modifier = 1.33f;
			Point pushVel = getPushVel();
			rideArmor.vel.y = pushVel.y * modifier;
			rideArmor.xDamagerPushVel = pushVel.x * modifier;
		}
		if (damagable is Hunter hunter && !hunter.isInvincible(damager.owner, projId)) {
			float modifier = 1.33f;
			Point pushVel = getPushVel();
			hunter.vel.y = pushVel.y * modifier;
			hunter.xDamagerPushVel = pushVel.x * modifier;
		}
	}

	public Point getPushVel() {
		return deltaPos.normalize().times(200f);
	}
}
