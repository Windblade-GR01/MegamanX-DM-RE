namespace MMXOnline;

public class FakeZeroShoot2State : MaverickState
{
	private int shootNum;

	private int lastShootFrame;

	private bool frames;
	
	private bool shootPressed;

	private FakeZero fakeZero;

	public FakeZeroShoot2State() : base("shoot2", "") {

	}

	public override void update() {
		base.update();
		maverick.stopOnCeilingHit();

		Point? shootPos = maverick.getFirstPOI();
		if (maverick.frameIndex == 0 || maverick.frameIndex == 4 || maverick.frameIndex == 10) {
			maverick.turnToInput(base.input, base.player);
		} else {
			if (input.isPressed("special1", player) &&
				maverick.aiBehavior == MaverickAIBehavior.Control
			) {
				shootPressed = true;
			}
		}
		if (maverick.frameIndex == 4 && shootNum == 0) {
			if (maverick.ammo < FakeZero.shoot2Ammo || !shootPressed) {
				maverick.changeToIdleOrFall();
				return;
			}
			shootPressed = false;
			shootNum = 1;
		}
		if (maverick.frameIndex == 10 && shootNum == 1) {
			if (maverick.ammo < FakeZero.shoot2Ammo || !shootPressed) {
				maverick.changeToIdleOrFall();
				return;
			}
			shootPressed = false;
			shootNum = 2;
		}
		if (maverick.frameIndex == 16 && shootNum == 2 && maverick.grounded) {
			if (maverick.ammo < FakeZero.shoot2Ammo || !shootPressed) {
				maverick.changeToIdleOrFall();
			}
			shootPressed = false;
			shootNum = 0;
			maverick.sprite.frameIndex = 0;
			maverick.sprite.frameTime = 0;
		}
		if (shootPos.HasValue && maverick.frameIndex != lastShootFrame)
		{
			if (shootNum == 0)
			{
				maverick.deductAmmo(FakeZero.shoot2Ammo);
				maverick.playSound("buster3X2", forcePlay: false, sendRpc: true);
				new FakeZeroBuster2Proj(maverick.weapon, shootPos.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			else if (shootNum == 1)
			{
				maverick.deductAmmo(FakeZero.shoot2Ammo);
				maverick.playSound("buster3X2", forcePlay: false, sendRpc: true);
				new FakeZeroBuster2Proj(maverick.weapon, shootPos.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			else if (shootNum == 2)
			{
				maverick.deductAmmo(FakeZero.shoot2Ammo);
				maverick.playSound("buster4X2", forcePlay: false, sendRpc: true);
				new FakeZeroSwordBeamProj(maverick.weapon, shootPos.Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			lastShootFrame = maverick.frameIndex;
			fakeZero.shootNum++;
			if (fakeZero.shootNum > 2) {
				fakeZero.shootNum = 0;
			}
		}
		if (maverick.isAnimOver()) {
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);

		fakeZero = maverick as FakeZero;
		shootNum = fakeZero.shootNum;

		if (shootNum == 1) {
			maverick.sprite.frameIndex = 4;
			maverick.sprite.frameTime = 0;
		}
		else if (shootNum == 2) {
			maverick.sprite.frameIndex = 10;
			maverick.sprite.frameTime = 0;
		}
	}
}


public class FakeZeroShoot1State : MaverickState {
	private bool shotOnce;

	public int shootFramesHeld;

	private bool shootReleased;
	
	private bool shootPressedAgain;

	public int busterType = 1;

	public int shootCount = 0;

	private int aiAttack;

	public FakeZeroShoot1State(int aiAttack = 0) : base("shoot", "") {
		this.aiAttack = aiAttack;
	}

	public override void update() {
		base.update();
		if (!maverick.ownedByLocalPlayer) {
			return;
		}
		if (base.player == null) {
			return;
		}
		if (!maverick.grounded && !maverick.isFlying) {
			airMove();
			maverick.stopOnCeilingHit();
		}
		if (base.input.isHeld("shoot", base.player)) {
			if (!shootReleased) {
				shootFramesHeld++;
			}
		} else {
			shootReleased = true;
			maverick.sprite.frameSpeed = 1;
		}
		Point? shootPos = maverick.getFirstPOI();
		if (!shotOnce && shootPos.HasValue) {
			shotOnce = true;
			if (busterType == 1 && maverick.ammo >= 4
				&& (
					aiAttack == 2 ||
					!isAI && !shootReleased && input.isHeld("shoot", player) ||
					isAI && maverick.commandMode != (int)MaverickModeId.Summoner ||
					isAI && maverick.commandMode == (int)MaverickModeId.Summoner && Helpers.randomRange(0, 2) == 0
				)
			) {
				maverick.playSound("buster2X2", forcePlay: false, sendRpc: true);
				maverick.deductAmmo(FakeZero.shoot1Ammo);
				new FakeZeroBusterProj(
					maverick.weapon, shootPos.Value, maverick.xDir,
					player, player.getNextActorNetId(), rpc: true
				);
				busterType = 2;
			} else {
				maverick.playSound("buster", forcePlay: false, sendRpc: true);
				new BusterProj(
					maverick.weapon, shootPos.Value.addxy(maverick.xDir * -4, 0), maverick.xDir, 1,
					player, player.getNextActorNetId(), rpc: true
				);
				busterType = 0;
				shootCount++;
			}
			maverick.sprite.frameSpeed = 1;
		}
		if (shootReleased && input.isPressed("shoot", player)) {
			shootPressedAgain = true;
		}
		if (busterType == 0 && shootCount < 2 && maverick.frameIndex >= 2 &&
			(shootPressedAgain || isAI && maverick.commandMode == (int)MaverickModeId.Summoner)
		) {
			maverick.sprite.frameIndex = 0;
			maverick.sprite.frameTime = 0;
			shotOnce = false;
		}
		if (maverick.isAnimOver()) {
			if (maverick.grounded) {
				maverick.changeState(new MIdle());
			} else {
				if (maverick.vel.y < 0) {
					maverick.changeState(new MJump());
				} else {
					maverick.changeState(new MFall());
				}
			}
		}
	}

	public override void onEnter(MaverickState oldState) {
		base.onEnter(oldState);
		maverick.sprite.frameSpeed = 0.6f;
	}

	public override void onExit(MaverickState newState) {
		base.onExit(newState);
		if (busterType == 0) {
			maverick.stateCooldowns[typeof(FakeZeroShoot1State)].cooldown = 0;
		}
	}
}
