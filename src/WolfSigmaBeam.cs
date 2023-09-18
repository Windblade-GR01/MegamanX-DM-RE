namespace MMXOnline;

public class WolfSigmaBeam : Projectile
{
	private Point origin;

	private bool hitWall;

	private const float beamMidHeight = 16f;

	private const float beamEndHeight = 14f;

	private int type;

	private int frameCount;

	private float newFrameTime;

	private int newFrameIndex;

	public WolfSigmaBeam(Weapon weapon, Point pos, int xDir, int yDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 800f, 6f, player, (type == 0) ? "ws_proj_beam" : "wsponge_thunder_point", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		base.yDir = yDir;
		this.type = type;
		origin = pos;
		if (type == 0)
		{
			projId = 240;
			frameCount = 2;
		}
		else
		{
			projId = 294;
			frameCount = 4;
			fadeSprite = "wsponge_thunder_fade";
			startSound = "wspongeThunder";
			fadeOnAutoDestroy = true;
			damager.damage = 2;
			damager.flinch = 13;
			damager.hitCooldown = 0.15f;
		}
		switch (type)
		{
		case 0:
			maxTime = 0.5f;
			break;
		case 1:
			maxDistance = 100f;
			break;
		case 2:
			maxTime = 0.5f;
			break;
		}
		destroyOnHit = false;
		shouldShieldBlock = false;
		base.frameSpeed = 0f;
		vel = new Point(0f, (float)yDir * speed);
		if (!ownedByLocalPlayer)
		{
			maxTime = float.MaxValue;
			maxDistance = float.MaxValue;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		newFrameTime += Global.spf;
		if (newFrameTime > 0.03f)
		{
			newFrameTime = 0f;
			newFrameIndex++;
			if (newFrameIndex >= frameCount)
			{
				newFrameIndex = 0;
			}
		}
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
		if (type == 0)
		{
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
		}
		else if (ownedByLocalPlayer && pieceCount >= 6 && !hitWall)
		{
			CollideData hit = Global.level.checkCollisionShape(new Rect(pos.x - 5f, pos.y, pos.x + 5f, pos.y + 10f).getShape(), null);
			if (hit != null)
			{
				hitWall = true;
				vel.y = 0f;
				changePos(hit.getHitPointSafe().addxy(0f, -8f));
				destroySelf();
			}
		}
	}

	public override void render(float x, float y)
	{
		base.render(x, y);
		string midSprite = "ws_beam_mid";
		string startSprite = "ws_beam_start";
		if (type != 0)
		{
			midSprite = "wsponge_thunder_mid";
			startSprite = "";
		}
		int piecesThatFit = getPiecesThatFit();
		int i;
		for (i = 0; i < piecesThatFit; i++)
		{
			Global.sprites[midSprite].draw(newFrameIndex, pos.x, pos.y - (float)i * 16f * (float)yDir, 1, 1, null, 1f, 1f, 1f, zIndex - 100);
		}
		if (!string.IsNullOrEmpty(startSprite))
		{
			if (yDir == -1)
			{
				i--;
			}
			Global.sprites[startSprite].draw(newFrameIndex, pos.x, pos.y - (float)i * 16f * (float)yDir, 1, yDir, null, 1f, 1f, 1f, zIndex - 100);
		}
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
