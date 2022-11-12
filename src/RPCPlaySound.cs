using System;
using Lidgren.Network;

namespace MMXOnline;

public class RPCPlaySound : RPC
{
	public RPCPlaySound()
	{
		netDeliveryMethod = NetDeliveryMethod.ReliableOrdered;
	}

	public override void invoke(params byte[] arguments)
	{
		ushort netId = BitConverter.ToUInt16(arguments, 0);
		ushort soundIndex = BitConverter.ToUInt16(new byte[2]
		{
			arguments[2],
			arguments[3]
		}, 0);
		Actor actor = Global.level.getActorByNetId(netId);
		if (actor != null && Global.soundNames.InRange(soundIndex))
		{
			string sound = Global.soundNames[soundIndex];
			SoundWrapper soundWrapper = actor.playSound(sound);
			actor.netSounds[soundIndex] = soundWrapper;
		}
	}

	public void sendRpc(string sound, ushort? netId)
	{
		if (netId.HasValue && Global.serverClient != null)
		{
			int soundIndex = Global.soundNames.IndexOf(sound);
			if (soundIndex != -1)
			{
				byte[] netIdBytes = BitConverter.GetBytes(netId.Value);
				byte[] soundIndexBytes = BitConverter.GetBytes((ushort)soundIndex);
				Global.serverClient?.rpc(this, netIdBytes[0], netIdBytes[1], soundIndexBytes[0], soundIndexBytes[1]);
			}
		}
	}
}
