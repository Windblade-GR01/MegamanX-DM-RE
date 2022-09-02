using System;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class BanEntry
{
	[ProtoMember(1)]
	public string ipAddress;

	[ProtoMember(2)]
	public string deviceId;

	[ProtoMember(3)]
	public string reason;

	[ProtoMember(4)]
	public DateTime? bannedUntil;

	[ProtoMember(5)]
	public int banType;

	public BanEntry()
	{
	}

	public BanEntry(string ipAddress, string deviceId, string reason, DateTime? bannedUntil, int banType)
	{
		this.ipAddress = ipAddress;
		this.deviceId = deviceId;
		this.reason = reason;
		this.bannedUntil = bannedUntil;
		this.banType = banType;
	}

	public bool isBanned(string senderIp, string senderDeviceId, int banType)
	{
		if (this.banType != banType)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(senderIp) && !string.IsNullOrEmpty(ipAddress) && ipAddress.ToUpperInvariant().Contains(senderIp.ToUpperInvariant()))
		{
			if (bannedUntil.HasValue)
			{
				return DateTime.UtcNow < bannedUntil.Value;
			}
			return true;
		}
		if (!string.IsNullOrEmpty(senderDeviceId) && !string.IsNullOrEmpty(deviceId) && deviceId.ToUpperInvariant().Contains(senderDeviceId.ToUpperInvariant()))
		{
			if (bannedUntil.HasValue)
			{
				return DateTime.UtcNow < bannedUntil.Value;
			}
			return true;
		}
		return false;
	}
}
