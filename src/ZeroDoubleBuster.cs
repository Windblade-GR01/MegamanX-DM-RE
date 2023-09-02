namespace MMXOnline;

public class ZeroDoubleBuster : CharState
{
	private bool fired1;

	private bool fired2;

	private bool isSecond;

	private bool shootPressedAgain;

	private bool isPinkCharge;

	public ZeroDoubleBuster(bool isSecond, bool isPinkCharge)
		: base("doublebuster", "", "", "")
	{
		this.isSecond = isSecond;
		superArmor = true;
		this.isPinkCharge = isPinkCharge;
	}

	public override void update()
	{
		base.update();
		if (!character.ownedByLocalPlayer)
		{
			return;
		}
		if (base.player.input.isPressed("shoot", base.player))
		{
			shootPressedAgain = true;
		}
		if (!character.grounded)
		{
			airCode();
			if (base.player.input.isHeld("dash", base.player))
			{
				character.isDashing = true;
			}
		}
		if (!fired1 && character.frameIndex == 3)
		{
			fired1 = true;
			if (!isPinkCharge)
			{
				character.playSound("buster3X3", forcePlay: false, sendRpc: true);
				new ZBuster4Proj(base.player.zeroBusterWeapon, character.getShootPos(), character.getShootXDir(), 1, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			else
			{
				character.playSound("buster2X3", forcePlay: false, sendRpc: true);
				new ZBuster2Proj(base.player.zeroBusterWeapon, character.getShootPos(), character.getShootXDir(), 1, base.player, base.player.getNextActorNetId(), rpc: true);
			}
		}
		if (!fired2 && character.frameIndex == 7)
		{
			fired2 = true;
			if (!isPinkCharge)
			{
				character.doubleBusterDone = true;
			}
			character.stockCharge(stockOrUnstock: false);
			if(!base.character.isNightmareZeroBS.getValue()){
			character.playSound("buster3X3", forcePlay: false, sendRpc: true);
			new ZBuster4Proj(base.player.zeroBusterWeapon, character.getShootPos(), character.getShootXDir(), 1, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			else
			{
			character.playSound("NZBuster", forcePlay: false, sendRpc: true);
			new ZBuster2Proj(base.player.zeroBusterWeapon, character.getShootPos(), character.getShootXDir(), 3, base.player, base.player.getNextActorNetId(), rpc: true);
			}		
		}
		if (character.isAnimOver())
		{
			character.changeToIdleOrFall();
		}
		else if (!isSecond && character.frameIndex >= 4 && !shootPressedAgain)
		{
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (!isSecond && !isPinkCharge)
		{
			character.stockSaber(addCharge: true);
		}
		if (!isSecond) {
			character.stockCharge(true);
		}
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
		if (isSecond)
		{
			character.frameIndex = 4;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		if (isSecond)
		{
			character.doubleBusterDone = true;
		}
	}
}


public class ZeroNightmareDoubleBuster : CharState
{
	private bool fired1;

	private bool fired2;

	private bool isSecond;

	private bool shootPressedAgain;

	private bool isPinkCharge;

	public ZeroNightmareDoubleBuster(bool isSecond, bool isPinkCharge)
		: base("doublebuster", "", "", "")
	{
		this.isSecond = isSecond;
		superArmor = true;
		this.isPinkCharge = isPinkCharge;
	}

	public override void update()
	{
		base.update();
		if (!character.ownedByLocalPlayer)
		{
			return;
		}
		if (base.player.input.isPressed("shoot", base.player))
		{
			shootPressedAgain = true;
		}
		if (!character.grounded)
		{
			airCode();
			if (base.player.input.isHeld("dash", base.player))
			{
				character.isDashing = true;
			}
		}
		if (!fired1 && character.frameIndex == 3)
		{
			fired1 = true;
			if (!isPinkCharge)
			{
				character.playSound("NZBuster", forcePlay: false, sendRpc: true);
				new ZBuster2Proj(base.player.zeroBusterWeapon, character.getShootPos(), character.getShootXDir(), 3, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			else
			{
				character.playSound("NZBuster", forcePlay: false, sendRpc: true);
				new ZBuster2Proj(base.player.zeroBusterWeapon, character.getShootPos(), character.getShootXDir(), 3, base.player, base.player.getNextActorNetId(), rpc: true);
			}
		}
		if (!fired2 && character.frameIndex == 7)
		{
			fired2 = true;
			if (!isPinkCharge)
			{
				character.doubleBusterDone = true;
			}
			character.stockCharge(stockOrUnstock: false);
			character.playSound("NZBuster", forcePlay: false, sendRpc: true);
			new ZBuster2Proj(base.player.zeroBusterWeapon, character.getShootPos(), character.getShootXDir(), 3, base.player, base.player.getNextActorNetId(), rpc: true);
		}
		if (character.isAnimOver())
		{
			character.changeToIdleOrFall();
		}
		else if (!isSecond && character.frameIndex >= 4 && !shootPressedAgain)
		{
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (!isSecond && !isPinkCharge)
		{
			character.stockSaber(addCharge: true);
		}
		if (!isSecond) {
			character.stockCharge(true);
		}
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
		if (isSecond)
		{
			character.frameIndex = 4;
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		if (isSecond)
		{
			character.doubleBusterDone = true;
		}
	}
}