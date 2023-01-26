namespace MMXOnline;

public class StraightNightmareAttack : CharState
{
	private bool shot;

	public StraightNightmareAttack(bool grounded)
		: base(grounded ? "idle_shoot" : "cannon_air", "", "", "")
	{
		enterSound = "straightNightmareShoot";
	}

	public override void update()
	{
		base.update();
		if (!shot)
		{
			shot = true;
			shoot(character);
		}
		if (character.sprite.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public static void shoot(Character character)
	{
		if (character.tryUseVileAmmo(character.player.vileLaserWeapon.getAmmoUsage(0)))
		{
			Point shootPos = character.setCannonAim(new Point(1f, 0f));
			new StraightNightmareProj(new VileLaser(VileLaserType.StraightNightmare), shootPos.addxy(-8 * character.xDir, 0f), character.xDir, character.player, character.player.getNextActorNetId(), sendRpc: true);
		}
	}
}
