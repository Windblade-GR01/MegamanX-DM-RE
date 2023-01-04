namespace MMXOnline;

public class FrostShieldProjPlatform : Projectile
{
	public FrostShieldProjPlatform(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "frostshield_charged_platform", 26, 1f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 8f;
		projId = 72;
		setIndestructableProperties();
		isShield = true;
		base.collider.wallOnly = true;
		grounded = false;
		canBeGrounded = false;
		useGravity = false;
		isPlatform = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && isAnimOver() && isUnderwater())
		{
			if (damager.damage != 0f)
			{
				updateDamager(0f);
			}
			move(new Point(0f, -100f));
		}
	}
}
