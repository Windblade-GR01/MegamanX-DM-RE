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
			character.changeState(new KaiserSigmaBeamState(base.player.input.isHeld("down", base.player)));
		}
		else if (base.player.input.isHeld("up", base.player) || base.player.input.isHeld("left", base.player) || base.player.input.isHeld("right", base.player))
		{
			if (character.kaiserHoverCooldown == 0f && character.kaiserHoverTime < character.kaiserMaxHoverTime - 0.25f)
			{
				character.changeState(new KaiserSigmaHoverState(), forceChange: true);
				return;
			}
		}
		else
		{
			if (base.player.input.isPressed("dash", base.player))
			{
				if (UpgradeMenu.subtankDelay > 0f)
				{
					Global.level.gameMode.setHUDErrorMessage(base.player, "Cannot become Virus in battle");
				}
				else
				{
					character.changeState(new KaiserSigmaVirusState(), forceChange: true);
				}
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
