namespace MMXOnline;

public class XUPGrabState : CharState
{
	public Actor victim;

	private float leechTime = 1f;

	public bool victimWasGrabbedSpriteOnce;

	private float timeWaiting;

	public XUPGrabState(Actor victim)
		: base("unpo_grab", "", "", "")
	{
		this.victim = victim;
		grabTime = 4f;
	}

	public override void update()
	{
		base.update();
		grabTime -= Global.spf;
		leechTime += Global.spf;
		if (victimWasGrabbedSpriteOnce && getVictim() == null)
		{
			character.changeState(new Idle(), forceChange: true);
			return;
		}
		if (getVictim() != null || victim != null && victim.sprite.name.EndsWith("_die")) {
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
				if (leechTime > 0.33f)
				{
					leechTime = 0f;
					character.addHealth(1f);
				}
				return;
			}
		}
		if (character.sprite.name.Contains("unpo_grab"))
		{
			Point enemyHeadPos = victim.getCenterPos().addxy(0f, -10f);
			if (victim is Character chara) {
				enemyHeadPos = chara.getHeadPos() ?? enemyHeadPos;
			}
			Point poi = character.getFirstPOIOffsetOnly().GetValueOrDefault();
			Point snapPos = enemyHeadPos.addxy((0f - poi.x) * (float)character.xDir, 0f - poi.y);
			character.changePos(Point.lerp(character.pos, snapPos, 0.25f));
			if (!character.grounded && !character.sprite.name.EndsWith("2"))
			{
				character.changeSpriteFromName("unpo_grab2", resetFrame: true);
			}
		}
		if (leechTime > 0.33f)
		{
			leechTime = 0f;
			character.addHealth(1f);
			if (victim is IDamagable damagable) {
				new Damager(base.player, 1f, 0, 0f).applyDamage(
					damagable, weakness: false, new XUPGrab(),
					character, (int)ProjIds.UPGrab
				);
			}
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

	public Actor getVictim() {
		if (victim == null) {
			return null;
		}
		if (victim is Character && victim.sprite.name.EndsWith("_grabbed")) {
			return victim;
		}
		if (victim is Maverick mvrk && mvrk.isInGrabState) {
			return victim;
		}
		return null;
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
		if (victim is Character chara) {
			chara.grabInvulnTime = 2f;
		} else if (victim is Maverick maverick) {
			maverick.grabInvulnTime = 2f;
		}
		victim?.releaseGrab(character);
	}
}
