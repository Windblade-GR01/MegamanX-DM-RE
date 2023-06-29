namespace MMXOnline;

public class DarkHoldState : CharState
{
	public float stunTime = totalStunTime;

	public const float totalStunTime = 1.5f;

	private int frameIndex;

	public bool shouldDrawAxlArm;

	public float lastArmAngle;

	public DarkHoldState(Character character)
		: base(character?.sprite?.name ?? "grabbed")
	{
		immuneToWind = true;
		frameIndex = character.frameIndex;
		shouldDrawAxlArm = character.shouldDrawArm();
		lastArmAngle = character.netArmAngle;
	}

	public override void update()
	{
		base.update();
		character.stopMoving();
		stunTime -= base.player.mashValue();
		if (stunTime <= 0f)
		{
			stunTime = 0f;
			character.changeToIdleOrFall();
		}
	}

	public override bool canEnter(Character character)
	{
		if (!base.canEnter(character))
		{
			return false;
		}
		if (character.darkHoldInvulnTime > 0f)
		{
			return false;
		}
		if (character.isInvulnerable())
		{
			return false;
		}
		if (character.isVaccinated())
		{
			return false;
		}
		if (!character.isCCImmune())
		{
			return !character.charState.invincible;
		}
		return false;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		character.frameSpeed = 0f;
		character.frameIndex = frameIndex;
		character.stopMoving();
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
		character.frameSpeed = 1f;
		character.darkHoldInvulnTime = 1f;
	}
}
