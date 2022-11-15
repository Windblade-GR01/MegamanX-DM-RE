namespace MMXOnline;

public class GigaCrushCharState : CharState
{
	private GigaCrushProj proj;

	private bool fired;
	
	Point moveDir = new(0, -20);

	public GigaCrushCharState()
		: base("gigacrush", "", "", "")
	{
		invincible = true;
	}

	public override void update()
	{
		character.subTankCooldown = Character.subTankCooldownMax;
		base.update();
		if (character.frameIndex == 4 && !fired)
		{
			fired = true;
			proj = new GigaCrushProj(new GigaCrush(), character.getCenterPos(), character.xDir, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (character.sprite.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}

		if (stateTime <= 1.6) {
			character.vel.x = moveDir.x * (1f - stateTime / 1.6f);
			character.vel.y = moveDir.y * (1f - stateTime / 1.6f);
		} else {
			character.vel.x = 0;
			character.vel.y = 0;
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		base.player.character.useGravity = false;
		base.player.character.vel.y = 0f;
		moveDir.x = 10 * base.player.character.xDir;

		if (player.input.isHeld("left", base.player)) {
			moveDir.x = -40f;
			moveDir.y = 0;
		} else if (player.input.isHeld("right", base.player)) {
			moveDir.x = 40f;
			moveDir.y = 0;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		base.player.character.useGravity = true;
		if (proj != null && !proj.destroyed)
		{
			proj.destroySelf();
		}
	}
}
