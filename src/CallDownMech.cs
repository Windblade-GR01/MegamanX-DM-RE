namespace MMXOnline;

public class CallDownMech : CharState {
	private RideArmor rideArmor;

	private bool isNew;

	public CallDownMech(RideArmor rideArmor, bool isNew, bool isVile, string transitionSprite = "")
		: base(isVile ? "call_down_mech" : "win", "", "", transitionSprite) {
		this.rideArmor = rideArmor;
		this.isNew = isNew;
		superArmor = true;
	}

	public override void update() {
		base.update();
		if (rideArmor == null || rideArmor.destroyed || stateTime > 4f) {
			character.changeState(new Idle(), forceChange: true);
		} else if (!(rideArmor.rideArmorState is RACalldown)) {
			if (!character.isVileMK5 &&
				!rideArmor.checkMK1Platform(character) &&
				MathF.Abs(character.pos.x - rideArmor.pos.x) < 10f) {
				rideArmor.putCharInRideArmor(character);
			} else {
				character.changeState(new Idle(), forceChange: true);
			}
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		rideArmor.changeState(new RACalldown(character.pos, isNew), forceChange: true);
		rideArmor.xDir = character.xDir;
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
	}
}
