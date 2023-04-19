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
		if (character.ownedByLocalPlayer && character.sprite.name.EndsWith("_land")) {
			float xDir = player.input.checkXDir(player);
			if (xDir != 0) {
				character.xDir = (int)xDir;
				if (player.character.canMove()) { character.move(new Point(xDir * character.getRunSpeed(), 0)); }
			}
		}
	}
}
