using System.Collections.Generic;

namespace MMXOnline;

public class SuiretsusanState : CharState
{
	private bool once;

	public bool isAlt;

	public SuiretsusanState(bool isAlt)
		: base("spear", "")
	{
		this.isAlt = isAlt;
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		if (isAlt)
		{
			if (character.sprite.frameIndex % 2 == 0)
			{
				character.sprite.frameSpeed = 2f;
			}
			else
			{
				character.sprite.frameSpeed = 1f;
			}
		}
		List<Point> pois = character.sprite.getCurrentFrame().POIs;
		if (pois != null && pois.Count > 0 && !once)
		{
			once = true;
			new SuiretsusenProj(base.player.raijingekiWeapon, character.getFirstPOIOrDefault(), character.xDir, base.player, base.player.getNextActorNetId(), sendRpc: true);
			character.playSound("spear", forcePlay: false, sendRpc: true);
		}
		if (character.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}
}
