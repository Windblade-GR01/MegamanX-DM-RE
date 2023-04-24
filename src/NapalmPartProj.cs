namespace MMXOnline;

public class NapalmPartProj : Projectile
{
	private int times;

	private int maxTimes = 2;

	private float xDist;

	private float maxXDist;

	private float napalmTime;

	private float timeOffset;

	private float napalmPeriod = 0.5f;

	public NapalmPartProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool isTimeOffset, float xDist, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "napalm_part", 0, 0.33f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 178;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir, (byte)(isTimeOffset ? 1 : 0));
		}
		useGravity = true;
		base.collider.wallOnly = true;
		destroyOnHit = false;
		shouldShieldBlock = false;
		/*fadeSprite = "napalm_part_fade";
		fadeOnAutoDestroy = true;*/
		gravityModifier = 0.25f;
		base.frameIndex = Helpers.randomRange(0, sprite.frames.Count - 1);
		if (isTimeOffset)
		{
			timeOffset = napalmPeriod * 0.5f;
		}
		maxXDist = xDist;
		visible = false;

		maxTime = 1.3f;
		if (player?.character != null && player.isVile && player.isGrapplerVile()) {
			maxTime *= 0.6f;
		}
	}

	public override void update()
	{
		base.update();
		if (isUnderwater())
		{
			destroySelf();
		}
		else
		{
			if (time < timeOffset)
			{
				return;
			}
			visible = true;
			napalmTime += Global.spf;
			if (!Options.main.lowQualityParticles())
			{
				alpha = 2f * (napalmPeriod - napalmTime);
				xScale = 1f + napalmTime * 2f;
				yScale = 1f + napalmTime * 2f;
			}
			if (ownedByLocalPlayer && xDist < MathF.Abs(maxXDist))
			{
				xDist += MathF.Abs(maxXDist * 0.25f);
				move(new Point(maxXDist * 0.25f, 0f), useDeltaTime: false);
			}
			if (napalmTime > napalmPeriod)
			{
				napalmTime = 0f;
				times++;
				if (ownedByLocalPlayer && times >= maxTimes)
				{
					destroySelf();
				}
			}
		}
	}

	public override void onHitWall(CollideData other)
	{
		_ = ownedByLocalPlayer;
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
	}
}
