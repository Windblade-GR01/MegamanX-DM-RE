namespace MMXOnline;

public class RisingSpecterState : CharState
{
	private bool shot;

	public Anim muzzle;

	public VileLaser weapon;

	public RisingSpecterState(VileLaser weapon)
		: base("idle_shoot_updiag", "", "", "")
	{
		this.weapon = weapon;
	}

	public override void update()
	{
		base.update();
		if (!shot)
		{
			shot = true;
			shoot(character, weapon, false);
		}
		if (stateTime > 0.5f)
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public static void shoot(Character character, VileLaser weapon, bool inRide)
	{
		Point poi = character.pos.addxy(15 * character.xDir, -10f);
		int xDir = character.getShootXDir();
		if (!inRide && !character.sprite.getCurrentFrame().POIs.IsNullOrEmpty())
		{
			poi = character.sprite.getCurrentFrame().POIs[0];
			poi.x *= xDir;
			poi = character.pos.add(poi);
		}
		if (character.tryUseVileAmmo(weapon.getAmmoUsage(0)))
		{
			new RisingSpecterProj(new VileLaser(VileLaserType.RisingSpecter), poi, xDir, character.player, character.player.getNextActorNetId(), rpc: true);
			character.playSound("risingSpecter", forcePlay: false, sendRpc: true);
		}
	}
}
