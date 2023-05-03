namespace MMXOnline;

public class MovingWheelProj : Projectile
{
	private int started;

	private float soundTime;

	private float startMaxTime = 2.5f;

	private int hitCount;

	private float hitCooldown;

	public MovingWheelProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "movingwheel_proj", 26, 1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 219;
		Character character = player.character;
		if (character != null && character.isWhiteAxl())
		{
			startMaxTime = 5f;
		}
		maxTime = startMaxTime;
		useGravity = true;
		base.collider.isTrigger = false;
		base.collider.wallOnly = true;
		destroyOnHit = true;
		damager.flinch = 26;
		destroyOnHit = false;
		xScale = 0.75f;
		yScale = 0.75f;
		base.angle = 0f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	//public override void onHitDamagable(IDamagable damagable)
	//{
		//base.onHitDamagable(damagable);
		//if (!(hitCooldown > 0f) && started != 0)
		//{
			//hitCooldown = 0.75f;
			//speed *= 0.66f;
			//damager.damage -= 1f;
		//	damager.flinch /= 2;
		//	hitCount++;
		//	if (damager.damage <= 1f)
		//	{
		//		damager.damage = 1f;
		//		damager.flinch = 0;
		//	}
		//	updateDamager();
		//	_ = hitCount;
		//	_ = 3;
		//}
	//}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref hitCooldown);
		if (started == 0)
		{
			if (base.frameIndex > 0)
			{
				base.frameIndex = 0;
			}
			if (grounded)
			{
				started = 1;
				damager.damage = 1f;
				damager.hitCooldown = 0.25f;
				if (isDefenderFavored())
				{
					damager.damage = 4f;
				}
				damager.flinch = 0;
				destroyOnHit = false;
				maxTime = startMaxTime;
				speed = 150f;
				updateDamager();
			}
		}
		if (started != 1)
		{
			return;
		}
		vel.x = (float)xDir * speed;
		base.angle += (float)xDir * speed * 3f * Global.spf;
		if (Global.level.checkCollisionActor(this, 0f, -1f) == null)
		{
			CollideData collideData = Global.level.checkCollisionActor(this, xDir, 0f, vel);
			if (collideData != null && collideData.hitData != null && !collideData.hitData.normal.Value.isAngled())
			{
				xDir *= -1;
				maxTime = startMaxTime;
				startMaxTime -= 0.2f;
			}
		}
		soundTime += Global.spf;
		if (soundTime > 0.15f)
		{
			soundTime = 0f;
		}
	}
}
