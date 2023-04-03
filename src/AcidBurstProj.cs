namespace MMXOnline;

public class AcidBurstProj : Projectile
{
	public AcidBurstProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 0f, player, "acidburst_proj", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		useGravity = true;
		reflectableByFlameBurner = true;
		maxTime = 1.5f;
		projId = 48;
		vel = new Point(xDir * 100, -200f);
		fadeSound = "acidBurst";
		//checkUnderwater();
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (!base.owner.isDead)
		{
			if (base.owner.input.isHeld("up", base.owner))
			{
				vel.y = Helpers.clampMin(vel.y - Global.spf * 10000f, -200f);
				vel.x = 0f;
				/*useGravity = false;
				maxTime = 1f;*/
			}
			if (base.owner.input.isHeld("down", base.owner))
			{
				vel.y = Helpers.clampMax(vel.y + Global.spf * 10000f, 200f);
				vel.x = 0f;
				/*useGravity = false;
				maxTime = 1f;*/
			}
		}
	}

	public void checkUnderwater()
	{
		if (isUnderwater())
		{
			new BubbleAnim(pos, "bigbubble1").vel = new Point(0f, -75f);
			Global.level.delayedActions.Add(new DelayedAction(delegate
			{
				new BubbleAnim(pos, "bigbubble2").vel = new Point(0f, -75f);
			}, 0.1f));
			destroySelf();
		}
	}

	public override void onHitWall(CollideData other)
	{
		if (ownedByLocalPlayer)
		{
			acidSplashEffect(other, ProjIds.AcidBurstSmall);
			destroySelf();
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (ownedByLocalPlayer)
		{
			acidFadeEffect();
		}
		base.onHitDamagable(damagable);
	}
}
