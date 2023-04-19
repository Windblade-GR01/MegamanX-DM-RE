namespace MMXOnline;

public class GenmuState : CharState
{
	private bool fired;

	public GenmuState()
		: base("genmu", "", "", "")
	{
	}

	public override void update()
	{
		base.update();
		if (character.frameIndex >= 8 && !fired)
		{
			fired = true;
			character.playSound("saberShot", forcePlay: false, sendRpc: true);
			character.playSound("GenmureiX5", forcePlay: false, sendRpc: true);
			new GenmuProj(
				new Genmu(),
				character.pos.addxy(20 * character.xDir, -20f * character.getYMod()),
				character.xDir, 0,
				base.player,
				base.player.getNextActorNetId(),
				rpc: true
			);
			new GenmuProj(
				new Genmu(),
				character.pos.addxy(20 * character.xDir, 25f * character.getYMod()),
				character.xDir, 1,
				base.player,
				base.player.getNextActorNetId(),
				rpc: true
			);
		}
		if (character.isAnimOver())
		{
			if (character.grounded)
			{
				character.changeState(new Idle(), forceChange: true);
			}
			else
			{
				character.changeState(new Fall(), forceChange: true);
			}
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.turnToInput(player.input, player);
	}
}
