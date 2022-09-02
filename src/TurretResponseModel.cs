using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class TurretResponseModel
{
	[ProtoMember(1)]
	public float x;

	[ProtoMember(2)]
	public float y;

	[ProtoMember(3)]
	public ushort netId;

	[ProtoMember(4)]
	public int playerId;
}
