namespace MMXOnline;

public class AncientGunProj : Projectile
{
	public float sparkleTime;

	public AncientGunProj(Weapon weapon, Point pos, Player player, Point bulletDir, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 600f, 1f, player, "ancientgun_proj", 0, 0.075f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "axl_bullet_fade";
		projId = 179;
		pixelPerfectRotation = true;
		base.angle = bulletDir.angle;
		vel.x = bulletDir.x * speed;
		vel.y = bulletDir.y * speed;
		maxTime = 0.3f;
		reflectable = true;
		destroyOnHit = false;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		sparkleTime += Global.spf;
		if ((double)sparkleTime > 0.05)
		{
			sparkleTime = 0f;
			new Anim(pos, "ancient_gun_sparkles", 1, null, destroyOnEnd: true);
		}
		if (ownedByLocalPlayer && getHeadshotVictim(base.owner, out var victim, out var _))
		{
			damager.applyDamage(victim, weakness: false, weapon, this, projId, damager.damage * 1.5f);
			playSound("hurt");
		}
		base.update();
	}
}
