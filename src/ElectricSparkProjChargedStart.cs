namespace MMXOnline;

public class ElectricSparkProjChargedStart : Projectile
{
	public ElectricSparkProjChargedStart(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId)
		: base(weapon, pos, xDir, 0f, 4f, player, "electric_spark_charge_start", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 21;
		destroyOnHit = false;
		shouldShieldBlock = false;
	}

	public override void update()
	{
		base.update();
		if (sprite.isAnimOver())
		{
			new ElectricSparkProjCharged(weapon, pos.addxy(-1f, 0f), -1, damager.owner, damager.owner.getNextActorNetId(allowNonMainPlayer: true), rpc: true);
			new ElectricSparkProjCharged(weapon, pos.addxy(1f, 0f), 1, damager.owner, damager.owner.getNextActorNetId(allowNonMainPlayer: true), rpc: true);
			destroySelf();
		}
	}
}
