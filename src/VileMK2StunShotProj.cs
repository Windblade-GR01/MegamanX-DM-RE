namespace MMXOnline;

public class VileMK2StunShotProj : Projectile
{
	public VileMK2StunShotProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 150f, 1f, player, "vile_stun_shot2", 0, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "vile_stun_shot_fade";
		projId = 145;
		maxTime = 0.75f;
		destroyOnHit = true;
		reflectableByFlameBurner = true;
		if (vel.HasValue)
		{
			Point norm = vel.Value.normalize();
			base.vel.x = norm.x * speed * (float)player.character.getShootXDir();
			base.vel.y = norm.y * speed;
			base.vel.x *= 1.5f;
			if (player.character.charState is InRideArmor)
			{
				base.vel.y *= 1.5f;
			}
			else
			{
				base.vel.y *= 2f;
			}
			if (base.vel.y == 0f)
			{
				base.vel.y = 5f;
			}
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		if (player?.character != null && player.isVile && player.isGrapplerVile()) {
			maxTime /= 2f;
		}
	}

	public override void update()
	{
		base.update();
	}
}
