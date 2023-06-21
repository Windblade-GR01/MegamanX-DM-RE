namespace MMXOnline;

public enum ArmorId {
	None = 0,
	Light = 1,
	Giga = 2,
	Max = 3,
	Xtreme = 14
}

public enum ArmorP {
	Boots = 0,
	Body = 1,
	Helm = 2,
	Arm = 3,
}

public enum SpecialStateIds {
	None,
	XtremeDash,
	VileDodge,
	AxlRoll,
	ZeroGravityRoll,
	FullPowerNova,
	HalfPowerNova
}

public static class ArmorParts {
	public static string[] name = {
		"Leg",
		"Body",
		"Helm",
		"Arm"
	};
}

public enum NewWeaponIds {
	MegaCrush = 200,
	EnemyTracer,
	Gadoken,
	GangarunLauncher,
	VileCore,
	VileRideCore,
	VileWeaponSystem,
	vileSharpnel = 248
}

public enum NewProjIds {
	VileSharpnel = 1000,
	SelfDmg = 1100,
	FireWaveWater,
	FireWaveWaterCharged,
	MegaCrush,
	MegaCrushOverclock,
	MegaCrushPull,
	EnemyTracer,
	EnemyTracerOverclock,
	Gadoken,
	GadokenOverclock,
	Koryuken,
	BusterXtr2,
	X3Saber,
	ZSaberSpin,
	AwakenedZeroSaber,
	ZBuster1k,
	ZBuster2k,
	ZBuster3k,
	MaverickZeroRock,
	VoltTornadoMK2,
	DoubleBullet,
	CurseBullet,
	SpreadShot,
	VileMK2GrabDrain,
	RideStomp,
	GatorStomp,
	SnowRiderProj,
	HeadGunnerMissile,
}