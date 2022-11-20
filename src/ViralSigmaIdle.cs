namespace MMXOnline;

public class ViralSigmaIdle : CharState
{
	private bool winTauntOnce;

	public ViralSigmaIdle()
		: base("viral_idle")
	{
		immuneToWind = true;
	}

	public override void update()
	{
		stateTime += Global.spf;
		character.stopMoving();
		Point inputDir = base.player.input.getInputDir(base.player);
		Point moveAmount = inputDir.times(125f);
		character.move(moveAmount);
		clampViralSigmaPos();
		if (character.angle != 0f)
		{
			return;
		}
		if (base.player.input.isPressed("dash", base.player) && character.viralSigmaTackleCooldown == 0f)
		{
			character.viralSigmaTackleCooldown = character.viralSigmaTackleMaxCooldown;
			character.changeState(new ViralSigmaTackle(inputDir), forceChange: true);
		}
		else if (base.player.input.isPressed("special1", base.player))
		{
			character.changeState(new ViralSigmaBeamState(), forceChange: true);
		}
		else if (base.player.input.isPressed("shoot", base.player) && base.player.sigmaAmmo >= base.player.weapon.getAmmoUsage(0))
		{
			character.changeState(new ViralSigmaShoot((inputDir.x != 0f) ? inputDir.x : ((float)character.lastViralSigmaXDir)), forceChange: true);
		}
		else if (base.player.input.isPressed("jump", base.player) && character.possessTarget != null)
		{
			character.changeState(new ViralSigmaPossessStart(character.possessTarget), forceChange: true);
		}
		else if (Global.level.gameMode.isOver && Global.level.gameMode.playerWon(base.player))
		{
			if (!winTauntOnce)
			{
				winTauntOnce = true;
				character.changeState(new ViralSigmaTaunt(isWin: true), forceChange: true);
			}
		}
		else if (base.player.input.isPressed("taunt", base.player))
		{
			character.changeState(new ViralSigmaTaunt(isWin: false), forceChange: true);
		}
	}
}
