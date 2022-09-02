using System;

namespace MMXOnline;

public class BanResponse
{
	public int banType;

	public string reason;

	public DateTime? bannedUntil;

	public BanResponse(int banType, string reason, DateTime? bannedUntil)
	{
		this.banType = banType;
		this.reason = reason;
		this.bannedUntil = bannedUntil;
	}

	public string getStatusString()
	{
		string banTypeString = "BANNED";
		if (banType == 1)
		{
			banTypeString = "CHAT/VOTE BANNED";
		}
		if (banType == 2)
		{
			banTypeString = "WARNING ISSUED";
		}
		string banDaysString = " (indefinite)";
		if (bannedUntil.HasValue)
		{
			banDaysString = " (ends " + bannedUntil.ToString() + ")";
		}
		return banTypeString + banDaysString;
	}
}
