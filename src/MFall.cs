namespace MMXOnline;

public class MFall : MaverickState
{
	public MFall(string transitionSprite = "")
		: base("fall", transitionSprite)
	{
	}

	public override void update()
	{
		base.update();
		if (base.player != null) {
			airCode();
		}
		if (maverick.canDoubleJump && player.input.isPressed("jump", player) && maverick.airJumpNum == 0) {
			maverick.airJumpNum++;
			maverick.vel.y = -maverick.getJumpPower() * maverick.getYMod();
			maverick.changeState(new MJump());
		}
	}
}
