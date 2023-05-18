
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
		4, 0.1f,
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
}
