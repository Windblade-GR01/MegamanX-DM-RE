namespace MMXOnline;

public class ArmoredAZappedState : MaverickState
{
	private int pushDir;

	private float hurtSpeed;

	private SoundWrapper hurtSound;

	public ArmoredAZappedState(int dir) : base("zapped", "") {
		canEnterSelf = false;
		pushDir = dir;
		hurtSpeed = dir * 100;
	}

	public override void update()
	{
		base.update();
		if (base.player != null)
		{
			if (hurtSpeed != 0f) {
				hurtSpeed = Helpers.toZero(hurtSpeed, 400f * Global.spf, pushDir);
				maverick.move(new Point(hurtSpeed, 0f));
			}
			if (stateTime > 0.43f) {
				//(maverick as ArmoredArmadillo).removeArmor(playAnim: true);
				maverick.changeState(new MIdle());
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		hurtSound = maverick.playSound("armoredaZap", forcePlay: false, sendRpc: true);
		maverick.vel.y = -100f;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		if (!hurtSound.deleted) {
			hurtSound.sound.Stop();
			RPC.stopSound.sendRpc("armoredaZap", maverick.netId);
		}
		/*
		if (maverick is ArmoredArmadillo aa && !aa.noArmor)
		{
			aa.removeArmor(playAnim: true);
		}
		*/
	}
}
