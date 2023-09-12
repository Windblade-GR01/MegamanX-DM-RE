namespace MMXOnline;

public class VileMK2GrabState : CharState
{
	public Actor victim;

	private float leechTime = 1f;

	public bool victimWasGrabbedSpriteOnce;

	private float timeWaiting;

	public int appliedDamage = 0;	

	public float floatSpeed = 0;

	public VileMK2GrabState(Actor victim)
		: base("grab", "", "", "")
	{
		this.victim = victim;
		grabTime = 1f;
	}

	public override void update()
	{
		base.update();
		grabTime -= Global.spf;
		leechTime += Global.spf;

		if (character.ownedByLocalPlayer && character.isVileMK5) {
			if (!character.grounded && !character.sprite.name.EndsWith("air_grab")) {
				character.changeSprite("vilemk5_air_grab", true);
				if (getVictim() != null) {
					victim.zIndex = character.zIndex + 100;
				}
			}
			float yDir = player.input.checkYDir(player);
			if (yDir != 0) {
				floatSpeed += 10 * yDir;
				if (yDir > 0 && floatSpeed > 200) {
					floatSpeed = 100;
				} else if (yDir < 0 && floatSpeed < -200) {
					floatSpeed = -100;
				}
			} else {
				floatSpeed -= 20 * MathF.Sign(floatSpeed);
			}
			if (yDir == -1 && character.grounded) {
				character.move(new Point(0, -4), false);
			}

			if (floatSpeed != 0) {
				character.move(new Point(0, floatSpeed));
			}
		}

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
						if (player.shieldHealth >= player.maxHealth) {
							character.playSound("heal", forcePlay: true);
						}
					} else {
						character.addHealth(1f);
						if (player.health >= player.maxHealth) {
							character.playSound("heal", forcePlay: true);
						}
					}
					character.addDamageText(-1);
				}
				return;
			}
		}
		if (leechTime > 0.5f)
		{
			leechTime = 0f;
			if (character.isVileMK2) {
				character.addShield(1f);
				if (player.shieldHealth >= player.maxHealth) {
					character.playSound("heal", forcePlay: true);
				}
			} else {
				character.addHealth(1f);
				if (player.health >= player.maxHealth) {
					character.playSound("heal", forcePlay: true);
				}
			}
			character.addDamageText(-1);
			if (victim is IDamagable damagable) {
				/*new Damager(player, 1f, 0, 0f).applyDamage(
					damagable, weakness: false, new VileMK2Grab(), character, (int)NewProjIds.VileMK2GrabDrain
				);*/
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
		victim.grabHitCooldown[player.id + "_" + (int)ProjIds.VileMK2Grab] = GenericGrabbedState.grabHitCooldown;
		victim?.releaseGrab(character);
	}
}
