namespace MMXOnline;

public class MagnaCMagnetPullState : MaverickState
{
	private SoundWrapper pullSound;

	public MagnaCMagnetPullProj proj;

	public MagnaCMagnetPullState()
		: base("drain_start", "")
	{
	}

	public override void update()
	{
		base.update();
		airControl();
		if (maverick.sprite.name.EndsWith("drain_start") && maverick.isAnimOver())
		{
			maverick.changeSpriteFromName("drain", resetFrame: true);
		}
		if (proj == null && maverick.getFirstPOI().HasValue)
		{
			pullSound = maverick.playSound("magnacPull", forcePlay: false, sendRpc: true);
			proj = new MagnaCMagnetPullProj(maverick.weapon, maverick.getFirstPOI().Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (base.isAI)
		{
			if (stateTime > 1f)
			{
				maverick.changeToIdleOrFall();
			}
		}
		else if (!base.input.isHeld("special1", base.player) && stateTime > 0.25f)
		{
			maverick.changeToIdleOrFall();
		}
		if (stateTime > 2f)
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override bool trySetGrabVictim(Actor grabbed)
	{
		maverick.changeState(new MagnaCDrainState(grabbed), ignoreCooldown: true);
		return true;
	}

	public override bool canEnter(Maverick maverick)
	{
		if (maverick is MagnaCentipede ms && ms.noTail)
		{
			return false;
		}
		return base.canEnter(maverick);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		proj?.destroySelf();
		if (pullSound != null && !pullSound.deleted)
		{
			pullSound.sound?.Stop();
		}
		RPC.stopSound.sendRpc("magnacPull", maverick.netId);
		(maverick as MagnaCentipede).aiAproachCooldown = 4;
	}
}
