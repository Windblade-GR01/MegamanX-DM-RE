namespace MMXOnline;

public class WheelGGrabbed : CharState
{
	public Character grabbedChar;

	public WheelGator grabber;

	public long savedZIndex;

	public float timeNotGrabbed;

	private string lastGrabberSpriteName;

	public float grabTime;

	public const float maxGrabTime = 4f;

	public WheelGGrabbed(WheelGator grabber)
		: base("grabbed")
	{
		this.grabber = grabber;
		grabTime = 4f;
	}

	public override void update()
	{
		base.update();
		string grabberSpriteName = grabber.sprite?.name ?? "";
		if (grabberSpriteName.EndsWith("_grab_start"))
		{
			if (lastGrabberSpriteName != grabberSpriteName)
			{
				Point newPos = grabber.getFirstPOIOrDefault().addxy(0f, 25f);
				character.changePos(newPos);
			}
			else
			{
				character.incPos(grabber.deltaPos);
			}
		}
		else
		{
			timeNotGrabbed += Global.spf;
			if (timeNotGrabbed > 0.1f)
			{
				character.changeToIdleOrFall();
				return;
			}
		}
		lastGrabberSpriteName = grabberSpriteName;
		grabTime -= base.player.mashValue();
		if (grabTime <= 0f)
		{
			character.changeToIdleOrFall();
		}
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
		character.useGravity = false;
		savedZIndex = character.zIndex;
		character.setzIndex(grabber.zIndex - 100);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.grabInvulnTime = 1f;
		character.useGravity = true;
		character.setzIndex(savedZIndex);
	}
}
