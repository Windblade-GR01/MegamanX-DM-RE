namespace MMXOnline;

public class WSpongeUpChainProj : Projectile
{
	public float dist;

	public float maxDist;

	public bool reversed;

	public Actor wireSponge;

	public bool latched;

	public Point netOrigin;

	public WSpongeUpChainProj(Weapon weapon, Point pos, int xDir, Actor wireSponge, float spinTime, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "wsponge_vine_spike_up", 26, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 292;
		setIndestructableProperties();
		this.wireSponge = wireSponge;
		vel = new Point(0f, -350f);
		maxDist = 50 + (int)(Helpers.clampMax(spinTime, 1.5f) * 100f);
		netOrigin = pos;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer)
		{
			CollideData hit = Global.level.checkCollisionActor(this, 0f, -1f);
			if (hit?.gameObject is Wall wall && !wall.topWall && !wall.isMoving && !reversed)
			{
				latched = true;
				vel.y = 0f;
				base.collider.isTrigger = true;
				Point hitPoint = hit.getHitPointSafe();
				changePos(new Point(pos.x, hitPoint.y + 8f));
				updateDamager(0f);
			}
			dist += MathF.Abs(vel.y * Global.spf);
			if (dist > maxDist && !reversed && !latched)
			{
				reverse();
			}
			if (dist > maxDist * 2f || (reversed && pos.y > wireSponge.getFirstPOIOrDefault().y))
			{
				destroySelf();
			}
		}
	}

	public void reverse()
	{
		reversed = true;
		vel.y *= -1f;
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		Point origin = (ownedByLocalPlayer ? wireSponge.getFirstPOIOrDefault() : netOrigin);
		renderGeneric(origin);
		if (ownedByLocalPlayer)
		{
			netOrigin = origin;
		}
	}

	public void renderGeneric(Point origin)
	{
		float num = MathF.Abs(pos.y - origin.y);
		float len = 8f;
		float pieceCount = num / len;
		for (int i = 0; (float)i < pieceCount; i++)
		{
			Global.sprites["wsponge_vine_base_up"].draw(0, pos.x, origin.y - len * (float)i, xDir, 1, null, 1f, 1f, 1f, -2999900L);
		}
	}
}
