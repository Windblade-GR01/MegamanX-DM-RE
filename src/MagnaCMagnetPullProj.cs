namespace MMXOnline;

public class MagnaCMagnetPullProj : Projectile
{
	public float radius = 150f;

	public MagnaCMagnetPullProj(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 0f, player, "empty", 0, 0.01f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 304;
		setIndestructableProperties();
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		foreach (GameObject go in Global.level.getGameObjectArray())
		{
			if (go is Character chr && chr.ownedByLocalPlayer && !chr.isImmuneToKnockback() && (go as IDamagable).canBeDamaged(damager.owner.alliance, damager.owner.id, null) && !(chr.pos.distanceTo(pos) > radius + 15f) && Global.level.noWallsInBetween(chr.getCenterPos(), pos))
			{
				vel.y = -1f;
				if (!chr.grounded)
				{
					chr.vel.y = 0f;
				}
				chr.grounded = false;
				float mag = 250f * Helpers.clamp01(1f - chr.getCenterPos().distanceTo(pos) / 150f);
				Point velVector = chr.getCenterPos().directionToNorm(pos).times(mag);
				if (chr.getCenterPos().distanceTo(pos) > mag * Global.spf * 2f)
				{
					chr.move(velVector);
					continue;
				}
				Point chrCenterPosOffset = chr.getCenterPos().subtract(chr.pos);
				chr.changePos(pos.subtract(chrCenterPosOffset));
			}
		}
	}
}
