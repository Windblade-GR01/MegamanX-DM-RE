namespace MMXOnline;

public class RPCKickPlayerJson
{
	public string playerName;

	public string deviceId;

	public int banTimeMinutes;

	public string banReason;

	public RPCKickPlayerJson(string playerName, string deviceId, int banTimeMinutes, string banReason)
	{
		this.playerName = playerName;
		this.deviceId = deviceId;
		this.banTimeMinutes = banTimeMinutes;
		this.banReason = banReason;
	}
}
