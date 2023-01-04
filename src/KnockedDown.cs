namespace MMXOnline;

public class KnockedDown : CharState
{
	public int hurtDir;

	public float hurtSpeed;

	public float flinchTime;

	public KnockedDown(int dir)
		: base("knocked_down")
	{
		hurtDir = dir;
		hurtSpeed = dir * 100;
		flinchTime = 0.5f;
	}

	public override bool canEnter(Character character)
	{
		if (character.isCCImmuneHyperMode())
		{
			return false;
		}
		if (character.charState.superArmor || character.charState.invincible)
		{
			return false;
		}
		if (character.isInvulnerable())
		{
			return false;
		}
		if (character.vaccineTime > 0f)
		{
			return false;
		}
		return base.canEnter(character);
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.vel.y = -100f;
	}

	public override void update()
	{
		base.update();
		if (hurtSpeed != 0f)
		{
			hurtSpeed = Helpers.toZero(hurtSpeed, 400f * Global.spf, hurtDir);
			character.move(new Point(hurtSpeed, 0f));
		}
		if (base.player.character.canCharge() && base.player.input.isHeld("shoot", base.player))
		{
			base.player.character.increaseCharge();
		}
		if (stateTime >= flinchTime)
		{
			character.changeState(new Idle());
		}
	}
}
