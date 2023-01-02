namespace MMXOnline;

public class StraightNightmareAttack : CharState
{
	private bool shot;

	public StraightNightmareAttack()
		: base("idle_shoot", "", "", "")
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
		Point poi = character.getCenterPos();
		if (!character.sprite.getCurrentFrame().POIs.IsNullOrEmpty())
		{
			poi = character.sprite.getCurrentFrame().POIs[0];
			poi.x *= character.xDir;
			poi = character.pos.add(poi);
		}
		if (character.tryUseVileAmmo(character.player.vileLaserWeapon.getAmmoUsage(0)))
		{
			new StraightNightmareProj(new VileLaser(VileLaserType.StraightNightmare), poi.addxy(-8 * character.xDir, 0f), character.xDir, character.player, character.player.getNextActorNetId(), sendRpc: true);
		}
	}
}
