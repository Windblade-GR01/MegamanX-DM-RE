namespace MMXOnline;

public class KKnuckleParryMeleeState : CharState
{
	private Actor counterAttackTarget;

	private Point counterAttackPos;
	private Point enemyAttackPos;
	private int initialFacingPos;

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
			if (character.frameIndex >= 2) {
				character.move(new Point(initialFacingPos * 30, 0));
			}
			goto SkipDash;
		}

		if (!calcOnce && character.frameIndex >= 2) {
			//float dist = currentPos.distanceTo(counterAttackPos);
			enemyAttackPos = counterAttackTarget.pos;
			character.turnToPos(counterAttackTarget.pos);
			initialFacingPos = character.xDir;
			counterAttackPos = counterAttackTarget.pos.addxy(character.xDir * 35, 0f);
			//float dist2 = currentPos.distanceTo(enemyAttackPos);

			//if (dist < 350f || dist2 < 350) {
				canCounterDash = true;
			//}
			calcOnce = true;
		}
		if (canCounterDash) {
			character.turnToPos(counterAttackTarget.pos);
			currentPos += (counterAttackPos - currentPos) * ((Global.spf / Global.spf2) * counterSpeed);
			character.pos = currentPos;
			counterSpeed += 0.01f;
			if (counterSpeed >= 0.125) {
				counterSpeed += 0.05f;
			}
			if (counterSpeed > 1) {
				canCounterDash = false;
				character.pos = enemyAttackPos;
				for (int i = 0; i < 7; i++) {
					character.move(new Point(initialFacingPos * 5, 0), false, true, false);
				}
				character.sprite.frameIndex = 3;
				character.sprite.frameTime = 0;
			}
		}
		if (character.isAnimOver() && canCounterDash) {
			character.sprite.frameIndex = 2;
			character.sprite.frameTime = 0;
		}
		// If "counterAttackTarget == null".
		SkipDash:

		if (!canCounterDash && character.isAnimOver()) { 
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
