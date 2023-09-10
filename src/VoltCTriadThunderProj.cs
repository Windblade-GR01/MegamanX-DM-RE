namespace MMXOnline;

public class VoltCTriadThunderProj : Projectile
{
	public bool electrified;

	public VoltCatfish vc;

	public VoltCTriadThunderProj(Weapon weapon, Point pos, int xDir, int type, Point velDir, VoltCatfish vc, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, (type == 0) ? "voltc_proj_triadt_deactivated" : "voltc_proj_ball", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 352;
		destroyOnHit = false;
		shouldShieldBlock = false;
		vel = velDir.normalize().times(150f);
		base.collider.wallOnly = true;
		maxTime = 2.6f;
		this.vc = vc;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public void electrify()
	{
		if (!electrified)
		{
			electrified = true;
			changeSprite("voltc_proj_triadt_electricity", resetFrame: true);
			time = 0f;
		}
	}

	public override void update()
	{
		base.update();
		if (sprite.name == "voltc_proj_ball")
		{
			damager.flinch = 4;
		}
		else if (sprite.name == "voltc_proj_triadt_electricity")
		{
			damager.flinch = 4;
			damager.hitCooldown = 0.25f;
		}
		if (time > 0.75f)
		{
			stopMoving();
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (ownedByLocalPlayer)
		{
			if (vel.isZero() &&
				sprite.name == "voltc_proj_triadt_deactivated" &&
				other.gameObject is VoltCTriadThunderProj ttp &&
				ttp.ownedByLocalPlayer &&
				ttp.owner == base.owner &&
				ttp.sprite.name == "voltc_proj_ball"
			) {
				electrify();
				ttp.destroySelf();
			}
			else if (other.gameObject is VoltCatfish vc && vc.state is VoltCSuckState && vc.ownedByLocalPlayer && vc == this.vc)
			{
				vc.addFixedAmmo(electrified ? 8 : 4);
				destroySelf();
			}
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (ownedByLocalPlayer)
		{
			if (other.isGroundHit() || other.isCeilingHit())
			{
				vel.y = 0f;
			}
			else
			{
				vel = Point.zero;
			}
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		if (ownedByLocalPlayer)
		{
			vc?.mines.Remove(this);
		}
	}
}
