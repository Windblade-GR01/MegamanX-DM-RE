
namespace MMXOnline;

public static class MaverickExtra {
	public static MaverickWeapon getMaverickWeaponByID(Player player, int maverickId)
	{
		return maverickId switch
		{
			1 => new ArmoredArmadilloWeapon(player),
			2 => new BoomerKuwangerWeapon(player),
			3 => new SparkMandrillWeapon(player),
			4 => new StormEagleWeapon(player),
			5 => new StingChameleonWeapon(player),
			6 => new ChillPenguinWeapon(player),
			7 => new LaunchOctopusWeapon(player),
			8 => new FlameMammothWeapon(player),
			14 => new OverdriveOstrichWeapon(player),
			12 => new WireSpongeWeapon(player),
			10 => new WheelGatorWeapon(player),
			16 => new BubbleCrabWeapon(player),
			11 => new FlameStagWeapon(player),
			15 => new MorphMothWeapon(player),
			9 => new MagnaCentipedeWeapon(player),
			13 => new CrystalSnailWeapon(player),
			_ => null, 
		};
	}
}