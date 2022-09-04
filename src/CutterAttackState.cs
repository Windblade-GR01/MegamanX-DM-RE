namespace MMXOnline;

public class CutterAttackState : CharState
{
	private VileCutterProj proj;

	public CutterAttackState()
		: base("idle_shoot", "", "", "")
	{
	}

	public override void update()
	{
		base.update();
		groundCodeWithMove();
		if (proj != null && !base.player.input.isHeld("special1", base.player))
		{
			proj.maroon();
		}
		if (character.sprite.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public void shootLogic(Character character)
	{
		if (!character.sprite.getCurrentFrame().POIs.IsNullOrEmpty())
		{
			Point shootVel = character.getVileShootVel(aimable: true);
			Point poi = character.sprite.getCurrentFrame().POIs[0];
			poi.x *= character.xDir;
			Player player = character.player;
			Point muzzlePos = character.pos.add(poi);
			character.playSound("frontrunner", forcePlay: false, sendRpc: true);
			proj = new VileCutterProj(player.vileCutterWeapon, muzzlePos, character.getShootXDir(), player, player.getNextActorNetId(), shootVel, rpc: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		shootLogic(character);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		proj?.maroon();
	}
}
