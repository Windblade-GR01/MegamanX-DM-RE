namespace MMXOnline;

public class ArmoredAGuardState : MaverickState
{
	public ArmoredAGuardState()
		: base("block", "")
	{
	}

	public override void update()
	{
		base.update();
		airMove();
		maverick.stopOnCeilingHit();

		if (base.player != null)
		{
			if (base.input.isHeld("left", base.player))
			{
				maverick.xDir = -1;
			}
			else if (base.input.isHeld("right", base.player))
			{
				maverick.xDir = 1;
			}
			if (maverick is ArmoredArmadillo aa && aa.noArmor)
			{
				maverick.changeState(new MIdle());
			}
			else if (maverick.aiBehavior == MaverickAIBehavior.Control && !base.player.input.isHeld("special1", base.player))
			{
				maverick.changeState(new MIdle());
			}
			else if (maverick.aiBehavior != MaverickAIBehavior.Control &&
				maverick.commandMode == (int)MaverickModeId.Puppeteer &&
				stateTime > 0.5f
			) {
				maverick.changeState(new MIdle());
			}
			else if (maverick.commandMode != (int)MaverickModeId.Summoner) {
				if (maverick.aiBehavior != MaverickAIBehavior.Control && stateTime > 1f) {
					maverick.changeState(new MIdle());
				}
				else if (maverick.ammo <= 0f) {
					maverick.changeToIdleOrFall();
				}
			} {
				if ((maverick as ArmoredArmadillo)?.aiGuardTime == 0) {
					maverick.changeState(new MIdle());
				}
				else if (stateTime > 1.5f) {
					maverick.changeState(new ArmoredAGuardChargeState(1));
				}
			}
		}
	}

	public override bool canEnter(Maverick maverick)
	{
		if (base.canEnter(maverick) && maverick is ArmoredArmadillo aa)
		{
			return !aa.noArmor;
		}
		return false;
	}
}
