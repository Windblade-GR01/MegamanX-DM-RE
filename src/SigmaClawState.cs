namespace MMXOnline;

public class SigmaClawState : CharState
{
	private bool once;

	private CharState prevCharState;

	private float slideVel;

	private bool isAir;

	private bool shootHeldContinuously = true;

	public SigmaClawState(CharState prevCharState, bool isAir)
		: base(prevCharState.attackSprite, "", "", "")
	{
		this.prevCharState = prevCharState;
		this.isAir = isAir;
	}

	public override void update()
	{
		base.update();
		if (!character.grounded)
		{
			airCode();
			landSprite = "attack";
		}
		else if (isAir && character.grounded)
		{
			once = true;
		}
		if (MathF.Abs(slideVel) > 0f)
		{
			character.move(new Point(slideVel, 0f));
			slideVel -= Global.spf * 750f * (float)character.xDir;
			if (MathF.Abs(slideVel) < Global.spf * 1000f)
			{
				slideVel = 0f;
			}
		}
		if (base.player.input.isPressed("shoot", base.player) && character.grounded && character.frameIndex >= 4 && sprite != "attack2" && !once)
		{
			once = true;
			sprite = "attack2";
			defaultSprite = sprite;
			character.saberCooldown = character.sigmaSaberMaxCooldown;
			character.changeSpriteFromName(sprite, resetFrame: true);
			character.playSound("sigma2slash", forcePlay: false, sendRpc: true);
		}
		else if (character.isAnimOver())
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

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (oldState is Dash)
		{
			slideVel = (float)character.xDir * character.getDashSpeed() * character.getRunSpeed();
		}
		character.playSound("sigma2slash", forcePlay: false, sendRpc: true);
	}
}
