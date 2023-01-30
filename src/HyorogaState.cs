using System.Collections.Generic;

namespace MMXOnline;

public class HyorogaState : CharState
{
	private float shootCooldown;

	public HyorogaState() : base("hyoroga_attack")
	{
	}

	public override void onEnter(CharState oldState)
	{
		character.turnToInput(player.input, player);
		base.onEnter(oldState);
		character.vel = new Point(0f, 0f);
		character.useGravity = false;
		if (character.reversedGravity) {
			character.yScale = 1;
			character.yDir = 1;
		} else {
			character.yScale = 1;
			character.yDir = -1;
		}
	}

	public override void onExit(CharState newState)
	{
		if (character.reversedGravity) {
			character.yScale = 1;
			character.gravityModifier = -1f;
			character.yDir = -1;
		} else {
			character.yScale = 1;
			character.gravityModifier = 1f;
			character.yDir = 1;
		}
		character.useGravity = true;
		base.onExit(newState);
	}

	public override void update()
	{
		base.update();
		List<Point> pois = character.sprite.getCurrentFrame().POIs;
		if (character.sprite.name == "zero_hyoroga_attack")
		{
			if (pois != null && pois.Count > 0 && shootCooldown == 0f)
			{
				shootCooldown = 1;
				Point poi = character.getFirstPOIOrDefault();
				new HyorogaProj(base.player.zeroAirSpecialWeapon, poi, new Point(0f, 1f), base.player, base.player.getNextActorNetId(), sendRpc: true);
				new HyorogaProj(base.player.zeroAirSpecialWeapon, poi, new Point(0.375f, 1f), base.player, base.player.getNextActorNetId(), sendRpc: true);
				new HyorogaProj(base.player.zeroAirSpecialWeapon, poi, new Point(-0.375f, 1f), base.player, base.player.getNextActorNetId(), sendRpc: true);
			}
		}
		if (character.isAnimOver()) {
			changeToIdle();
		}
		/*else
		{
			character.turnToInput(base.player.input, base.player);
		}
		if (base.player.input.isPressed("jump", base.player))
		{
			character.changeState(new Fall(), forceChange: true);
		}*/
	}
}
