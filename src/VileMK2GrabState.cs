namespace MMXOnline;

public class VileMK2GrabState : CharState
{
	public Actor victim;

	private float leechTime = 1f;

	public bool victimWasGrabbedSpriteOnce;

	private float timeWaiting;

	public int appliedDamage = 0;

	public VileMK2GrabState(Actor victim)
		: base("grab", "", "", "")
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
			character.changeToIdleOrFall();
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
			if (character.isDefenderFavored()) {
				if (leechTime > 0.5f)
				{
					leechTime = 0f;
					if (character.isVileMK2) {
						character.addShield(1f);
					} else {
						character.addHealth(1f);
					}
				}
				return;
			}
		}
		if (leechTime > 0.5f)
		{
			leechTime = 0f;
			if (character.isVileMK2) {
				character.addShield(1f);
			} else {
				character.addHealth(1f);
			}
			if (victim is IDamagable damagable) {
				new Damager(player, 1f, 0, 0f).applyDamage(
					damagable, weakness: false, new VileMK2Grab(), character, (int)NewProjIds.VileMK2GrabDrain
				);
			}
			if (appliedDamage <= 2) { appliedDamage += 1; }
		}
		if (grabTime <= 0f) {
			character.changeToIdleOrFall();
			return;
		}
		if (appliedDamage == 2) { appliedDamage = 3; }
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
		if (character.isVileMK5) {
			character.useGravity = false;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.grabCooldown = 1f;
		character.useGravity = true;
		if (victim is Character chara) {
			chara.grabInvulnTime = 2f;
		} else if (victim is Maverick maverick) {
			maverick.grabInvulnTime = 2f;
		}
		victim?.releaseGrab(character);
	}
}
