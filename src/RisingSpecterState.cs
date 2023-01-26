namespace MMXOnline;

public class RisingSpecterState : CharState
{
	private bool shot;

	public Anim muzzle;

	private bool grounded;

	public RisingSpecterState(bool grounded)
		: base(grounded ? "idle_shoot" : "fall", "", "", "")
	{
		this.grounded = grounded;
	}

	public override void update()
	{
		base.update();
		if (!grounded)
		{
			if (!character.grounded)
			{
				stateTime = 0f;
				return;
			}
			character.changeSpriteFromName("idle_shoot", resetFrame: true);
			grounded = true;
			return;
		}
		if (!shot)
		{
			shot = true;
			shoot(character);
		}
		if (stateTime > 0.5f)
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public void shoot(Character character)
	{
		Point shootPos = character.setCannonAim(new Point(1.5f, -1f));
		if (character.tryUseVileAmmo(character.player.vileLaserWeapon.getAmmoUsage(0)))
		{
			new RisingSpecterProj(new VileLaser(VileLaserType.RisingSpecter), shootPos, character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
			character.playSound("risingSpecter", forcePlay: false, sendRpc: true);
		}
	}
}
