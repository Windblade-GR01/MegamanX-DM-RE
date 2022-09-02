namespace MMXOnline;

public class SpinWheelProjChargedStart : Projectile
{
	public SpinWheelProjChargedStart(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 4f, player, "spinwheel_charged_start", 26, 0.5f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 34;
		if (rpc)
		{
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update()
	{
		base.update();
		if (sprite.isAnimOver())
		{
			new SpinWheelProjCharged(weapon, pos, -1, -1, damager.owner, damager.owner.getNextActorNetId(), rpc: true);
			new SpinWheelProjCharged(weapon, pos, -1, 0, damager.owner, damager.owner.getNextActorNetId(), rpc: true);
			new SpinWheelProjCharged(weapon, pos, -1, 1, damager.owner, damager.owner.getNextActorNetId(), rpc: true);
			new SpinWheelProjCharged(weapon, pos, 0, -1, damager.owner, damager.owner.getNextActorNetId(), rpc: true);
			new SpinWheelProjCharged(weapon, pos, 0, 1, damager.owner, damager.owner.getNextActorNetId(), rpc: true);
			new SpinWheelProjCharged(weapon, pos, 1, -1, damager.owner, damager.owner.getNextActorNetId(), rpc: true);
			new SpinWheelProjCharged(weapon, pos, 1, 0, damager.owner, damager.owner.getNextActorNetId(), rpc: true);
			new SpinWheelProjCharged(weapon, pos, 1, 1, damager.owner, damager.owner.getNextActorNetId(), rpc: true);
			destroySelf();
		}
	}
}
