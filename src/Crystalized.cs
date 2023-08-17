namespace MMXOnline;

public class Crystalized : CharState
{
	public float crystalizedTime;

	public float maxTime;

	public Crystalized(int crystalizedTime)
		: base("idle")
	{
		this.crystalizedTime = crystalizedTime;
		maxTime = crystalizedTime;
	}

	public override bool canEnter(Character character)
	{
		if (!base.canEnter(character))
		{
			return false;
		}
		if (character.crystalizeInvulnTime > 0f)
		{
			return false;
		}
		if (!character.ownedByLocalPlayer)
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
		if (!character.isCCImmune())
		{
			return !character.charState.invincible;
		}
		return false;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.crystalizeStart();
		character.frameSpeed = 0f;
		Global.serverClient?.rpc(RPC.playerToggle, (byte)character.player.id, 2);
		if (character.player.isAxl)
		{
			character.changeSprite("axl_crystalized", resetFrame: true);
		}
	}

	public override void onExit(CharState newState)
	{
		character.crystalizeInvulnTime = 3f;
		character.crystalizeEnd();
		character.frameSpeed = 1f;
		Global.serverClient?.rpc(RPC.playerToggle, (byte)character.player.id, 3);
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		crystalizedTime -= base.player.mashValue();
		if (crystalizedTime <= 0f)
		{
			crystalizedTime = 0f;
			character.changeState(new Idle(), forceChange: true);
		}
	}
}
