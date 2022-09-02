namespace MMXOnline;

public class Raijingeki : CharState
{
	private bool playedSoundYet;

	private bool isAlt;

	public Raijingeki(bool isAlt)
		: base(isAlt ? "raijingeki2" : "raijingeki", "", "")
	{
		this.isAlt = isAlt;
	}

	public override void update()
	{
		base.update();
		if (isAlt)
		{
			if (character.sprite.frameIndex % 2 == 0)
			{
				character.sprite.frameSpeed = 2f;
			}
			else
			{
				character.sprite.frameSpeed = 1f;
			}
		}
		if (character.sprite.frameIndex > 10 && !playedSoundYet)
		{
			playedSoundYet = true;
			character.playSound("raijingeki", forcePlay: false, sendRpc: true);
		}
		if (character.isAnimOver())
		{
			character.changeState(new Idle());
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
