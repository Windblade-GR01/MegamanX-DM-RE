namespace MMXOnline;

public class X6SaberState : CharState
{
	private bool fired;

	private bool grounded;

	public X6SaberState(bool grounded, bool hasUltimate = false) : base(getStartSprite(grounded, hasUltimate))
	{
		this.grounded = grounded;
		landSprite = getStartSprite(true, hasUltimate);
	}

	private static string getStartSprite(bool grounded, bool hasUltimate) {
		if (!hasUltimate)
			if (grounded)
				return "beam_saber";
			else
				return "beam_saber_air";
		else
			if (grounded)
				return "beam_saber";
			else
				return "beam_saber_air";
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
			character.playSound("saberShot", sendRpc: true);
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

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.xSaberCooldown = character.xSaberCooldownMax;
	}

	public override void onExit(CharState oldState) {
		base.onEnter(oldState);
		character.xSaberCooldown = character.xSaberCooldownMax;
	}
}
