using System.Collections.Generic;

namespace MMXOnline;

public class KKnuckleParryStartState : CharState {
	public bool removeOnce = false;
	
	public KKnuckleParryStartState() : base("parry_start", "", "", "") {
		superArmor = true;
	}

	public override void update() {
		base.update();
		if (stateTime < 0.1f) {
			character.turnToInput(base.player.input, base.player);
		}
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
		if (character.frameIndex != 0 && !removeOnce) {
			superArmor = false;
			removeOnce = true;
		}
	}

	public void counterAttack(Player damagingPlayer, Actor damagingActor, float damage) {
		Actor counterAttackTarget = null;
		if (damagingActor is GenericMeleeProj gmp && gmp.owningActor != null) {
			counterAttackTarget = gmp.owningActor;
		}
		if (counterAttackTarget == null || counterAttackTarget.destroyed) {
			counterAttackTarget = damagingPlayer?.character ?? damagingActor;
		}
		// Stun enemy
		/*if (counterAttackTarget != null &&
			counterAttackTarget is Character chara &&
			character.pos.distanceTo(counterAttackTarget.pos) <= 75f
		) {
			if (!chara.ownedByLocalPlayer) {
				RPC.actorToggle.sendRpc(chara.netId, RPCActorToggleType.ChangeToParriedState);
			} else {
				chara.changeState(new ParriedState(), forceChange: true);
			}
		}*/
		if (damage < 2 || Helpers.randomRange(0, 10) < 10) {
			character.playSound("zeroParry", forcePlay: false, sendRpc: true);
		} else {
			character.playSound("zeroParry2", forcePlay: false, sendRpc: true);
		}
		character.changeState(new KKnuckleParryMeleeState(counterAttackTarget), forceChange: true);
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
	}

	public bool canParry(Actor damagingActor) {
		if (player.isRaidBoss) {
			return true;
		}
		if (damagingActor is Projectile proj && !canParryId(proj.projId)) {
			return false;
		}
		return character.frameIndex == 0;
	}

	public bool canParryId(int projId) {
		return projId switch {
			(int)NewProjIds.MegaCrush => false,
			(int)NewProjIds.MegaCrushOverclock => false,
			(int)NewProjIds.EnemyTracer => false,
			(int)NewProjIds.EnemyTracerOverclock => false,
			(int)NewProjIds.SelfDmg => false,
			(int)ProjIds.ItemTracer => false,
			(int)ProjIds.GigaCrush => false,
			(int)ProjIds.Rekkoha => false,
			(int)ProjIds.Rakuhouha => false,
			(int)ProjIds.CFlasher => false,
			(int)ProjIds.DarkHold => false,
			(int)ProjIds.ShinMessenkou => false,
			(int)ProjIds.Sigma2Ball2 => false,
			_ => true
		};
	}
}
