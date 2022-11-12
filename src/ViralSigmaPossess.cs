namespace MMXOnline;

public class ViralSigmaPossess : CharState
{
	public Character target;

	private int state;

	public ViralSigmaPossess(Character target)
		: base("viral_exit")
	{
		immuneToWind = true;
		this.target = target;
	}

	public override void update()
	{
		base.update();
		RPC.syncScale.sendRpc(character.netId, character.xScale, character.yScale);
		if (state == 0)
		{
			character.xScale -= Global.spf;
			if (character.xScale < 0f)
			{
				character.xScale = 0f;
			}
			character.yScale = character.xScale;
			character.changePos(target.pos.addxy(0f, -20f));
			bool unpossessButtonPressed = base.player.input.isPressed("shoot", base.player) || base.player.input.isPressed("special1", base.player);
			if (target.player.possessedTime == 0f || target.destroyed || unpossessButtonPressed)
			{
				unpossess();
			}
			else
			{
				target.player.possesserUpdate();
			}
		}
		else if (state == 1)
		{
			character.xScale += Global.spf;
			if (character.xScale > 1f)
			{
				character.xScale = 1f;
			}
			character.yScale = character.xScale;
			if (character.xScale >= 1f)
			{
				character.changeState(new ViralSigmaIdle(), forceChange: true);
			}
		}
	}

	public void unpossess()
	{
		target.player.unpossess(sendRpc: true);
		character.possessTarget = null;
		target = null;
		state = 1;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		target?.player?.unpossess(sendRpc: true);
		character.possessTarget = null;
	}
}
