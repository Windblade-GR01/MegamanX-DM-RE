using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class PlayerPB
{
	[ProtoMember(1)]
	public int newAlliance;

	[ProtoMember(2)]
	public int weaponIndex;

	[ProtoMember(3)]
	public bool isAI;

	[ProtoMember(6)]
	public int newCharNum;

	[ProtoMember(7)]
	public ushort curMaxNetId;

	[ProtoMember(8)]
	public bool warpedIn;

	[ProtoMember(9)]
	public float readyTime;

	[ProtoMember(10)]
	public bool spawnChar;

	[ProtoMember(11)]
	public ushort armorFlag;

	[ProtoMember(12)]
	public LoadoutData loadoutData;

	[ProtoMember(13)]
	public Disguise disguise;

	[ProtoMember(14)]
	public ushort? charNetId;

	[ProtoMember(15)]
	public ushort? charRollingShieldNetId;

	[ProtoMember(16)]
	public float charXPos;

	[ProtoMember(17)]
	public float charYPos;

	[ProtoMember(18)]
	public int charXDir;

	[ProtoMember(20)]
	public ServerPlayer serverPlayer;

	public PlayerPB()
	{
	}

	public PlayerPB(Player player)
	{
		serverPlayer = player.serverPlayer;
		newAlliance = player.newAlliance;
		newCharNum = player.newCharNum;
		curMaxNetId = player.curMaxNetId;
		warpedIn = player.warpedIn;
		readyTime = player.readyTime;
		spawnChar = player.readyTextOver;
		armorFlag = player.armorFlag;
		loadoutData = player.loadout;
		disguise = player.disguise;
		charNetId = player.charNetId;
		charRollingShieldNetId = player.charRollingShieldNetId;
		charXPos = player.charXPos;
		charYPos = player.charYPos;
		charXDir = player.charXDir;
	}
}
