namespace MMXOnline;

public class Frozen : CharState
{
	public float startFreezeTime;

	public float freezeTime;

	public Frozen(float freezeTime)
		: base("frozen")
	{
		startFreezeTime = freezeTime;
		this.freezeTime = freezeTime;
	}

	public override bool canEnter(Character character)
	{
		if (!base.canEnter(character))
		{
			return false;
		}
		if (character.freezeInvulnTime > 0f)
		{
			return false;
		}
		if (character.isInvulnerable())
		{
			return false;
		}
		if (character.isVaccinated())
		{
			return false;
		}
		if (!character.isCCImmuneHyperMode())
		{
			return !character.charState.invincible;
		}
		return false;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (character.vel.y < 0f)
		{
			character.vel.y = 0f;
		}
		character.playSound("igFreeze");
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.breakFreeze(base.player, null, sendRpc: true);
		character.freezeInvulnTime = 2f;
	}

	public override void update()
	{
		base.update();
		freezeTime -= base.player.mashValue();
		if (freezeTime <= 0f)
		{
			freezeTime = 0f;
			character.changeState(new Idle(), forceChange: true);
		}
	}
}
