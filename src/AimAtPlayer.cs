namespace MMXOnline;

public class AimAtPlayer : AIState
{
	public float jumpDelay;

	public AimAtPlayer(Character character)
		: base(character)
	{
	}

	public override void update()
	{
		base.update();
		if (character.grounded && (double)jumpDelay > 0.3)
		{
			jumpDelay = 0f;
		}
		if (base.target != null && character.pos.y > base.target.pos.y && character.pos.y < base.target.pos.y + 80f)
		{
			jumpDelay += Global.spf;
			if ((double)jumpDelay > 0.3)
			{
				base.ai.doJump();
			}
		}
	}
}
