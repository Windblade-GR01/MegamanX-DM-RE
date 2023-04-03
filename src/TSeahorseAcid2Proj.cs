namespace MMXOnline;

public class TSeahorseAcid2Proj : Projectile
{
	private int bounces;

	private int type;

	private bool once;

	private bool acidSplashOnce;

	public TSeahorseAcid2Proj(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 0f, player, "tseahorse_proj_acid", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 4f;
		projId = 343;
		useGravity = true;
		fadeSound = "acidBurst";
		reflectableByFlameBurner = true;
		vel = new Point(xDir * 112, -235f);
		this.type = type;
		if (type == 2)
		{
			vel = new Point(xDir * 50, -300f);
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		checkBigAcidUnderwater();
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer)
		{
			if (sprite.name == "acidburst_charged_start" && isAnimOver())
			{
				changeSprite("acidburst_charged", resetFrame: true);
				vel.x = xDir * 100;
			}
			checkBigAcidUnderwater();
		}
	}

	public override void onHitWall(CollideData other)
	{
		if (!ownedByLocalPlayer)
		{
			return;
		}
		acidSplashEffect(other, ProjIds.TSeahorseAcid2);
		bounces++;
		if (bounces > 3)
		{
			destroySelf();
			return;
		}
		if ((other.hitData.normal ?? new Point(0f, -1f)).isSideways())
		{
			vel.x *= -1f;
			incPos(new Point(5 * MathF.Sign(vel.x), 0f));
		}
		else
		{
			if (type == 1 && !once)
			{
				once = true;
				vel.x *= -1f;
			}
			vel.y *= -1f;
			if (vel.y < -300f)
			{
				vel.y = -300f;
			}
			incPos(new Point(0f, 5 * MathF.Sign(vel.y)));
		}
		playSound("acidBurst", forcePlay: false, sendRpc: true);
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (ownedByLocalPlayer && !acidSplashOnce)
		{
			acidSplashOnce = true;
			acidSplashParticles(pos, isSide: false, 1, 1, ProjIds.TSeahorseAcid2);
			acidFadeEffect();
		}
		base.onHitDamagable(damagable);
	}
}
