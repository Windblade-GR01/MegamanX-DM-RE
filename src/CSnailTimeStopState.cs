namespace MMXOnline;

public class CSnailTimeStopState : MaverickState
{
	private bool shotOnce;

	private float spinCycles;

	private bool soundOnce;

	public CSnailTimeStopState(float spinCycles) : base("timestop", "timestop_start") {
		this.spinCycles = spinCycles;
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (base.player == null || inTransition())
		{
			return;
		}
		if (!soundOnce)
		{
			soundOnce = true;
			maverick.playSound("csnailSpecial", forcePlay: false, sendRpc: true);
		}
		CrystalSnail cs = maverick as CrystalSnail;
		Point? shootPos = maverick.getFirstPOI();
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			float overrideTime = spinCycles * 2f;
			if (cs.chargedCrystalHunter != null)
			{
				cs.chargedCrystalHunter.destroySelf();
			}
			cs.chargedCrystalHunter = new CrystalHunterCharged(
				new Point(cs.pos.x, shootPos.Value.y), base.player, base.player.getNextActorNetId(),
				base.player.ownedByLocalPlayer, overrideTime, sendRpc: true
			);
			maverick.playSound("csnailSlowStart", forcePlay: false, sendRpc: true);
		}
		if (maverick.isAnimOver())
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		maverick.useGravity = false;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
	}
}
