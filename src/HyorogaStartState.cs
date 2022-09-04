namespace MMXOnline;

public class HyorogaStartState : CharState
{
	public HyorogaStartState()
		: base("hyoroga_rise")
	{
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.vel = new Point(0f, 0f);
		character.gravityModifier = -1f;
		character.dashedInAir = 0;
		character.quakeBlazerBounces = 0;
	}

	public override void onExit(CharState newState)
	{
		character.useGravity = true;
		character.gravityModifier = 1f;
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		if (character.sprite.name == "zero_hyoroga_rise")
		{
			CollideData collideData = Global.level.checkCollisionActor(character, 0f, -1f);
			if (collideData != null && collideData.isCeilingHit())
			{
				character.changeSprite("zero_hyoroga_start", resetFrame: true);
				character.gravityModifier = -1f;
				character.useGravity = true;
			}
		}
		else if (character.sprite.name == "zero_hyoroga_start" && character.isAnimOver())
		{
			character.changeState(new HyorogaState(), forceChange: true);
		}
	}
}
