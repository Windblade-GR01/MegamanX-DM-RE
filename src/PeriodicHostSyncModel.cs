using System.Collections.Generic;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class PeriodicHostSyncModel
{
	[ProtoMember(1)]
	public RPCMatchOverResponse matchOverResponse;

	[ProtoMember(2)]
	public int bluePoints;

	[ProtoMember(3)]
	public int redPoints;

	[ProtoMember(4)]
	public HashSet<byte> crackedWallBytes = new HashSet<byte>();

	[ProtoMember(5)]
	public byte virusStarted;

	[ProtoMember(6)]
	public byte safeZoneSpawnIndex;

	[ProtoMember(7)]
	public int team3Points;
	
	[ProtoMember(8)]
	public int team4Points;
}
