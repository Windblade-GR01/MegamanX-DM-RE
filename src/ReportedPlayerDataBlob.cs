namespace MMXOnline;

public class ReportedPlayerDataBlob
{
	public string name;

	public string ipAddress;

	public string deviceId;

	public ReportedPlayerDataBlob(string name, string ipAddress, string deviceId)
	{
		this.name = name;
		this.ipAddress = ipAddress;
		this.deviceId = deviceId;
	}
}
