namespace MMXOnline;

public class FlamethrowerState : CharState
{
	public float shootTime;

	public Point shootPOI = new Point(-1f, -1f);

	public FlamethrowerState(string transitionSprite = "")
		: base("flamethrower", "", "", transitionSprite)
	{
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
				character.changeState(new Fall(), forceChange: true);
				return;
			}
			shootTime = 0f;
			character.playSound("flamethrower");
			new FlamethrowerProj(base.player.vileFlamethrowerWeapon, character.getPOIPos(shootPOI), character.xDir, base.player, base.player.getNextActorNetId(), sendRpc: true);
		}
		if (character.loopCount > 4 || base.player.input.isPressed("special1", base.player))
		{
			character.changeState(new Fall(), forceChange: true);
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
