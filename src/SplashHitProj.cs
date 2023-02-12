namespace MMXOnline;

public class SplashHitProj : Projectile
{
	private Player player;
	
	public float soundTime = 0;

	public SplashHitProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool sendRpc = false)
		: base(weapon, pos, 1, 0f, 1f, player, "napalm_sh_proj", 0, 0.4f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 177;
		shouldShieldBlock = false;
		shouldVortexSuck = false;
		destroyOnHit = false;
		maxTime = 0.75f;
		this.player = player;
		if (sendRpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}

		if (player?.character != null && player.isVile && player.isGrapplerVile()) {
			maxTime = 0.45f;
		}
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref soundTime);
		if (soundTime == 0f)
		{
			playSound("straightNightmare");
			soundTime = 0.275f;
		}
	}

	public override bool shouldDealDamage(IDamagable damagable)
	{
		if (damagable is Actor actor && MathF.Abs(pos.x - actor.pos.x) > 35f)
		{
			return false;
		}
		return true;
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
				chr.move(new Point(xMoveVel * 50f * modifier, 0));
				if (MathF.Abs(pos.x - chr.pos.x) <= 35f) {
					chr.move(new Point(xMoveVel * 50f * modifier, -300f));
					chr.vel.y = 0;
				}
			}
		}
	}
}
