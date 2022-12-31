namespace MMXOnline;

public class DeadLiftGrabbed : CharState
{
	public Character grabbedChar;

	public BoomerKuwanger grabber;

	public long savedZIndex;

	public bool launched;

	public bool once;

	public DeadLiftGrabbed(BoomerKuwanger grabber)
		: base("grabbed")
	{
		this.grabber = grabber;
	}

	public override void update()
	{
		base.update();
		Sprite obj = grabber.sprite;
		if (!once) {
			new BoomerKDeadLiftWeapon2(grabber.player).applyDamage(character, false, character, 238);
			once = true;
		}
		if (obj != null && obj.name.EndsWith("_deadlift"))
		{
			if (grabber.frameIndex < 4)
			{
				Point newPos = grabber.getFirstPOIOrDefault();
				Point incVec = Point.lerp(character.pos, newPos, 0.25f);
				if (Global.level.checkCollisionActor(character, incVec.x, incVec.y)?.gameObject is Wall)
				{
					character.changeState(new Idle(), forceChange: true);
					return;
				}
				character.changePos(incVec);
			}
			else if (!launched)
			{
				launched = true;
				character.unstickFromGround();
				character.vel.y = -600f;
			}
		}
		if (launched && character.stopCeiling())
		{
			new BoomerKDeadLiftWeapon(grabber.player).applyDamage(character, weakness: false, character, 238);
		}
		if (stateTime > 1f)
		{
			character.changeState(new Fall(), forceChange: true);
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
