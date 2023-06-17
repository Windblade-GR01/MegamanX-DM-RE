namespace MMXOnline;

public class X3ChargeShot : CharState
{
	private bool fired;

	private int state;

	public HyperBuster hyperBusterWeapon;

	public X3ChargeShot(HyperBuster hyperBusterWeapon)
		: base("x3_shot", "", "", "")
	{
		this.hyperBusterWeapon = hyperBusterWeapon;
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
		else
		{
			character.turnToInput(base.player.input, base.player);
		}
		if (!fired && character.currentFrame.getBusterOffset().HasValue)
		{
			fired = true;
			if (state == 0)
			{
				new Anim(character.getShootPos(), "buster4_x3_muzzle", character.getShootXDir(), base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				new Buster3Proj(base.player.weapon, character.getShootPos(), character.getShootXDir(), 3, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			else
			{
				if (hyperBusterWeapon != null)
				{
					hyperBusterWeapon.ammo -= hyperBusterWeapon.getChipFactoredAmmoUsage(base.player, 0);
					if (hyperBusterWeapon.ammo < 0) {
						hyperBusterWeapon.ammo = 0;
					}
				}
				character.playSound("buster3X3", forcePlay: false, sendRpc: true);
				new BusterX3Proj2(base.player.weapon, character.getShootPos(), character.getShootXDir(), 0, base.player, base.player.getNextActorNetId(), rpc: true);
				new BusterX3Proj2(base.player.weapon, character.getShootPos(), character.getShootXDir(), 1, base.player, base.player.getNextActorNetId(), rpc: true);
				new BusterX3Proj2(base.player.weapon, character.getShootPos(), character.getShootXDir(), 2, base.player, base.player.getNextActorNetId(), rpc: true);
				new BusterX3Proj2(base.player.weapon, character.getShootPos(), character.getShootXDir(), 3, base.player, base.player.getNextActorNetId(), rpc: true);
			}
		}
		if (!character.isAnimOver())
		{
			return;
		}
		if (state == 0)
		{
			if (hyperBusterWeapon != null && hyperBusterWeapon.ammo < hyperBusterWeapon.getChipFactoredAmmoUsage(player, 0))
			{
				if (character.grounded)
				{
					character.changeState(new Idle(), forceChange: true);
				}
				else
				{
					character.changeState(new Fall(), forceChange: true);
				}
				return;
			}
			if (character.grounded)
			{
				character.changeSpriteFromName("x3_shot2", resetFrame: true);
			}
			else
			{
				character.changeSpriteFromName("x3_air_shot2", resetFrame: true);
			}
			landSprite = "x3_shot2";
			state = 1;
			fired = false;
		}
		else if (character.grounded)
		{
			character.changeState(new Idle(), forceChange: true);
		}
		else
		{
			character.changeState(new Fall(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		if (character.grounded)
		{
			sprite = "x3_shot";
			character.changeSpriteFromName(sprite, resetFrame: true);
		}
		else
		{
			sprite = "x3_air_shot";
			landSprite = "x3_shot";
			character.changeSpriteFromName(sprite, resetFrame: true);
		}
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		character.shootAnimTime = 0;
	}
}
