namespace MMXOnline;

public class FrostShieldProjChargedGround : Projectile
{
	public Anim slideAnim;

	public Character character;

	public FrostShieldProjChargedGround(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 2f, player, "frostshield_charged_ground", 13, 1f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 2f;
		projId = 71;
		destroyOnHit = true;
		shouldVortexSuck = false;
		character = player.character;
		useGravity = true;
		isShield = true;
		vel = new Point(xDir * 150, -100f);
		base.collider.wallOnly = true;
		slideAnim = new Anim(pos, "frostshield_charged_slide", xDir, null, destroyOnEnd: false);
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		slideAnim.visible = grounded;
		slideAnim.changePos(pos.addxy(-xDir * 5, 0f));
		_ = ownedByLocalPlayer;
	}

	public override void onHitWall(CollideData other)
	{
		base.onHitWall(other);
		if (other.isSideWallHit())
		{
			vel.x *= -1f;
			xDir *= -1;
			slideAnim.xDir *= -1;
		}
	}

	public override void onDestroy()
	{
		base.onDestroy();
		breakFreeze(base.owner);
		slideAnim?.destroySelf();
		_ = ownedByLocalPlayer;
	}
}
