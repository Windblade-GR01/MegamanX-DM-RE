namespace MMXOnline;

public class NovaStrikeSeraph : Weapon
{
	public static int exAmmo = 28;
	public static int minimumAmmo = 16;

	public float ammoUsage {
		get { return getAmmoUsage(0); }
	}

	public NovaStrikeSeraph(Player player)
	{
		damager = new Damager(player, 2, 4, 0.5f);
		if (player?.character != null) {
			if (player.character.specialState == (int)SpecialStateIds.FullPowerNova) {
				damager.damage = 4;
				damager.flinch = 26;
			}
			else if (player.character.specialState == (int)SpecialStateIds.HalfPowerNova) {
				damager.damage = 3;
				damager.flinch = 13;
			}
		}
		rateOfFire = 1.5f;
		index = 35;
		weaponBarBaseIndex = 42;
		weaponBarIndex = 36;
		weaponSlotIndex = 95;
		killFeedIndex = 104;
		ammo = 16f;
		maxAmmo = 32f;
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		setAttackState(player);
	}

	public void setAttackState(Player player) {
		if (!player.character.ownedByLocalPlayer) {
			return;
		}
		int novaPower = 1;
		if (ammo >= NovaStrikeSeraph.exAmmo) { novaPower = 2; }
		if (ammo < NovaStrikeSeraph.minimumAmmo) {novaPower = 0; }
		player.character.changeState(new NovaStrikeSeraphState(novaPower), forceChange: true);
	}

	public override float getAmmoUsage(int chargeLevel)
	{
		if (ammo >= minimumAmmo) {
			return minimumAmmo;
		}
		return 0;
	}

	public override bool canShoot(int chargeLevel, Player player)
	{
		return true;
	}
}
