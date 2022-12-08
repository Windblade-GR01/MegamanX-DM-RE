namespace MMXOnline;

public class RisingSpecterState : CharState
{
	private bool shot;

	public Anim muzzle;

	public RisingSpecterState()
		: base("idle_shoot_updiag", "", "", "")
	{
	}

	public override void update()
	{
		base.update();
		if (!shot)
		{
			shot = true;
			shoot(character, false);
		}
		if (stateTime > 0.5f)
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public static void shoot(Character character, bool inRide)
	{
		Point poi = character.pos.addxy(15 * character.xDir, -10f);
		int xDir = character.getShootXDir();
		if (!inRide && !character.sprite.getCurrentFrame().POIs.IsNullOrEmpty())
		{
			poi = character.sprite.getCurrentFrame().POIs[0];
			poi.x *= xDir;
			poi = character.pos.add(poi);
		}
		if (character.tryUseVileAmmo(character.player.vileLaserWeapon.getAmmoUsage(0)))
		{
			new RisingSpecterProj(new VileLaser(VileLaserType.RisingSpecter), poi, xDir, character.player, character.player.getNextActorNetId(), rpc: true);
			character.playSound("risingSpecter", forcePlay: false, sendRpc: true);
		}
	}
}
