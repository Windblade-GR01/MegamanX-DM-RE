namespace MMXOnline;

public class RACalldown : RideArmorState
{
	private const float warpHeight = 150f;

	private float origYPos;

	private int phase;

	private Point summonPos;

	private bool isNew;

	public RACalldown(Point summonPos, bool isNew)
		: base("vile_warp_beam")
	{
		this.summonPos = summonPos;
		this.isNew = isNew;
	}

	public override void update()
	{
		base.update();
		if (phase == 0)
		{
			rideArmor.incPos(new Point(0f, (0f - Global.spf) * 450f));
			if (rideArmor.pos.y < origYPos - 150f)
			{
				rideArmor.changePos(summonPos.addxy(0f, -150f));
				rideArmor.playSound("warpIn");
				phase = 1;
			}
		}
		else
		{
			if (phase != 1)
			{
				return;
			}
			rideArmor.incPos(new Point(0f, Global.spf * 450f));
			if (rideArmor.pos.y >= summonPos.y)
			{
				if (!rideArmor.ownedByMK5)
				{
					rideArmor.changeState(new RADeactive(), forceChange: true);
				}
				else
				{
					rideArmor.changeState(new RAIdle(), forceChange: true);
				}
			}
		}
	}

	public override void onEnter(RideArmorState oldState)
	{
		base.onEnter(oldState);
		rideArmor.playSound("warpIn");
		rideArmor.vel = Point.zero;
		rideArmor.xIceVel = 0f;
		rideArmor.xPushVel = 0f;
		rideArmor.xFlinchPushVel = 0f;
		rideArmor.useGravity = false;
		origYPos = rideArmor.pos.y;
		if (rideArmor.character != null && !rideArmor.character.isVileMK5)
		{
			rideArmor.character.changeState(new Fall(), forceChange: true);
			rideArmor.character.changePos(rideArmor.pos.addxy(0f, -10f));
			rideArmor.removeCharacter();
		}
		if (isNew)
		{
			rideArmor.changePos(summonPos.addxy(0f, -150f));
			rideArmor.playSound("warpIn");
			phase = 1;
		}
	}

	public override void onExit(RideArmorState newState)
	{
		base.onExit(newState);
		rideArmor.useGravity = true;
	}
}
