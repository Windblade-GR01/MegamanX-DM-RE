namespace MMXOnline;

public class StingCHangState : MaverickState
{
	private int state;

	private float spikeTime;

	private float endTime;

	private float ceilingY;

	public StingCHangState(float ceilingY)
		: base("hang", "")
	{
		this.ceilingY = ceilingY;
	}

	public override bool canEnter(Maverick maverick)
	{
		Point incPos = getTargetPos(maverick).subtract(maverick.pos);
		if (Global.level.checkCollisionActor(maverick, incPos.x, incPos.y) != null)
		{
			return false;
		}
		return base.canEnter(maverick);
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		maverick.stopMoving();
		maverick.useGravity = false;
		maverick.changePos(getTargetPos(maverick));
		maverick.frameSpeed = 0f;
	}

	private Point getTargetPos(Maverick maverick)
	{
		return new Point(maverick.pos.x, ceilingY + 97f);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		maverick.useGravity = true;
	}

	public override void update()
	{
		base.update();
		if (base.player == null)
		{
			return;
		}
		if (state == 0)
		{
			if (stateTime > 0.25f)
			{
				maverick.frameSpeed = 1f;
				state = 1;
			}
		}
		else if (state == 1)
		{
			spikeTime += Global.spf;
			if (spikeTime > 0.075f)
			{
				spikeTime = 0f;
				float randX = Helpers.randomRange(-150, 150);
				new StingCSpikeProj(pos: new Point(maverick.pos.x + randX, ceilingY), weapon: new StingCSpikeWeapon(), xDir: 1, player: base.player, netProjId: base.player.getNextActorNetId(), rpc: true);
				maverick.playSound("stingcSpikeDrop", forcePlay: false, sendRpc: true);
			}
			if (maverick.loopCount > 4)
			{
				maverick.frameSpeed = 0f;
				maverick.frameIndex = 1;
				state = 2;
			}
		}
		else if (state == 2)
		{
			endTime += Global.spf;
			if (endTime > 0.25f)
			{
				maverick.changeState(new MFall());
			}
		}
	}
}
