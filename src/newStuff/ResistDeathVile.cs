using SFML.Graphics;
namespace MMXOnline;

public class ResistDeathVile : CharState {
	private bool once;

	public ResistDeathVile() : base("die") {
		invincible = true;
	}

	public override void update() {
		base.update();
		if (Global.frameCount % 4 < 2) {
			character.addRenderEffect(RenderEffectType.Flash);
		}
		else {
			character.removeRenderEffect(RenderEffectType.Flash);
		}
		if (stateTime > 2 && !once) {
			character.playSound("crush");
			base.player.health = 1f;
			character.addHealth(base.player.maxHealth);
			once = true;
		}
		if (stateTime > 3) {
			character.isLastStand = true;
			character.changeState(new Fall(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.playSound("revive");
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		character.useGravity = true;
		character.isLastStand = true;
		invincible = false;
		character.removeRenderEffect(RenderEffectType.Flash);
		if (character != null) {
			character.invulnTime = 0.5f;
		}
	}
}