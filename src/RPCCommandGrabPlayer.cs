using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCCommandGrabPlayer : RPC
{
	public RPCCommandGrabPlayer()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		ushort grabberNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[0],
			arguments[1]
		}, 0);
		ushort victimNetId = BitConverter.ToUInt16(new byte[2]
		{
			arguments[2],
			arguments[3]
		}, 0);
		CommandGrabScenario hookScenario = (CommandGrabScenario)arguments[4];
		bool isDefenderFavored = Helpers.byteToBool(arguments[5]);
		Actor grabber = Global.level.getActorByNetId(grabberNetId);
		if (grabber == null)
		{
			return;
		}
		Actor victim = Global.level.getActorByNetId(victimNetId);
		if (victim == null)
		{
			return;
		}
		Character grabberChar = grabber as Character;
		Character victimChar = victim as Character;
		switch (hookScenario)
		{
		case CommandGrabScenario.StrikeChain:
			if (victimChar == null)
			{
				break;
			}
			if (!isDefenderFavored)
			{
				Projectile scp2 = Global.level.getActorByNetId(grabberNetId) as Projectile;
				if (scp2 is StrikeChainProj || scp2 is WSpongeSideChainProj)
				{
					victimChar.hook(scp2);
				}
			}
			else if (grabber is StrikeChainProj scp)
			{
				scp.hookActor(victimChar);
			}
			break;
		case CommandGrabScenario.MK2Grab:
			if (grabberChar == null || victimChar == null || victimChar.grabInvulnTime > 0f)
			{
				break;
			}
			if (!isDefenderFavored)
			{
				if (victim.ownedByLocalPlayer && !(victimChar.charState is Grabbed))
				{
					victimChar.changeState(new Grabbed(grabberChar), forceChange: true);
				}
			}
			else if (grabberChar.ownedByLocalPlayer)
			{
				grabberChar.changeState(new VileMK2GrabState(victimChar));
			}
			break;
		case CommandGrabScenario.MK2GrabRelease:
			victimChar?.releaseMk2Grab();
			break;
		case CommandGrabScenario.UPGrab:
			if (grabberChar == null || victimChar == null || victimChar.grabInvulnTime > 0f)
			{
				break;
			}
			if (!isDefenderFavored)
			{
				if (victimChar.ownedByLocalPlayer && !(victimChar.charState is UPGrabbed))
				{
					victimChar.changeState(new UPGrabbed(grabberChar), forceChange: true);
				}
			}
			else if (grabberChar.ownedByLocalPlayer)
			{
				grabberChar.changeState(new XUPGrabState(victimChar));
			}
			break;
		case CommandGrabScenario.UPGrabRelease:
			victimChar?.releaseUPGrab();
			break;
		case CommandGrabScenario.WhirlpoolGrab:
			if (!(grabber is LaunchOctopus launcho) || victimChar == null || victimChar.grabInvulnTime > 0f)
			{
				break;
			}
			if (!isDefenderFavored)
			{
				if (victimChar.ownedByLocalPlayer && !(victimChar.charState is WhirlpoolGrabbed))
				{
					victimChar.changeState(new WhirlpoolGrabbed(launcho), forceChange: true);
				}
			}
			else if (launcho.ownedByLocalPlayer)
			{
				launcho.changeState(new LaunchODrainState(victimChar));
			}
			break;
		case CommandGrabScenario.WhirlpoolGrabRelease:
			victimChar?.releaseWhirlpoolGrab();
			break;
		case CommandGrabScenario.DeadLiftGrab:
			if (!(grabber is BoomerKuwanger boomerk) || victimChar == null || victimChar.grabInvulnTime > 0f)
			{
				break;
			}
			if (!isDefenderFavored)
			{
				if (victimChar.ownedByLocalPlayer && !(victimChar.charState is DeadLiftGrabbed))
				{
					victimChar.changeState(new DeadLiftGrabbed(boomerk), forceChange: true);
				}
			}
			else if (boomerk.ownedByLocalPlayer)
			{
				boomerk.changeState(new BoomerKDeadLiftState());
			}
			break;
		case CommandGrabScenario.DeadLiftGrabRelease:
			victimChar?.releaseDeadLiftGrab();
			break;
		case CommandGrabScenario.WheelGGrab:
			if (!(grabber is WheelGator wheelg) || victimChar == null || victimChar.grabInvulnTime > 0f)
			{
				break;
			}
			if (!isDefenderFavored)
			{
				if (victimChar.ownedByLocalPlayer && !(victimChar.charState is WheelGGrabbed))
				{
					victimChar.changeState(new WheelGGrabbed(wheelg), forceChange: true);
				}
			}
			else if (wheelg.ownedByLocalPlayer && wheelg.state is WheelGUpBiteState upBiteState)
			{
				upBiteState.victim = victimChar;
			}
			break;
		case CommandGrabScenario.WheelGGrabRelease:
			victimChar?.releaseWheelGGrab();
			break;
		case CommandGrabScenario.FStagGrab:
			if (!(grabber is FlameStag flameStag) || victimChar == null || victimChar.grabInvulnTime > 0f)
			{
				break;
			}
			if (!isDefenderFavored)
			{
				if (victimChar.ownedByLocalPlayer && !(victimChar.charState is FStagGrabbed))
				{
					victimChar.changeState(new FStagGrabbed(flameStag), forceChange: true);
				}
			}
			else if (flameStag.ownedByLocalPlayer && flameStag.state is FStagGrabState grabState)
			{
				grabState.victim = victimChar;
			}
			break;
		case CommandGrabScenario.FStagGrabRelease:
			victimChar?.releaseFStagGrab();
			break;
		case CommandGrabScenario.MagnaCGrab:
			if (!(grabber is MagnaCentipede magnac) || victimChar == null || victimChar.grabInvulnTime > 0f)
			{
				break;
			}
			if (!isDefenderFavored)
			{
				if (victimChar.ownedByLocalPlayer && !(victimChar.charState is MagnaCDrainGrabbed))
				{
					victimChar.changeState(new MagnaCDrainGrabbed(magnac), forceChange: true);
				}
			}
			else if (magnac.ownedByLocalPlayer)
			{
				magnac.changeState(new MagnaCDrainState(victimChar));
			}
			break;
		case CommandGrabScenario.MagnaCGrabRelease:
			victimChar?.releaseMagnaCGrab();
			break;
		}
	}

	public void sendRpc(ushort? grabberNetId, ushort? victimCharNetId, CommandGrabScenario hookScenario, bool isDefenderFavored)
	{
		if (victimCharNetId.HasValue)
		{
			byte[] grabberNetIdBytes = BitConverter.GetBytes(grabberNetId.Value);
			byte[] victimNetIdBytes = BitConverter.GetBytes(victimCharNetId.Value);
			Global.serverClient?.rpc(this, grabberNetIdBytes[0], grabberNetIdBytes[1], victimNetIdBytes[0], victimNetIdBytes[1], (byte)hookScenario, Helpers.boolToByte(isDefenderFavored));
		}
	}
}
