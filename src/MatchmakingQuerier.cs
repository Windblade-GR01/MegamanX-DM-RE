using System;
using System.Net.Sockets;
using Newtonsoft.Json;

namespace MMXOnline;

public class MatchmakingQuerier
{
	public TcpClient getTcpClient(string ip, int timeoutMs)
	{
		TcpClient tcpClient = new TcpClient();
		if (!tcpClient.BeginConnect(ip, 14242, null, null).AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(timeoutMs)))
		{
			throw new Exception("Failed to connect.");
		}
		return tcpClient;
	}

	private string sendHelper(string ip, string query, int? timeoutMs = null)
	{
		try
		{
			if (!timeoutMs.HasValue)
			{
				timeoutMs = Options.main.getNetworkTimeoutMs();
			}
			using TcpClient client = getTcpClient(ip, timeoutMs.Value);
			using NetworkStream networkStream = client.GetStream();
			client.SendTimeout = timeoutMs.Value;
			client.ReceiveTimeout = timeoutMs.Value;
			client.SendStringMessage(query, networkStream);
			return client.ReadStringMessage(networkStream);
		}
		catch
		{
			return null;
		}
	}

	private byte[] sendHelperGetBytes(string ip, string query, int? timeoutMs = null)
	{
		try
		{
			if (!timeoutMs.HasValue)
			{
				timeoutMs = Options.main.getNetworkTimeoutMs();
			}
			using TcpClient client = getTcpClient(ip, timeoutMs.Value);
			using NetworkStream networkStream = client.GetStream();
			client.SendTimeout = timeoutMs.Value;
			client.ReceiveTimeout = timeoutMs.Value;
			client.SendStringMessage(query, networkStream);
			return client.ReadMessage(networkStream);
		}
		catch
		{
			return null;
		}
	}

	public string send(string ip, string query, string responseHeader, int? timeoutMs = null)
	{
		string result = sendHelper(ip, query, timeoutMs);
		if (result == null)
		{
			return null;
		}
		if (result.StartsWith(responseHeader + ":"))
		{
			result = result.Substring(responseHeader.Length + 1);
		}
		return result;
	}

	public byte[] send(string ip, string query, int? timeoutMs = null)
	{
		return sendHelperGetBytes(ip, query, timeoutMs);
	}

	public CreateServerResponse createServer(Server serverData)
	{
		Server requestServer = new Server(Global.version, serverData.region, serverData.name, serverData.level, serverData.shortLevelName, serverData.gameMode, serverData.playTo, serverData.botCount, serverData.maxPlayers, serverData.timeLimit.GetValueOrDefault(), serverData.fixedCamera, serverData.hidden, serverData.netcodeModel, serverData.netcodeModelPing, serverData.isLAN, serverData.mirrored, serverData.useLoadout, Global.checksum, LevelData.getChecksumFromName(serverData.level), LevelData.getCustomMapUrlFromName(serverData.level), serverData.extraCpuCharData, serverData.customMatchSettings, serverData.disableHtSt, serverData.disableVehicles);
		string response = send(serverData.region.ip, "CreateServer:" + JsonConvert.SerializeObject(requestServer), "CreateServer");
		if (!string.IsNullOrEmpty(response))
		{
			if (response.StartsWith("fail:"))
			{
				string failReason = "Error: " + response.RemovePrefix("fail:");
				return new CreateServerResponse
				{
					failReason = failReason
				};
			}
			return new CreateServerResponse
			{
				server = JsonConvert.DeserializeObject<Server>(response)
			};
		}
		return new CreateServerResponse
		{
			failReason = "Error: could not connect to server."
		};
	}
}
