using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class ControlPointResponseModel
{
	[ProtoMember(1)]
	public int alliance;

	[ProtoMember(2)]
	public int num;

	[ProtoMember(3)]
	public bool locked;

	[ProtoMember(4)]
	public bool captured;

	[ProtoMember(5)]
	public float captureTime;
}
