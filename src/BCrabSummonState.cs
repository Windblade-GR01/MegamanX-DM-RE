namespace MMXOnline;

public class BCrabSummonState : MaverickState
{
	private bool once;

	public BCrabSummonState()
		: base("summon", "")
	{
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		Point? shootPos = maverick.getFirstPOI("summon_crab");
		if (!once && shootPos.HasValue)
		{
			once = true;
			BubbleCrab bc = maverick as BubbleCrab;
			if (bc.crabs.Count < 3)
			{
				bc.crabs.Add(new BCrabSummonCrabProj(maverick.weapon, shootPos.Value, new Point(-50f, -300f), bc, base.player, base.player.getNextActorNetId(), rpc: true));
			}
			if (bc.crabs.Count < 3)
			{
				bc.crabs.Add(new BCrabSummonCrabProj(maverick.weapon, shootPos.Value, new Point(0f, -300f), bc, base.player, base.player.getNextActorNetId(), rpc: true));
			}
			if (bc.crabs.Count < 3)
			{
				bc.crabs.Add(new BCrabSummonCrabProj(maverick.weapon, shootPos.Value, new Point(50f, -300f), bc, base.player, base.player.getNextActorNetId(), rpc: true));
			}
		}
		if (maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}
}
