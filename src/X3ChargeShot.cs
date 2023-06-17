namespace MMXOnline;

public class X3ChargeShot : CharState {
	private bool fired;

	private int state;

	private int dirMul = 1;

	private bool isWall;

	public X3ChargeShot() : base("x3_shot", "", "", "") {
	
	}

	public override void update() {
		base.update();
		if (!character.ownedByLocalPlayer) {
			return;
		}
		if (!character.grounded) {
			airCode();
			if (base.player.input.isHeld("dash", base.player)) {
				character.isDashing = true;
			}
		} else {
			character.turnToInput(base.player.input, base.player);
		}
		if (!fired && character.currentFrame.getBusterOffset().HasValue) {
			fired = true;
			if (state == 0 || isWall) {
				new Anim(
					character.getShootPos(), "buster4_x3_muzzle",
					character.getShootXDir(), player.getNextActorNetId(),
					destroyOnEnd: true, sendRpc: true
				);
				new Buster3Proj(
					player.weapon, character.getShootPos(), character.getShootXDir() * dirMul,
					3, player, player.getNextActorNetId(), rpc: true
				);
			}
			if (state == 1 || isWall) {
				if (!isWall) {
					character.playSound("buster3X3", forcePlay: false, sendRpc: true);
				}
				new BusterX3Proj2(
					player.weapon, character.getShootPos(), character.getShootXDir() * dirMul,
					0, player, player.getNextActorNetId(), rpc: true
				);
				new BusterX3Proj2(
					player.weapon, character.getShootPos(), character.getShootXDir() * dirMul,
					1, player, player.getNextActorNetId(), rpc: true
				);
				new BusterX3Proj2(
					player.weapon, character.getShootPos(), character.getShootXDir() * dirMul,
					2, player, player.getNextActorNetId(), rpc: true
				);
				new BusterX3Proj2(
					player.weapon, character.getShootPos(), character.getShootXDir() * dirMul,
					3, player, player.getNextActorNetId(), rpc: true
				);
			}
		}
		if (!character.isAnimOver() || isWall) {
			return;
		}
		if (state == 0) {
			if (character.grounded) {
				character.changeSpriteFromName("x3_shot2", resetFrame: true);
			} else {
				character.changeSpriteFromName("x3_air_shot2", resetFrame: true);
			}
			landSprite = "x3_shot2";
			state = 1;
			fired = false;
		} else if (character.grounded) {
			character.changeState(new Idle(), forceChange: true);
		} else {
			character.changeState(new Fall(), forceChange: true);
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (oldState is WallSlide) {
			sprite = "wall_slide_shoot";
			character.changeSpriteFromName("wall_slide_shoot", resetFrame: true);
			dirMul = -1;
			isWall = true;
			return;
		}
		if (character.grounded) {
			sprite = "x3_shot";
			character.changeSpriteFromName(sprite, resetFrame: true);
		} else {
			sprite = "x3_air_shot";
			landSprite = "x3_shot";
			character.changeSpriteFromName(sprite, resetFrame: true);
		}
	}

	public override void onExit(CharState newState)
	{
		base.onExit(newState);
		if (!sprite.EndsWith("wall_slide_shoot")) {
			character.shootAnimTime = 0;
		}
	}
}
