namespace MMXOnline;

public class RocketPunchAttack : CharState
{
	private bool shot;

	private RocketPunchProj proj;

	private float specialPressTime;
	
	public float pushBackSpeed;

	public RocketPunch weapon;

	public RocketPunchAttack(RocketPunch weapon, string transitionSprite = "")
		: base("rocket_punch", "", "", transitionSprite)
	{
		this.weapon = weapon;
		isVileAttack = true;
	}

	public override void update()
	{
		airChecks();
		//airMove();
		sndOnLanding();

		if (!character.grounded && pushBackSpeed > 0) {
			character.useGravity = false;
			character.move(new Point(-60 * character.xDir, -pushBackSpeed * 2f));
			pushBackSpeed -= 7.5f;
		} else {
			if (!character.grounded) {
				character.move(new Point(-30 * character.xDir, 0));
			}
			character.useGravity = true;
		}

		base.update();
		Helpers.decrementTime(ref specialPressTime);
		if (proj != null && !base.player.input.isHeld("special1", base.player) && proj.time >= proj.minTime)
		{
			proj.reversed = true;
		}
		if (!shot && character.sprite.frameIndex == 1)
		{
			shoot();
		}
		if (stateTime > VileWeaponData.maxPunchTime) {
			character.changeToIdleOrFall();
		}
		if (proj == null) {
			return;
		}
		if (proj.returned) {
			character.sprite.frameIndex = 0;
			character.sprite.frameTime = 0;
		}
		if (stateTime <= VileWeaponData.minPunchTime) {
			return;
		}
		if (proj.returned || proj.destroyed || weapon.type == (int)RocketPunchType.SpoiledBrat && proj.reversed) {
			character.changeToIdleOrFall();
		}
	}

	public void shoot()
	{
		shot = true;
		character.playSound("rocketPunch", forcePlay: false, sendRpc: true);
		character.frameIndex = 1;
		character.frameTime = 0f;
		Point poi = character.sprite.getCurrentFrame().POIs[0];
		poi.x *= character.xDir;
		proj = new RocketPunchProj(weapon, character.pos.add(poi), character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
	}

	public void reset()
	{
		character.frameIndex = 0;
		stateTime = 0f;
		shot = false;
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (!character.grounded) {
			character.stopMovingWeak();
			pushBackSpeed = 100;
		}
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		character.useGravity = true;
	}
}
