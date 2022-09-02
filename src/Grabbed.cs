namespace MMXOnline;

public class Grabbed : CharState
{
	public const float maxGrabTime = 4f;

	public float grabTime = 4f;

	public Character grabber;

	public long savedZIndex;

	public Grabbed(Character grabber)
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
		if (!character.isInvulnerable() && !character.charState.invincible)
		{
			return !character.isCCImmuneHyperMode();
		}
		return false;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.vel = default(Point);
		character.useGravity = false;
		character.stopCharge();
		savedZIndex = character.zIndex;
		character.setzIndex(grabber.zIndex - 100);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
		character.grabInvulnTime = 2f;
		character.setzIndex(savedZIndex);
	}

	public override void update()
	{
		base.update();
		if (grabber.sprite?.name == "vilemk2_grab")
		{
			float offset = 22f;
			if (base.player.charNum == 1 || base.player.charNum == 2)
			{
				offset = 28f;
			}
			if (base.player.charNum == 4)
			{
				offset = 38f;
			}
			Point newPos = grabber.getShootPos().addxy(0f, offset);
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
			character.changeState(new Fall(), forceChange: true);
		}
	}
}
