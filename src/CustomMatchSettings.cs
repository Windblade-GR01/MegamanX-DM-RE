using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class CustomMatchSettings
{
	[ProtoMember(1)]
	public bool hyperModeMatch;

	[ProtoMember(2)]
	public int startScrap = 3;

	[ProtoMember(3)]
	public int startHeartTanks;

	[ProtoMember(4)]
	public int startSubTanks;

	[ProtoMember(5)]
	public int healthModifier = 1;

	[ProtoMember(6)]
	public int redHealthModifier = 1;

	[ProtoMember(7)]
	public int damageModifier = 1;

	[ProtoMember(8)]
	public int redDamageModifier = 1;

	[ProtoMember(9)]
	public int sameCharNum = -1;

	[ProtoMember(10)]
	public int redSameCharNum = -1;

	[ProtoMember(11)]
	public int maxHeartTanks = 4;

	[ProtoMember(12)]
	public int maxSubTanks = 4;

	[ProtoMember(13)]
	public int heartTankHp = 1;
}
