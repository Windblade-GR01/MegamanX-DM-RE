namespace MMXOnline;

public class MagnaCDrainState : MaverickState
{
	private Actor victim;

	private float soundTime = 1f;

	private float leechTime = 0.5f;

	public bool victimWasGrabbedSpriteOnce;

	private float timeWaiting;

	public MagnaCDrainState(Actor grabbedChar)
		: base("drain", "")
	{
		victim = grabbedChar;
	}

	public override void update()
	{
		base.update();
		leechTime += Global.spf;
		if (victimWasGrabbedSpriteOnce && getGrabVictim(victim) == null)
		{
			maverick.changeState(new MFall(), ignoreCooldown: true);
			return;
		}
		if (getGrabVictim(victim) != null|| victim != null && victim.sprite.name.EndsWith("_die")) {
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
				}
				return;
			}
		}
		if (leechTime > 0.5f) {
			leechTime = 0f;
			maverick.addHealth(1f, fillSubtank: true);
			if (victim is IDamagable damagable) {
				new Damager(player, 0f, 0, 0f).applyDamage(
					damagable, weakness: false,
					maverick.weapon, maverick, (int)ProjIds.MagnaCTail
				);
			}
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
		victim?.releaseGrab(maverick);
		(maverick as MagnaCentipede).aiAproachCooldown = 4;
	}
}
