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
		if (!character.tryMove(moveAmount, out var hitData))
		{
			character.playSound("crash", forcePlay: false, sendRpc: true);
			character.shakeCamera(sendRpc: true);
			float snapY = hitData.getHitPointSafe().y;
			if (snapY > character.pos.y)
			{
				character.changePos(new Point(character.pos.x, snapY));
			}
			character.changeToKaiserIdleOrFall();
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.kaiserHoverCooldown = 0.75f;
	}
}
