namespace MMXOnline;

public class VoltCSpecialState : MaverickState
{
	private int state;

	private VoltCUpBeamProj upBeamProj;

	private VoltCChargeProj chargeProj1;

	private VoltCChargeProj chargeProj2;

	private VoltCBarrierProj barrierProj1;

	private VoltCBarrierProj barrierProj2;

	private const float drainAmmoRate = 6f;

	private float partTime;

	private float partSoundTime;

	public VoltCSpecialState()
		: base("charge_start", "")
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		airControl();
		if (state == 0)
		{
			maverick.ammo -= 8f;
			Point beamPos = maverick.pos.addxy(0f, -150f);
			upBeamProj = new VoltCUpBeamProj(maverick.weapon, beamPos, maverick.xDir, 1, base.player, base.player.getNextActorNetId(), rpc: true);
			maverick.playSound("voltcStrongBolt", forcePlay: false, sendRpc: true);
			state = 1;
		}
		else if (state == 1)
		{
			maverick.drainAmmo(6f);
			if (upBeamProj.destroyed)
			{
				upBeamProj = null;
				chargeProj2 = new VoltCChargeProj(maverick.weapon, maverick.getFirstPOI(1).Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
				chargeProj1 = new VoltCChargeProj(maverick.weapon, maverick.getFirstPOI().Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
				stateTime = 0f;
				maverick.playSound("voltcStatic", forcePlay: false, sendRpc: true);
				maverick.changeSpriteFromName("charge", resetFrame: true);
				state = 2;
			}
		}
		else if (state == 2)
		{
			maverick.drainAmmo(6f);
			updateChargeProjs();
			if (stateTime > 0.5f)
			{
				stateTime = 0f;
				state = 3;
				barrierProj1 = new VoltCBarrierProj(maverick.weapon, maverick.getFirstPOI(2).Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
				barrierProj2 = new VoltCBarrierProj(maverick.weapon, maverick.getFirstPOI(3).Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
			}
		}
		else if (state == 3)
		{
			maverick.drainAmmo(6f);
			updateChargeProjs();
			updateBarrierProjs();
			spawnParticles();
			if (maverick.ammo <= 0f || isHoldStateOver(1f, float.MaxValue, 2f, "dash"))
			{
				maverick.changeToIdleOrFall();
			}
		}
	}

	public void spawnParticles()
	{
		partTime += Global.spf;
		if (partTime > 0.25f)
		{
			partTime = 0f;
			new VoltCSparkleProj(maverick.weapon, maverick.getFirstPOI().Value, maverick.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		Helpers.decrementTime(ref partSoundTime);
		if (partSoundTime <= 0f)
		{
			partSoundTime = 0.5f;
			maverick.playSound("voltcCrash", forcePlay: false, sendRpc: true);
		}
	}

	public void updateChargeProjs()
	{
		chargeProj1.changePos(maverick.getFirstPOI().Value);
		chargeProj2.changePos(maverick.getFirstPOI(1).Value);
	}

	public void updateBarrierProjs()
	{
		barrierProj1.changePos(maverick.getFirstPOI(2).Value);
		barrierProj2.changePos(maverick.getFirstPOI(3).Value);
	}

	public override void onExit(MaverickState newState)
	{
		base.onExit(newState);
		chargeProj1?.destroySelf();
		chargeProj2?.destroySelf();
		barrierProj1?.destroySelf();
		barrierProj2?.destroySelf();
	}
}
