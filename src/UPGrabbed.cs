namespace MMXOnline;

public class UPGrabbed : CharState
{
	public const float maxGrabTime = 4f;

	public float grabTime = 4f;

	public Character grabber;

	public long savedZIndex;

	public UPGrabbed(Character grabber)
		: base("grabbed")
	{
		this.grabber = grabber;
	}

	public override bool canEnter(Character character)
	{
		if (!base.canEnter(character))
		{
			return false;
		}
		if (!character.isInvulnerable())
		{
			return !character.charState.invincible;
		}
		return false;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.stopMoving();
		character.stopCharge();
		savedZIndex = character.zIndex;
		character.setzIndex(grabber.zIndex - 100);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.grabInvulnTime = 2f;
		character.setzIndex(savedZIndex);
	}

	public override void update()
	{
		base.update();
		grabTime -= base.player.mashValue();
		if (grabTime <= 0f)
		{
			character.changeToIdleOrFall();
		}
	}
}
