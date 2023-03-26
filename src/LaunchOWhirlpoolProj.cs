namespace MMXOnline;

public class LaunchOWhirlpoolProj : Projectile
{
	private Player player;

	public LaunchOWhirlpoolProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 0f, 0f, player, "launcho_whirlpool", 0, 0.25f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 254;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		destroyOnHit = false;
		this.player = player;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		_ = ownedByLocalPlayer;
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (damagable is Character chr)
		{
			float modifier = 1f;
			if (chr.isUnderwater())
			{
				modifier = 2f;
			}
			if (!chr.isImmuneToKnockback())
			{
				float xMoveVel = MathF.Sign(pos.x - chr.pos.x);
				chr.move(new Point(xMoveVel * 70f * modifier, 0f));
				if (MathF.Abs(pos.x - chr.pos.x) <= 35f) {
					chr.move(new Point(xMoveVel * 50f * modifier, -225f));
					chr.vel.y = 0;
				}
			}
		}
	}
}
