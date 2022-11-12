namespace MMXOnline;

public class FStagGrabbed : CharState
{
	public Character grabbedChar;

	public FlameStag grabber;

	public long savedZIndex;

	public float timeNotGrabbed;

	private string lastGrabberSpriteName;

	public float grabTime;

	public const float maxGrabTime = 4f;

	public FStagGrabbed(FlameStag grabber)
		: base("grabbed")
	{
		this.grabber = grabber;
		grabTime = 4f;
	}

	public override void update()
	{
		base.update();
		string grabberSpriteName = grabber.sprite?.name ?? "";
		if (grabberSpriteName.EndsWith("_dash_grab"))
		{
			Point newPos2 = grabber.getFirstPOIOrDefault("g").addxy(0f, 20f);
			Point incVec = Point.lerp(character.pos, newPos2, 0.25f);
			character.changePos(incVec);
		}
		else if (grabberSpriteName.EndsWith("_updash") || grabberSpriteName.EndsWith("_downdash"))
		{
			if (lastGrabberSpriteName != grabberSpriteName)
			{
				Point newPos = grabber.getFirstPOIOrDefault("g").addxy(0f, 20f);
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
