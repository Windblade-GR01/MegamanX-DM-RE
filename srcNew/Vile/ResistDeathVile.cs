using SFML.Graphics;
namespace MMXOnline;

public class ResistDeathVile : CharState {
	private bool runOnce;
	private float hpTimer = 0;
	private bool enterRide = false;
	private bool rideChecked = false;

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
		if (stateTime > 2 && !runOnce) {
			character.playSound("crush");
			base.player.health = 1f;
			character.addHealth(base.player.maxHealth);
			runOnce = true;
		}
		/*if (stateTime > 2 && player.shieldHealth < player.getShieldlMaxHealth()) {
			if (hpTimer > 0.05) {
				player.shieldHealth += player.getHealthModifier();
				hpTimer = 0;
			} else {
				hpTimer += Global.spf;
			}
		}*/
		/*
		if (false && !rideChecked && character.ownedByLocalPlayer && stateTime > 2.5) {
			if (player.isPilotVile() && character.vileStartRideArmor == null) {
				character.vileStartRideArmor = new RideArmor(
					player, character.pos, player.loadout.vileLoadout.ride, 0,
					player.getNextActorNetId(), ownedByLocalPlayer: true,
					sendRpc: true, isPilotRide: true
				);
				character.vileStartRideArmor.goliathHealth = 0;
				character.vileStartRideArmor.xDir = character.xDir;
				enterRide = true;
			}
			if (!character.isVileMK5 && character.vileStartRideArmor != null) {
				character.vileStartRideArmor.changeState(new RACalldownMK2(character.pos.clone()), true);
			}
			rideChecked = true;
		}
		*/
		if (stateTime > 3) {
			character.isLastStand = true;

			if (character.ownedByLocalPlayer && !character.isVileMK5 && character.vileStartRideArmor != null) {
				character.vileStartRideArmor.character = character;
				character.rideArmor = character.vileStartRideArmor;
				character.vileStartRideArmor.changeState(new RACalldownMK2(character.pos), true);
				character.changeState(new InRideArmor(), true);
			} else {
				character.changeState(new Fall(), forceChange: true);
			}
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