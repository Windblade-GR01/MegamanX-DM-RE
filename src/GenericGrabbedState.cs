namespace MMXOnline;

public class GenericGrabbedState : CharState
{
	public Actor grabber;

	public long savedZIndex;

	public string grabSpriteSuffix;

	public bool reverseZIndex;

	public bool freeOnHitWall;

	public bool lerp;

	public bool freeOnGrabberLeave;

	public string additionalGrabSprite;

	public float notGrabbedTime;

	public float maxNotGrabbedTime;

	public bool customUpdate;

	public GenericGrabbedState(Actor grabber, float maxGrabTime, string grabSpriteSuffix, bool reverseZIndex = false, bool freeOnHitWall = true, bool lerp = true, string additionalGrabSprite = null, float maxNotGrabbedTime = 0.5f)
		: base("grabbed")
	{
		isGrabbedState = true;
		this.grabber = grabber;
		grabTime = maxGrabTime;
		this.grabSpriteSuffix = grabSpriteSuffix;
		this.reverseZIndex = reverseZIndex;
		this.lerp = lerp;
		this.additionalGrabSprite = additionalGrabSprite;
		this.maxNotGrabbedTime = maxNotGrabbedTime;
	}

	public override void update()
	{
		base.update();
		if (customUpdate)
		{
			return;
		}
		Sprite obj = grabber.sprite;
		if (obj != null && obj.name.EndsWith(grabSpriteSuffix))
		{
			goto IL_0064;
		}
		if (!string.IsNullOrEmpty(additionalGrabSprite))
		{
			Sprite obj2 = grabber.sprite;
			if (obj2 != null && obj2.name.EndsWith(additionalGrabSprite))
			{
				goto IL_0064;
			}
		}
		notGrabbedTime += Global.spf;
		if (notGrabbedTime > maxNotGrabbedTime)
		{
			character.changeToIdleOrFall();
			return;
		}
		goto IL_00b2;
		IL_00b2:
		grabTime -= base.player.mashValue();
		if (grabTime <= 0f)
		{
			character.changeToIdleOrFall();
		}
		return;
		IL_0064:
		if (!trySnapToGrabPoint(lerp) && freeOnHitWall)
		{
			character.changeToIdleOrFall();
			return;
		}
		goto IL_00b2;
	}

	public bool trySnapToGrabPoint(bool lerp)
	{
		Point grabberGrabPoint = grabber.getFirstPOIOrDefault("g");
		Point victimGrabOffset = character.pos.subtract(character.getFirstPOIOrDefault("g", 0));
		Point destPos = grabberGrabPoint.add(victimGrabOffset);
		if (character.pos.distanceTo(destPos) > 25f)
		{
			lerp = true;
		}
		Point lerpPos = (lerp ? Point.lerp(character.pos, destPos, 0.25f) : destPos);
		if (Global.level.checkCollisionActor(character, lerpPos.x - character.pos.x, lerpPos.y - character.pos.y)?.gameObject is Wall)
		{
			return false;
		}
		character.changePos(lerpPos);
		return true;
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
		character.grounded = false;
		savedZIndex = character.zIndex;
		if (!reverseZIndex)
		{
			character.setzIndex(grabber.zIndex - 100);
		}
		else
		{
			character.setzIndex(grabber.zIndex + 100);
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.grabInvulnTime = 2f;
		character.useGravity = true;
		character.setzIndex(savedZIndex);
	}
}
