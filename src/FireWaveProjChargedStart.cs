namespace MMXOnline;

public class FireWaveProjChargedStart : Projectile
{
	public FireWaveProjChargedStart(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 150f, 2f, player, "fire_wave_charge", 0, 0.222f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 16;
		base.collider.wallOnly = true;
		destroyOnHit = false;
		shouldShieldBlock = false;
	}

	public override void update()
	{
		base.update();
		if (!ownedByLocalPlayer)
		{
			return;
		}
		if (isUnderwater())
		{
			destroySelf();
			return;
		}
		incPos(new Point(0f, Global.spf * 100f));
		if (grounded)
		{
			destroySelf();
			new FireWaveProjCharged(weapon, pos, xDir, damager.owner, 0f, Global.level.mainPlayer.getNextActorNetId(), 0, rpc: true);
			playSound("fireWave");
		}
	}

	public override void onHitDamagable(IDamagable damagable)
	{
		base.onHitDamagable(damagable);
		(damagable as Character)?.unfreezeIfFrozen();
	}

	public void putOutFire()
	{
		destroySelf(null, null, disableRpc: false, doRpcEvenIfNotOwned: true);
	}
}
