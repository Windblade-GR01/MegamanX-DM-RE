namespace MMXOnline;

public class ZeroDoubleBuster : CharState
{
	private bool fired1;

	private bool fired2;

	public ZeroDoubleBuster()
		: base("doublebuster", "", "", "")
	{
	}

	public override void update()
	{
		base.update();
		if (!character.ownedByLocalPlayer)
		{
			return;
		}
		if (!character.grounded)
		{
			airCode();
			if (base.player.input.isHeld("dash", base.player))
			{
				character.isDashing = true;
			}
		}
		int type = (base.player.isZBusterZero() ? 1 : 0);
		if (!fired1 && character.frameIndex == 3)
		{
			fired1 = true;
			character.playSound("buster4", forcePlay: false, sendRpc: true);
			new ZBuster4Proj(base.player.zeroBusterWeapon, character.getShootPos(), character.getShootXDir(), type, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (!fired2 && character.frameIndex == 7)
		{
			fired2 = true;
			character.playSound("buster4", forcePlay: false, sendRpc: true);
			new ZBuster4Proj(base.player.zeroBusterWeapon, character.getShootPos(), character.getShootXDir(), type, base.player, base.player.getNextActorNetId(), rpc: true);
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

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (character.grounded)
		{
			sprite = "doublebuster";
			character.changeSpriteFromName(sprite, resetFrame: true);
		}
		else
		{
			sprite = "doublebuster_air";
			landSprite = "doublebuster";
			character.changeSpriteFromName(sprite, resetFrame: true);
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.stockSaber(stockOrUnstock: true);
	}
}
