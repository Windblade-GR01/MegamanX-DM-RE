namespace MMXOnline;

public class VileMK2GrabState : CharState
{
	public Character victim;

	private float leechTime = 1f;

	public float grabTime = 4f;

	public bool victimWasGrabbedSpriteOnce;

	private float timeWaiting;

	public VileMK2GrabState(Character victim)
		: base("grab", "", "", "")
	{
		this.victim = victim;
	}

	public override void update()
	{
		base.update();
		grabTime -= Global.spf;
		leechTime += Global.spf;
		if (victimWasGrabbedSpriteOnce && !victim.sprite.name.EndsWith("_grabbed"))
		{
			character.changeState(new Idle(), forceChange: true);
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
			if (character.isDefenderFavored())
			{
				if (leechTime > 0.5f)
				{
					leechTime = 0f;
					character.addHealth(1f);
				}
				return;
			}
		}
		if (leechTime > 0.5f)
		{
			leechTime = 0f;
			character.addHealth(1f);
			new Damager(base.player, 1f, 0, 0f).applyDamage(victim, weakness: false, new VileMK2Grab(), character, 150);
		}
		if (base.player.input.isPressed("special1", base.player))
		{
			character.changeState(new Idle(), forceChange: true);
		}
		else if (grabTime <= 0f)
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.grabCooldown = 1f;
		victim.grabInvulnTime = 2f;
		victim.releaseMk2Grab();
		RPC.commandGrabPlayer.sendRpc(character.netId, victim.netId, CommandGrabScenario.MK2GrabRelease, character.isDefenderFavored());
	}
}
