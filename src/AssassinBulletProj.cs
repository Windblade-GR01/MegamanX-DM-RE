using System;

namespace MMXOnline;

public class AssassinBulletProj : Projectile
{
	public Player player;

	public Character headshotChar;

	public IDamagable target;

	public Point destroyPos;

	public float distTraveled;

	private int frames;

	private float dist;

	private float maxDist;

	private Point hitPos;

	public const float range = 150f;

	public AssassinBulletProj(Weapon weapon, Point pos, Point hitPos, int xDir, Player player, IDamagable target, Character headshotChar, ushort netProjId)
		: base(weapon, pos, xDir, 1000f, 6f, player, "assassin_bullet_proj", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		this.target = target;
		Point bulletDir = pos.directionToNorm(hitPos);
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		this.player = player;
		this.headshotChar = headshotChar;
		fadeSprite = "axl_bullet_fade";
		projId = 182;
		if (player != null && player.character?.isQuickAssassinate == true)
		{
			projId = 183;
		}
		base.xDir = xDir;
		base.angle = bulletDir.angle;
		visible = false;
		reflectable = true;
		this.hitPos = hitPos;
		maxTime = float.MaxValue;
		maxDist = pos.distanceTo(hitPos);
	}

	public override void update()
	{
		base.update();
		base.angle = deltaPos.angle;
		if (ownedByLocalPlayer && !destroyed)
		{
			frames++;
			if (frames > 1)
			{
				visible = true;
			}
			dist += deltaPos.magnitude;
			if (pos.distanceTo(hitPos) < speed * Global.spf || dist >= maxDist)
			{
				changePos(hitPos);
				destroySelf();
			}
		}
	}

	public void applyDamage(IDamagable damagable, bool weakness)
	{
		float overrideDamage = (weakness ? (damager.damage * 2f) : damager.damage);
		if (weapon is AssassinBullet && weakness)
		{
			overrideDamage = 12;
			if (damagable is Character chara) {
				overrideDamage = (float)Math.Floor((decimal)chara.player.maxHealth * 0.75m);
			}
		}
		damager.applyDamage(damagable, weakness: false, weapon, this, projId, overrideDamage);
		if (weakness)
		{
			playSound("hurt");
		}
	}
}
