namespace MMXOnline;

public class ViralSigmaBeamState : CharState
{
	private ViralSigmaBeamProj proj;

	public ViralSigmaBeamState()
		: base("viral_shoot")
	{
		immuneToWind = true;
	}

	public override void update()
	{
		base.update();
		Point inputDir = base.player.input.getInputDir(base.player);
		character.move(inputDir.times(125f));
		clampViralSigmaPos();
		character.viralSigmaBeamLength -= Global.spf * 0.1f;
		if (character.viralSigmaBeamLength <= 0f)
		{
			character.viralSigmaBeamLength = 0f;
			character.changeState(new ViralSigmaIdle(), forceChange: true);
			return;
		}
		if (stateTime > 0.2f && !base.player.input.isHeld("special1", base.player))
		{
			character.changeState(new ViralSigmaIdle(), forceChange: true);
		}
		proj?.changePos(character.getFirstPOIOrDefault());
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.frameSpeed = 2f;
		proj = new ViralSigmaBeamProj(new ViralSigmaBeamWeapon(), character.getFirstPOIOrDefault(), base.player, base.player.getNextActorNetId(), rpc: true);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.angle = 0f;
		character.frameSpeed = 1f;
		proj.destroySelf();
	}
}
