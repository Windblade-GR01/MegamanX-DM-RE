namespace MMXOnline;

public class Fall : CharState
{
	public float limboVehicleCheckTime;

	public Actor limboVehicle;

	public Fall()
		: base("fall", "fall_shoot", Options.main.getAirAttack(), "fall_start")
	{
		accuracy = 5;
	}

	public override void update()
	{
		base.update();
		if (limboVehicleCheckTime > 0f)
		{
			limboVehicleCheckTime -= Global.spf;
			if (limboVehicle.destroyed || limboVehicleCheckTime <= 0f)
			{
				limboVehicleCheckTime = 0f;
				character.useGravity = true;
				character.limboRACheckCooldown = 1f;
			}
		}
		else
		{
			airCode();
		}
	}

	public void setLimboVehicleCheck(Actor limboVehicle)
	{
		if (limboVehicleCheckTime == 0f && character.limboRACheckCooldown == 0f)
		{
			this.limboVehicle = limboVehicle;
			limboVehicleCheckTime = 1f;
			character.stopMoving();
			character.useGravity = false;
			if (limboVehicle is RideArmor ra)
			{
				RPC.checkRAEnter.sendRpc(base.player.id, ra.netId, ra.neutralId, ra.raNum);
			}
			else if (limboVehicle is RideChaser rc)
			{
				RPC.checkRCEnter.sendRpc(base.player.id, rc.netId, rc.neutralId);
			}
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
	}
}
