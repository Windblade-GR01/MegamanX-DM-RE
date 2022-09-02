namespace MMXOnline;

public class RPCKillFeedEntryResponse
{
	public string message;

	public int alliance;

	public int? playerId;

	public RPCKillFeedEntryResponse(string message, int alliance, int? id)
	{
		this.message = message;
		this.alliance = alliance;
		playerId = id;
	}
}
