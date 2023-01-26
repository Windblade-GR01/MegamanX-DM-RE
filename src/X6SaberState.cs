namespace MMXOnline;

public class X6SaberState : CharState
{
	private bool fired;

	private bool grounded;

	public X6SaberState(bool grounded)
		: base(grounded ? "beam_saber2" : "beam_saber_air2", "", "", "")
	{
		this.grounded = grounded;
		landSprite = "beam_saber2";
	}

	public override void update()
	{
		base.update();
		if (!character.grounded)
		{
			airCode();
			if (base.player.input.isHeld("dash", base.player))
			{
				character.isDashing = true;
			}
		}
		int frameSound = 5;
		if (character.frameIndex >= frameSound && !fired)
		{
			fired = true;
			character.playSound("saberShot");
		}
		if (base.player.character.canCharge() && base.player.input.isHeld("shoot", base.player))
		{
			base.player.character.increaseCharge();
		}
		if (character.isAnimOver())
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
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
