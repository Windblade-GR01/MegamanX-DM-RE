namespace MMXOnline;

public class MTaunt : MaverickState
{
	public MTaunt()
		: base("taunt", "")
	{
	}

	public override void update()
	{
		base.update();
		if (maverick.isAnimOver() && !Global.level.gameMode.playerWon(base.player))
		{
			maverick.changeState(new MIdle());
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		if (maverick is FlameMammoth)
		{
			maverick.playSound("flamemTaunt", forcePlay: false, sendRpc: true);
		}
		else if (maverick is Velguarder)
		{
			maverick.playSound("velgHowl", forcePlay: false, sendRpc: true);
		}
		else if (maverick is OverdriveOstrich)
		{
			maverick.playSound("overdriveoTaunt", forcePlay: false, sendRpc: true);
		}
	}
}
