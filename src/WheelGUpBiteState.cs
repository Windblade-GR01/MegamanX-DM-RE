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
				landingCode();
				new GatorStomp(
					0, GatorStompWeapon.obj,
					maverick.pos.clone(),
					maverick.xDir, player,
					player.getNextActorNetId(), true
				);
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

	public void setGrabbedChar(Character chr)
	{
		if (victim == null)
		{
			victim = chr;
			if (maverick.ownedByLocalPlayer)
			{
				(maverick as WheelGator).upBiteWeapon.applyDamage(victim, weakness: false, maverick, 282);
				maverick.playSound("wheelgBite", forcePlay: false, sendRpc: true);
			}
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		if (getVictim() != null)
		{
			victim.releaseWheelGGrab();
			RPC.commandGrabPlayer.sendRpc(maverick.netId, victim.netId, CommandGrabScenario.WheelGGrabRelease, maverick.isDefenderFavored());
		}
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		canLandCustom = false;
		maverick.canUseAirRisingAttacks = false;
	}
}
