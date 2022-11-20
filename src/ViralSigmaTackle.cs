namespace MMXOnline;

public class ViralSigmaTackle : CharState
{
	private Point tackleDir;

	public ViralSigmaTackle(Point tackleDir)
		: base("viral_tackle")
	{
		immuneToWind = true;
		this.tackleDir = tackleDir;
	}

	public override void update()
	{
		base.update();
		if (tackleDir.x > 0f)
		{
			character.viralSigmaAngle = Helpers.to360(tackleDir.angle + 90f);
		}
		else
		{
			character.viralSigmaAngle = Helpers.to360(tackleDir.angle + 90f);
		}
		if (!character.tryMove(tackleDir.times(225f), out var _) || stateTime > 0.6f)
		{
			character.changeState(new ViralSigmaIdle(), forceChange: true);
		}
		else
		{
			clampViralSigmaPos();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.frameSpeed = 2f;
		character.xDir = ((tackleDir.x != 0f) ? MathF.Sign(tackleDir.x) : character.lastViralSigmaXDir);
		if (tackleDir.isZero())
		{
			tackleDir = new Point(character.lastViralSigmaXDir, 0f);
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.viralSigmaAngle = 0f;
		character.frameSpeed = 1f;
	}
}
