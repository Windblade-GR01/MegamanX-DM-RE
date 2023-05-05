namespace MMXOnline;

public class StunShotProj : Projectile
{
	public StunShotProj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 150f, 0f, player, (type == 0) ? "vile_stun_shot" : "vile_ebomb_start", 0, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		projId = (int)ProjIds.StunShot;
		maxTime = 0.75f;
		destroyOnHit = true;
		if (vel.HasValue)
		{
			if (type == 0)
			{
				Point norm = vel.Value.normalize();
				base.vel.x = norm.x * speed * (float)player.character.getShootXDir();
				base.vel.y = norm.y * speed;
				base.vel.x *= 1.5f;
				base.vel.y *= 2f;
			}
			else
			{
				base.vel = vel.Value;
			}
		}
		if (type == 1)
		{
			damager.damage = 1f;
			damager.hitCooldown = 1f;
			projId = (int)NewProjIds.SpreadShot;
		} else {
			fadeSprite = "vile_stun_shot_fade";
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
