namespace MMXOnline;

public class SigmaElectricBall2State : CharState
{
	private bool fired;

	private bool sound;

	public SigmaElectricBall2State(string transitionSprite = "")
		: base("shoot2", "", "", transitionSprite)
	{
		invincible = true;
	}

	public override void update()
	{
		base.update();
		character.turnToInput(base.player.input, base.player);
		if (!sound && character.frameIndex >= 13)
		{
			sound = true;
			character.playSound("NeoSigmaESpark", forcePlay: false, sendRpc: true);
		}
		if (!fired && character.getFirstPOI().HasValue)
		{
			fired = true;
			new SigmaElectricBall2Proj(new SigmaElectricBall2Weapon(), character.getFirstPOI().Value, character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (character.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}
}
