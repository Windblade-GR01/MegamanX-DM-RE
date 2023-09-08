namespace MMXOnline;

public class VoltCUpBeamState : MaverickState
{
	public VoltCUpBeamState()
		: base("thunder_vertical", "")
	{
		exitOnAnimEnd = true;
	}

	public override void update()
	{
		base.update();
		airMove();
		attackJump();

		Point? shootPos = maverick.getFirstPOI();
		Point? shootPos2 = maverick.getFirstPOI(1);
		if (once || !shootPos.HasValue)
		{
			return;
		}
		once = true;
		maverick.playSound("voltcWeakBolt", forcePlay: false, sendRpc: true);
		if (base.isAI || maverick.ammo >= 8f)
		{
			if (!base.isAI)
			{
				maverick.deductAmmo(8);
			}
			new VoltCUpBeamProj(maverick.weapon, shootPos.Value, maverick.xDir, 0, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (base.isAI || maverick.ammo >= 8f)
		{
			if (!base.isAI)
			{
				maverick.deductAmmo(8);
			}
			new VoltCUpBeamProj(maverick.weapon, shootPos2.Value, maverick.xDir, 0, base.player, base.player.getNextActorNetId(), rpc: true);
		}
	}
}
