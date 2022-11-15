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

	[ProtoMember(7)]
	public int laser;

	[ProtoMember(8)]
	public int cutter;

	[ProtoMember(9)]
	public int flamethrower;
	
	[ProtoMember(10)]
	public int core;
	
	[ProtoMember(11)]
	public int ride;

	public List<Weapon> getWeaponsFromLoadout(bool includeMech)
	{
		List<Weapon> weapons = new List<Weapon>();
		
		if (core != 1) {
			weapons.Add(new VileCannon((VileCannonType)cannon));
			weapons.Add(new Vulcan((VulcanType)vulcan));
		} else {
			weapons.Add(new VileCannon((VileCannonType)cannon));
		}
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
			ball = Helpers.randomRange(0, 1),
			laser = Helpers.randomRange(0, 1),
			cutter = Helpers.randomRange(0, 3),
			flamethrower = Helpers.randomRange(0, 2),
			core = Helpers.randomRange(0, 1),
			ride = Helpers.randomRange(0, 3)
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
		if (!inRange(laser) || laser > 1)
		{
			laser = 0;
		}
		if (cutter < 0 || cutter > 3)
		{
			cutter = 0;
		}
		if (!inRange(flamethrower))
		{
			flamethrower = 0;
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
