namespace MMXOnline;

public class RisingSpecterState : CharState
{
	private bool shot;

	public Anim muzzle;

	public VileLaser weapon;

	bool grounded;

	public RisingSpecterState(VileLaser weapon, bool grounded)
		: base(grounded ? "idle_shoot" : "cannon_air", "", "", "")
	{
		this.weapon = weapon;
		this.grounded = grounded;
		isVileAttack = true;
	}

	public override void update()
	{
		base.update();
		if (!character.grounded) {
			airChecks();
			airMove(); 
			if (shot) { wallClimbCheck(); }
		}
		if (!grounded && character.grounded) {
			grounded = true;
			character.changeSpriteFromName("idle_shoot", resetFrame: false);
			character.setCannonAim(new Point(1.5f, -1f));
			character.playSound("land", forcePlay: false, sendRpc: true);
		}
		if (!shot)
		{
			shot = true;
			shoot(character, weapon, false);
		}
		if (stateTime > 0.5f)
		{
			character.changeToIdleOrFall();
		}
	}

	public static void shoot(Character character, VileLaser weapon, bool inRide)
	{
		Point shootPos = character.pos.addxy(15 * character.xDir, -10f);
		if (!inRide)
		{
			shootPos = character.setCannonAim(new Point(1.5f, -1f));
		}
		if (character.tryUseVileAmmo(weapon.getAmmoUsage(0)))
		{
			new RisingSpecterProj(new VileLaser(VileLaserType.RisingSpecter), shootPos, character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
			character.playSound("risingSpecter", forcePlay: false, sendRpc: true);
		}
	}
}
