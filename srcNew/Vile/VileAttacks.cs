namespace MMXOnline;

public class CrimsonPhantomState : CharState {
	public CrimsonPhantomWeapon weapon;

	public CrimsonPhantomState(
		CrimsonPhantomWeapon weapon, bool grounded
	) : base(
		grounded ? "idle_shoot" : "cannon_air"
	) {
		this.weapon = weapon;
		invincible = true;
	}

	public override void update() {
		base.update();
		if (!character.ownedByLocalPlayer) {
			return;
		}
		if (stateTime < 0.15f) {
			character.addRenderEffect(RenderEffectType.StockedChargeLv2, 0.05f, 0.1f);
		}
		if (stateTime > 0.2f && stateTime < 0.35f) {
			character.specialState = (int)SpecialStateIds.VileDodge;
			character.move(new Point(character.xDir * 500f, 0));
		}
		if (stateTime >= 0.35) {
			character.specialState = (int)SpecialStateIds.None;
		}

		if (stateTime >= 0.45f) {
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.stopMovingWeak();
		character.useGravity = false;
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		weapon.shootTime = weapon.rateOfFire;
		character.useGravity = true;
		character.specialState = (int)SpecialStateIds.None;
	}
}

public class VileGrabAtacck : CharState {
	public VileGrabWeapon weapon;

	public VileGrabAtacck(
		VileGrabWeapon weapon, bool grounded
	) : base(
		grounded ? "dash_grab_st" : "dash_grab_st"
	) {
		this.weapon = weapon;
		invincible = true;
	}

	public override void update() {
		base.update();
		if (!character.ownedByLocalPlayer) {
			return;
		}
		if (stateTime >= 0.05f) {
			character.move(new Point(character.xDir * 600f, 0));
		}

		if (stateTime >= 0.225) {
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.stopMovingWeak();
		character.useGravity = false;
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		weapon.shootTime = weapon.rateOfFire;
		character.useGravity = true;
	}
}
