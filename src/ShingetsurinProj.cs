namespace MMXOnline;

public class ShingetsurinProj : Projectile
{
	public Actor target;

	public ShingetsurinProj(Weapon weapon, Point pos, int xDir, float startTime, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 150f, 2f, player, "shingetsurin_proj", 13, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 2f;
		destroyOnHit = false;
		time = startTime;
		projId = 114;
		ZBuster2Proj.hyorogaCode(this, player);
		Character character = player.character;
		if (character.isAwakenedZero()) //WHY IS NOT WORKINGGGGGG AAAAAAAAAAA
		{
			 reflectable = true;
		}
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (time >= 1f && time < 2f)
		{
			vel = default(Point);
		}
		else if (time >= 2f && target == null)
		{
			target = Global.level.getClosestTarget(pos, damager.owner.alliance, checkWalls: true);
			if (target != null)
			{
				vel = pos.directionToNorm(target.getCenterPos()).times(speed);
			}
		}
	}
}
