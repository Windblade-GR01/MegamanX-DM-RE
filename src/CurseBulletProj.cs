
namespace MMXOnline;

// The Ancient Gun curse bullet.
public class CurseBulletProj : Projectile {
	public CurseBulletProj(
		Weapon weapon, Point pos, int chargeLevel,
		Player player, Point bulletDir,
		ushort netProjId, bool sendRpc = false
	) : base(
		weapon, pos, 1, 300f, 2f,
		player, "cursebullet_proj",
		4, 0.2f,
		netProjId, player.ownedByLocalPlayer
	) {
		// Default sprite and propieties.
		fadeSprite = "cursebullet_proj_fade";
		projId = (int)NewProjIds.CurseBullet;

		// Axl angular bullet speed.
		angle = bulletDir.angle;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 0.4f;

		// Reflection and destroy propieties,
		reflectable = true;
		reflectableByFlameBurner = false;
		destroyOnHit = true;
		destroyOnHitWall = true;

		// Change damage based on level.
		if (chargeLevel == 2) {
			damager.damage = 3f;
			damager.flinch = 13;
			speed *= 1.5f;
			maxTime = 0.5f;
			xScale = 1.25f;
			yScale = 1.25f;
		}
		if (chargeLevel >= 3) {
			damager.damage = 4f;
			damager.flinch = 26;
			speed *= 2f;
			maxTime = 0.6f;
			xScale = 1.5f;
			yScale = 1.5f; 
			forceDeflect = true;
		}

		// Netcode to create on other players PCs.
		if (sendRpc) {
			rpcCreateAngle(pos, player, netProjId, (int)vel.angle, new byte[] { (byte)chargeLevel });
		}
	}

	public override void onHitDamagable(IDamagable damagable) {
		if (damagable is not Actor actor || !actor.ownedByLocalPlayer) {
			return;
		}
		if (damagable is Character character &&
			!character.charState.invincible &&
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
		base.onHitDamagable(damagable);
	}

	public Point getPushVel() {
		return deltaPos.normalize().times(200f);
	}
}
