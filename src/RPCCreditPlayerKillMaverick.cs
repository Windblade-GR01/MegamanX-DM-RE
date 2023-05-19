using System;
using System.Collections.Generic;
using Lidgren.Network;

namespace MMXOnline;

public class RPCCreditPlayerKillMaverick : RPC {
	public RPCCreditPlayerKillMaverick() {
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments) {
		int killerId = arguments[0];
		int assisterId = arguments[1];
		int ownerPlayerId = arguments[2];
		ushort victimNetId = BitConverter.ToUInt16(new byte[2] {
			arguments[3],
			arguments[4]
		});
		int? weaponIndex = null;
		int type = arguments[5];
		if (arguments.Length >= 7) {
			weaponIndex = arguments[6];
		}
		Player killer = Global.level.getPlayerById(killerId);
		Player assister = Global.level.getPlayerById(assisterId);
		Player player = Global.level.getPlayerById(ownerPlayerId);

		Maverick.creditMaverickKill(
			type, player, (Global.level.getActorByNetId(victimNetId) as Maverick),
			killer, assister, weaponIndex
		);
	}

	public void sendRpc(Player killer, Player assister, Player victimPlayer, Maverick victim, int type, int? weaponIndex) {
		if (killer != null && victim != null && victim.netId.HasValue) {
			byte assisterId = ((assister == null) ? byte.MaxValue : ((byte)assister.id));
			byte[] victimBytes = BitConverter.GetBytes(victim.netId.Value);
			List<byte> bytesToAdd = new List<byte> {
				(byte)killer.id,
				assisterId,
				(byte)victimPlayer.id,
				victimBytes[0],
				victimBytes[1],
				(byte)type
			};
			if (weaponIndex.HasValue) {
				bytesToAdd.Add((byte)weaponIndex.Value);
			}
			if (Global.serverClient != null) {
				Global.serverClient.rpc(RPC.creditPlayerKillMaverick, bytesToAdd.ToArray());
			}
		}
	}
}
