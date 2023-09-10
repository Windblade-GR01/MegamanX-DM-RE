namespace MMXOnline;

public class VoltCSuckState : MaverickState
{
	private float partTime;

	private VoltCSuckProj suckProj;

	public VoltCSuckState()
		: base("suck", "")
	{
	}

	public override void update()
	{
		base.update();
		airMove();
		attackJump();
		partTime += Global.spf;
		if (partTime > 0.1f)
		{
			partTime = 0f;
			float randX = Helpers.randomRange(25, 50);
			float randY = Helpers.randomRange(-25, 25);
			Point spawnPos = maverick.pos.addxy(randX * (float)maverick.xDir, -14f + randY);
			Point spawnVel = spawnPos.directionToNorm(maverick.getFirstPOIOrDefault()).times(150f);
			new Anim(spawnPos, "voltc_particle_suck", 1, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
			{
				vel = spawnVel,
				ttl = 0.15f
			};
		}
		if (maverick.commandMode == (int)MaverickModeId.Summoner && (
			stateTime >= 1 ||
			(maverick as VoltCatfish)?.mines.Count == 0 && (	
				maverick.target == null ||
				MathF.Abs(maverick.target.pos.x - maverick.pos.x) < 30
			)
		)) {
			maverick.changeToIdleOrFall();
		}
		if (isHoldStateOver(0.5f, 4f, 2f, "special1"))
		{
			maverick.changeToIdleOrFall();
		}
	}

	public override void onEnter(MaverickState oldState)
	{
		base.onEnter(oldState);
		suckProj = new VoltCSuckProj(maverick.weapon, maverick.pos.addxy(maverick.xDir * 75, 0f), maverick.xDir, maverick as VoltCatfish, base.player, base.player.getNextActorNetId(), sendRpc: true);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		suckProj?.destroySelf();
	}
}
