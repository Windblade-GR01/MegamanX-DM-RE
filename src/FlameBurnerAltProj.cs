namespace MMXOnline;

public class FlameBurnerAltProj : Projectile
{
	public float maxSpeed = 400f;

	public FlameBurnerAltProj(Weapon weapon, Point pos, int xDir, Player player, Point bulletDir, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, xDir, 100f, 0f, player, "airblast_proj", 0, 0.15f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 230;
		maxTime = 0.15f;
		Character character = player.character;
		if (character != null && character.isWhiteAxl())
		{
			maxTime *= 2f;
		}
		xScale = 1f;
		yScale = 1f;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		destroyOnHit = false;
		shouldShieldBlock = false;
		updateAngle();
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public void updateAngle()
	{
		base.angle = vel.angle;
	}

	public override void onStart()
	{
		base.onStart();
		if (ownedByLocalPlayer)
		{
			Character chr = base.owner.character;
			if (chr != null)
			{
				Point moveVel = chr.getAxlBulletDir().times(-250f);
				chr.vel.y = moveVel.y;
				chr.xSwingVel = moveVel.x * 0.66f;
			}
		}
	}

	public override void update()
	{
		base.update();
		updateAngle();
		float timeFactor = time / sprite.getAnimLength();
		xScale = 1f + 3f * timeFactor;
		yScale = 1f + 3f * timeFactor;
		alpha = 1f - timeFactor;
		if (ownedByLocalPlayer && isAnimOver())
		{
			destroySelf();
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (other.gameObject is Projectile proj &&
			proj.owner.alliance != base.owner.alliance &&
			proj.reflectCount == 0 &&
			(proj.reflectableByFlameBurner || proj.reflectable) &&
			!proj.nonReflectableByFlameBurner
		) {
			proj.reflect2(base.owner, deltaPos.angle, sendRpc: true);
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		if (damagable is Character character && !character.charState.invincible && !character.charState.immuneToWind && character.ownedByLocalPlayer && !character.isCCImmune())
		{
			if (character.isClimbingLadder())
			{
				character.setFall();
				return;
			}
			float modifier = 1.33f;
			Point pushVel = getPushVel();
			character.vel.y = pushVel.y * modifier;
			character.xPushVel = pushVel.x * modifier;
		}
	}

	public Point getPushVel()
	{
		return deltaPos.normalize().times(300f);
	}
}
