namespace MMXOnline;

public class GigaCrushCharState : CharState
{
	private GigaCrushProj proj;

	private bool fired;

	public GigaCrushCharState()
		: base("gigacrush", "", "", "")
	{
		invincible = true;
	}

	public override void update()
	{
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
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		base.player.character.useGravity = false;
		base.player.character.vel.y = 0f;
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
