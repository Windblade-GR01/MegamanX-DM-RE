namespace MMXOnline;

public class StraightNightmareAttack : CharState
{
	private bool shot;

	public VileLaser weapon;
	
	public StraightNightmareAttack(VileLaser weapon, bool grounded)
		: base(grounded ? "idle_shoot" : "cannon_air", "", "", "")
	{
		enterSound = "straightNightmareShoot";
		this.weapon = weapon;
	}

	public override void update()
	{
		base.update(); 
		airChecks();
		airMove();
		if (shot) { wallClimbCheck(); }

		if (character.sprite.name.Contains("cannon_air") && character.grounded) {
			character.changeSpriteFromName("idle_shoot", resetFrame: false);
			character.playSound("land", forcePlay: false, sendRpc: true);
		}
		if (!shot)
		{
			shot = true;
			shoot(character, weapon, false);
		}
		if (character.sprite.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public static void shoot(Character character, VileLaser weapon, bool inRide)
	{
		if (character.tryUseVileAmmo(weapon.getAmmoUsage(0)))
		{
			Point shootPos = character.pos.addxy(15 * character.xDir, -10f);
			if (!inRide) {
				shootPos = character.setCannonAim(new Point(1f, 0f));
			}
			new StraightNightmareProj(new VileLaser(VileLaserType.StraightNightmare), shootPos.addxy(-8 * character.xDir, 0f), character.xDir, character.player, character.player.getNextActorNetId(), sendRpc: true);
		}
	}
}
