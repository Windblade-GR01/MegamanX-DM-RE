namespace MMXOnline;

public class Buster2Proj : Projectile
{
	public Buster2Proj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 350f, 2f, player, "buster2", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		fadeSprite = "buster2_fade";
		reflectable = true;
		reflectableByFlameBurner = true;
		maxTime = 0.5f;
		projId = 1;
		if (weapon is Buster busterWeapon)
		{
			damager.damage = busterWeapon.getDamage(damager.damage);
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
