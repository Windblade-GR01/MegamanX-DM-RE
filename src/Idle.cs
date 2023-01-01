namespace MMXOnline;

public class Idle : CharState
{
	public Idle(string transitionSprite = "")
		: base("idle", "shoot", "attack", transitionSprite)
	{
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (base.player.isX && character.isHyperX)
		{
			sprite = "weak";
			character.changeSpriteFromName("weak", resetFrame: true);
		}
		character.dashedInAir = 0;
	}

	public override void update()
	{
		base.update();
		if ((base.player.input.isHeld("left", base.player) || base.player.input.isHeld("right", base.player)) && !character.isAttacking() && !character.isSoftLocked() && character.canTurn())
		{
			if (base.player.input.isHeld("left", base.player))
			{
				character.xDir = -1;
			}
			if (base.player.input.isHeld("right", base.player))
			{
				character.xDir = 1;
			}
			if (base.player.character.canMove())
			{
				character.changeState(new Run());
			}
		}
		groundCode();
		if (!Options.main.disableDoubleDash
			&& base.player.input.checkDoubleTap("dash")
			&& character.canDash() && character.dodgeRollCooldown == 0f
			&& base.player.isAxl && base.player.canControl
			&& character.stealthAxlTime <= 0
		) {
			character.changeState(new DodgeRoll(), forceChange: true);
			return;
		}
		if (base.player.dashPressed(out var dashControl) && character.canDash())
		{
			character.changeState(new Dash(dashControl), forceChange: true);
		}
		if (!Global.level.gameMode.isOver)
		{
			return;
		}
		if (Global.level.gameMode.playerWon(base.player))
		{
			if (!character.sprite.name.Contains("_win"))
			{
				character.changeSpriteFromName("win", resetFrame: true);
			}
		}
		else if (!character.sprite.name.Contains("lose"))
		{
			string loseSprite = "lose";
			if (base.player.isX && (character.player.hasArmor(2) || character.player.hasArmor((int)ArmorId.Xtreme)))
			{
				loseSprite = "mmx_lose_x2";
			}
			if (base.player.isX && character.player.hasArmor(3))
			{
				loseSprite = "mmx_lose_x3";
			}
			character.changeSpriteFromName(loseSprite, resetFrame: true);
		}
	}
}
