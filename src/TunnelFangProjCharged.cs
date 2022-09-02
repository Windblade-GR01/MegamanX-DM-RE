namespace MMXOnline;

public class TunnelFangProjCharged : Projectile
{
	public Character character;

	private float sparksCooldown;

	public TunnelFangProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 1f, player, "tunnelfang_charged", 26, 0.125f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 71;
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		character = player.character;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref sparksCooldown);
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (character == null || character.destroyed)
		{
			destroySelf();
			return;
		}
		character.player.weapon.addAmmo((0f - Global.spf) * 5f, character.player);
		if (character.player.weapon.ammo <= 0f)
		{
			destroySelf();
		}
		else if (!(character.player.weapon is TunnelFang) && !(character.player.weapon is HyperBuster))
		{
			destroySelf();
		}
	}

	public override void postUpdate()
	{
		base.postUpdate();
		if (ownedByLocalPlayer && !destroyed)
		{
			changePos(character.getShootPos());
			xDir = character.getShootXDir();
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (sparksCooldown == 0f)
		{
			playSound("tunnelFangDrill");
			new Anim(pos.addxy(15 * xDir, 0f), "tunnelfang_sparks", xDir, null, destroyOnEnd: true).setzIndex(zIndex + 100);
			sparksCooldown = 0.25f;
		}
		if (damagable is Character chr)
		{
			chr.vel = Point.lerp(chr.vel, Point.zero, Global.spf * 10f);
			chr.slowdownTime = 0.25f;
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		character?.removeBusterProjs();
	}
}
