namespace MMXOnline;

public class MoveTowardsTarget : AIState
{
	public MoveTowardsTarget(Character character)
		: base(character)
	{
		facePlayer = false;
		shouldAttack = false;
		shouldDodge = false;
		randomlyChangeState = false;
		randomlyDash = true;
		randomlyJump = false;
		randomlyChangeWeapon = false;
		randomlyChargeWeapon = true;
	}

	public override void update()
	{
		base.update();
		if (base.ai.target == null)
		{
			base.ai.changeState(new FindPlayer(character));
		}
		else if (character.pos.x - base.ai.target.pos.x > base.ai.getMaxDist())
		{
			base.player.press("left");
		}
		else if (character.pos.x - base.ai.target.pos.x < 0f - base.ai.getMaxDist())
		{
			base.player.press("right");
		}
		else
		{
			base.ai.changeState(new AimAtPlayer(character));
		}
	}
}
