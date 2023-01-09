namespace MMXOnline;

public class KaiserSigmaBeamState : KaiserSigmaBaseState
{
	private int state;

	private float chargeTime;

	private KaiserSigmaBeamProj proj;

	private float randPartTime;

	private bool isDown;

	private SoundWrapper chargeSound;

	private SoundWrapper beamSound;

	public KaiserSigmaBeamState(bool isDown)
		: base(isDown ? "kaiser_shoot" : "kaiser_shoot2")
	{
		immuneToWind = true;
		canShootBallistics = true;
		this.isDown = isDown;
	}

	public override void update()
	{
		base.update();
		if (state == 0)
		{
			if (chargeTime == 0f)
			{
				chargeSound = character.playSound("kaiserSigmaCharge", forcePlay: false, sendRpc: true);
			}
			chargeTime += Global.spf;
			Point shootPos = character.getFirstPOIOrDefault();
			randPartTime += Global.spf;
			if (randPartTime > 0.025f)
			{
				randPartTime = 0f;
				int partSpawnAngle = Helpers.randomRange(0, 360);
				float spawnRadius = 20f;
				float spawnSpeed = 150f;
				Point partSpawnPos = shootPos.addxy(Helpers.cosd(partSpawnAngle) * spawnRadius, Helpers.sind(partSpawnAngle) * spawnRadius);
				Point partVel = partSpawnPos.directionToNorm(shootPos).times(spawnSpeed);
				new Anim(partSpawnPos, "sigma3_kaiser_charge", 1, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true)
				{
					vel = partVel,
					ttl = (spawnRadius - 2f) / spawnSpeed
				};
			}
			if (chargeTime > 1f)
			{
				state = 1;
				proj = new KaiserSigmaBeamProj(new KaiserBeamWeapon(), shootPos, character.xDir, !isDown, base.player, base.player.getNextActorNetId(), rpc: true);
				beamSound = character.playSound("kaiserSigmaBeam", forcePlay: false, sendRpc: true);
			}
		}
		else if (state == 1 && proj.destroyed)
		{
			character.changeToKaiserIdleOrFall();
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		proj?.destroySelf();
		if (chargeSound != null && !chargeSound.deleted)
		{
			chargeSound.sound.Stop();
			RPC.stopSound.sendRpc(chargeSound.soundBuffer.soundKey, character.netId);
		}
		if (beamSound != null && !beamSound.deleted)
		{
			beamSound.sound.Stop();
			RPC.stopSound.sendRpc(beamSound.soundBuffer.soundKey, character.netId);
		}
	}
}
