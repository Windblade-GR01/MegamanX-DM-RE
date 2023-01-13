namespace MMXOnline;

public class MagnetMineProjCharged : Projectile
{
	public float size;

	public MagnetMineProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 50f, 1f, player, "magnetmine_charged", 26, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 4f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		projId = 42;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		for (int i = Global.level.chargedCrystalHunters.Count - 1; i >= 0; i--)
		{
			CrystalHunterCharged cch = Global.level.chargedCrystalHunters[i];
			if (cch.pos.distanceTo(pos) < 120f && cch.owner.alliance != damager.owner.alliance)
			{
				cch.destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
				size = 11f;
				changeSprite("magnetmine_charged3", resetFrame: true);
				damager.damage = 4f;
			}
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (!ownedByLocalPlayer)
		{
			return;
		}
		GameObject go = other.gameObject;
		if (!(go is Projectile))
		{
			return;
		}
		Projectile proj = go as Projectile;
		if (proj.shouldVortexSuck && (!(proj is MagnetMineProj magnetMine) || magnetMine.canBeSucked(damager.owner.alliance)))
		{
			size += proj.damager.damage;
			proj.destroySelfNoEffect(rpc: false, doRpcEvenIfNotOwned: true);
			if (size > 10f)
			{
				changeSprite("magnetmine_charged3", resetFrame: true);
				damager.damage = 4f;
			}
			else if (size > 5f)
			{
				changeSprite("magnetmine_charged2", resetFrame: true);
				damager.damage = 2f;
			}
		}
	}
}
