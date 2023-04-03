namespace MMXOnline;

public class IceGattlingProj : Projectile
{
	public float sparkleTime;

	public IceGattlingProj(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, ushort netProjId)
		: base(weapon, pos, xDir, 600f, 0.76f, player, "icegattling_proj", 0, 0, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.28f;
		reflectable = true;
		reflectableByFlameBurner = true;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		projId = (int)ProjIds.IceGattling;
		fadeSprite = "icegattling_proj_fade";
		updateAngle();
		Character character = player.character;
		if (character != null && character.isWhiteAxl())
		{
			projId = (int)ProjIds.IceGattlingHyper;
			damager.damage = 0.4f;
			speed *= 1.5f;
			maxTime = 0.187f;
		}
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		updateAngle();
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
