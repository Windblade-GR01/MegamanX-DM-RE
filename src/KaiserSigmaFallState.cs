namespace MMXOnline;

public class KaiserSigmaFallState : KaiserSigmaBaseState
{
	public float velY;

	public KaiserSigmaFallState()
		: base("kaiser_fall")
	{
		immuneToWind = true;
	}

	public override void update()
	{
		base.update();
		character.addGravity(ref velY);
		Point moveAmount = new Point(0f, velY);
		if (!moveAmount.isZero())
		{
			if (moveAmount.y > 0f && character.checkCollision(0f, moveAmount.y * Global.spf) != null)
			{
				character.changeToKaiserIdleOrFall();
				character.playSound("crash", forcePlay: false, sendRpc: true);
				character.shakeCamera(sendRpc: true);
			}
			else
			{
				character.move(new Point(moveAmount.x, moveAmount.y));
			}
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.kaiserHoverCooldown = 0.75f;
	}
}
