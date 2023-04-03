namespace MMXOnline;

public class AcidBurstProjCharged : Projectile
{
	private int bounces;

	private bool acidSplashOnce;

	public AcidBurstProjCharged(Weapon weapon, Point pos, int xDir, int type, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 0f, player, "acidburst_charged_start", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 4f;
		projId = 50;
		useGravity = true;
		reflectableByFlameBurner = true;
		fadeSound = "acidBurst";
		switch (type)
		{
		case 0:
			vel = new Point(xDir * 75, -270f);
			break;
		case 1:
			vel = new Point(xDir * 150, -200f);
			break;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		//checkBigAcidUnderwater();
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
			//checkBigAcidUnderwater();
		}
	}

	public override void onHitWall(CollideData other)
	{
		if (!ownedByLocalPlayer)
		{
			return;
		}
		acidSplashEffect(other, ProjIds.AcidBurstSmall);
		bounces++;
		if (bounces > 4)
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
			acidSplashParticles(pos, isSide: false, 1, 1, ProjIds.AcidBurstSmall);
			acidFadeEffect();
		}
		base.onHitDamagable(damagable);
	}
}
