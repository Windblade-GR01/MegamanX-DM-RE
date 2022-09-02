namespace MMXOnline;

public abstract class NodeTransitionPhase
{
	public float maxTimeBeforeAbort = 2f;

	public float time;

	public AI ai;

	public Player player;

	public Character character;

	public FindPlayer findPlayer;

	public NodeTransitionPhase(FindPlayer findPlayer)
	{
		ai = findPlayer.ai;
		player = findPlayer.player;
		character = player.character;
		this.findPlayer = findPlayer;
	}

	public virtual void update()
	{
		time += Global.spf;
	}

	public virtual bool exitCondition()
	{
		return true;
	}
}
