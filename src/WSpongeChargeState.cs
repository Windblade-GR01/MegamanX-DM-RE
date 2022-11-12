namespace MMXOnline;

public class WSpongeChargeState : MaverickState
{
	private int state;

	private bool once;

	public const float maxChargeTime = 4f;

	private SoundWrapper chargeSound;

	public WSpongeChargeState()
		: base("angry_start", "")
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (state == 0)
		{
			if (!base.isAI && !base.input.isHeld("dash", base.player))
			{
				maverick.changeToIdleOrFall();
			}
			(maverick as WireSponge).chargeTime = stateTime;
			if (stateTime > 4f)
			{
				state = 1;
				stateTime = 0f;
				maverick.changeSpriteFromName("angry_explode", resetFrame: true);
			}
		}
		else if (state == 1)
		{
			if (!once && maverick.getFirstPOI().HasValue)
			{
				once = true;
				maverick.playSound("wspongePuff", forcePlay: false, sendRpc: true);
				new Anim(maverick.getFirstPOIOrDefault(), "wsponge_angry_puff", maverick.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
			}
			if (maverick.isAnimOver())
			{
				maverick.changeState(new WSpongeLightningState());
			}
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		chargeSound = maverick.playSound("wspongeCharge", forcePlay: false, sendRpc: true);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		(maverick as WireSponge).chargeTime = 0f;
		if (!chargeSound.deleted)
		{
			chargeSound.sound.Stop();
		}
		RPC.stopSound.sendRpc("wspongeCharge", maverick.netId);
	}
}
