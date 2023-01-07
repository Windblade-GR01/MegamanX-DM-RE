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
	public byte mode;
	[ProtoMember (13)]
	public byte ex1;
	[ProtoMember (14)]
	public byte ex2;

	public const int maxWeight = 32;

	public List<Weapon> getWeaponsFromLoadout(bool includeMech) {
		List<Weapon> weapons = new List<Weapon>();
		//weapons.Add(new VileWeaponSystem());

		if (includeMech) {
			weapons.Add(new MechMenuWeapon((VileMechMenuType)0));
			weapons = Helpers.sortWeapons(weapons, Options.main.weaponOrderingVile);
		}

		return weapons;
	}

	public Weapon getWeaponById(int arg) {
		if (arg == (int)VileWeaponIds.none) {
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
	// Stun Shots
	StunShot,
	// Misile
	HumerusCrush,
	PopcornDemon,
	// R.Punch
	GoGetterRight,
	SpoiledBrat,
	InfinityGig,
	// Cutter
	QuickHomesick,
	ParasiteSword,
	MaroonedTomahawk,
	// Naplam
	RumblingBang,
	FireGrenade,
	SplashHit,
	// Ball
	AirBombs,
	StunBalls,
	PeaceOutRoller,
	// Flamethrower
	WildHorseKick,
	SeaDragonRage,
	DragonsWrath,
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