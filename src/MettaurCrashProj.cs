using SFML.Graphics;

namespace MMXOnline;

public class MettaurCrashProj : Projectile
{
	private int numHits = 0;

	public bool hasHitWall = false;

	public MettaurCrashProj(Weapon weapon, Point pos, Player player, Point bulletDir, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 600f, 1f, player, "axl_bullet", 0, 0.1f, netProjId, player.ownedByLocalPlayer)
	{ 
		fadeSprite = "axl_bullet_fade";
		projId = 195;
		base.angle = bulletDir.angle;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 0.3f;
		reflectable = true;
		reflectableByFlameBurner = true;
		destroyOnHit = false;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void render(float x, float y)
	{
		DrawWrappers.DrawLine(pos.x, pos.y, pos.x + deltaPos.normalize().x * 10f, pos.y + deltaPos.normalize().y * 10f, Color.Yellow, 2f, 0L);
	}

	public override void onHitDamagable(IDamagable damagable) {
		base.onHitDamagable(damagable);
		if (!ownedByLocalPlayer) {
			return;
		}
		if (damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, projId)) {
			if (damagable.projectileCooldown.ContainsKey(projId + "_" + owner.id) && 
				damagable.projectileCooldown[projId + "_" + owner.id] >= damager.hitCooldown
			) {
				numHits++;
			}
			if (numHits >= 2) {
				destroySelf();
			}
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer && !hasHitWall) {
			hasHitWall = true;
			numHits++;
			if (numHits >= 2) {
				destroySelf();
				return;
			}
			updateDamager(damager.damage - 1, 0);
		}
	}
}
