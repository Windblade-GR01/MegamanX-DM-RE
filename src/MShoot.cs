using System;

namespace MMXOnline;

public class MShoot : MaverickState
{
	private bool shotOnce;

	private string shootSound;

	public Action<Point, int> getProjectile;

	public int shootFramesHeld;

	private bool shootReleased;

	public MShoot(Action<Point, int> getProjectile, string shootSound)
		: base("shoot", "")
	{
		this.getProjectile = getProjectile;
		this.shootSound = shootSound;
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (!maverick.grounded && !maverick.isFlying) {
			airMove();
			maverick.stopOnCeilingHit();
		}
		if (base.input.isHeld("shoot", base.player))
		{
			if (!shootReleased)
			{
				shootFramesHeld++;
			}
		}
		else
		{
			shootReleased = true;
		}
		Point? shootPos = maverick.getFirstPOI();
		if (!shotOnce && shootPos.HasValue)
		{
			shotOnce = true;
			if (!string.IsNullOrEmpty(shootSound))
			{
				maverick.playSound(shootSound, forcePlay: false, sendRpc: true);
			}
			getProjectile(shootPos.Value, maverick.xDir);
		}
		if (consecutiveWaitTime > 0f)
		{
			consecutiveWaitTime += Global.spf;
			if (consecutiveWaitTime >= consecutiveData.consecutiveDelay)
			{
				consecutiveData.consecutiveCount++;
				MShoot newState = new MShoot(getProjectile, shootSound);
				newState.consecutiveData = consecutiveData;
				maverick.changeState(newState, ignoreCooldown: true);
			}
		}
		if (!maverick.isAnimOver())
		{
			return;
		}
		MaverickStateConsecutiveData maverickStateConsecutiveData = consecutiveData;
		if (maverickStateConsecutiveData != null && !maverickStateConsecutiveData.isOver())
		{
			if (consecutiveWaitTime == 0f)
			{
				maverick.changeSpriteFromName("idle", resetFrame: true);
				consecutiveWaitTime = Global.spf;
			}
		}
		else
		{
			if (maverick.grounded) {
				maverick.changeState(new MIdle());
			} else {
				if (maverick.vel.y < 0) {
					maverick.changeState(new MJump());
				} else {
					maverick.changeState(new MFall());
				}
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
	}
}
