namespace MMXOnline;

public class ItemTracerProj : Projectile
{
	public Character target;

	public Character scannedChar;

	public ItemTracerProj(Weapon weapon, Point pos, int xDir, Player player, Character target, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 300f, 0f, player, "itemscan_proj", 0, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		maxTime = 1f;
		destroyOnHit = false;
		shouldShieldBlock = false;
		base.frameSpeed = 0f;
		projId = 77;
		this.target = target;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (ownedByLocalPlayer)
		{
			if (scannedChar != null)
			{
				changePos(scannedChar.getCenterPos());
			}
			if (target != null)
			{
				vel = pos.directionTo(target.getCenterPos()).normalize().times(speed);
			}
			if (isAnimOver())
			{
				destroySelf();
			}
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		if (!ownedByLocalPlayer)
		{
			return;
		}
		Character chr = damagable as Character;
		if (scannedChar != null || chr == null) //|| chr.isStealthy(damager.owner.alliance))
		{
			return;
		}
		scannedChar = chr;
		if (damager.owner == Global.level.mainPlayer)
		{
			if (scannedChar.player.scanned)
			{
				foreach (Player player in Global.level.players)
				{
					player.tagged = false;
				}
				scannedChar.player.tagged = true;
			}
			scannedChar.player.scanned = true;
		}
		base.frameSpeed = 1f;
		time = 0f;
	}
}
