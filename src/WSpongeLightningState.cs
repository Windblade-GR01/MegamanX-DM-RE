namespace MMXOnline;

public class WSpongeLightningState : MaverickState
{
	private int state;

	private Point poi;

	public WSpongeLightningState()
		: base("angry_thunder_start", "")
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (state == 0 && maverick.getFirstPOI().HasValue)
		{
			state++;
			poi = maverick.getFirstPOIOrDefault();
			new WolfSigmaBeam(maverick.weapon, poi.addxy(0f, -130f), maverick.xDir, 1, 1, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (state == 1 && maverick.frameIndex == 5)
		{
			state++;
			Point spawnPos2 = poi.addxy(50 * maverick.xDir, -120f);
			Actor closestTarget2 = Global.level.getClosestTarget(poi, base.player.alliance, checkWalls: true, 150f);
			if (closestTarget2 != null)
			{
				spawnPos2.x = closestTarget2.pos.x;
			}
			new WolfSigmaBeam(maverick.weapon, spawnPos2, maverick.xDir, 1, 2, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (state == 2 && maverick.frameIndex == 8)
		{
			state++;
			Point spawnPos = poi.addxy(-50 * maverick.xDir, -120f);
			Actor closestTarget = Global.level.getClosestTarget(poi, base.player.alliance, checkWalls: true, 150f);
			if (closestTarget != null)
			{
				spawnPos.x = closestTarget.pos.x;
			}
			new WolfSigmaBeam(maverick.weapon, spawnPos, maverick.xDir, 1, 2, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}
}
