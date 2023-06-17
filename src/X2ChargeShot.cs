namespace MMXOnline;

public class X2ChargeShot : CharState
{
	private bool fired;

	private int type;

	public X2ChargeShot(int type)
		: base("x2_shot", "", "", "")
	{
		this.type = type;
	}

	public override void update()
	{
		base.update();
		if (!character.grounded)
		{
			airCode();
			if (base.player.input.isHeld("dash", base.player))
			{
				character.isDashing = true;
			}
		}
		if (!fired && character.currentFrame.getBusterOffset().HasValue)
		{
			fired = true;
			if (type == 0)
			{
				new Buster3Proj(base.player.weapon, character.getShootPos(), character.getShootXDir(), 1, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			else if (type == 1)
			{
				new Buster3Proj(base.player.weapon, character.getShootPos(), character.getShootXDir(), 2, base.player, base.player.getNextActorNetId(), rpc: true);
			}
			else if (type == 2)
			{
				new Anim(character.getShootPos(), "buster4_muzzle_flash", character.getShootXDir(), base.player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true);
				new BusterPlasmaProj(base.player.weapon, character.getShootPos(), character.getShootXDir(), base.player, base.player.getNextActorNetId(), rpc: true);
			}
		}
		if (character.isAnimOver())
		{
			character.changeState(new Idle(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		bool air = !character.grounded;
		if (type == 0 && !air)
		{
			sprite = "x2_shot";
			character.changeSpriteFromName("x2_shot", resetFrame: true);
		}
		if (type == 1 && !air)
		{
			sprite = "x2_shot2";
			character.changeSpriteFromName("x2_shot2", resetFrame: true);
		}
		if (type == 0 && air)
		{
			sprite = "x2_air_shot";
			character.changeSpriteFromName("x2_air_shot", resetFrame: true);
			landSprite = "x2_shot";
		}
		if (type == 1 && air)
		{
			sprite = "x2_air_shot2";
			character.changeSpriteFromName("x2_air_shot2", resetFrame: true);
			landSprite = "x2_shot2";
		}
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		character.shootAnimTime = 0;
	}
}
