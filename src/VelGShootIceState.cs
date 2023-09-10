namespace MMXOnline;

public class VelGShootIceState : MaverickState
{
	private bool shot;

	private bool firstShot = false;

	private int index;

	public VelGShootIceState()
		: base("shoot", "")
	{
	}

	public override void update()
	{
		base.update();
		airControl();
		maverick.stopOnCeilingHit();

		if (base.player == null)
		{
			return;
		}
		maverick.turnToInput(base.input, base.player);
		if (maverick.frameIndex % 2 == 1)
		{
			if (!shot)
			{
				shot = true;
				index++;
				Point poi = maverick.getFirstPOIOrDefault();
				float xSpeed = ((base.input.getInputDir(base.player).x == (float)maverick.xDir) ? 200 : 150);
				new VelGIceProj(new VelGIceWeapon(), poi, maverick.xDir, new Point(xSpeed * (float)maverick.xDir, -200f), base.player, base.player.getNextActorNetId(), rpc: true);

				if (!firstShot) {
					firstShot = true;
					maverick.frameIndex += 2;
				}
			}
		}
		else
		{
			shot = false;
		}
		if (maverick.isAnimOver())
		{
			maverick.changeState(new MIdle());
		}
	}
}
