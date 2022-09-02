using System.Collections.Generic;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class PeriodicServerSyncModel
{
	[ProtoMember(1)]
	public List<ServerPlayer> players;
}
