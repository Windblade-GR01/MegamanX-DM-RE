namespace MMXOnline;

public class CutterAttackState : CharState
{
	private VileCutterProj proj;

	public VileCutter weapon;

	public CutterAttackState(VileCutter weapon)
		: base("idle_shoot", "", "", "")
	{
		this.weapon = weapon;
	}

	public override void update()
	{
		base.update();
		if (character.grounded) {
			groundCode();
		} else {
			airChecks();
			airMove();
		}
		if (proj != null && !base.player.input.isHeld("special1", base.player))
		{
			proj.maroon();
		}
		if (character.sprite.isAnimOver())
		{
			character.changeToIdleOrFall();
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
			proj = new VileCutterProj(weapon, muzzlePos, character.getShootXDir(), player, player.getNextActorNetId(), shootVel, rpc: true);
		}
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);
		bool wasHover = false;
		if (!character.grounded && character.isVileMK5 &&
			(oldState is VileHover || oldState is AirDash || (
				oldState.wasVileHovering && oldState is not Fall && oldState is not Jump
			))
		) {
			sprite = "hover";
			defaultSprite = sprite;
			character.changeSpriteFromName("hover", resetFrame: true);
			character.useGravity = false;
			character.vel.y = 0;
			wasHover = true;
		}
		base.onEnter(oldState);
		if (wasHover) {
			wasVileHovering = true;
		}
		shootLogic(character);
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		character.useGravity = true;
		proj?.maroon();
	}
}
