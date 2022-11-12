namespace MMXOnline;

public class MagnaCDrainGrabbed : CharState
{
	public MagnaCentipede grabber;

	public const float maxGrabTime = 4f;

	public float grabTime = 4f;

	public long savedZIndex;

	public MagnaCDrainGrabbed(MagnaCentipede grabber)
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
		character.useGravity = false;
		savedZIndex = character.zIndex;
		character.setzIndex(grabber.zIndex - 100);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.grabInvulnTime = 2f;
		character.useGravity = true;
		character.setzIndex(savedZIndex);
	}

	public override void update()
	{
		base.update();
		Sprite obj = grabber.sprite;
		if (obj != null && obj.name.EndsWith("_drain"))
		{
			float offset = 22f;
			if (base.player.charNum == 1 || base.player.charNum == 2)
			{
				offset = 28f;
			}
			Point newPos = grabber.getFirstPOIOrDefault().addxy(0f, offset);
			Point incVec = Point.lerp(character.pos, newPos, 0.25f);
			if (Global.level.checkCollisionActor(character, incVec.x, incVec.y)?.gameObject is Wall)
			{
				character.changeState(new Idle(), forceChange: true);
				return;
			}
			character.changePos(incVec);
		}
		grabTime -= base.player.mashValue();
		if (grabTime <= 0f)
		{
			character.changeToIdleOrFall();
		}
	}
}
