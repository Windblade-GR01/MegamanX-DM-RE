namespace MMXOnline;

public enum ArmorId {
	None = 0,
	Light = 1,
	Giga = 2,
	Max = 3,
	Force = 4,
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
	HalfPowerNova,
	ForceNovaStrike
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
	ForceNovaStrike,
	EnemyTracer,
	Gadoken,
	GangarunLauncher,
	VileCore,
	VileRideCore,
	VileWeaponSystem,
	vileSharpnel = 248
}

public enum NewProjIds {
	AZBuster,
	VileSharpnel = 1000,
	SelfDmg = 1100,
	FireWaveWater,
	FireWaveWaterCharged,
	BubbleSplashShield,
	MegaCrush,
	MegaCrushOverclock,
	ForceNovaStrike,
	MegaCrushPull,
	EnemyTracer,
	EnemyTracerOverclock,
	Gadoken,
	GadokenOverclock,
	Koryuken,
	BusterXtr2,
	BusterStockProj,
	BusterForcePlasmaProj,
	BusterForcePlasmaHit,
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
