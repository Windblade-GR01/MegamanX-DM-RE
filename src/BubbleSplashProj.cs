namespace MMXOnline;

public class BubbleSplashProj : Projectile
{
	public BubbleSplashProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 75f, 0.75f, player, "bubblesplash_proj_start", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.75f;
		useGravity = false;
		vel.y = -20f * Helpers.randomRange(0.75f, 1.25f);
		vel.x *= Helpers.randomRange(0.75f, 1.25f);
		if (!player.input.isHeld("dash", player))
		{
			vel.y *= 0.55f;
			vel.x *= 1.45f;
		}
		else
		{
			vel.x *= 2.5f;
		}
		fadeSprite = "bubblesplash_pop";
		fadeSound = "bubbleSplashPop";
		fadeOnAutoDestroy = true;
		projId = 29;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (sprite.name == "bubblesplash_proj_start" && isAnimOver())
		{
			int num = Helpers.randomRange(0, 2);
			if (num == 0)
			{
				changeSprite("bubblesplash_proj", resetFrame: true);
			}
			if (num == 1)
			{
				changeSprite("bubblesplash_proj2", resetFrame: true);
			}
			if (num == 2)
			{
				changeSprite("bubblesplash_proj3", resetFrame: true);
			}
		}
		vel.y -= Global.spf * 100f;
	}
}
