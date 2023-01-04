using System;
using System.Collections.Generic;
using ProtoBuf;

namespace MMXOnline;

public class VileLoadoutEx {
	public int weaponsShootUp;
	public int weaponsShootDown;
	public int weaponsShootFoward;
	public int weaponsShootNormal;
	public int weaponsSpecialUp;
	public int weaponsSpecialDown;
	public int weaponsSpecialFoward;
	public int weaponsSpecialNormal;
	public int weaponsDashUp;
	public int weaponsDashDown;
	public int weaponsDashFoward;
	public int weaponsDashNormal;


	public Weapon[] extra = new Weapon[4];
	public int core = 0;

	public const int maxWeight = 32;

	public List<Weapon> getWeaponsFromLoadout(bool includeMech) {
		List<Weapon> weapons = new List<Weapon>();

		if (includeMech) {
			weapons.Add(new MechMenuWeapon((VileMechMenuType)0));
			weapons = Helpers.sortWeapons(weapons, Options.main.weaponOrderingVile);
		}

		return weapons;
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
