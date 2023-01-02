namespace MMXOnline;

public class SigmaThrowShieldState : CharState
{
	private SigmaShieldProj proj;

	public SigmaThrowShieldState()
		: base("throw", "", "", "")
	{
	}

	public override void update()
	{
		base.update();
		SigmaShieldProj sigmaShieldProj = proj;
		if (sigmaShieldProj != null && sigmaShieldProj.destroyed)
		{
			character.changeToIdleOrFall();
			return;
		}
		if (proj == null && character.frameIndex >= 1)
		{
			proj = new SigmaShieldProj(base.player.sigmaShieldWeapon, character.getFirstPOIOrDefault(), character.xDir, base.player, base.player.getNextActorNetId(), sendRpc: true);
		}
		if (proj != null && !once)
		{
			proj.changePos(character.getFirstPOIOrDefault());
		}
		if (character.frameIndex >= 2 && !once)
		{
			once = true;
			proj.launch(base.player);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		proj?.destroySelf();
	}
}
