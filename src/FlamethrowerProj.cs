namespace MMXOnline;

public class FlamethrowerProj : Projectile
{
	public float maxTimeMul = 1;

	private bool napalmInput;

	private float destroyTime;

	public FlamethrowerProj(VileFlamethrower weapon, Point pos, int xDir, bool napalmInput, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, weapon.projSprite, 0, 0.1f, netProjId, player.ownedByLocalPlayer)
	{
		projId = weapon.projId;
		fadeSprite = weapon.projFadeSprite;
		destroyOnHit = true;
		this.napalmInput = napalmInput;
		destroyTime = 0.3f;
		if (weapon.type == 1) //ice
		{
			destroyTime = 0.2f;
			damager.hitCooldown = 0.11f;
		}
		if (weapon.type == 0) //fire
		{
			destroyTime = 0.25f;
			damager.hitCooldown = 0.2f;
			damager.flinch = 4;
		}
		if (weapon.type == 2) //green
		{
			destroyTime = 0.42f;
			damager.damage = 1f;
			damager.hitCooldown = 0.15f;
		}
		if (!napalmInput)
		{
			vel = new Point(xDir, 2f);
			vel = vel.normalize().times(350f);
			if (weapon.type == 2)
			{
				vel.x = xDir * 350;
				vel.y = 225f;
			}
		}
		else
		{
			vel = new Point(xDir, -0.5f);
			vel = vel.normalize().times(350f);
			if (weapon.type == 2)
			{
				vel.x = xDir * 350;
				vel.y = -250f;
				destroyTime = 0.4f;
			}
		}
		base.angle = vel.angle;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}

		if (player?.character != null && player.isVile && player.isGrapplerVile()) {
			maxTimeMul = 0.5f;
		}
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (weapon.type != 1 && isUnderwater())
		{
			destroySelf();
			return;
		}
		if (!napalmInput)
		{
			if (weapon.type == 2) //green
			{
				vel.y -= Global.spf * 800f;
			}
			else
			{
				//ice
				vel.x *= 0.9f;
			}
		}
		else if (weapon.type == 2)
		{
			vel.x -= (float)xDir * Global.spf * 800f;
		}
		else
		{
			vel.y *= 0.9f;
		}
		if (time > destroyTime * maxTimeMul)
		{
			destroySelf(fadeSprite);
		}
	}

	public override void onHitWall(CollideData other)
	{
		if (weapon.type != 2)
		{
			destroySelf(fadeSprite);
		}
		else if (vel.y > 0f)
		{
			vel.y = 0f;
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (weapon.type == 0)
		{
			(damagable as Character)?.unfreezeIfFrozen();
		}
	}
}
