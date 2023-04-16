namespace MMXOnline;

public class AncientGunProj : Projectile
{
	public float sparkleTime;

	public AncientGunProj(Weapon weapon, Point pos, Player player, Point bulletDir, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 800f, 2f, player, "ancientgun_proj", 0, 0.075f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "axl_bullet_fade";
		fadeSound = "ancientGunHit";
		projId = 199;
		base.angle = bulletDir.angle;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 0.14f;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
	public void updateAngle()
	{
		base.angle = vel.angle;
	}
	public override void update()
	{
		/*sparkleTime += Global.spf;
		if ((double)sparkleTime > 0.05)
		{
			sparkleTime = 0f;
			new Anim(pos, "ancient_gun_sparkles", 1, null, destroyOnEnd: true);
		}*/
		if (ownedByLocalPlayer && getHeadshotVictim(base.owner, out var victim, out var _))
		{
			damager.flinch = 12/*(victim, weakness: false, weapon, this, projId, damager.damage * 1.5f)*/;
			playSound("agheadShot");

		}
		base.update();
		updateAngle();
		_ = ownedByLocalPlayer;
	}
		public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		destroySelf();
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
		return deltaPos.normalize().times(100f);
	}
}
