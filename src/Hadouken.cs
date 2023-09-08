namespace MMXOnline;

public class Hadouken : CharState {
	private bool fired;

	public Hadouken() : base("hadouken", "", "", "") {
		superArmor = false;
	}

	public override void update() {
		base.update();
		character.hadoukenCooldownTime = character.maxHadoukenCooldownTime;
		if (character.frameIndex >= 2 && !fired) {
			fired = true;
			player.scrap -= 1;
			HadoukenWeapon weapon = new HadoukenWeapon(base.player);
			float x = character.pos.x;
			new HadoukenProj(
					weapon, 
					new Point(y: character.pos.y - 20f, x: x + (float)(20 * character.xDir)), 
					character.xDir, base.player, base.player.getNextActorNetId(), rpc: true
				);
			character.playSound("hadouken", forcePlay: false, sendRpc: true);
		}
		if (character.isAnimOver()) {
			character.changeState(new Idle());
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.stopCharge();
		character.hadoukenCooldownTime = character.maxHadoukenCooldownTime;
	}

	public override void onExit(CharState newState) {
		character.hadoukenCooldownTime = character.maxHadoukenCooldownTime;
		base.onExit(newState);
	}
}
