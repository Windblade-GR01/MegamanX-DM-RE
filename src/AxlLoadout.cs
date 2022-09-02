using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class AxlLoadout
{
	[ProtoMember(1)]
	public int weapon2;

	[ProtoMember(2)]
	public int weapon3;

	[ProtoMember(3)]
	public int hyperMode;

	[ProtoMember(4)]
	public int blastLauncherAlt;

	[ProtoMember(5)]
	public int rayGunAlt;

	[ProtoMember(6)]
	public int blackArrowAlt;

	[ProtoMember(7)]
	public int spiralMagnumAlt;

	[ProtoMember(8)]
	public int boundBlasterAlt;

	[ProtoMember(9)]
	public int plasmaGunAlt;

	[ProtoMember(10)]
	public int iceGattlingAlt;

	[ProtoMember(11)]
	public int flameBurnerAlt;

	[JsonIgnore]
	public int[] altFireArray => new int[9] { 0, rayGunAlt, blastLauncherAlt, blackArrowAlt, spiralMagnumAlt, boundBlasterAlt, plasmaGunAlt, iceGattlingAlt, flameBurnerAlt };

	public List<int> getAxlWeaponFIs()
	{
		return new List<int> { 0, weapon2, weapon3 };
	}

	public List<int> getAxlWeaponIndices()
	{
		return new List<int>
		{
			Weapon.fiToAxlWep(0).index,
			Weapon.fiToAxlWep(weapon2).index,
			Weapon.fiToAxlWep(weapon3).index
		};
	}

	public List<Weapon> getWeaponsFromLoadout()
	{
		return new List<byte>
		{
			(byte)Weapon.fiToAxlWep(0).index,
			(byte)Weapon.fiToAxlWep(weapon2).index,
			(byte)Weapon.fiToAxlWep(weapon3).index
		}.Select((byte index) => Weapon.getAllAxlWeapons(this).Find((Weapon w) => w.index == index).clone()).ToList();
	}

	public void setAltFireArray(List<int> altFireArray)
	{
		rayGunAlt = altFireArray[1];
		blastLauncherAlt = altFireArray[2];
		blackArrowAlt = altFireArray[3];
		spiralMagnumAlt = altFireArray[4];
		boundBlasterAlt = altFireArray[5];
		plasmaGunAlt = altFireArray[6];
		iceGattlingAlt = altFireArray[7];
		flameBurnerAlt = altFireArray[8];
	}

	public void validate()
	{
		if (weapon2 < 1 || weapon2 > 8)
		{
			weapon2 = 1;
		}
		if (weapon3 < 1 || weapon3 > 8)
		{
			weapon3 = 2;
		}
		if (weapon2 == 0 || weapon3 == 0 || weapon2 == weapon3)
		{
			weapon2 = 1;
			weapon3 = 2;
		}
		if (!inRange(rayGunAlt))
		{
			rayGunAlt = 0;
		}
		if (!inRange(blastLauncherAlt))
		{
			blastLauncherAlt = 0;
		}
		if (!inRange(blackArrowAlt))
		{
			blackArrowAlt = 0;
		}
		if (!inRange(spiralMagnumAlt))
		{
			spiralMagnumAlt = 0;
		}
		if (!inRange(boundBlasterAlt))
		{
			boundBlasterAlt = 0;
		}
		if (!inRange(plasmaGunAlt))
		{
			plasmaGunAlt = 0;
		}
		if (!inRange(iceGattlingAlt))
		{
			iceGattlingAlt = 0;
		}
		if (!inRange(flameBurnerAlt))
		{
			flameBurnerAlt = 0;
		}
		if (!inRange(hyperMode))
		{
			hyperMode = 0;
		}
	}

	private bool inRange(int altFire)
	{
		if (altFire >= 0)
		{
			return altFire <= 1;
		}
		return false;
	}

	public static AxlLoadout createRandom()
	{
		List<int> randomAxlWeapons = Weapon.getRandomAxlWeapons();
		return new AxlLoadout
		{
			weapon2 = randomAxlWeapons[1],
			weapon3 = randomAxlWeapons[2],
			blastLauncherAlt = Helpers.randomRange(0, 1),
			rayGunAlt = Helpers.randomRange(0, 1),
			blackArrowAlt = Helpers.randomRange(0, 1),
			spiralMagnumAlt = Helpers.randomRange(0, 1),
			boundBlasterAlt = Helpers.randomRange(0, 1),
			plasmaGunAlt = Helpers.randomRange(0, 1),
			iceGattlingAlt = Helpers.randomRange(0, 1),
			flameBurnerAlt = Helpers.randomRange(0, 1)
		};
	}
}
