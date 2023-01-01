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
		if (base.player.input.isHeld("right", base.player))
		{
			character.xDir = 1;
		}
		else if (base.player.input.isHeld("left", base.player))
		{
			character.xDir = -1;
		}
		if (!base.player.isCrouchHeld() && (!base.player.isZero || !character.isAttacking()))
		{
			character.changeState(new Idle("crouch_start"));
			return;
		}
		string dashControl;
		if (base.player.isAxl)
		{
			if (base.player.input.isHeld("dash", base.player)
				&& character.canDash()
				&& character.dodgeRollCooldown == 0f
				&& character.stealthAxlTime <= 0	
			) {
				character.changeState(new DodgeRoll());
			}
		}
		else if (base.player.dashPressed(out dashControl) && character.canDash())
		{
			if (player.hasBootsArmor(ArmorId.Xtreme) && character.hasOverclock(ArmorP.Boots) && character.xtremeDashCooldown <= 0f) {
				character.changeState(new XtremeDash(dashControl));
			} else {
				character.changeState(new Dash(dashControl));
			}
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
