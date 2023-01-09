namespace MMXOnline;

public class KaiserSigmaFallState : KaiserSigmaBaseState
{
	private float velY;

	public KaiserSigmaFallState()
		: base("kaiser_fall")
	{
		immuneToWind = true;
	}

	public override void update()
	{
		base.update();
		velY += 800f * Global.spf;
		Point moveAmount = new Point(0f, velY);
		if (!character.tryMove(moveAmount, out var hitData))
		{
			character.playSound("crash", forcePlay: false, sendRpc: true);
			character.shakeCamera(sendRpc: true);
			character.changePos(new Point(character.pos.x, hitData.getHitPointSafe().y));
			character.changeToKaiserIdleOrFall();
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.kaiserHoverCooldown = 0.75f;
	}
}
