namespace MMXOnline;

public class MorphMCThreadProj : Projectile
{
	private Point origin;

	public bool hitCeiling;

	private bool reversed;

	private float reverseDist;

	private float range = 200f;

	public MorphMCThreadProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "morphmc_silk_spike", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 317;
		vel = new Point(0f, -200f);
		origin = pos;
		setIndestructableProperties();
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (deltaPos.y >= 0f)
		{
			damager.damage = 0f;
		}
		else
		{
			damager.damage = 2f;
		}
		if (ownedByLocalPlayer)
		{
			if (moveDistance > range && !reversed)
			{
				reverse();
			}
			if (reversed && moveDistance > reverseDist * 2f)
			{
				destroySelf();
			}
		}
	}

	public void reverse()
	{
		if (!reversed)
		{
			reversed = true;
			vel.y *= -1f;
			reverseDist = moveDistance;
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (!reversed && other.gameObject is Wall wall && !wall.topWall && !wall.isMoving)
		{
			hitCeiling = true;
			stopMoving();
			changePos(other.getHitPointSafe());
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		float dist = origin.y - pos.y;
		int h = 8;
		for (int i = 0; (float)i < dist / (float)h; i++)
		{
			Global.sprites["morphmc_silk_animated"].draw(base.frameIndex, origin.x, origin.y - (float)(i * h), 1, 1, null, 1f, 1f, 1f, -2000000L);
		}
	}
}
