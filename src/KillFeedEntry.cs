using Newtonsoft.Json;

namespace MMXOnline;

public class KillFeedEntry
{
	public Player killer;

	public Player assister;

	public Player victim;

	public int? weaponIndex;

	public string customMessage;

	public int customMessageAlliance;

	public float time;
	
	public int specialVictim = 0;

	public int? maverickKillFeedIndex;

	public KillFeedEntry(
		Player killer, Player assister, Player victim, int? weaponIndex,
		int? maverickKillFeedIndex = null, int specialVictim = 0
	) {
		this.killer = killer;
		this.assister = assister;
		this.victim = victim;
		this.weaponIndex = weaponIndex;
		this.maverickKillFeedIndex = maverickKillFeedIndex;
		this.specialVictim = specialVictim;
	}

	public KillFeedEntry(string message, int alliance, Player player = null)
	{
		customMessage = message;
		customMessageAlliance = alliance;
		victim = player;
		if (message.EndsWith("scored") || message.EndsWith("captured point"))
		{
			Global.playSound("ching");
		}
	}

	public void sendRpc()
	{
		string json = JsonConvert.SerializeObject(new RPCKillFeedEntryResponse(customMessage, customMessageAlliance, victim?.id));
		Global.serverClient?.rpc(RPC.sendKillFeedEntry, json);
	}

	public string rawString()
	{
		if (!string.IsNullOrEmpty(customMessage))
		{
			return customMessage;
		}
		return string.Format("Killer: {0}, assister: {1}, victim: {2}, weapon index: {3}", killer?.name ?? "", assister?.name ?? "", victim?.name ?? "", (!weaponIndex.HasValue) ? "" : weaponIndex.Value.ToString());
	}
}
