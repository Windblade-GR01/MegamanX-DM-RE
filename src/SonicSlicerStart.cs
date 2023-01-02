namespace MMXOnline;

public class SonicSlicerStart : Projectile
{
	public SonicSlicerStart(Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 0f, 1f, player, "sonicslicer_start", 0, 0f, netProjId, player.ownedByLocalPlayer)
	{
		projId = 38;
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
			new SonicSlicerProj(weapon, pos, xDir, 0, damager.owner, damager.owner.getNextActorNetId(), rpc: true);
			new SonicSlicerProj(weapon, pos, xDir, 1, damager.owner, damager.owner.getNextActorNetId(), rpc: true);
			destroySelf();
		}
	}
}
