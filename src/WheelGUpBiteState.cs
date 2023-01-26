namespace MMXOnline;

public class WheelGUpBiteState : MaverickState
{
	public Character victim;

	private int state;

	private int shootFramesHeld;

	private bool shootReleased;

	public WheelGUpBiteState()
		: base("grab_start", "jump_start")
	{
	}

	public override void update()
	{
		base.update();
		airMove();

		if (base.input.isHeld("shoot", base.player) && !shootReleased)
		{
			shootFramesHeld++;
		}
		else
		{
			shootReleased = true;
		}
		if (state == 0)
		{
			if (!inTransition())
			{
				state = 1;
				float jumpMod = 1f + Helpers.clamp01((float)shootFramesHeld / 24f);
				maverick.vel.y = (0f - maverick.getJumpPower()) * jumpMod * 0.875f;
			}
		}
		else if (state == 1)
		{
			maverick.stopOnCeilingHit();
			if (maverick.grounded)
			{
				canLandCustom = true;
				inAttackLandingCode();
				landingCode();
			}
		}
	}

	public Character getVictim()
	{
		if (victim == null)
		{
			return null;
		}
		if (victim.sprite.name.EndsWith("_grabbed"))
		{
			return null;
		}
		return victim;
	}

	public override bool trySetGrabVictim(Character grabbed)
	{
		if (victim == null)
		{
			victim = grabbed;
			if (maverick.ownedByLocalPlayer)
			{
				(maverick as WheelGator).upBiteWeapon.applyDamage(victim, weakness: false, maverick, 301);
				maverick.playSound("wheelgBite", forcePlay: false, sendRpc: true);
			}
			return true;
		}
		return false;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		if (getVictim() != null)
		{
			victim?.releaseGrab(maverick);
		}
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		maverick.canUseAirRisingAttacks = false;
		canLandCustom = false;
	}
}
