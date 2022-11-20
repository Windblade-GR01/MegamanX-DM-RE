namespace MMXOnline;

public class ViralSigmaPossessStart : CharState
{
	private Character target;

	public ViralSigmaPossessStart(Character target)
		: base("viral_possess")
	{
		immuneToWind = true;
		this.target = target;
	}

	public override void update()
	{
		base.update();
		base.player.input.getInputDir(base.player);
		character.changePos(target.pos.addxy(0f, -20f));
		character.possessEnemyTime += Global.spf;
		if (character.possessEnemyTime > character.maxPossessEnemyTime)
		{
			character.possessEnemyTime = 0f;
			character.numPossesses++;
			float ammoToRefill = 32f;
			base.player.sigmaAmmo += ammoToRefill;
			if (base.player.sigmaAmmo > base.player.sigmaMaxAmmo)
			{
				base.player.sigmaAmmo = base.player.sigmaMaxAmmo;
			}
			target.player.startPossess(base.player, sendRpc: true);
			character.changeState(new ViralSigmaPossess(target), forceChange: true);
		}
		else if ((stateTime > 0.2f && !base.player.input.isHeld("jump", base.player)) || !character.canPossess(target))
		{
			character.changeState(new ViralSigmaIdle(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.possessEnemyTime = 0f;
	}
}
