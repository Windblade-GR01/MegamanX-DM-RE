namespace MMXOnline;

public class UpDash : CharState
{
	public float dashTime;

	public string initialDashButton;

	private bool once;

	public UpDash(string initialDashButton)
		: base("up_dash", "up_dash_shoot")
	{
		this.initialDashButton = initialDashButton;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.isDashing = true;
		character.useGravity = false;
		character.vel = new Point(0f, -4f);
		character.dashedInAir++;
		character.lastAirDashWasSide = false;
		character.frameSpeed = 2f;
	}

	public override void onExit(CharState newState)
	{
		character.useGravity = true;
		character.vel.y = 0f;
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		if (!base.player.input.isHeld(initialDashButton, base.player))
		{
			character.changeState(new Fall());
			return;
		}
		if (!once)
		{
			once = true;
			character.vel = new Point(0f, -250f);
			new Anim(character.pos.addxy(0f, -10f), "dash_sparks_up", character.xDir, base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
			character.playSound("dash", forcePlay: false, sendRpc: true);
		}
		dashTime += Global.spf;
		float maxDashTime = 0.4f;
		if (character.isUnderwater())
		{
			maxDashTime *= 1.5f;
		}
		if (dashTime > maxDashTime)
		{
			character.changeState(new Fall());
		}
	}
}
