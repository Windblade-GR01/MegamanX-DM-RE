namespace MMXOnline;

public class KKnuckleParryMeleeState : CharState
{
	private Actor counterAttackTarget;

	private Point counterAttackPos;
	private Point counterAttackFacingPos;

	private Point currentPos;
	private bool calcOnce = false;
	private bool canCounterDash = false;
	private float counterSpeed = 0.1f;

	public KKnuckleParryMeleeState(Actor counterAttackTarget)
		: base("parry", "", "", "")
	{
		invincible = true;
		this.counterAttackTarget = counterAttackTarget;
	}

	public override void update()
	{
		base.update();
		if (counterAttackTarget == null) {
			goto SkipDash;
		}

		if (!calcOnce && character.frameIndex >= 1) {
			float dist = currentPos.distanceTo(counterAttackPos);
			counterAttackFacingPos = counterAttackTarget.pos;
			counterAttackPos = counterAttackTarget.pos.addxy(character.xDir * 15, 0f);
			float dist2 = currentPos.distanceTo(counterAttackPos);

			if (dist < 350f || dist2 < 350) {
				canCounterDash = true;
			}
			calcOnce = true;
		}
		if (canCounterDash) {
			character.turnToPos(counterAttackTarget.pos);
			currentPos += (counterAttackPos - currentPos) * ((Global.spf / Global.spf2) * counterSpeed);
			character.pos = currentPos;
			counterSpeed += 0.05f;
			if (counterSpeed >= 0.25) {
				counterSpeed += 0.1f;
			}
			if (counterSpeed > 1) {
				canCounterDash = false;
				currentPos = counterAttackTarget.pos.addxy(character.xDir * 15, 0f);
			}
		}
		// If "counterAttackTarget == null".
		SkipDash:

		if (character.isAnimOver() && !canCounterDash)
		{ 
			character.changePos(character.pos);
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		if (counterAttackTarget != null)
		{
			currentPos = character.pos;
			counterAttackPos = counterAttackTarget.pos.addxy(0f, 0f);
		}
	}

	public override void onExit(CharState newState)
	{
		character.useGravity = true;
		base.onExit(newState);
		character.parryCooldown = character.maxParryCooldown;
	}
}
