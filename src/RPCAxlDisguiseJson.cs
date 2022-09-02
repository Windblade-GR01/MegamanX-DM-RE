namespace MMXOnline;

public class RPCAxlDisguiseJson
{
	public int playerId;

	public string targetName;

	public RPCAxlDisguiseJson()
	{
	}

	public RPCAxlDisguiseJson(int playerId, string targetName)
	{
		this.playerId = playerId;
		this.targetName = targetName;
	}
}
