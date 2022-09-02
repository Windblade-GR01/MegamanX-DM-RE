using System.Collections.Generic;

namespace MMXOnline;

public class JoinServerResponse
{
	public Server server;

	public JoinServerResponse(Server server)
	{
		this.server = server;
	}

	public ServerPlayer getLastPlayer()
	{
		List<ServerPlayer> players = server.players;
		for (int i = players.Count - 1; i >= 0; i--)
		{
			if (!players[i].isBot)
			{
				return players[i];
			}
		}
		return null;
	}
}
