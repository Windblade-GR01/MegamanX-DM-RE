namespace MMXOnline;

public class ViralSigmaTaunt : CharState
{
	private float lastFrameTime;

	private bool isWin;

	public ViralSigmaTaunt(bool isWin)
		: base("viral_taunt")
	{
		immuneToWind = true;
		this.isWin = isWin;
	}

	public override void update()
	{
		base.update();
		if (character.loopCount > 2 && character.frameIndex >= character.sprite.frames.Count - 1)
		{
			character.frameIndex = character.sprite.frames.Count - 1;
			character.frameSpeed = 0f;
			lastFrameTime += Global.spf;
			if (lastFrameTime > 0f && !isWin)
			{
				character.changeState(new ViralSigmaIdle(), forceChange: true);
			}
		}
	}
}
