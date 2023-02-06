namespace MMXOnline;

public class FrostShieldProjPlatform : Projectile
{
	public FrostShieldProjPlatform(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 3f, player, "frostshield_charged_platform", 26, 1f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 30;
		projId = 72;
		setIndestructableProperties();
		//isShield = true;
		grounded = false;
		canBeGrounded = true;
		useGravity = false;
		isPlatform = true;
		isNonClimbablePlatform = true;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && isAnimOver()) {
			if (damager.damage != 0f) {
				updateDamager(0f);
			}
			if (isUnderwater()) {
				useGravity = false;
				move(new Point(0f, -100f));
			} else {
				useGravity = true;
			}
		}
	}

	public override void onDestroy() {
		base.onDestroy();
		breakFreeze(owner);
	}
}
