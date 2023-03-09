namespace MMXOnline;

public class CrushCGrabState : MaverickState
{
	private Actor victim;

	private float hurtTime;

	public bool victimWasGrabbedSpriteOnce;

	private float timeWaiting;

	public CrushCGrabState(Actor grabbedChar)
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
					if (victim is IDamagable damagable) {
						(maverick as CrushCrawfish).meleeWeapon.applyDamage(
							damagable, weakness: false,
							maverick, (int)ProjIds.CrushCGrabAttack
						);
					}
				}
			}
		}
		if (victimWasGrabbedSpriteOnce && getGrabVictim(victim) == null)
		{
			maverick.changeToIdleOrFall();
			return;
		}
		if (getGrabVictim(victim) != null ||
			victim != null && victim.sprite.name.EndsWith("_die")
		) {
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
