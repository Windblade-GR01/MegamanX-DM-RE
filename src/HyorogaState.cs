using System.Collections.Generic;

namespace MMXOnline;

public class HyorogaState : CharState
{
	private float shootCooldown;

	public HyorogaState()
		: base("hyoroga", "hyoroga_shoot", "hyoroga_attack")
	{
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		character.vel = new Point(0f, 0f);
		character.useGravity = false;
		character.gravityModifier = 0f;
	}

	public override void onExit(CharState newState)
	{
		character.useGravity = true;
		character.gravityModifier = 1f;
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		Helpers.decrementTime(ref shootCooldown);
		List<Point> pois = character.sprite.getCurrentFrame().POIs;
		if (character.sprite.name == "zero_hyoroga_attack")
		{
			if (pois != null && pois.Count > 0 && shootCooldown == 0f)
			{
				Point poi = character.getFirstPOIOrDefault();
				new HyorogaProj(base.player.zeroAirSpecialWeapon, poi, new Point(0f, 1f), base.player, base.player.getNextActorNetId(), sendRpc: true);
				new HyorogaProj(base.player.zeroAirSpecialWeapon, poi, new Point(0.375f, 1f), base.player, base.player.getNextActorNetId(), sendRpc: true);
				new HyorogaProj(base.player.zeroAirSpecialWeapon, poi, new Point(-0.375f, 1f), base.player, base.player.getNextActorNetId(), sendRpc: true);
			}
		}
		else
		{
			character.turnToInput(base.player.input, base.player);
		}
		if (base.player.input.isPressed("jump", base.player))
		{
			character.changeState(new Fall(), forceChange: true);
		}
	}
}
