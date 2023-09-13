namespace MMXOnline;

public class X2ChargeShot : CharState {
	private bool fired;

	private int type;

	private int dirMul = 1;

	public X2ChargeShot(int type)
		: base("x2_shot", "", "", "") {
		this.type = type;
	}

	public override void update() {
		base.update();
		if (!character.grounded) {
			airCode();
			if (base.player.input.isHeld("dash", base.player)) {
				character.isDashing = true;
			}
		}
		if (!fired && character.currentFrame.getBusterOffset().HasValue) {
			fireProj();
		}
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}

	public void fireProj() {
		fired = true;
		if (player.weapon is Buster) {
			if (type == 0) {
				new Buster3Proj(
					base.player.weapon, character.getShootPos(), character.getShootXDir() * dirMul,
					1, base.player, base.player.getNextActorNetId(), rpc: true
				);
			} else if (type == 1) {
				new Buster3Proj(
					player.weapon, character.getShootPos(), character.getShootXDir() * dirMul,
					2, player, player.getNextActorNetId(), rpc: true
				);
			} else if (type >= 2) {
				new Anim(
					character.getShootPos(), "buster4_muzzle_flash", character.getShootXDir() * dirMul,
					player.getNextActorNetId(), destroyOnEnd: true, sendRpc: true
				);
				new BusterPlasmaProj(
					player.weapon, character.getShootPos(), character.getShootXDir() * dirMul,
					player, player.getNextActorNetId(), rpc: true
				);
			}
		} else {
			character.shootRpc(
				character.getShootPos(), player.weapon.index, character.getShootXDir() * dirMul,
				4, player.getNextActorNetId(), sendRpc: true
			);
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		bool air = !character.grounded;
		if (oldState is WallSlide) {
			sprite = "wall_slide_shoot";
			character.changeSpriteFromName(sprite, resetFrame: true);
			dirMul = -1;
			return;
		}
		if (type % 2 == 0 && !air) {
			sprite = "x2_shot";
			character.changeSpriteFromName("x2_shot", resetFrame: true);
		}
		if (type % 2 == 1 && !air) {
			sprite = "x2_shot2";
			character.changeSpriteFromName("x2_shot2", resetFrame: true);
		}
		if (type % 2 == 0 && air) {
			sprite = "x2_air_shot";
			character.changeSpriteFromName("x2_air_shot", resetFrame: true);
			landSprite = "x2_shot";
		}
		if (type % 2 == 1 && air) {
			sprite = "x2_air_shot2";
			character.changeSpriteFromName("x2_air_shot2", resetFrame: true);
			landSprite = "x2_shot2";
		}
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		character.shootAnimTime = 0;

		if (!fired &&
			newState is not Hurt &&
			!newState.isGrabbedState
		) {
			fireProj();
		}
	}
}
