using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Lidgren.Network;
using Newtonsoft.Json;

namespace MMXOnline;

public class ServerClient
{
	public NetClient client;

	public bool isHost;

	public ServerPlayer serverPlayer;

	private Stopwatch packetLossStopwatch = new Stopwatch();

	private Stopwatch gameLoopStopwatch = new Stopwatch();

	public long packetsReceived;

	private float gameLoopLagTime;

	private ServerClient(NetClient client, bool isHost)
	{
		this.client = client;
		this.isHost = isHost;
	}

	public static NetClient GetPingClient(string serverIp)
	{
		NetPeerConfiguration netPeerConfiguration = new NetPeerConfiguration("matchmaking");
		netPeerConfiguration.EnableMessageType(NetIncomingMessageType.ConnectionLatencyUpdated);
		netPeerConfiguration.AutoFlushSendQueue = true;
		NetClient netClient = new NetClient(netPeerConfiguration);
		netClient.Start();
		NetOutgoingMessage hail = netClient.CreateMessage("a");
		netClient.Connect(serverIp, 14242, hail);
		return netClient;
	}

	public static ServerClient Create(string serverIp, string serverName, int serverPort, ServerPlayer inputServerPlayer, out JoinServerResponse joinServerResponse, out string error)
	{
		error = null;
		NetPeerConfiguration netPeerConfiguration = new NetPeerConfiguration(serverName);
		netPeerConfiguration.EnableMessageType(NetIncomingMessageType.ConnectionLatencyUpdated);
		netPeerConfiguration.AutoFlushSendQueue = false;
		netPeerConfiguration.ConnectionTimeout = 15f;
		NetClient netClient = new NetClient(netPeerConfiguration);
		netClient.Start();
		NetOutgoingMessage hail = netClient.CreateMessage(JsonConvert.SerializeObject(inputServerPlayer));
		netClient.Connect(serverIp, serverPort, hail);
		ServerClient serverClient = new ServerClient(netClient, inputServerPlayer.isHost);
		int count = 0;
		while (count < 20)
		{
			serverClient.getMessages(out var messages, invokeRpcs: false);
			foreach (string message in messages)
			{
				if (message.StartsWith("joinservertargetedresponse:"))
				{
					joinServerResponse = JsonConvert.DeserializeObject<JoinServerResponse>(message.RemovePrefix("joinservertargetedresponse:"));
					serverClient.serverPlayer = joinServerResponse.getLastPlayer();
					return serverClient;
				}
				if (message.StartsWith("hostdisconnect:"))
				{
					string reason = message.Split(':')[1];
					error = "Could not join: " + reason;
					joinServerResponse = null;
					serverClient.disconnect("client couldn't get response");
					return null;
				}
			}
			count++;
			Thread.Sleep(100);
		}
		error = "Failed to get connect response from server.";
		joinServerResponse = null;
		serverClient.disconnect("client couldn't get response");
		return null;
	}

	public bool isLagging()
	{
		if (packetLossStopwatch.ElapsedMilliseconds > 2000 || gameLoopLagTime > 0f)
		{
			return true;
		}
		return false;
	}

	public void disconnect(string disconnectMessage)
	{
		client.Disconnect(disconnectMessage);
		flush();
	}

	public void flush()
	{
		client.FlushSendQueue();
	}

	public void rpc(RPC rpcTemplate, params byte[] arguments)
	{
		int num = RPC.templates.IndexOf(rpcTemplate);
		if (num == -1)
		{
			throw new Exception("RPC index not found!");
		}
		byte rpcIndexByte = (byte)num;
		NetOutgoingMessage om = client.CreateMessage();
		om.Write(rpcIndexByte);
		om.Write((ushort)arguments.Length);
		om.Write(arguments);
		client.SendMessage(om, rpcTemplate.netDeliveryMethod);
	}

	public void rpc(RPC rpcTemplate, string message)
	{
		int num = RPC.templates.IndexOf(rpcTemplate);
		if (num == -1)
		{
			throw new Exception("RPC index not found!");
		}
		byte rpcIndexByte = (byte)num;
		NetOutgoingMessage om = client.CreateMessage();
		om.Write(rpcIndexByte);
		om.Write(message);
		client.SendMessage(om, rpcTemplate.netDeliveryMethod);
	}

	public void getMessages(out List<string> stringMessages, bool invokeRpcs)
	{
		if (gameLoopStopwatch.ElapsedMilliseconds > 250)
		{
			Level level = Global.level;
			if (level != null && level.time > 1f)
			{
				gameLoopLagTime = (float)gameLoopStopwatch.ElapsedMilliseconds / 1000f;
			}
		}
		gameLoopStopwatch.Restart();
		Helpers.decrementTime(ref gameLoopLagTime);
		stringMessages = new List<string>();
		NetIncomingMessage im;
		while ((im = client.ReadMessage()) != null)
		{
			switch (im.MessageType)
			{
			case NetIncomingMessageType.VerboseDebugMessage:
			case NetIncomingMessageType.DebugMessage:
			case NetIncomingMessageType.WarningMessage:
			case NetIncomingMessageType.ErrorMessage:
				im.ReadString();
				break;
			case NetIncomingMessageType.StatusChanged:
			{
				byte num = im.ReadByte();
				string reason = im.ReadString();
				if (num == 7)
				{
					stringMessages.Add("hostdisconnect:" + reason);
				}
				break;
			}
			case NetIncomingMessageType.Data:
			{
				byte rpcIndexByte = im.ReadByte();
				RPC rpcTemplate = RPC.templates[rpcIndexByte];
				if (rpcTemplate is RPCPeriodicServerPing)
				{
					packetLossStopwatch.Restart();
					packetsReceived++;
				}
				if (!rpcTemplate.isString)
				{
					ushort argCount = BitConverter.ToUInt16(im.ReadBytes(2), 0);
					byte[] bytes = im.ReadBytes(argCount);
					if (invokeRpcs)
					{
						Helpers.tryWrap(delegate
						{
							rpcTemplate.invoke(bytes);
						}, isServer: false);
					}
					break;
				}
				string message = im.ReadString();
				if (invokeRpcs)
				{
					if (rpcTemplate is RPCJoinLateResponse)
					{
						rpcTemplate.invoke(message);
					}
					else
					{
						Helpers.tryWrap(delegate
						{
							rpcTemplate.invoke(message);
						}, isServer: false);
					}
				}
				stringMessages.Add(message);
				break;
			}
			}
			client.Recycle(im);
		}
	}
}
