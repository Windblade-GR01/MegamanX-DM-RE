namespace MMXOnline;

public class MechFrogStompShockwave : Projectile
{
	public MechFrogStompShockwave(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "groundpound_explosion", 0, 1f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 0.75f;
		projId = 144;
		//yScale = 0.5f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void onStart()
	{
		base.onStart();
		shakeCamera();
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer && isAnimOver())
		{
			destroySelf();
		}
	}
}
