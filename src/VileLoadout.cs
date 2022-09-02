using System.Collections.Generic;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class VileLoadout
{
	[ProtoMember(1)]
	public int cannon;

	[ProtoMember(2)]
	public int vulcan;

	[ProtoMember(3)]
	public int missile;

	[ProtoMember(4)]
	public int rocketPunch;

	[ProtoMember(5)]
	public int napalm;

	[ProtoMember(6)]
	public int ball;

	public List<Weapon> getWeaponsFromLoadout(bool includeMech)
	{
		List<Weapon> weapons = new List<Weapon>();
		weapons.Add(new VileCannon((VileCannonType)cannon));
		weapons.Add(new Vulcan((VulcanType)vulcan));
		if (includeMech)
		{
			weapons.Add(new MechMenuWeapon());
			weapons = Helpers.sortWeapons(weapons, Options.main.weaponOrderingVile);
		}
		return weapons;
	}

	public static VileLoadout createRandom()
	{
		return new VileLoadout
		{
			cannon = Helpers.randomRange(0, 2),
			vulcan = Helpers.randomRange(0, 2),
			missile = Helpers.randomRange(0, 2),
			rocketPunch = Helpers.randomRange(0, 2),
			napalm = Helpers.randomRange(0, 2),
			ball = Helpers.randomRange(0, 1)
		};
	}

	public void validate()
	{
		if (!inRange(cannon))
		{
			cannon = 0;
		}
		if (!inRange(vulcan))
		{
			vulcan = 0;
		}
		if (!inRange(missile))
		{
			missile = 0;
		}
		if (!inRange(rocketPunch))
		{
			rocketPunch = 0;
		}
		if (!inRange(napalm))
		{
			napalm = 0;
		}
		if (!inRange(ball))
		{
			ball = 0;
		}
	}

	private bool inRange(int weaponNum)
	{
		if (weaponNum >= 0)
		{
			return weaponNum <= 2;
		}
		return false;
	}
}
