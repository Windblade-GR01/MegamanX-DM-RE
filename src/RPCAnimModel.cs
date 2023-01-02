using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class RPCAnimModel
{
	[ProtoMember(1)]
	public long? zIndex;

	[ProtoMember(2)]
	public ushort? zIndexRelActorNetId;

	[ProtoMember(3)]
	public bool fadeIn;

	[ProtoMember(4)]
	public bool hasRaColorShader;
}
