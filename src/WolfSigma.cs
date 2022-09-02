namespace MMXOnline;

public class WolfSigma : CharState
{
	private bool winTauntOnce;

	private Point startPos;

	public WolfSigma()
		: base("head")
	{
		immuneToWind = true;
	}

	public override void update()
	{
		character.stopMoving();
		character.changePos(startPos);
		stateTime += Global.spf;
		if (Global.level.gameMode.isOver && Global.level.gameMode.playerWon(base.player))
		{
			if (!winTauntOnce)
			{
				winTauntOnce = true;
				character.head.tauntTime = Global.spf;
				character.head.changeSprite("sigma_wolf_head_taunt", resetFrame: true);
				character.visible = false;
			}
		}
		else if (stateTime > 0.5f && base.player.input.isPressed("taunt", base.player) && character.head.shootTime == 0f && character.head.tauntTime == 0f)
		{
			character.head.tauntTime = Global.spf;
			character.head.changeSprite("sigma_wolf_head_taunt", resetFrame: true);
			character.visible = false;
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.invulnTime = 0.5f;
		character.stopMoving();
		startPos = character.pos;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.leftHand.destroySelf();
		character.rightHand.destroySelf();
		ExplodeDieEffect leftHandExplodeEffect = ExplodeDieEffect.createFromActor(base.player, character.leftHand, 10, 3f, isMaverick: false);
		ExplodeDieEffect rightHandExplodeEffect = ExplodeDieEffect.createFromActor(base.player, character.rightHand, 10, 3f, isMaverick: false);
		leftHandExplodeEffect.silent = Helpers.clamp01(character.leftHand.pos.distanceTo(character.head.pos) / 298f) < 1f;
		rightHandExplodeEffect.silent = Helpers.clamp01(character.rightHand.pos.distanceTo(character.head.pos) / 298f) < 1f;
		Global.level.addEffect(leftHandExplodeEffect);
		Global.level.addEffect(rightHandExplodeEffect);
		character.head.explode();
	}

	public override bool canExit(Character character, CharState newState)
	{
		if (!(newState is Die))
		{
			return false;
		}
		return base.canExit(character, newState);
	}
}
