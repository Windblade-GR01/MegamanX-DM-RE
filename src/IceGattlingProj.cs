namespace MMXOnline;

public class IceGattlingProj : Projectile
{
	public float sparkleTime;

	public IceGattlingProj(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, ushort netProjId)
		: base(weapon, pos, xDir, 400f, 1f, player, "icegattling_proj", 0, 0.1f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.4f;
		reflectable = true;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		pixelPerfectRotation = true;
		projId = 205;
		updateAngle();
		Character character = player.character;
		if (character != null && character.isWhiteAxl())
		{
			projId = 207;
		}
	}

	public void updateAngle()
	{
		base.angle = vel.angle;
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		destroySelf();
	}

	public override void update()
	{
		if (getHeadshotVictim(base.owner, out var victim, out var _))
		{
			damager.applyDamage(victim, weakness: false, weapon, this, 206);
			damager.damage = 0f;
			destroySelf();
			return;
		}
		base.update();
		sparkleTime += Global.spf;
		if ((double)sparkleTime > 0.05)
		{
			sparkleTime = 0f;
			new Anim(pos, "shotgun_ice_sparkles", 1, null, destroyOnEnd: true);
		}
	}
}
