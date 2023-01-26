namespace MMXOnline;

public class NecroBurstAttack : CharState
{
	private bool shot;

	public NecroBurstAttack(bool grounded)
		: base(grounded ? "idle_shoot" : "cannon_air", "", "", "")
	{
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
			new NecroBurstProj(new VileLaser(VileLaserType.NecroBurst), shootPos, character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
			character.playSound("necroburst", forcePlay: false, sendRpc: true);
		}
	}
}
