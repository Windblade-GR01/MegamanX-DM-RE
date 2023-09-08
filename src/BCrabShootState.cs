namespace MMXOnline;

public class BCrabShootState : MaverickState
{
	private bool secondAnim;

	private float shootCooldown;

	private int num;

	public BCrabShootState()
		: base("ring_attack_start", "")
	{
	}

	public override void update()
	{
		base.update();
		airMove();
		attackJump();
		maverick.stopOnCeilingHit();

		if (base.player == null)
		{
			return;
		}
		if (maverick.frameIndex == 0)
		{
			maverick.turnToInput(base.input, base.player);
		}
		Point? shootPos = maverick.getFirstPOI("bubble_ring");
		Helpers.decrementTime(ref shootCooldown);
		if (shootCooldown == 0f && shootPos.HasValue)
		{
			shootCooldown = 0.25f;
			num = ((num != 1) ? 1 : 0);
			maverick.playSound("bcrabShoot", forcePlay: false, sendRpc: true);
			int type = (base.input.isHeld("up", base.player) ? 1 : 0);
			new BCrabBubbleSplashProj(maverick.weapon, shootPos.Value, maverick.xDir, num, type, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (!secondAnim)
		{
			if (maverick.isAnimOver())
			{
				maverick.changeSpriteFromName("ring_attack", resetFrame: true);
				secondAnim = true;
			}
		}
		else if (base.isAI)
		{
			if (maverick.loopCount >= 4)
			{
				maverick.changeState(new MIdle());
			}
		}
		else if (maverick.loopCount >= 4)
		{
			maverick.changeState(new MIdle());
		}
		else if (maverick.loopCount >= 1 && !base.input.isHeld("shoot", base.player))
		{
			maverick.changeState(new MIdle());
		}
	}
}
