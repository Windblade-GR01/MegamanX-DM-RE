namespace MMXOnline;

public class CrushCGrabState : MaverickState
{
	private Character victim;

	private float hurtTime;

	public bool victimWasGrabbedSpriteOnce;

	private float timeWaiting;

	public CrushCGrabState(Character grabbedChar)
		: base("grab_attack", "")
	{
		victim = grabbedChar;
	}

	public override void update()
	{
		base.update();
		if (!victimWasGrabbedSpriteOnce)
		{
			maverick.frameSpeed = 0f;
		}
		else
		{
			maverick.frameSpeed = 1f;
			if (maverick.frameIndex > 0)
			{
				Helpers.decrementTime(ref hurtTime);
				if (hurtTime == 0f)
				{
					hurtTime = 0.16666f;
					(maverick as CrushCrawfish).meleeWeapon.applyDamage(victim, weakness: false, maverick, 363);
				}
			}
		}
		if (victimWasGrabbedSpriteOnce && !victim.sprite.name.EndsWith("_grabbed"))
		{
			maverick.changeToIdleOrFall();
			return;
		}
		if (victim.sprite.name.EndsWith("_grabbed") || victim.sprite.name.EndsWith("_die"))
		{
			victimWasGrabbedSpriteOnce = true;
		}
		if (!victimWasGrabbedSpriteOnce)
		{
			timeWaiting += Global.spf;
			if (timeWaiting > 1f)
			{
				victimWasGrabbedSpriteOnce = true;
			}
		}
		if (stateTime > 4f)
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		victim?.releaseGrab(maverick);
	}
}
