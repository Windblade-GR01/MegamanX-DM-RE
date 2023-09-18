namespace MMXOnline;

public class GravityWellChargedState : CharState
{
	private bool fired;

	public GravityWellChargedState() : base(
		"point_up", "", "", ""
	) {
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (character.frameIndex >= 3 && !fired)
		{
			fired = true;
			stateTime = 0f;
			character.chargedGravityWell = new GravityWellProjCharged(base.player.weapon, character.getShootPos(), 1, (!base.player.input.isHeld("down", base.player)) ? 1 : (-1), base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (stateTime > 0.65f)
		{
			character.changeState(new Idle());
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
