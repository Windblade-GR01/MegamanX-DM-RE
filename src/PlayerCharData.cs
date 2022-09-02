using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class PlayerCharData
{
	[ProtoMember(1)]
	public int charNum;

	[ProtoMember(2)]
	public int armorSet = 1;

	[ProtoMember(3)]
	public int alliance = -1;

	[ProtoMember(4)]
	public bool isRandom;

	public int uiSelectedCharIndex;

	public bool xSelected => charNum == 0;

	public PlayerCharData()
	{
	}

	public PlayerCharData(int charNum)
	{
		this.charNum = charNum;
	}
}
