namespace MMXOnline;

public class IceGattlingProj : Projectile
{
	public float sparkleTime;

	public IceGattlingProj(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, ushort netProjId)
		: base(weapon, pos, xDir, 400f, 0.5f, player, "icegattling_proj", 0, 0.1f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.4f;
		reflectable = true;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		projId = 206;
		updateAngle();
		Character character = player.character;
		if (character != null && character.isWhiteAxl())
		{
			projId = 208;
			reflectable = false;
			damager.hitCooldown = 0f;
			damager.damage = 0.25f;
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
		base.update();
		sparkleTime += Global.spf;
		if ((double)sparkleTime > 0.05)
		{
			sparkleTime = 0f;
			new Anim(pos, "shotgun_ice_sparkles", 1, null, destroyOnEnd: true);
		}
	}
}
