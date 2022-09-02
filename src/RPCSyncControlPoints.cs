using Lidgren.Network;

namespace MMXOnline;

public class RPCSyncControlPoints : RPC
{
	public RPCSyncControlPoints()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int cpIndex = arguments[0];
		int alliance = arguments[1];
		int captureProgress = arguments[2];
		int attackerCount = arguments[3];
		int defenderCount = arguments[4];
		bool locked = ((arguments[5] != 0) ? true : false);
		bool captured = ((arguments[6] != 0) ? true : false);
		int redCaptureProgress = arguments[7];
		int blueCaptureProgress = arguments[8];
		int redRemainingTime = arguments[9];
		int blueRemainingTime = arguments[10];
		byte hillAttackerCountSync = arguments[11];
		ControlPoint cp;
		if (Global.level?.gameMode is ControlPoints)
		{
			if (cpIndex >= Global.level.controlPoints.Count)
			{
				return;
			}
			cp = Global.level.controlPoints[cpIndex];
		}
		else
		{
			cp = Global.level.hill;
		}
		cp.alliance = alliance;
		cp.captureTime = captureProgress;
		cp.attackerCount = attackerCount;
		cp.defenderCount = defenderCount;
		cp.locked = locked;
		cp.captured = captured;
		cp.redCaptureTime = redCaptureProgress;
		cp.blueCaptureTime = blueCaptureProgress;
		cp.redRemainingTime = redRemainingTime;
		cp.blueRemainingTime = blueRemainingTime;
		cp.hillAttackerCountSync = hillAttackerCountSync;
	}
}
