namespace MMXOnline;

public class NeonTWallShootState : MaverickState
{
	private MaverickState prevState;

	public NeonTWallShootState(MaverickState prevState)
		: base("wall_shoot", "")
	{
		useGravity = false;
		this.prevState = prevState;
	}

	public override void update()
	{
		base.update();
		Point? shootPos = maverick.getFirstPOI();
		if (!once && shootPos.HasValue)
		{
			NeonTiger nt = maverick as NeonTiger;
			once = true;
			new NeonTRaySplasherProj(maverick.weapon, shootPos.Value, maverick.xDir * -1, nt.shootNum, isHanging: true, base.player, base.player.getNextActorNetId(), sendRpc: true);
			nt.shootNum++;
		}
		if (maverick.isAnimOver())
		{
			maverick.changeState(prevState, ignoreCooldown: true);
		}
	}
}
