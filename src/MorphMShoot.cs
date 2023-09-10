namespace MMXOnline;

public class MorphMShoot : MaverickState {
	private bool shotOnce;

	public MorphMShoot() : base("shoot_ground", "shoot_ground_start") {

	}

	public override void update() {
		base.update();
		airMove();
		attackJump();

		if (base.player != null) {
			if (!shotOnce) {
				maverick.turnToInput(base.input, base.player);
			}
			Point? shootPos = maverick.getFirstPOI();
			if (!shotOnce && shootPos.HasValue) {
				shotOnce = true;
				morphMothBeam(shootPos.Value, isGround: true);
			}
			if (maverick.isAnimOver()) {
				maverick.changeToIdleFallOrFly();
			}
		}
	}
}
