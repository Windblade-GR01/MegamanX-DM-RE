namespace MMXOnline;

public class ChillPIceBlowState : MaverickState
{
	private float shootTime;

	private bool soundOnce;

	private bool statueOnce;

	public ChillPIceBlowState()
		: base("blow", "")
	{
	}

	public override void update()
	{
		base.update();
		airControl();
		if (base.player == null) {
			return;
		}
		Helpers.decrementTime(ref shootTime);
		if (shootTime == 0f)
		{
			Point? shootPos = maverick.getFirstPOI();
			if (shootPos.HasValue)
			{
				shootTime = 0.1f;
				new ShotgunIceProjCharged((maverick as ChillPenguin).iceWindWeapon, shootPos.Value, maverick.xDir, base.player, 1, isChillP: true, base.player.getNextActorNetId(), rpc: true);
				if (!soundOnce)
				{
					soundOnce = true;
					maverick.playSound("icyWind", forcePlay: false, sendRpc: true);
				}
			}
		}
		if (stateTime > 0.25f && !statueOnce && maverick.grounded)
		{
			Point iceStatuePos1 = new Point(maverick.pos.x + (float)(maverick.xDir * 35), maverick.pos.y - 5f);
			Point iceStatuePos2 = new Point(maverick.pos.x + (float)(maverick.xDir * 65), maverick.pos.y - 5f);
			statueOnce = true;
			if (base.player.iceStatues.Count == 0)
			{
				addIceStatueIfSpace(iceStatuePos1);
				addIceStatueIfSpace(iceStatuePos2);
			}
			else if (base.player.iceStatues.Count == 1)
			{
				ChillPIceStatueProj existingIceStatue = base.player.iceStatues[0];
				if (existingIceStatue.pos.distanceTo(iceStatuePos1) > existingIceStatue.pos.distanceTo(iceStatuePos2))
				{
					addIceStatueIfSpace(iceStatuePos1);
				}
				else
				{
					addIceStatueIfSpace(iceStatuePos2);
				}
			}
		}
		if (maverick.sprite.loopCount > 12)
		{
			maverick.changeState(new MIdle());
		}
	}

	public void addIceStatueIfSpace(Point pos)
	{
		base.player.iceStatues.Add(new ChillPIceStatueProj((maverick as ChillPenguin).iceStatueWeapon, pos, maverick.xDir, base.player, base.player.getNextActorNetId(), sendRpc: true));
	}
}
