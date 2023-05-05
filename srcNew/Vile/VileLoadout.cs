using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MMXOnline;

[ProtoContract]
public class VileLoadoutEx {
	[ProtoMember(1)]
	public byte weaponsShootUp;
	[ProtoMember(2)]
	public byte weaponsShootDown;
	[ProtoMember(3)]
	public byte weaponsShootFoward;
	[ProtoMember(4)]
	public byte weaponsShootNormal;
	[ProtoMember(5)]
	public byte weaponsSpecialUp;
	[ProtoMember(6)]
	public byte weaponsSpecialDown;
	[ProtoMember(7)]
	public byte weaponsSpecialFoward;
	[ProtoMember(8)]
	public byte weaponsSpecialNormal;
	[ProtoMember(9)]
	public byte weaponsDashUp;
	[ProtoMember(10)]
	public byte weaponsDashDown;
	[ProtoMember(11)]
	public byte weaponsDashFoward;
	[ProtoMember(12)]
	public byte weaponsDashNormal;
	[ProtoMember(13)]
	public byte core;
	[ProtoMember(14)]
	public byte body;
	[ProtoMember(15)]
	public byte ride;
	[ProtoMember(16)]
	public byte rideWeapon1;
	[ProtoMember(17)]
	public byte rideWeapon2;
	[ProtoMember(18)]
	public byte ex1;
	[ProtoMember(19)]
	public byte ex2;
	[ProtoMember(20)]
	public byte ex3;
	[ProtoMember(21)]
	public bool hasDash;

	public string dashInput = "dash";

	public List<Weapon> getWeaponsFromLoadout(bool includeMech) {
		List<Weapon> weapons = new List<Weapon>();

		// Vile custom weapon system.
		var wps = new VileWeaponSystem(
			getWeaponsFromArray(getByteSubArray(2), "dash"),
			getWeaponsFromArray(getByteSubArray(0), "shoot"),
			getWeaponsFromArray(getByteSubArray(1), "special1")
		);
		weapons.Add(wps);

		// Check for dash.
		string[] dashButtons = { "shoot", "special1", "dash" };
		hasDash = false;
		byte[] weaponBytes = getArrayOfWeapons();
		for (int i = 0; i < 12; i++) {
			if (weaponBytes[i] == (byte)VileWeaponIds.DashJetPack) {
				hasDash = true;
				dashInput = dashButtons[i / 4];
				break;
			}
		}

		// Ride slot.
		if (includeMech && core != 2) {
			weapons.Add(new MechMenuWeapon((VileMechMenuType)0));
			weapons = Helpers.sortWeapons(weapons, Options.main.weaponOrderingVile);
		}

		// Grappler stuff.
		if (core == 2) {
			if (body == 0) {
				wps.extraWeapons.Add(new CrimsonPhantomWeapon());
			}
			//wps.extraWeapons.Add(new VileGrabWeapon());
		}

		return weapons;
	}

	public void getRideWeapons(Weapon[] vileRideWeapon) {
		vileRideWeapon[0] = getWeaponById(rideWeapon1);
		vileRideWeapon[1] = getWeaponById(rideWeapon2);
	}

	public static Weapon getWeaponById(int arg, string button = null) {
		if (arg == (int)VileWeaponIds.none || arg >= (int)VileWeaponIds.EnumEnd) {
			return null;
		}
		// --------------------
		// Cannon
		else if (arg == (int)VileWeaponIds.FrontRunner) {
			return new VileCannon(VileCannonType.FrontRunner);
		} else if (arg == (int)VileWeaponIds.FatBoy) {
			return new VileCannon(VileCannonType.FatBoy);
		} else if (arg == (int)VileWeaponIds.LongshotGizmo) {
			return new VileCannon(VileCannonType.LongshotGizmo);
		}
		// --------------------
		// Vulcan
		else if (arg == (int)VileWeaponIds.CherryBlast) {
			return new Vulcan(VulcanType.CherryBlast, button);
		} else if (arg == (int)VileWeaponIds.BuckshotDance) {
			return new Vulcan(VulcanType.BuckshotDance, button);
		} else if (arg == (int)VileWeaponIds.DistanceNeedler) {
			return new Vulcan(VulcanType.DistanceNeedler, button);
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
		} else if (arg == (int)VileWeaponIds.PopcornDemon) {
			return new VileMissile(VileMissileType.PopcornDemon);
		}
		// --------------------
		// R.Punch
		else if (arg == (int)VileWeaponIds.GoGetterRight) {
			return new RocketPunch(RocketPunchType.GoGetterRight);
		} else if (arg == (int)VileWeaponIds.SpoiledBrat) {
			return new RocketPunch(RocketPunchType.SpoiledBrat);
		} else if (arg == (int)VileWeaponIds.InfinityGig) {
			return new RocketPunch(RocketPunchType.InfinityGig);
		}
		// --------------------
		// Cutter
		else if (arg == (int)VileWeaponIds.QuickHomesick) {
			return new VileCutter(VileCutterType.QuickHomesick);
		} else if (arg == (int)VileWeaponIds.ParasiteSword) {
			return new VileCutter(VileCutterType.ParasiteSword);
		} else if (arg == (int)VileWeaponIds.MaroonedTomahawk) {
			return new VileCutter(VileCutterType.MaroonedTomahawk);
		}
		// --------------------
		// Naplam
		else if (arg == (int)VileWeaponIds.RumblingBang) {
			return new Napalm(NapalmType.RumblingBang);
		} else if (arg == (int)VileWeaponIds.FireGrenade) {
			return new Napalm(NapalmType.FireGrenade);
		} else if (arg == (int)VileWeaponIds.SplashHit) {
			return new Napalm(NapalmType.SplashHit); ;
		}
		// --------------------
		// Ball
		else if (arg == (int)VileWeaponIds.AirBombs) {
			return new VileBall(VileBallType.AirBombs, button);
		} else if (arg == (int)VileWeaponIds.StunBalls) {
			return new VileBall(VileBallType.StunBalls, button);
		} else if (arg == (int)VileWeaponIds.PeaceOutRoller) {
			return new VileBall(VileBallType.PeaceOutRoller, button);
		}
		// --------------------
		// Flamethrower
		else if (arg == (int)VileWeaponIds.WildHorseKick) {
			return new VileFlamethrower(VileFlamethrowerType.WildHorseKick, button);
		} else if (arg == (int)VileWeaponIds.SeaDragonRage) {
			return new VileFlamethrower(VileFlamethrowerType.SeaDragonRage, button);
		} else if (arg == (int)VileWeaponIds.DragonsWrath) {
			return new VileFlamethrower(VileFlamethrowerType.DragonsWrath, button);
		}
		// --------------------
		// Other
		else if (arg == (int)VileWeaponIds.DashJetPack) {
			var retVal = new VileDash();
			if (button != null) {
				retVal.button = button;
			}
			return retVal;
		}
		else if (arg == (int)VileWeaponIds.CrimsonPhantom) {
			return new CrimsonPhantomWeapon();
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
			rideWeapon1 = (byte)Helpers.randomRange(1, 24),
			rideWeapon2 = (byte)Helpers.randomRange(1, 24),
			core = (byte)Helpers.randomRange(0, 2),
			body = (byte)Helpers.randomRange(0, 2),
			ride = (byte)Helpers.randomRange(0, 3),
		};
	}

	public void validate() {
		if (getTotalWeight() == 0 || getTotalWeight() > Player.getMaxWeight(core, body)) {
			Options.main.vileLoadout.weaponsShootUp = weaponsShootUp = 0;
			Options.main.vileLoadout.weaponsShootDown = weaponsShootDown = (int)VileWeaponIds.AirBombs;
			Options.main.vileLoadout.weaponsShootFoward = weaponsShootFoward = 0;
			Options.main.vileLoadout.weaponsShootNormal = weaponsShootNormal = (int)VileWeaponIds.CherryBlast;
			Options.main.vileLoadout.weaponsSpecialUp = weaponsSpecialUp = 0;
			Options.main.vileLoadout.weaponsSpecialDown = weaponsSpecialDown = (int)VileWeaponIds.RumblingBang;
			Options.main.vileLoadout.weaponsSpecialFoward = weaponsSpecialFoward = (int)VileWeaponIds.GoGetterRight;
			Options.main.vileLoadout.weaponsSpecialNormal = weaponsSpecialNormal = (int)VileWeaponIds.StunShot;
			Options.main.vileLoadout.weaponsDashUp = weaponsDashUp = 0;
			Options.main.vileLoadout.weaponsDashDown = weaponsDashDown = 0;
			Options.main.vileLoadout.weaponsDashFoward = weaponsDashFoward = 0;
			Options.main.vileLoadout.weaponsDashNormal = weaponsDashNormal = (int)VileWeaponIds.DashJetPack;
			Options.main.vileLoadout.core = core = 0;
			Options.main.vileLoadout.body = body = 0;
			Options.main.vileLoadout.core = rideWeapon1 = (int)VileWeaponIds.StunShot;;
			Options.main.vileLoadout.core = rideWeapon2 = (int)VileWeaponIds.RumblingBang;;
		}
		if (ride > 3) {
			Options.main.vileLoadout.ride = ride = 0;
		}
	}

	public int getTotalWeight() {
		byte[] weaponBytes = getArrayOfWeapons();
		int weight = 0;
		foreach (byte weaponByte in weaponBytes) {
			if (weaponByte > 0 && weaponByte < 26) {
				weight += getWeaponById(weaponByte).vileWeight;
			}
		}
		return weight;
	}

	public byte[] getArrayOfWeapons() {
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
			weaponsDashNormal
		};
	}

	public byte[] getArrayOfExWP() {
		return new byte[] {
			ex1,
			ex2,
			ex3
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

	public Weapon[] getWeaponsFromArray(byte[] arg, string button = null) {
		List<Weapon> weapons = new();
		foreach (byte weaponByte in arg) {
			weapons.Add(getWeaponById(weaponByte, button));
		}
		return weapons.ToArray();
	}

	public static Weapon getModuleById(int arg, bool isLoadout = false) {
		if (arg == (int)VileModuleIds.none) {
			return null;
		}
		// --------------------
		// Weapons
		else if (arg == (int)VileModuleIds.NecroBurst) {
			return new VileLaser(VileLaserType.NecroBurst);
		}
		else if (arg == (int)VileModuleIds.RisingSpecter) {
			return new VileLaser(VileLaserType.RisingSpecter);
		}
		else if (arg == (int)VileModuleIds.StraightNightmare) {
			return new VileLaser(VileLaserType.StraightNightmare);
		}
		else if (arg == (int)VileModuleIds.HexaInvolute) {
			return new HexaInvoluteWeapon();
		}
		// --------------------
		// Armor
		else if (arg == (int)VileModuleIds.FrozenCastle) {
			if (!isLoadout) { return null; }
			return new FrozenCastle();
		}
		else if (arg == (int)VileModuleIds.InfernalCapacity) {
			if (!isLoadout) { return null; }
			return new InfernalCapacity();
		}
		else if (arg == (int)VileModuleIds.ThundergodRage) {
			if (!isLoadout) { return null; }
			return new ThundergodRage();
		}
		else if (arg == (int)VileModuleIds.PhoenixFlame) {
			if (!isLoadout) { return null; }
			return new PhoenixFlame();
		}
		// --------------------
		// Legs
		else if (arg == (int)VileModuleIds.SpeedDevil) {
			if (!isLoadout) { return null; }
			return new SpeedDevil();
		}
		else if (arg == (int)VileModuleIds.ShiningSpark) {
			if (!isLoadout) { return null; }
			return new ShiningSpark();
		}
		else if (arg == (int)VileModuleIds.DemonImpulse) {
			if (!isLoadout) { return null; }
			return new DemonImpulse();
		}
		else if (arg == (int)VileModuleIds.GlacialBeast) {
			if (!isLoadout) { return null; }
			return new GlacialBeast();
		}
		// --------------------
		// Etc
		else if (arg == (int)VileModuleIds.NightOwl) {
			if (!isLoadout) { return null; }
			return new NightOwl();
		}
		return null;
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
	CrimsonPhantom,
	// Counter
	EnumEnd,
}

public enum VileModuleIds {
	none,
	// Weapons
	NecroBurst = 1,
	RisingSpecter,
	StraightNightmare,
	HexaInvolute,

	// Boots
	SpeedDevil = 9,
	ShiningSpark,
	DemonImpulse,
	GlacialBeast,

	// Armor
	FrozenCastle = 17,
	ThundergodRage,
	InfernalCapacity,
	PhoenixFlame,

	// Other
	NightOwl = 25,
	AirBooster,

	// Max Value
	MaxValue = 33
}

public delegate Weapon generateVileWeaponFunct();