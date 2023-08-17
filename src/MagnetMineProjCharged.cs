namespace MMXOnline;

public class MagnetMineProjCharged : Projectile
{
	public float size;

	private float startY;

	public MagnetMineProjCharged(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 30f, 1f, player, "magnetmine_charged", 13, 0.2f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 4f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		projId = 42;
		startY = pos.y;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
		playSound("magnetminechargedtravelX2", forcePlay: false, sendRpc: true);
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
		if (!ownedByLocalPlayer || base.owner == null)
		{
			return;
		}
		int maxY = 150;
		if (!base.owner.isDead)
		{
			if (base.owner.input.isHeld("up", base.owner))
			{
				vel.y = Helpers.clampMin(vel.y - Global.spf * 2000f, -300f);
			}
			if (base.owner.input.isHeld("down", base.owner))
			{
				vel.y = Helpers.clampMax(vel.y + Global.spf * 2000f, 300f);
			}
		}
		if (pos.y > startY + (float)maxY)
		{
			pos.y = startY + (float)maxY;
			vel.y = 0f;
		}
		if (pos.y < startY - (float)maxY)
		{
			pos.y = startY - (float)maxY;
			vel.y = 0f;
		}
	}

	public override void onCollision(CollideData other)
	{
		base.onCollision(other);
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (destroyed) {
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
			if (proj is MagnetMineProjCharged) {
				size += 10;
			} else {
				size += proj.damager.damage;
			}
			proj.destroySelfNoEffect(disableRpc: false, doRpcEvenIfNotOwned: true);
			if (size >= 8)
			{
				changeSprite("magnetmine_charged3", resetFrame: true);
				damager.damage = 4f;
				damager.flinch = 26;
			}
			else if (size >= 4)
			{
				changeSprite("magnetmine_charged2", resetFrame: true);
				damager.damage = 2f;
			}
		}
	}
}
