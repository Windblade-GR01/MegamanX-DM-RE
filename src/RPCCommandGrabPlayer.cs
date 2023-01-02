using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCCommandGrabPlayer : RPC
{
	public RPCCommandGrabPlayer()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public void maverickGrabCode(Maverick grabber, Character victimChar, CharState grabbedState, bool isDefenderFavored, MaverickState optionalGrabberState = null)
	{
		if (grabber == null || victimChar == null || !victimChar.canBeGrabbed())
		{
			return;
		}
		if (!isDefenderFavored)
		{
			if (victimChar.ownedByLocalPlayer && !Helpers.isOfClass(victimChar.charState, grabbedState.GetType()))
			{
				victimChar.changeState(grabbedState, forceChange: true);
			}
		}
		else if (grabber.ownedByLocalPlayer)
		{
			if (optionalGrabberState != null)
			{
				grabber.changeState(optionalGrabberState, ignoreCooldown: true);
			}
			grabber.state.trySetGrabVictim(victimChar);
		}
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
		Maverick grabberMaverick = grabber as Maverick;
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
			if (grabberChar == null || victimChar == null || !victimChar.canBeGrabbed())
			{
				break;
			}
			if (!isDefenderFavored)
			{
				if (victim.ownedByLocalPlayer && !(victimChar.charState is VileMK2Grabbed))
				{
					victimChar.changeState(new VileMK2Grabbed(grabberChar), forceChange: true);
				}
			}
			else if (grabberChar.ownedByLocalPlayer)
			{
				grabberChar.changeState(new VileMK2GrabState(victimChar));
			}
			break;
		case CommandGrabScenario.UPGrab:
			if (grabberChar == null || victimChar == null || !victimChar.canBeGrabbed())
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
		case CommandGrabScenario.WhirlpoolGrab:
			maverickGrabCode(grabberMaverick, victimChar, new WhirlpoolGrabbed(grabber as LaunchOctopus), isDefenderFavored);
			break;
		case CommandGrabScenario.DeadLiftGrab:
			maverickGrabCode(grabberMaverick, victimChar, new DeadLiftGrabbed(grabber as BoomerKuwanger), isDefenderFavored);
			break;
		case CommandGrabScenario.WheelGGrab:
			maverickGrabCode(grabberMaverick, victimChar, new WheelGGrabbed(grabber as WheelGator), isDefenderFavored);
			break;
		case CommandGrabScenario.FStagGrab:
			maverickGrabCode(grabberMaverick, victimChar, new FStagGrabbed(grabber as FlameStag), isDefenderFavored, new FStagUppercutState(victimChar));
			break;
		case CommandGrabScenario.MagnaCGrab:
			maverickGrabCode(grabberMaverick, victimChar, new MagnaCDrainGrabbed(grabber as MagnaCentipede), isDefenderFavored);
			break;
		case CommandGrabScenario.BeetleLiftGrab:
			maverickGrabCode(grabberMaverick, victimChar, new BeetleGrabbedState(grabber as GravityBeetle), isDefenderFavored);
			break;
		case CommandGrabScenario.CrushCGrab:
			maverickGrabCode(grabberMaverick, victimChar, new CrushCGrabbed(grabber as CrushCrawfish), isDefenderFavored, new CrushCGrabState(victimChar));
			break;
		case CommandGrabScenario.BBuffaloGrab:
			maverickGrabCode(grabberMaverick, victimChar, new BBuffaloDragged(grabber as BlizzardBuffalo), isDefenderFavored);
			break;
		case CommandGrabScenario.Release:
			victimChar?.charState?.releaseGrab();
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
