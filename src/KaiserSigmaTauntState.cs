namespace MMXOnline;

public class KaiserSigmaTauntState : KaiserSigmaBaseState
{
	public KaiserSigmaTauntState()
		: base("kaiser_taunt")
	{
		immuneToWind = true;
	}

	public override void update()
	{
		base.update();
		if (character.isAnimOver())
		{
			character.changeToKaiserIdleOrFall();
		}
	}
}
