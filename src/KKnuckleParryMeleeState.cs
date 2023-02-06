namespace MMXOnline;

public class KKnuckleParryMeleeState : CharState
{
	private Actor counterAttackTarget;

	private Point counterAttackPos;

	public KKnuckleParryMeleeState(Actor counterAttackTarget)
		: base("parry", "", "", "")
	{
		invincible = true;
		this.counterAttackTarget = counterAttackTarget;
	}

	public override void update()
	{
		base.update();
		if (counterAttackTarget != null)
		{
			character.turnToPos(counterAttackPos);
			float dist = character.pos.distanceTo(counterAttackPos);
			if (dist < 150f && character.frameIndex >= 1 && !once && dist > 5f)
			{
				Point destPos = Point.lerp(character.pos, counterAttackPos, Global.spf * 5f);
				character.changePos(destPos);
			}
		}
		if (character.isAnimOver())
		{
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (counterAttackTarget != null)
		{
			counterAttackPos = counterAttackTarget.pos.addxy(character.xDir * 30, 0f);
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.parryCooldown = character.maxParryCooldown;
	}
}
