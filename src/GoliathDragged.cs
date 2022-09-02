namespace MMXOnline;

public class GoliathDragged : CharState
{
	public RideArmor goliath;

	public GoliathDragged(RideArmor goliath)
		: base("hurt")
	{
		this.goliath = goliath;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		character.vel.y = 0f;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
	}

	public override void update()
	{
		base.update();
		if (!(goliath.rideArmorState is RADash goliathDash) || !goliath.isAttacking())
		{
			if (character.grounded)
			{
				character.changeState(new Idle(), forceChange: true);
			}
			else
			{
				character.changeState(new Fall(), forceChange: true);
			}
		}
		else
		{
			character.move(goliathDash.getDashVel());
		}
	}
}
