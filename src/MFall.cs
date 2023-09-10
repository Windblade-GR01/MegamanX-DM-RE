namespace MMXOnline;

public class MFall : MaverickState
{
	public MFall(string transitionSprite = "") : base("fall", transitionSprite) {
		canActAir = true;
		usesDefaultLand = true;
	}

	public override void update()
	{
		base.update();
		if (base.player != null) {
			airCode();
		}
		if (maverick.canDoubleJump && maverick.airJumpNum == 0 && maverick.input.isPressed("jump", player)) {
			maverick.airJumpNum++;
			maverick.vel.y = -maverick.getJumpPower() * maverick.getYMod();
			maverick.changeState(new MJump());
			maverick.playSound("jump", sendRpc: true);
		}
	}
}
