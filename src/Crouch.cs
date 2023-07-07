namespace MMXOnline;

public class Crouch : CharState
{
	public Crouch(string transitionSprite = "crouch_start")
		: base("crouch", "crouch_shoot", "attack_crouch", transitionSprite)
	{
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.globalCollider = character.getCrouchingCollider();
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		groundCode();
		if (character.canTurn()) {
			character.turnToInput(player.input, player);
		}

		if (!player.isCrouchHeld() && (!player.isZero || !character.isAttacking())) {
			character.changeState(new Idle("crouch_start"));
			return;
		}
		if (player.isAxl && player.input.isHeld("dash", player)
			&& character.canDash() && character.dodgeRollCooldown == 0f &&
			!player.darknessTriggerDebuff
		) {
			character.changeState(new DodgeRoll());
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
			character.changeSpriteFromName("lose", resetFrame: true);
		}
	}
}
