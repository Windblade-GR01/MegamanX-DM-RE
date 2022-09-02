namespace MMXOnline;

public class StrikeChainPullToWall : CharState
{
	private StrikeChainProj scp;

	public bool isUp;

	public StrikeChainPullToWall(StrikeChainProj scp, string lastSprite, bool isUp)
		: base(string.IsNullOrEmpty(lastSprite) ? "shoot" : lastSprite, "", "", "")
	{
		this.scp = scp;
		this.isUp = isUp;
	}

	public override void update()
	{
		base.update();
		if (scp == null || scp.destroyed)
		{
			if (Global.level.checkCollisionActor(base.player.character, 0f, 1f)?.gameObject is Wall)
			{
				base.player.character.vel.y = 0f;
				base.player.character.changeState(new Idle(), forceChange: true);
			}
			else
			{
				base.player.character.changeState(new Fall(), forceChange: true);
			}
		}
	}

	public override bool canEnter(Character character)
	{
		if (character.isCCImmuneHyperMode())
		{
			return false;
		}
		return base.canEnter(character);
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		base.player.character.useGravity = false;
		base.player.character.vel.y = 0f;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		base.player.character.useGravity = true;
		if (scp != null && !scp.destroyed)
		{
			scp.destroySelf();
		}
	}
}
