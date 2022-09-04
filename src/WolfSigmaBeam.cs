namespace MMXOnline;

public class WolfSigmaBeam : Projectile
{
	private Point origin;

	private bool hitWall;

	private const float beamMidHeight = 16f;

	private const float beamEndHeight = 14f;

	public WolfSigmaBeam(Weapon weapon, Point pos, int xDir, int yDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 800f, 10f, player, "ws_proj_beam", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		base.yDir = yDir;
		origin = pos;
		projId = 220;
		destroyOnHit = false;
		shouldShieldBlock = false;
		base.frameSpeed = 0f;
		vel = new Point(0f, (float)yDir * speed);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		int pieceCount = getPiecesThatFit();
		Rect rect = base.collider._shape.getRect();
		if (yDir == 1)
		{
			rect.y1 = (pieceCount + 1) * -14;
		}
		else
		{
			rect.y1 = -14f;
			rect.y2 = pieceCount * 14;
		}
		base.collider._shape = rect.getShape();
		if (pieceCount >= 6 && !hitWall)
		{
			hitWall = true;
			vel.y = 0f;
		}
		if (hitWall)
		{
			base.frameIndex = 1;
			origin.y += Global.spf * speed * (float)yDir;
			if ((yDir == 1 && origin.y >= pos.y) || (yDir == -1 && origin.y <= pos.y))
			{
				base.frameIndex = 2;
				destroySelf();
			}
		}
		else if (time > 0.5f)
		{
			destroySelf();
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		int piecesThatFit = getPiecesThatFit();
		int i;
		for (i = 0; i < piecesThatFit; i++)
		{
			Global.sprites["ws_beam_mid"].draw(0, pos.x, pos.y - (float)i * 16f * (float)yDir, 1, 1, null, 1f, 1f, 1f, zIndex - 100);
		}
		if (yDir == -1)
		{
			i--;
		}
		Global.sprites["ws_beam_start"].draw((!Global.isOnFrameCycle(2)) ? 1 : 0, pos.x, pos.y - (float)i * 16f * (float)yDir, 1, yDir, null, 1f, 1f, 1f, zIndex - 100);
	}

	private int getPiecesThatFit()
	{
		int piecesThatFit = MathF.Floor(MathF.Abs(pos.y - origin.y) / 16f);
		if (piecesThatFit > 6)
		{
			piecesThatFit = 6;
		}
		return piecesThatFit;
	}
}
