namespace MMXOnline;

public class VileCannonProj : Projectile
{
	public VileCannonProj(VileCannon weapon, Point pos, int xDir, int gizmoNum, Player player, ushort netProjId, Point? vel = null, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 3f, player, weapon.projSprite, 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = weapon.fadeSprite;
		projId = 130;
		maxTime = 0.5f;
		destroyOnHit = true;
		if (weapon.type == 0)
		{
			xScale = 0.75f * (float)xDir;
			yScale = 0.75f;
		}
		else if (weapon.type == 1)
		{
			xScale = xDir;
			damager.damage = 4f;
			damager.flinch = 26;
			projId = 132;
			maxTime = 0.35f;
		}
		else if (weapon.type == 2)
		{
			xScale = 0.75f * (float)xDir;
			yScale = 0.75f;
			if (player.vileAmmo >= 32f - weapon.vileAmmoUsage)
			{
				damager.damage = 3f;
			}
			else if (player.vileAmmo >= 32f - weapon.vileAmmoUsage * 2f)
			{
				damager.damage = 2f;
			}
			else
			{
				damager.damage = 1f;
			}
			projId = 131;
		}
		if (vel.HasValue)
		{
			Point norm = vel.Value.normalize();
			base.vel.x = norm.x * speed * (float)xDir;
			base.vel.y = norm.y * speed;
		}
		pixelPerfectRotation = true;
		base.angle = base.vel.angle;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		base.angle = vel.angle;
	}
}
