namespace MMXOnline;

public class Fall : CharState
{
	public float limboRACheckTime;

	public RideArmor limboRA;

	public Fall()
		: base("fall", "fall_shoot", Options.main.getAirAttack(), "fall_start")
	{
		accuracy = 5;
	}

	public override void update()
	{
		base.update();
		if (limboRACheckTime > 0f)
		{
			limboRACheckTime -= Global.spf;
			if (limboRA.destroyed || limboRACheckTime <= 0f)
			{
				limboRACheckTime = 0f;
				character.useGravity = true;
				character.limboRACheckCooldown = 1f;
			}
		}
		else
		{
			airCode();
		}
	}

	public void setLimboRACheck(RideArmor limboRA)
	{
		if (limboRACheckTime == 0f && character.limboRACheckCooldown == 0f)
		{
			this.limboRA = limboRA;
			limboRACheckTime = 1f;
			character.stopMoving();
			character.useGravity = false;
			RPC.checkRAEnter.sendRpc(base.player.id, limboRA.netId, limboRA.neutralId, limboRA.raNum);
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
	}
}
