using Lidgren.Network;

namespace MMXOnline;

public class RPCSyncPossessInput : RPC
{
	public RPCSyncPossessInput()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		int playerId = arguments[0];
		Player player = Global.level.getPlayerById(playerId);
		if (player != null && player.isPossessed())
		{
			bool[] inputHeldArray = Helpers.byteToBoolArray(arguments[1]);
			bool[] inputPressedArray = Helpers.byteToBoolArray(arguments[2]);
			player.input.possessedControlHeld["left"] = inputHeldArray[0];
			player.input.possessedControlHeld["right"] = inputHeldArray[1];
			player.input.possessedControlHeld["up"] = inputHeldArray[2];
			player.input.possessedControlHeld["down"] = inputHeldArray[3];
			player.input.possessedControlHeld["jump"] = inputHeldArray[4];
			player.input.possessedControlHeld["dash"] = inputHeldArray[5];
			player.input.possessedControlHeld["taunt"] = inputHeldArray[6];
			player.input.possessedControlPressed["left"] = inputPressedArray[0];
			player.input.possessedControlPressed["right"] = inputPressedArray[1];
			player.input.possessedControlPressed["up"] = inputPressedArray[2];
			player.input.possessedControlPressed["down"] = inputPressedArray[3];
			player.input.possessedControlPressed["jump"] = inputPressedArray[4];
			player.input.possessedControlPressed["dash"] = inputPressedArray[5];
			player.input.possessedControlPressed["taunt"] = inputPressedArray[6];
		}
	}

	public void sendRpc(int playerId, byte inputHeldByte, byte inputPressedByte)
	{
		Global.serverClient?.rpc(this, (byte)playerId, inputHeldByte, inputPressedByte);
	}
}
