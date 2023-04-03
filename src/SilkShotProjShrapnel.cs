namespace MMXOnline;

public class SilkShotProjShrapnel : Projectile
{
	public SilkShotProjShrapnel(Weapon weapon, Point pos, int xDir, Player player, int type, Point vel, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 1f, player, "silkshot_piece", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.6f;
		reflectable = true;
		reflectableByFlameBurner = true;
		base.vel.x *= MathF.Sign(vel.x);
		base.vel.y = speed * (float)MathF.Sign(vel.y);
		if (type == 1)
		{
			changeSprite("silkshot_proj", resetFrame: true);
		}
		projId = 32;
		healAmount = 1;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}
}
