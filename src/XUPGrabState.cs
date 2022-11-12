namespace MMXOnline;

public class XUPGrabState : CharState
{
	public Character victim;

	private float leechTime = 1f;

	public float grabTime = 4f;

	public bool victimWasGrabbedSpriteOnce;

	private float timeWaiting;

	public XUPGrabState(Character victim)
		: base("unpo_grab", "", "", "")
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
		if (character.sprite.name.Contains("unpo_grab"))
		{
			Point enemyHeadPos = victim.getHeadPos() ?? victim.getCenterPos().addxy(0f, -10f);
			Point poi = character.getFirstPOIOffsetOnly().GetValueOrDefault();
			Point snapPos = enemyHeadPos.addxy((0f - poi.x) * (float)character.xDir, 0f - poi.y);
			character.changePos(Point.lerp(character.pos, snapPos, 0.25f));
			if (!character.grounded && !character.sprite.name.EndsWith("2"))
			{
				character.changeSpriteFromName("unpo_grab2", resetFrame: true);
			}
		}
		if (leechTime > 0.25f)
		{
			leechTime = 0f;
			character.addHealth(1f);
			new Damager(base.player, 1f, 0, 0f).applyDamage(victim, weakness: false, new XUPGrab(), character, 80);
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
		character.useGravity = false;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
		character.grabCooldown = 1f;
		victim.grabInvulnTime = 2f;
		victim.releaseUPGrab();
		RPC.commandGrabPlayer.sendRpc(character.netId, victim.netId, CommandGrabScenario.UPGrabRelease, isDefenderFavored: false);
	}
}
