using System;

namespace MMXOnline;

public class PlayerLimboState : CharState {
	public PlayerLimboState() : base("warp_beam") {

	}


	public override void update() {
		float[] hunterPos = {
			character.maverickHunters[character.selectedHunter].pos.x,
			character.maverickHunters[character.selectedHunter].pos.y
		};

		float[] dist = { hunterPos[0] - character.pos.x, hunterPos[1] - character.pos.y };

		
		if (MathF.Abs(dist[0]) > 5) {
			character.pos.x += 5 * MathF.Sign(dist[0]);
		} else {
			character.pos.x = hunterPos[0];
		}
		if (MathF.Abs(dist[1]) > 5) {
			character.pos.y += 5 * MathF.Sign(dist[1]);
		} else {
			character.pos.y = hunterPos[1];
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.stopMoving();
		character.useGravity = false;
		character.visible = false;
	}
}

public class HtStandState : HunterState {
	public HtStandState(Hunter owner) {
		sprite = "idle";
		ctrl = true;
		hunter = owner;
	}

	public override void airTrasition() {
		if (!hunter.grounded) {
			hunter.changeState(new HtFallState(hunter));
		}
	}
}

public class HtJumpState : HunterState {
	public HtJumpState(Hunter owner, bool isDoubleJump) {
		sprite = "jump";
		if (isDoubleJump) sprite = "djump";
		ctrl = true;
		hunter = owner;
	}

	public override void onEnter(HunterState oldState) {
		base.onEnter(oldState);
		hunter.vel.y = hunter.jumpSpeed * 60f;
	}

	public override void update() {
		if (hunter.vel.y >= 0) {
			hunter.changeState(new HtFallState(hunter));
		}
		base.update();
		hunter.walk();
	}

	public override void airTrasition() {
		if (hunter.grounded) {
			hunter.changeState(new HtLandState(hunter));
		}
	}
}

public class HtFallState : HunterState {
	public HtFallState(Hunter owner) {
		sprite = "fall";
		ctrl = true;
		hunter = owner;
	}

	public override void update() {
		base.update();
		hunter.walk();
	}

	public override void airTrasition() {
		if (hunter.grounded) {
			hunter.changeState(new HtLandState(hunter));
		}
	}
}

public class HtLandState : HunterState {
	public HtLandState(Hunter owner) {
		sprite = "land";
		ctrl = true;
		hunter = owner;
	}

	public override void update() {
		base.update();
		if (stateTime >= 4) {
			hunter.changeState(new HtStandState(hunter));
		}
	}

	public override void airTrasition() {
		if (!hunter.grounded) {
			hunter.changeState(new HtFallState(hunter));
		}
	}
}

public class HtWalkState : HunterState {
	public HtWalkState(Hunter owner) {
		sprite = "run";
		ctrl = true;
		hunter = owner;
	}

	public override void update() {
		base.update();
		hunter.walk();

		if (!hunter.isAI && (!(player.input.isHeld("left", player) ^ player.input.isHeld("right", player)))) {
			hunter.changeState(new HtStandState(hunter));
		}
		if (hunter.isAI && MathF.Abs(hunter.leader.pos.x - hunter.pos.x) <= hunter.followDistance()) {
			hunter.changeState(new HtStandState(hunter));
		}
	}

	public override void airTrasition() {
		if (!hunter.grounded) {
			hunter.changeState(new HtFallState(hunter));
		}
	}
}

public class HtDeathState : HunterState {
	public bool isSuicide;
	bool once = false;

	public HtDeathState(Hunter owner, bool isSuicide) {
		sprite = "die";
		ctrl = false;
		hunter = owner;
		this.isSuicide = isSuicide;
	}

	public override void update() {
		base.update();
		if (!once) {
			once = true;

			ExplodeDieEffect dieEffect = ExplodeDieEffect.createFromActor(player, hunter, 20, 5.5f, true);
			dieEffect.isHunter = !isSuicide;
			Global.level.addEffect(dieEffect);
			hunter.destroySelf();
		}
	}

	public override void onEnter(HunterState oldState) {
		base.onEnter(oldState);
		hunter.canFall = false;
		hunter.stopMoving();
		hunter.globalCollider = null;
		hunter.changeSprite("die", true);
	}
}