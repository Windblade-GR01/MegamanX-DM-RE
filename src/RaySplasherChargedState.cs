namespace MMXOnline;

public class RaySplasherChargedState : CharState
{
	private bool fired;

	public RaySplasherChargedState()
		: base("point_up", "", "", "")
	{
		superArmor = true;
	}

	public override void update()
	{
		base.update();
		if (character.frameIndex >= 3 && !fired)
		{
			fired = true;
			RaySplasherTurret turret = new RaySplasherTurret(character.getShootPos(), base.player, character.xDir, base.player.getNextActorNetId(), character.ownedByLocalPlayer, rpc: true);
			base.player.turrets.Add(turret);
			if (base.player.turrets.Count > 1)
			{
				base.player.turrets[0].destroySelf();
			}
		}
		if (stateTime > 0.5f)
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
