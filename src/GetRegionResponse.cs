using System.Collections.Generic;

namespace MMXOnline;

public class GetRegionResponse
{
	public Region region;

	public List<Server> servers;

	public GetRegionResponse(Region region, List<Server> servers)
	{
		this.region = region;
		this.servers = servers;
	}
}
