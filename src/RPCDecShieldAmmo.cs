using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCDecShieldAmmo : RPC
{
	public RPCDecShieldAmmo()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int targetId = arguments[0];
		int ownerId = arguments[1];
		float projId = BitConverter.ToInt16(
			new byte[] { arguments[2], arguments[3] }, 0
		);
		float decAmmoAmount = BitConverter.ToSingle(
			new byte[] { arguments[4], arguments[5], arguments[6], arguments[7] }, 0
		);
		float hitCooldown = BitConverter.ToSingle(
			new byte[] { arguments[8], arguments[9], arguments[10], arguments[11] }, 0
		);
		Player player = Global.level.getPlayerById(targetId);
		if (player?.character?.chargedRollingShieldProj != null)
		{
			player.character.chargedRollingShieldProj.DecAmmo(decAmmoAmount, hitCooldown, projId + "_" + ownerId);
		}
	}

	public void sendRpc(byte targetId, float damage, float cooldown, byte ownerId, short projId) {
		byte[] projIdByte = BitConverter.GetBytes(projId);
		byte[] damagerByte = BitConverter.GetBytes(damage);
		byte[] coodownByte = BitConverter.GetBytes(cooldown);

		Global.serverClient?.rpc(
			RPC.decShieldAmmo,
			targetId, ownerId, projIdByte[0], projIdByte[1],
			damagerByte[0], damagerByte[1], damagerByte[2], damagerByte[3],
			coodownByte[0], coodownByte[1], coodownByte[2], coodownByte[3]
		);
	}
}
