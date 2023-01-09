using System;

namespace MMXOnline;

public class KaiserSigmaHoverState : KaiserSigmaBaseState
{
	public KaiserSigmaHoverState()
		: base("kaiser_hover")
	{
		immuneToWind = true;
		showExhaust = true;
		canShootBallistics = true;
	}

	public override void update()
	{
		base.update();
		if (base.player.input.isPressed("jump", base.player) || character.kaiserHoverTime > character.kaiserMaxHoverTime)
		{
			character.changeState(new KaiserSigmaFallState(), forceChange: true);
			return;
		}
		Point moveAmount = base.player.input.getInputDir(base.player).times(75f);
		moveAmount.y *= 0.5f;
		character.kaiserHoverTime += Global.spf * 0.5f;
		if (moveAmount.y != 0f)
		{
			character.kaiserHoverTime += Global.spf * 1.5f;
		}
		if (character.kaiserHoverTime > character.kaiserMaxHoverTime)
		{
			moveAmount.y = 0f;
		}
		exhaustMoveDir = 0;
		if (moveAmount.isZero())
		{
			return;
		}
		if (moveAmount.y > 0f && character.checkCollision(0f, moveAmount.y * Global.spf) != null)
		{
			character.changeToKaiserIdleOrFall();
			character.playSound("crash", forcePlay: false, sendRpc: true);
			character.shakeCamera(sendRpc: true);
			return;
		}
		character.move(new Point(moveAmount.x, moveAmount.y));
		if (moveAmount.x != 0f)
		{
			exhaustMoveDir = Math.Sign(moveAmount.x);
			character.xDir = exhaustMoveDir;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.kaiserHoverCooldown = 0.75f;
	}
}
