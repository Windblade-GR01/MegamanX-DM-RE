namespace MMXOnline;

public class RollingShieldProj : Projectile
{
	public RollingShieldProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 200f, 2f, player, "rolling_shield", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 12;
		fadeSprite = "explosion";
		fadeSound = "explosion";
		useGravity = true;
		base.collider.wallOnly = true;
		vel.x = 0f;
	}

	public override void update()
	{
		if (!ownedByLocalPlayer)
		{
			base.update();
			return;
		}
		move(new Point(xDir * 200, 0f));
		if (Global.level.checkCollisionActor(this, 0f, -1f) == null)
		{
			CollideData collideData = Global.level.checkCollisionActor(this, xDir, 0f, vel);
			if (collideData != null)
			{
				HitData hitData = collideData.hitData;
				if (hitData != null && hitData.normal.HasValue && !collideData.hitData.normal.Value.isAngled())
				{
					xDir *= -1;
				}
			}
		}
		base.update();
		if ((double)time > 1.5)
		{
			destroySelf(fadeSprite, fadeSound);
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (!(damagable is TorpedoProj))
		{
			base.onHitDamagable(damagable);
		}
	}
}
