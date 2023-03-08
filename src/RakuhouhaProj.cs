namespace MMXOnline;

public class RakuhouhaProj : Projectile
{
	private bool isCFlasher;

	public RakuhouhaProj(Weapon weapon, Point pos, bool isCFlasher, float xVel, float yVel, Player player, ushort netProjId, int angle, bool rpc = false)
		: base(weapon, pos, (xVel >= 0f) ? 1 : (-1), 300f, 4f, player, isCFlasher ? "cflasher" : "rakuhouha", 26, 1f, netProjId, player.ownedByLocalPlayer)
	{
		this.isCFlasher = isCFlasher;
		switch (angle)
		{
		case 45:
		{
			string sprite3 = (isCFlasher ? "cflasher_diag" : "rakuhouha_diag");
			changeSprite(sprite3, resetFrame: false);
			break;
		}
		case 90:
		{
			string sprite2 = (isCFlasher ? "cflasher_up" : "rakuhouha_up");
			changeSprite(sprite2, resetFrame: false);
			break;
		}
		case 135:
		{
			xDir = -1;
			string sprite = (isCFlasher ? "cflasher_diag" : "rakuhouha_diag");
			changeSprite(sprite, resetFrame: false);
			break;
		}
		case 180:
			xDir = -1;
			break;
		}
		if (!isCFlasher)
		{
			fadeSprite = "rakuhouha_fade";
		}
		else
		{
			damager.damage = 2f;
			damager.hitCooldown = 0.5f;
			damager.flinch = 4;
		}
		if (player?.character?.reversedGravity == true) {
			yDir = -1;
			pos.x -= player.character.reversedGravityOffset;
			vel.y *= player.character.getYMod();
		}
		reflectable = true;
		projId = 116;
		if (isCFlasher)
		{
			projId = 118;
		}
		vel.x = xVel * 300f;
		vel.y = yVel * 300f;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		netcodeOverride = NetcodeModel.FavorDefender;
		destroyOnHit = !isCFlasher;
	}

	public override void update()
	{
		base.update();
		if ((double)time > 0.5)
		{
			destroySelf(fadeSprite);
		}
	}

	public override void onHitDamagable(IDamagable damagable) {
		base.onHitDamagable(damagable);

		if (isCFlasher &&
			ownedByLocalPlayer &&
			damagable.canBeDamaged(damager.owner.alliance, damager.owner.id, projId) && 
			damagable.projectileCooldown.ContainsKey(projId + "_" + owner.id) &&
			damagable.projectileCooldown[projId + "_" + owner.id] >= damager.hitCooldown
		) {
			destroySelf();
		}
	}
}
