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
		: base(weapon, pos, xDir, 0f, 2f, player, (type == 0) ? "boomerang_charge" : "boomerang_charge2", 26, 0.65f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 23;
		maxTime = 1f;
		customAngleRendering = true;
		base.angle = angle;
		this.type = type;
		shouldShieldBlock = false;
		this.twin = twin;
		destroyOnHit = true;
		if (twin != null) {
			damager.damage = 0;
			damager.flinch = 0;
			damager.hitCooldown = 0;
			projId = -1;
			destroyOnHit = false;
		}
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
			incPos(lerpOffset.times(Global.spf * 1f));
			lerpTime += Global.spf * 1f;
		}
		vel.x = Helpers.cosd(base.angle.Value) * maxSpeed;
		vel.y = Helpers.sind(base.angle.Value) * maxSpeed;
		if (type == 0)
		{
			if ((double)time > 0.1 && (double)time < 0.72)
			{
				base.angle += Global.spf * 900f;
			}
		}
		else if ((double)time > 0.15 && (double)time < 0.77)
		{
			base.angle += Global.spf * 900f;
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
