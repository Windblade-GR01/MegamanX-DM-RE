namespace MMXOnline;

public class DropKickState : CharState
{
	private bool once;

	private float stuckTime;

	public DropKickState()
		: base("dropkick", "", "")
	{
	}

	public override void update()
	{
		if (!character.ownedByLocalPlayer)
		{
			return;
		}
		if (character.frameIndex >= 3)
		{
			character.vel.x = character.xDir * 300;
			character.vel.y = 450f;
			if (!once)
			{
				once = true;
				character.playSound("punch2", forcePlay: false, sendRpc: true);
			}
		}
		base.update();
		airCode();
		CollideData hit = Global.level.checkCollisionActor(character, character.vel.x * Global.spf, character.vel.y * Global.spf);
		if (hit != null && hit.isSideWallHit())
		{
			character.changeState(new Fall(), forceChange: true);
		}
		else if (hit != null)
		{
			stuckTime += Global.spf;
			if (stuckTime > 0.1f)
			{
				character.changeState(new Fall(), forceChange: true);
			}
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.stopMoving();
		character.useGravity = false;
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
		character.stopMoving();
		base.player.zeroDownThrustWeaponA.shootTime = 1f;
		base.player.zeroDownThrustWeaponS.shootTime = 1f;
	}
}
