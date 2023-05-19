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
		if (maverick.commandMode == (int)MaverickModeId.Striker) {
			if (stateTime > 3) {
				maverick.changeToIdleOrFall();
			}
			return;
		}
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
				maverick.changeToIdleOrFall();
			}
			else if (maverick.aiBehavior == MaverickAIBehavior.Control && !base.player.input.isHeld("special1", base.player))
			{
				maverick.changeToIdleOrFall();
			}
			else if (maverick.aiBehavior != MaverickAIBehavior.Control &&
				maverick.commandMode == (int)MaverickModeId.Puppeteer &&
				stateTime > 1f
			) {
				maverick.changeToIdleOrFall();
			}
			else if (maverick.commandMode == (int)MaverickModeId.Summoner) {
				if ((maverick as ArmoredArmadillo)?.aiGuardTime == 0) {
					maverick.changeToIdleOrFall();
				}
				else if (stateTime > 1.5f) {
					maverick.changeState(new ArmoredAGuardChargeState(1));
				}
			}
			if (maverick.ammo <= 0f) {
				maverick.changeToIdleOrFall();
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
