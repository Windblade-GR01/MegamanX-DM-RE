using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class SigmaLoadout
{
	[ProtoMember(1)]
	public int maverick1;

	[ProtoMember(2)]
	public int maverick2;

	[ProtoMember(4)]
	public int sigmaForm;

	[ProtoMember(5)]
	public int commandMode;

	private int startMaverick => 38;

	private int endMaverick => 26;

	public List<int> getWeaponIndices()
	{
		return new List<int>
		{
			37,
			maverick1 + startMaverick,
			maverick2 + startMaverick
		};
	}

	public void validate()
	{
		if (maverick1 < 0 || maverick1 > endMaverick)
		{
			maverick1 = startMaverick;
		}
		if (maverick2 < 0 || maverick2 > endMaverick)
		{
			maverick2 = startMaverick;
		}
		if (maverick1 == maverick2)
		{
			maverick1 = 0;
			maverick2 = 1;
		}
		commandMode = Helpers.clamp(commandMode, 0, 3);
		sigmaForm = Helpers.clamp(sigmaForm, 0, 2);
	}

	public List<Weapon> getWeaponsFromLoadout(Player player, int sigmaWeaponSlot)
	{
		sigmaWeaponSlot = Helpers.clamp(sigmaWeaponSlot, 0, 2);
		List<byte> list = new List<byte>();
		list.Add((byte)(maverick1 + startMaverick));
		list.Add((byte)(maverick2 + startMaverick));
		list.Insert(sigmaWeaponSlot, 37);
		return list.Select((byte index) => Weapon.getAllSigmaWeapons(player).Find((Weapon w) => w.index == index).clone()).ToList();
	}

	public static SigmaLoadout createRandom()
	{
		return new SigmaLoadout
		{
			maverick1 = 0,
			maverick2 = 1
		};
	}
}
