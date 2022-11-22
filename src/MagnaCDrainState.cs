namespace MMXOnline;

public class MagnaCDrainState : MaverickState
{
	private Character victim;

	private float soundTime = 1f;

	private float leechTime = 0.5f;

	public bool victimWasGrabbedSpriteOnce;

	private float timeWaiting;

	public MagnaCDrainState(Character grabbedChar)
		: base("drain", "")
	{
		victim = grabbedChar;
	}

	public override void update()
	{
		base.update();
		leechTime += Global.spf;
		if (victimWasGrabbedSpriteOnce && !victim.sprite.name.EndsWith("_grabbed"))
		{
			maverick.changeState(new MFall(), ignoreCooldown: true);
			return;
		}
		if (victim.sprite.name.EndsWith("_grabbed") || victim.sprite.name.EndsWith("_die"))
		{
			victimWasGrabbedSpriteOnce = true;
		}
		if (!victimWasGrabbedSpriteOnce)
		{
			timeWaiting += Global.spf;
			if (timeWaiting > 1f)
			{
				victimWasGrabbedSpriteOnce = true;
			}
			if (maverick.isDefenderFavored())
			{
				if (leechTime > 0.5f)
				{
					leechTime = 0f;
					maverick.addHealth(2f, fillSubtank: true);
				}
				return;
			}
		}
		if (leechTime > 0.5f)
		{
			leechTime = 0f;
			maverick.addHealth(2f, fillSubtank: true);
			new Damager(base.player, 2f, 0, 0f).applyDamage(victim, weakness: false, maverick.weapon, maverick, 305);
		}
		soundTime += Global.spf;
		if (soundTime > 1f)
		{
			soundTime = 0f;
			maverick.playSound("magnacDrain", forcePlay: false, sendRpc: true);
		}
		if (stateTime > 2f)
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		victim?.releaseMagnaCGrab();
		RPC.commandGrabPlayer.sendRpc(maverick.netId, victim?.netId, CommandGrabScenario.MagnaCGrabRelease, maverick.isDefenderFavored());
	}
}
