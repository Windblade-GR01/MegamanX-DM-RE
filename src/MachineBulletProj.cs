namespace MMXOnline;

public class MachineBulletProj : Projectile
{
	public MachineBulletProj(Weapon weapon, Point pos, Player player, Point bulletDir, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 600f, 1f, player, "machinebullet_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "machinebullet_proj_fade";
		projId = 198;
		base.angle = bulletDir.angle;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 0.22f;
		reflectable = true;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		destroySelf();
	}

	public override void update()
	{
		if (ownedByLocalPlayer && getHeadshotVictim(base.owner, out var victim, out var hitPoint))
		{
			if (hitPoint.HasValue)
			{
				changePos(hitPoint.Value);
			}
			damager.applyDamage(victim, weakness: false, weapon, this, projId, damager.damage * 1.5f);
			damager.damage = 0f;
			playSound("headShot");
			destroySelf();
		}
		else
		{
			base.update();
		}
	}
}
