namespace MMXOnline;

public class ParriedState : CharState
{
	public ParriedState()
		: base("grabbed", "", "", "")
	{
	}

	public override bool canEnter(Character character)
	{
		if (!base.canEnter(character))
		{
			return false;
		}
		if (character.charState is ParriedState)
		{
			return false;
		}
		if (character.isInvulnerable())
		{
			return false;
		}
		if (character.charState.invincible)
		{
			return false;
		}
		return true;
	}

	public override void update()
	{
		base.update();
		if (stateTime > 0.5f)
		{
			character.changeToIdleOrFall();
		}
	}
}
