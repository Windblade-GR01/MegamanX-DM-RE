using System;

namespace MMXOnline;

public class BanRequest
{
	public string dataBlobStr;

	public string reason;

	public int banType;

	public DateTime? bannedUntil;

	public BanRequest(string dataBlobStr, string reason, int banType, DateTime? bannedUntil)
	{
		this.dataBlobStr = dataBlobStr;
		this.reason = reason;
		this.banType = banType;
		this.bannedUntil = bannedUntil;
	}
}
