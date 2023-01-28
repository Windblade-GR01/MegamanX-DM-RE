namespace MMXOnline;

public class RocketPunchAttack : CharState
{
	private bool shot;

	private RocketPunchProj proj;

	private float specialPressTime;

	public RocketPunch weapon;

	public RocketPunchAttack(RocketPunch weapon, string transitionSprite = "")
		: base("rocket_punch", "", "", transitionSprite)
	{
		this.weapon = weapon;
	}

	public override void update()
	{
		airChecks();
		airMove();
		sndOnLanding();

		base.update();
		Helpers.decrementTime(ref specialPressTime);
		if (proj != null && !base.player.input.isHeld("special1", base.player) && proj.time >= proj.minTime)
		{
			proj.reversed = true;
		}
		if (!shot && character.sprite.frameIndex == 1)
		{
			shoot();
		}
		if (proj == null)
		{
			return;
		}
		if (weapon.type == 1)
		{
			if (base.player.input.isPressed("special1", base.player))
			{
				specialPressTime = 0.25f;
			}
			if (specialPressTime > 0f && (base.player.input.isHeld("left", base.player) || base.player.input.isHeld("right", base.player)))
			{
				character.frameIndex = 1;
				character.frameTime = 0f;
			}
			else if (character.isAnimOver())
			{
			character.changeToIdleOrFall();
			}
		}
		else if (proj.returned || proj.destroyed)
		{
			character.changeToIdleOrFall();
		}
	}

	public void shoot()
	{
		shot = true;
		character.playSound("rocketPunch", forcePlay: false, sendRpc: true);
		character.frameIndex = 1;
		character.frameTime = 0f;
		Point poi = character.sprite.getCurrentFrame().POIs[0];
		poi.x *= character.xDir;
		proj = new RocketPunchProj(weapon, character.pos.add(poi), character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
	}

	public void reset()
	{
		character.frameIndex = 0;
		stateTime = 0f;
		shot = false;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}
}
