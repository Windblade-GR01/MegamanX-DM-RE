namespace MMXOnline;

public class MegaPunchState : CharState
{
	private bool once;

	private bool isAlt;

	public MegaPunchState(bool isAlt)
		: base("megapunch", "")
	{
		this.isAlt = isAlt;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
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
		if (character.frameIndex >= 7 && !once)
		{
			once = true;
			character.playSound("megapunch", forcePlay: false, sendRpc: true);
		}
		if (character.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}
}
