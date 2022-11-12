namespace MMXOnline;

public class LaunchODrainState : MaverickState
{
	private Character victim;

	private float soundTime = 1f;

	private float leechTime = 0.5f;

	public bool victimWasGrabbedSpriteOnce;

	private float timeWaiting;

	public LaunchODrainState(Character grabbedChar)
		: base("drain", "")
	{
		victim = grabbedChar;
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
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
			new Damager(base.player, 2f, 0, 0f).applyDamage(victim, weakness: false, new LaunchODrainWeapon(base.player), maverick, 236);
		}
		soundTime += Global.spf;
		if (soundTime > 1f)
		{
			soundTime = 0f;
			maverick.playSound("launchoDrain", forcePlay: false, sendRpc: true);
		}
		if (stateTime > 4f)
		{
			maverick.changeState(new MFall());
		}
	}

	public override bool canEnter(Maverick maverick)
	{
		return base.canEnter(maverick);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		maverick.useGravity = false;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
		victim?.releaseWhirlpoolGrab();
		RPC.commandGrabPlayer.sendRpc(maverick.netId, victim?.netId, CommandGrabScenario.WhirlpoolGrabRelease, maverick.isDefenderFavored());
		MaverickStateCooldown maverickStateCooldown = maverick.stateCooldowns[typeof(LaunchOWhirlpoolState)];
		maverickStateCooldown.cooldown = maverickStateCooldown.maxCooldown;
	}
}
