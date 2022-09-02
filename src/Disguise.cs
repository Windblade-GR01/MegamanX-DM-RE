using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class Disguise
{
	[ProtoMember(1)]
	public string targetName { get; set; }

	public Disguise()
	{
	}

	public Disguise(string name)
	{
		targetName = name;
	}
}
