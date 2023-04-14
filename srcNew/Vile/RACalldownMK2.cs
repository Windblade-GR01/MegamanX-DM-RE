namespace MMXOnline;

public class RACalldownMK2 : RideArmorState {
	private const float warpHeight = 150f;

	private int phase;

	private Point originalPos;

	private Point summonPos;

	public RACalldownMK2(Point summonPos) : base("vile_warp_beam") {
		this.summonPos = summonPos;
	}

	public override void update() {
		base.update();
		if (phase == 0) {
			rideArmor.pos = summonPos;
			rideArmor.playSound("warpIn");
			phase = 1;
		}
		else if (phase == 1) {
			summonPos.y += Global.spf * 450f;
			rideArmor.pos = summonPos;
			if (summonPos.y >= originalPos.y) {
				phase = 2;
			}
		}
		else if (phase == 2) {
			rideArmor.pos = originalPos;
			rideArmor.changeSprite("ridearmor_fall", true);
			phase = 3;
		}
		else if (phase == 3) {
			if (rideArmor.character == null || rideArmor.character.charState is not ResistDeathVile) {
				rideArmor.changeState(new RAFall(), true);
			}
		}
	}

	public override void onEnter(RideArmorState oldState) {
		base.onEnter(oldState);
		rideArmor.playSound("warpIn");
		rideArmor.vel = Point.zero;
		rideArmor.xIceVel = 0f;
		rideArmor.xPushVel = 0f;
		rideArmor.xFlinchPushVel = 0f;
		rideArmor.useGravity = false;
		originalPos = rideArmor.pos;
		summonPos = rideArmor.pos;
		summonPos.y -= warpHeight;
	}

	public override void onExit(RideArmorState newState) {
		base.onExit(newState);
		rideArmor.useGravity = true;
	}
}