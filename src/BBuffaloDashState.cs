namespace MMXOnline;

public class BBuffaloDashState : MaverickState
{
	private float dustTime;

	private Actor victim;

	public BBuffaloDashState()
		: base("dash", "dash_start")
	{
		superArmor = true;
	}

	public override void update() {
		base.update();
		if (!player.ownedByLocalPlayer) {
			return;
		}
		airControl();

		Helpers.decrementTime(ref dustTime);
		if (dustTime == 0f && maverick.grounded) {
			new Anim(maverick.pos.addxy(-maverick.xDir * 30, 0f), "dust", maverick.xDir, null, destroyOnEnd: true).vel = new Point(0f, -25f);
			dustTime = 0.1f;
		}
		Point move = new Point(200 * maverick.xDir, 0f);
		if (inTransition()) {
			move.x = (48 * maverick.xDir);
		}
		if (maverick.grounded && Global.level.checkCollisionActor(maverick, move.x * Global.spf * 5f, 20f) == null) {
			maverick.changeToIdleOrFall();
			return;
		}
		CollideData collideData = Global.level.checkCollisionActor(maverick, maverick.xDir * 20, -5f);
		if (collideData != null && collideData.isSideWallHit()) {
			crashAndDamage();
			maverick.playSound("crash", forcePlay: false, sendRpc: true);
			maverick.shakeCamera(sendRpc: true);
			maverick.changeState(new MIdle());
		} else {
			maverick.move(move);
			if (!inTransition() && isHoldStateOver(1f, 4f, 2f, "dash")) {
				maverick.changeToIdleOrFall();
			}
		}
	}

	/*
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
	*/

	public void crashAndDamage()
	{
		new BBuffaloCrashProj(maverick.weapon, maverick.pos, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		maverick.playSound("crash", forcePlay: false, sendRpc: true);
		maverick.shakeCamera(sendRpc: true);
	}

	public override bool trySetGrabVictim(Actor grabbed)
	{
		if (victim == null)
		{
			victim = grabbed;
			maverick.changeSpriteFromName("dash_grab", resetFrame: false);
		}
		return true;
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		victim?.releaseGrab(maverick);
	}
}
