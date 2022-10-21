namespace MMXOnline;

public class RADropIn : RideArmorState
{
	public bool warpSoundPlayed;

	public Point spawnPos;

	public float basepos;

	public float yVel;

	public RADropIn()
		: base("ridearmor_idle")
	{
	}

	public override void update()
	{
		if (!Global.level.mainPlayer.readyTextOver)
		{
			base.character.visible = false;
			rideArmor.visible = false;
			rideArmor.frameSpeed = 0f;
			return;
		}
		base.character.visible = true;
		rideArmor.visible = true;
		rideArmor.frameSpeed = 1f;
		yVel += Global.level.gravity * Global.spf;
		float yInc = Global.spf * yVel;
		basepos += yInc;
		rideArmor.pos.y = basepos;
		rideArmor.pos.x = spawnPos.x;
		if (basepos >= spawnPos.y)
		{
			rideArmor.shakeCamera(sendRpc: true);
			rideArmor.playCrashSound();
			rideArmor.changePos(new Point(rideArmor.pos.x, spawnPos.y));
			rideArmor.changeState(new RAIdle("ridearmor_land"), forceChange: true);
		}
	}

	public override void onEnter(RideArmorState oldState)
	{
		base.onEnter(oldState);
		rideArmor.useGravity = false;
		spawnPos = rideArmor.pos;
		yVel = 0f;
		rideArmor.incPos(new Point(0f, -150f));
		basepos = rideArmor.pos.y;
	}

	public override void onExit(RideArmorState newState)
	{
		base.onExit(newState);
		if (base.character != null)
		{
			base.character.invulnTime = (base.player.warpedInOnce ? 2 : 0);
			base.player.warpedInOnce = true;
		}
		rideArmor.useGravity = true;
		rideArmor.visible = true;
	}
}
