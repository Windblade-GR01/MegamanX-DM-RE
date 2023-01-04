namespace MMXOnline;

public class KaiserSigmaIdleState : KaiserSigmaBaseState
{
	public KaiserSigmaIdleState()
		: base("kaiser_idle")
	{
		canShootBallistics = true;
		immuneToWind = true;
	}

	public override void update()
	{
		base.update();
		if (base.player.input.isPressed("shoot", base.player))
		{
			character.changeState(new KaiserSigmaBeamState(base.player.input.isHeld("up", base.player)));
		}
		else if (base.player.input.isHeld("up", base.player) || base.player.input.isHeld("left", base.player) || base.player.input.isHeld("right", base.player))
		{
			if (character.kaiserHoverCooldown == 0f)
			{
				character.changeState(new KaiserSigmaHoverState(), forceChange: true);
				return;
			}
		}
		else
		{
			if (base.player.input.isPressed("dash", base.player))
			{
				character.changeState(new KaiserSigmaVirusState(), forceChange: true);
				return;
			}
			if (base.player.input.isPressed("taunt", base.player))
			{
				character.changeState(new KaiserSigmaTauntState(), forceChange: true);
				return;
			}
		}
		ballisticAttackLogic();
	}
}
