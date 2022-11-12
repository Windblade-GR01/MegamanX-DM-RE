using System;
using System.Collections.Generic;
using Lidgren.Network;

namespace MMXOnline;

public class RPC_CreditKillOther : RPC {
	public RPC_CreditKillOther() {
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments) {
		int i = 0;
		byte type = arguments[i++];
		byte extraId = arguments[i++];
		byte scrapReward = arguments[i++];
		byte victimId = arguments[i++];
		byte killerId = arguments[i++];
		byte assisterId = arguments[i++];
		int? weaponIndex = null;
		if (arguments.Length - 1 == i) {
			weaponIndex = arguments[i++];
		}

		if (type == 0) {
			RideArmor.creditRideKill(
				scrapReward,
				Global.level.getPlayerById(victimId),
				Global.level.getPlayerById(killerId),
				Global.level.getPlayerById(assisterId),
				weaponIndex
			);
		}
	}

	public void sendRpc(
		byte type, byte extraId, byte scrapReward,
		Player victim, Player killer, Player assister, int? weaponIndex
	) {
		if (killer != null && victim != null) {
			byte assisterId = ((assister == null) ? byte.MaxValue : ((byte)assister.id));

			List<byte> bytesToAdd = new List<byte> {
				type,
				extraId,
				scrapReward,
				(byte)victim.id,
				(byte)killer.id,
				assisterId
			};
			if (weaponIndex.HasValue) {
				bytesToAdd.Add((byte)weaponIndex.Value);
			}

			if (Global.serverClient != null) {
				RPC.hdmCustomRPC.sendRpc(1, bytesToAdd.ToArray());
			}
		}
	}
}

public class HdmCustomRPC : RPC {
	public HdmCustomRPC() {
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments) {
		byte type = arguments[0];
		byte[] finalArguments = arguments[1..];

		if (type == 0) {
			RPC.useSubtank.invoke(finalArguments);
		}
		else if (type == 1) {
			RPC.creditKillOther.invoke(finalArguments);
		}
	}

	public void sendRpc(byte type, byte[] arguments) {
		byte[] sendValues = new byte[arguments.Length + 1];
		sendValues[0] = type;
		Array.Copy(arguments, 0, sendValues, 1, arguments.Length);

		if (Global.serverClient != null) {
			Global.serverClient.rpc(RPC.hdmCustomRPC, sendValues);
		}
	}
}