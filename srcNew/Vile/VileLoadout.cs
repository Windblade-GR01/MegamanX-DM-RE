using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class VileLoadoutEx {
	[ProtoMember (1)]
	public byte weaponsShootUp;
	[ProtoMember (2)]
	public byte weaponsShootDown;
	[ProtoMember (3)]
	public byte weaponsShootFoward;
	[ProtoMember (4)]
	public byte weaponsShootNormal;
	[ProtoMember (5)]
	public byte weaponsSpecialUp;
	[ProtoMember (6)]
	public byte weaponsSpecialDown;
	[ProtoMember (7)]
	public byte weaponsSpecialFoward;
	[ProtoMember (8)]
	public byte weaponsSpecialNormal;
	[ProtoMember (9)]
	public byte weaponsDashUp;
	[ProtoMember (10)]
	public byte weaponsDashDown;
	[ProtoMember (11)]
	public byte weaponsDashFoward;
	[ProtoMember (12)]
	public byte weaponsDashNormal;
	[ProtoMember (13)]
	public byte core;
	[ProtoMember (14)]
	public byte body;
	[ProtoMember (15)]
	public byte ride;
	[ProtoMember (16)]
	public byte ex1;
	[ProtoMember (17)]
	public byte ex2;
	[ProtoMember (18)]
	public bool hasDash;

	public List<Weapon> getWeaponsFromLoadout(bool includeMech) {
		List<Weapon> weapons = new List<Weapon>();

		// Vile custom weapon system.
		weapons.Add(new VileWeaponSystem(
			getWeaponsFromArray(getByteSubArray(2)),
			getWeaponsFromArray(getByteSubArray(0)),
			getWeaponsFromArray(getByteSubArray(1))
		));

		// Check for dash.
		hasDash = false;
		byte[] weaponBytes = getArrayOfBytes();
		for (int i = 0; i < 12; i++) {
			if (weaponBytes[i] == (byte)VileWeaponIds.DashJetPack) {
				hasDash = true;
				break;
			}
		}

		// Ride slot.
		if (includeMech) {
			weapons.Add(new MechMenuWeapon((VileMechMenuType)0));
			weapons = Helpers.sortWeapons(weapons, Options.main.weaponOrderingVile);
		}

		return weapons;
	}

	public static Weapon getWeaponById(int arg) {
		if (arg == (int)VileWeaponIds.none || arg >= (int)VileWeaponIds.DashJetPack) {
			return null;
		}
		// --------------------
		// Cannon
		else if (arg == (int)VileWeaponIds.FrontRunner) {
			return new VileCannon(VileCannonType.FrontRunner);
		}
		else if (arg == (int)VileWeaponIds.FatBoy) {
			return new VileCannon(VileCannonType.FatBoy);
		}
		else if (arg == (int)VileWeaponIds.LongshotGizmo) {
			return new VileCannon(VileCannonType.LongshotGizmo);
		}
		// --------------------
		// Vulcan
		else if (arg == (int)VileWeaponIds.CherryBlast) {
			return new Vulcan(VulcanType.CherryBlast);
		}
		else if (arg == (int)VileWeaponIds.BuckshotDance) {
			return new Vulcan(VulcanType.BuckshotDance);
		}
		else if (arg == (int)VileWeaponIds.DistanceNeedler) {
			return new Vulcan(VulcanType.DistanceNeedler);
		}
		// --------------------
		// Stun Shots
		else if (arg == (int)VileWeaponIds.StunShot) {
			return new VileMissile(VileMissileType.StunShot);
		}
		// --------------------
		// Misile
		else if (arg == (int)VileWeaponIds.HumerusCrush) {
			return new VileMissile(VileMissileType.HumerusCrush);
		}
		else if (arg == (int)VileWeaponIds.PopcornDemon) {
			return new VileMissile(VileMissileType.PopcornDemon);
		}
		// --------------------
		// R.Punch
		else if (arg == (int)VileWeaponIds.GoGetterRight) {
			return new RocketPunch(RocketPunchType.GoGetterRight);
		}
		else if (arg == (int)VileWeaponIds.SpoiledBrat) {
			return new RocketPunch(RocketPunchType.SpoiledBrat);
		}
		else if (arg == (int)VileWeaponIds.InfinityGig) {
			return new RocketPunch(RocketPunchType.InfinityGig);
		}
		// --------------------
		// Cutter
		else if (arg == (int)VileWeaponIds.QuickHomesick) {
			return new VileCutter(VileCutterType.QuickHomesick);
		}
		else if (arg == (int)VileWeaponIds.ParasiteSword) {
			return new VileCutter(VileCutterType.ParasiteSword);
		}
		else if (arg == (int)VileWeaponIds.MaroonedTomahawk) {
			return new VileCutter(VileCutterType.MaroonedTomahawk);
		}
		// --------------------
		// Naplam
		else if (arg == (int)VileWeaponIds.RumblingBang) {
			return new Napalm(NapalmType.RumblingBang);
		}
		else if (arg == (int)VileWeaponIds.FireGrenade) {
			return new Napalm(NapalmType.FireGrenade);
		}
		else if (arg == (int)VileWeaponIds.SplashHit) {
			return new Napalm(NapalmType.SplashHit);;
		}
		// --------------------
		// Ball
		else if (arg == (int)VileWeaponIds.AirBombs) {
			return new VileBall(VileBallType.AirBombs);
		}
		else if (arg == (int)VileWeaponIds.StunBalls) {
			return new VileBall(VileBallType.StunBalls);
		}
		else if (arg == (int)VileWeaponIds.PeaceOutRoller) {
			return new VileBall(VileBallType.PeaceOutRoller);
		}
		// --------------------
		// Flamethrower
		else if (arg == (int)VileWeaponIds.WildHorseKick) {
			return new VileFlamethrower(VileFlamethrowerType.WildHorseKick);
		}
		else if (arg == (int)VileWeaponIds.SeaDragonRage) {
			return new VileFlamethrower(VileFlamethrowerType.SeaDragonRage);
		}
		else if (arg == (int)VileWeaponIds.DragonsWrath) {
			return new VileFlamethrower(VileFlamethrowerType.DragonsWrath);
		}
		// --------------------
		// Other
		else if (arg == (int)VileWeaponIds.DashJetPack) {
			return null;
		}

		return null;
	}

	public static VileLoadoutEx createRandom() {
		return new VileLoadoutEx {
			weaponsShootUp = (byte)Helpers.randomRange(1, 24),
			weaponsShootDown = (byte)Helpers.randomRange(1, 24),
			weaponsShootFoward = (byte)Helpers.randomRange(1, 24),
			weaponsShootNormal = (byte)Helpers.randomRange(1, 24),
			weaponsSpecialUp = (byte)Helpers.randomRange(1, 24),
			weaponsSpecialDown = (byte)Helpers.randomRange(1, 24),
			weaponsSpecialFoward = (byte)Helpers.randomRange(1, 24),
			weaponsSpecialNormal = (byte)Helpers.randomRange(1, 24),
			weaponsDashUp = (byte)Helpers.randomRange(1, 24),
			weaponsDashDown = (byte)Helpers.randomRange(1, 24),
			weaponsDashFoward = (byte)Helpers.randomRange(1, 24),
			weaponsDashNormal = (byte)Helpers.randomRange(1, 24),
			core = (byte)Helpers.randomRange(0, 2),
			body = (byte)Helpers.randomRange(0, 2),
			ride = (byte)Helpers.randomRange(0, 3),
		};
	}

	public void validate() {
		// TODO: implement this.
	}

	public int getTotalWeight() {
		byte[] weaponBytes = getArrayOfBytes();
		int weight = 0;
		foreach (byte weaponByte in weaponBytes) {
			if (weaponByte > 0 && weaponByte < 26) {
				weight += getWeaponById(weaponByte).vileWeight;
			}
		}
		return weight;
	}

	public byte[] getArrayOfBytes() {
		return new byte[] {
			weaponsShootUp,
			weaponsShootDown,
			weaponsShootFoward,
			weaponsShootNormal,
			weaponsSpecialUp,
			weaponsSpecialDown,
			weaponsSpecialFoward,
			weaponsSpecialNormal,
			weaponsDashUp,
			weaponsDashDown,
			weaponsDashFoward,
			weaponsDashNormal,
			core,
			body,
			ride
		};
	}

	public byte[] getByteSubArray(int arg) {
		if (arg == 1) {
			return new byte[] {
				weaponsSpecialNormal,
				weaponsSpecialFoward,
				weaponsSpecialUp,
				weaponsSpecialDown
			};
		} else if (arg == 2) {
			return new byte[] {
				weaponsDashNormal,
				weaponsDashFoward,
				weaponsDashUp,
				weaponsDashDown
			};
		} else {
			return new byte[] {
				weaponsShootNormal,
				weaponsShootFoward,
				weaponsShootUp,
				weaponsShootDown
			};
		}
	}

	public Weapon[] getWeaponsFromArray(byte[] arg) {
		List<Weapon> weapons = new();
		foreach (byte weaponByte in arg) {
			weapons.Add(getWeaponById(weaponByte));
		}
		return weapons.ToArray();
	}
}

public enum VileWeaponIds {
	none,
	// Cannon
	FrontRunner,
	FatBoy,
	LongshotGizmo,
	// Vulcan
	CherryBlast,
	BuckshotDance,
	DistanceNeedler,
	// Misile
	HumerusCrush,
	PopcornDemon,
	// Stun Shots
	StunShot,
	// R.Punch
	GoGetterRight,
	SpoiledBrat,
	InfinityGig,
	// Cutter
	ParasiteSword,
	QuickHomesick,
	MaroonedTomahawk,
	// Flamethrower
	WildHorseKick,
	DragonsWrath,
	SeaDragonRage,
	// Naplam
	RumblingBang,
	FireGrenade,
	SplashHit,
	// Ball
	AirBombs,
	StunBalls,
	PeaceOutRoller,
	// Other
	DashJetPack,
}

public enum VileCoreIds {
	none,
	FrozenCastle,
	SpeedDevil,
	RideRF,
	NightOwl,
	AirBooster,
	RisingSpecter,
	NecroBurst,
	StraightNightmare,
}

public delegate Weapon generateVileWeaponFunct();

class VileDash : Weapon {
	public VileDash() {
		displayName = "Dash Module";
		vileWeight = 3;
		description = new string[] {
			"A backpack module that allows Vile",
			"to propel himself at high speeds"
		};
	}
	

}