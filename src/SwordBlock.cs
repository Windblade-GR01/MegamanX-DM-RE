namespace MMXOnline;

public class SwordBlock : CharState
{
	public SwordBlock()
		: base("block")
	{
		immuneToWind = false;
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		groundCode();
		bool isHoldingGuard = (base.player.isSigma ? base.player.isCrouchHeld() : (base.player.input.isHeld("weaponleft", base.player) || base.player.input.isHeld("weaponright", base.player)));
		if (!base.player.isControllingPuppet())
		{
			bool num = base.player.input.isHeld("left", base.player);
			bool rightGuard = base.player.input.isHeld("right", base.player);
			if (num)
			{
				character.xDir = -1;
			}
			else if (rightGuard)
			{
				character.xDir = 1;
			}
		}
		if (!isHoldingGuard)
		{
			character.changeState(new Idle());
		}
		else if (base.player.input.isPressed("shoot", base.player) && character.saberCooldown == 0f && !base.player.isControllingPuppet())
		{
			character.noBlockTime = 0.25f;
			character.changeState(new Idle());
		}
		else
		{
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

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (player.isZero) {
			superArmor = false;
		}
	}
}
