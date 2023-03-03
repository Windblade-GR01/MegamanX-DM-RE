using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class XLoadout
{
	[ProtoMember(1)]
	public int weapon1;

	[ProtoMember(2)]
	public int weapon2;

	[ProtoMember(3)]
	public int weapon3;

	[ProtoMember(4)]
	public int melee;

	public List<int> getXWeaponIndices()
	{
		return new List<int> { weapon1, weapon2, weapon3 };
	}

	public void validate()
	{
		if (weapon1 < 0 || weapon1 > 24)
		{
			weapon1 = 0;
		}
		if (weapon2 < 0 || weapon2 > 24)
		{
			weapon2 = 0;
		}
		if (weapon3 < 0 || weapon3 > 24)
		{
			weapon3 = 0;
		}
		if ((weapon1 == weapon2 && weapon1 >= 0) || (weapon1 == weapon3 && weapon2 >= 0) || (weapon2 == weapon3 && weapon3 >= 0))
		{
			weapon1 = 0;
			weapon2 = 1;
			weapon3 = 2;
		}
		if (melee < 0 || melee > 1)
		{
			melee = 0;
		}
	}

	public List<Weapon> getWeaponsFromLoadout(Player player)
	{
		List<byte> indices = new List<byte>();
		indices.Add((byte)weapon1);
		indices.Add((byte)weapon2);
		indices.Add((byte)weapon3);
		/*
		if (player.hasArmArmor(3)) {
			indices.Add((int)WeaponIds.HyperBuster);
		}
		*/
		if (player.hasBodyArmor(2))
		{
			indices.Add((int)WeaponIds.GigaCrush);   
		}
		if (player.hasBodyArmor((int)ArmorId.Xtreme))
		{
			indices.Add((int)NewWeaponIds.MegaCrush);
		}
		if (player.hasUltimateArmor())
		{
			indices.Add((int)WeaponIds.NovaStrike);
		}
		return indices.Select((byte index) => Weapon.getAllSwitchableWeapons(new AxlLoadout()).Find((Weapon w) => w.index == index).clone()).ToList();
	}

	public static XLoadout createRandom()
	{
		List<int> randomXWeapons = Weapon.getRandomXWeapons();
		return new XLoadout
		{
			weapon1 = randomXWeapons[0],
			weapon2 = randomXWeapons[1],
			weapon3 = randomXWeapons[2]
		};
	}
}
