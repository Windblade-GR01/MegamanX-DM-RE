namespace MMXOnline;

public class BoomerangProjCharged : Projectile
{
	public float angleDist;

	public float turnDir = 1f;

	public Pickup pickup;

	public float maxSpeed = 400f;

	public int type;

	public Point blurPosOffset;

	public BoomerangProjCharged twin;

	public Point lerpOffset;

	public float lerpTime;

	public BoomerangProjCharged(Weapon weapon, Point pos, Point? lerpToPos, int xDir, Player player, float angle, int type, ushort netProjId, BoomerangProjCharged twin)
		: base(weapon, pos, xDir, 0f, 2f, player, (type == 0) ? "boomerang_charge" : "boomerang_charge2", 13, 0.375f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 22;
		maxTime = 1.2f;
		customAngleRendering = true;
		base.angle = angle;
		this.type = type;
		shouldShieldBlock = false;
		this.twin = twin;
		destroyOnHit = false;
		if (lerpToPos.HasValue)
		{
			lerpOffset = lerpToPos.Value.subtract(pos);
		}
	}

	public override void renderFromAngle(float x, float y)
	{
		sprite.draw(base.frameIndex, pos.x + x, pos.y + y, 1, 1, getRenderEffectSet(), 1f, 1f, 1f, zIndex);
	}

	public override void update()
	{
		base.update();
		if (lerpTime < 1f)
		{
			incPos(lerpOffset.times(Global.spf * 15f));
			lerpTime += Global.spf * 15f;
		}
		vel.x = Helpers.cosd(base.angle.Value) * maxSpeed;
		vel.y = Helpers.sind(base.angle.Value) * maxSpeed;
		if (type == 0)
		{
			if ((double)time > 0.1 && (double)time < 0.72)
			{
				base.angle += Global.spf * 500f;
			}
		}
		else if ((double)time > 0.15 && (double)time < 0.77)
		{
			base.angle += Global.spf * 500f;
		}
	}

	public override void onDestroy()
	{
		if (twin != null)
		{
			twin.destroySelfNoEffect();
		}
	}
}
