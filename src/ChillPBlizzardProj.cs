namespace MMXOnline;

public class ChillPBlizzardProj : Projectile
{
	private const float pushSpeed = 150f;

	public ChillPBlizzardProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "chillp_wind", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 244;
		shouldShieldBlock = false;
		destroyOnHit = false;
		shouldVortexSuck = false;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (sprite.loopCount > 30)
		{
			destroySelf();
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (other.gameObject is ChillPIceStatueProj iceStatue && iceStatue.owner == base.owner && iceStatue.isAnimOver())
		{
			iceStatue.move(new Point(150f * (float)xDir, 0f));
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (damagable is Character character && !character.charState.invincible && !character.charState.immuneToWind && !immuneToKnockback && !character.isCCImmuneHyperMode())
		{
			float modifier = 1f;
			if (character.grounded)
			{
				modifier = 0.5f;
			}
			if (character.charState is Crouch)
			{
				modifier = 0.25f;
			}
			character.move(new Point(150f * (float)xDir * modifier, 0f));
			character.pushedByTornadoInFrame = true;
		}
	}
}
