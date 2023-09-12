namespace MMXOnline;

public class BeeCursorAnim : Anim {
	public int state;

	private Character character;

	public Actor target;

	public BeeSwarm parent;

	public BeeCursorAnim(Point pos, Character character, BeeSwarm parent)
		: base(pos, "parasite_cursor_start", 1, character.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true, character.ownedByLocalPlayer) {
		this.character = character;
		this.parent = parent;
	}

	public override void update() {
		base.update();
		if (!ownedByLocalPlayer) {
			return;
		}
		if (state == 0) {
			if (sprite.name == "parasite_cursor_start" && sprite.isAnimOver()) {
				changeSprite("parasite_cursor", resetFrame: true);
				state = 1;
				time = 0f;
			}
		} else if (state == 1) {
			if (target != null) {
				state = 2;
			}
		} else if (state == 2) {
			if (target.destroyed) {
				state = 3;
				return;
			}
			move(pos.directionToNorm(target.getCenterPos()).times(350f));
			if (pos.distanceTo(target.getCenterPos()) < 5f) {
				state = 3;
				changeSprite("parasite_cursor_lockon", resetFrame: true);
			}
		} else {
			if (state != 3) {
				return;
			}
			pos = target.getCenterPos();
			if (isAnimOver()) {
				state = 4;
				destroySelf();
				if (!target.destroyed) {
					character.chargeTime = 3f;
					character.shoot(doCharge: true);
					character.chargeTime = 0f;
					var bee = new ParasiticBombProjCharged(
						new ParasiticBomb(), character.getShootPos(),
						(character.pos.x - target.getCenterPos().x < 0f) ? 1 : (-1),
						character.player, character.player.getNextActorNetId(), target, rpc: true
					);
					if (character.player.hasPlasma() && parent.plasmaShootNum == 0) {
						bee.releasePlasma = true;
					}
					parent.plasmaShootNum++;
					if (parent.plasmaShootNum >= 3) {
						parent.plasmaShootNum = 0;
					}
				}
			}
		}
	}

	public void reset() {
		state = 0;
		changeSpriteIfDifferent("parasite_cursor_start", resetFrame: true);
		target = null;
	}
}
