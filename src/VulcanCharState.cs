namespace MMXOnline;

public class VulcanCharState : CharState
{
	private bool isCrouch;

	public VulcanCharState(bool isCrouch)
		: base(isCrouch ? "crouch_shoot" : "idle_shoot", "", "", "")
	{
		this.isCrouch = isCrouch;
	}

	public override void update()
	{
		base.update();
		if (isCrouch && !base.player.input.isHeld("down", base.player))
		{
			character.changeState(new Idle(), forceChange: true);
			return;
		}
		if (!base.player.input.isHeld("shoot", base.player) || !(base.player.weapon is Vulcan))
		{
			if (isCrouch)
			{
				character.changeState(new Crouch(transitionSprite = ""), forceChange: true);
			}
			else
			{
				character.changeState(new Idle(), forceChange: true);
			}
			return;
		}
		if (base.player.input.isHeld("left", base.player))
		{
			character.xDir = -1;
		}
		if (base.player.input.isHeld("right", base.player))
		{
			character.xDir = 1;
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}
}
