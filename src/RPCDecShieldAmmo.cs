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
		int playerId = arguments[0];
		float decAmmoAmount = BitConverter.ToSingle(new byte[4]
		{
			arguments[1],
			arguments[2],
			arguments[3],
			arguments[4]
		}, 0);
		Player player = Global.level.getPlayerById(playerId);
		if (player?.character?.chargedRollingShieldProj != null)
		{
			player.character.chargedRollingShieldProj.decAmmo(decAmmoAmount);
		}
	}
}
