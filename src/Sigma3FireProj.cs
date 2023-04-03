namespace MMXOnline;

public class Sigma3FireProj : Projectile
{
	private int upDownDir;

	private bool startedWallCrawl;

	private int spriteXDir = 1;

	private string spriteName;

	private float smokeTime;

	public Sigma3FireProj(Weapon weapon, Point pos, float angle, int upDownDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 0f, 2f, player, "sigma3_proj_fire", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 387;
		maxTime = 0.75f;
		reflectableByFlameBurner = true;
		base.angle = angle;
		vel = Point.createFromAngle(angle).times(250f);
		this.upDownDir = upDownDir;
		spriteName = sprite.name;
		wallCrawlSpeed = 250f;
		wallCrawlUpdateAngle = true;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		bool underwater = isUnderwater();
		if (underwater)
		{
			smokeTime += Global.spf;
			if (smokeTime > 0.1f)
			{
				smokeTime = 0f;
				new Anim(pos, "torpedo_smoke", xDir, null, destroyOnEnd: true);
			}
		}
		if (!ownedByLocalPlayer)
		{
			return;
		}
		string spriteNameToChangeTo = (underwater ? "sigma3_proj_fire_underwater" : spriteName);
		changeSpriteIfDifferent(spriteNameToChangeTo, resetFrame: true);
		if (startedWallCrawl)
		{
			updateWallCrawl();
			if (spriteXDir == -1)
			{
				base.angle -= 180f;
			}
		}
		else if (upDownDir != 0)
		{
			if (base.owner.input.isHeld("down", base.owner))
			{
				vel.y = 250f;
			}
			else if (base.owner.input.isHeld("up", base.owner))
			{
				vel.y = -250f;
			}
			else
			{
				vel.y = 0f;
			}
		}
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (Global.level.levelData.wallPathNodes.Count == 0 || startedWallCrawl || !ownedByLocalPlayer)
		{
			return;
		}
		setupWallCrawl(deltaPos);
		stopMoving();
		startedWallCrawl = true;
		changePos(other.getHitPointSafe());
		if (deltaPos.x >= 0f)
		{
			spriteXDir = 1;
			spriteName = "sigma3_proj_fire_ground";
			if (!isUnderwater())
			{
				changeSprite(spriteName, resetFrame: true);
			}
		}
		else
		{
			spriteXDir = -1;
			spriteName = "sigma3_proj_fire_ground_left";
			if (!isUnderwater())
			{
				changeSprite(spriteName, resetFrame: true);
			}
		}
	}
}
