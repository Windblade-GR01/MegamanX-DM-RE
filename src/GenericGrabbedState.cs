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

	public int grabId;

	public const float grabHitCooldown = 3;

	public GenericGrabbedState(
		Actor grabber, float maxGrabTime, string grabSpriteSuffix, int projId,
		bool reverseZIndex = false, bool freeOnHitWall = true,
		bool lerp = true, string additionalGrabSprite = null, float maxNotGrabbedTime = 0.5f
	) : base("grabbed") {
		isGrabbedState = true;
		this.grabber = grabber;
		grabTime = maxGrabTime;
		this.grabSpriteSuffix = grabSpriteSuffix;
		this.reverseZIndex = reverseZIndex;
		this.lerp = lerp;
		this.additionalGrabSprite = additionalGrabSprite;
		this.maxNotGrabbedTime = maxNotGrabbedTime;
		this.grabId = projId;
	}

	public override void update() {
		base.update();
		if (customUpdate) {
			return;
		}
		if (grabber.sprite == null ||
			!grabber.sprite.name.EndsWith(grabSpriteSuffix) &&
			(string.IsNullOrEmpty(additionalGrabSprite) || !grabber.sprite.name.EndsWith(additionalGrabSprite))
		) {
			notGrabbedTime += Global.spf;
			if (notGrabbedTime > maxNotGrabbedTime) {
				character.changeToIdleOrFall();
				return;
			}
		}
		if (!trySnapToGrabPoint(lerp) && freeOnHitWall) {
			character.changeToIdleOrFall();
			return;
		}
		grabTime -= base.player.mashValue();
		if (grabTime <= 0f) {
			character.changeToIdleOrFall();
		}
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
		character.useGravity = false;
		character.grounded = false;
		savedZIndex = character.zIndex;
		character.playSound("hurt");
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
		if (grabber is Character chara) {
			character.grabHitCooldown[chara.player.id + "_" + grabId] = GenericGrabbedState.grabHitCooldown;
		} else if (grabber is Maverick maverick) {
			character.grabHitCooldown[maverick.player.id + "_" + grabId] = GenericGrabbedState.grabHitCooldown;
		}
		character.useGravity = true;
		character.setzIndex(savedZIndex);
	}
}
