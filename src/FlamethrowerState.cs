namespace MMXOnline;

public class FlamethrowerState : CharState
{
	public float shootTime;

	public Point shootPOI = new Point(-1f, -1f);

	public VileFlamethrower weapon;

	public FlamethrowerState(VileFlamethrower weapon, string transitionSprite = "")
		: base("flamethrower", "", "", transitionSprite)
	{
		this.weapon = weapon;
	}

	public override void update()
	{
		base.update();
		character.turnToInput(base.player.input, base.player);
		shootTime += Global.spf;
		if (shootTime > 0.06f)
		{
			if (!character.tryUseVileAmmo(2f))
			{
				character.changeToIdleOrFall();
				return;
			}
			shootTime = 0f;
			character.playSound("flamethrower");
			new FlamethrowerProj(weapon, character.getPOIPos(shootPOI), character.xDir, base.player, base.player.getNextActorNetId(), sendRpc: true);
		}
		if (character.loopCount > 4 || base.player.input.isPressed("special1", base.player))
		{
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.useGravity = false;
		character.vel = default(Point);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
	}
}
