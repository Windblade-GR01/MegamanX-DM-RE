using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class VileLoadout
{
	[ProtoMember(1)]
	public int cannon;

	private int internalVulcan;

	[ProtoMember(2)]
	public int vulcan {
		get {
			if (core == 1) {
				return -1;
			}
			return internalVulcan;
		}
		set { internalVulcan = value; }
	}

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
	public int hyperMode;

	[ProtoMember(12)]
	public int body;

	[ProtoMember(13)]
	public int core;

	[ProtoMember(14)]
	public int ride;

	public const int maxWeight = 16;

	public List<Weapon> getWeaponsFromLoadout(bool includeMech)
	{
		List<Weapon> weapons = new List<Weapon>();
		if (cannon > -1)
		{
			weapons.Add(new VileCannon((VileCannonType)cannon));
		}
		if (vulcan > -1)
		{
			weapons.Add(new Vulcan((VulcanType)vulcan));
		}
		if (includeMech && core != 2)
		{
			weapons.Add(new MechMenuWeapon(VileMechMenuType.All));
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
			ball = Helpers.randomRange(0, 2),
			laser = Helpers.randomRange(0, 2),
			cutter = Helpers.randomRange(0, 2),
			flamethrower = Helpers.randomRange(0, 2),
			body = Helpers.randomRange(0, 2),
			core = Helpers.randomRange(0, 1),
			ride = Helpers.randomRange(0, 3)
		};
	}

	public void validate()
	{
		if (!inRange(cannon, 0))
		{
			cannon = 0;
		}
		if (!inRange(vulcan, 0))
		{
			vulcan = 0;
		}
		if (!inRange(missile, 0))
		{
			missile = 0;
		}
		if (!inRange(rocketPunch, 0))
		{
			rocketPunch = 0;
		}
		if (!inRange(napalm, -1, 3))
		{
			napalm = 0;
		}
		if (!inRange(ball, -1, 3))
		{
			ball = 0;
		}
		if (!inRange(laser, 0))
		{
			laser = 0;
		}
		if (cutter < -1 || cutter > 2)
		{
			cutter = 0;
		}
		if (!inRange(flamethrower, -1, 3))
		{
			flamethrower = 0;
		}
		if (hyperMode < 0 || hyperMode > 2)
		{
			hyperMode = 0;
		}
		if (getTotalWeight() > Player.getMaxWeight(core, body))
		{
			cannon = 0;
			vulcan = 0;
			missile = 0;
			rocketPunch = 0;
			napalm = 0;
			ball = 0;
			laser = -1;
			cutter = -1;
			flamethrower = -1;
			body = 0;
			core = 0;
		}
	}

	public int getTotalWeight()
	{
		return SelectVileWeaponMenu.vileWeaponCategories[0].Item2.FirstOrDefault((Weapon w) => w.type == cannon).vileWeight
		+ SelectVileWeaponMenu.vileWeaponCategories[1].Item2.FirstOrDefault((Weapon w) => w.type == vulcan).vileWeight
		+ SelectVileWeaponMenu.vileWeaponCategories[2].Item2.FirstOrDefault((Weapon w) => w.type == missile).vileWeight
		+ SelectVileWeaponMenu.vileWeaponCategories[3].Item2.FirstOrDefault((Weapon w) => w.type == rocketPunch).vileWeight
		+ SelectVileWeaponMenu.vileWeaponCategories[4].Item2.FirstOrDefault((Weapon w) => w.type == napalm).vileWeight
		+ SelectVileWeaponMenu.vileWeaponCategories[5].Item2.FirstOrDefault((Weapon w) => w.type == ball).vileWeight
		+ SelectVileWeaponMenu.vileWeaponCategories[6].Item2.FirstOrDefault((Weapon w) => w.type == cutter).vileWeight
		+ SelectVileWeaponMenu.vileWeaponCategories[7].Item2.FirstOrDefault((Weapon w) => w.type == flamethrower).vileWeight
		+ SelectVileWeaponMenu.vileWeaponCategories[8].Item2.FirstOrDefault((Weapon w) => w.type == laser).vileWeight
		+ SelectVileWeaponMenu.vileWeaponCategories[9].Item2.FirstOrDefault((Weapon w) => w.type == body).vileWeight
		+ SelectVileWeaponMenu.vileWeaponCategories[10].Item2.FirstOrDefault((Weapon w) => w.type == core).vileWeight
		+ SelectVileWeaponMenu.vileWeaponCategories[11].Item2.FirstOrDefault((Weapon w) => w.type == ride).vileWeight;
	}

	private bool inRange(int weaponNum, int min = -1, int max = 2)
	{
		if (weaponNum >= min)
		{
			return weaponNum <= max;
		}
		return false;
	}
}
