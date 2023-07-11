using System.Collections.Generic;

namespace MMXOnline;

public class Die : CharState
{
	private bool sigmaHasMavericks;

	private bool isLastStand;

	private List<DamageEvent> rideDeathHistory = null;

	public Die()
		: base("die")
	{
	}

	public override void onEnter(CharState oldState)
	{
		base.onEnter(oldState);

		if (character.ownedByLocalPlayer) {
			isLastStand = character.isLastStand;
			saveRideArmorKill();

			if (player.isAxl && player.darknessTrigger) {
				player.darknessTriggerStacks++;
				float multiplier = MathF.Round((1f + ((player.darknessTriggerStacks - 1f) / 2f)) * 100);

				Global.level.gameMode.setHUDErrorMessage(
					player,
					"HP loss increased to " + multiplier + "%",
					playSound: false, resetCooldown: true
				);
				Global.level.gameMode.hudErrorMsgTime = 5f;
			}
		}

		character.useGravity = false;
		character.stopMoving();
		character.stopCharge();
		new Anim(character.pos.addxy(0f, -12f), "die_sparks", 1, null, destroyOnEnd: true);
		character.stingChargeTime = 0f;
		character.removeBarrier();
		character.sniperMissileProj?.destroySelf();
		character.sniperMissileProj = null;
		
		if (character.ownedByLocalPlayer && (character.player.isDisguisedAxl || character.player.isAxl)) {
			if (character.player.isDisguisedAxl) {
				character.player.revertToAxlDeath();
				character.changeSpriteFromName("die", resetFrame: true);
			}
			for (int i = 0; i < player.savedDNACoreWeapons.Count; i++) {
				if (player.savedDNACoreWeapons[i] is DNACore dnaCore && dnaCore.usedOnce) {
					player.savedDNACoreWeapons.Remove(dnaCore);
					player.weapons.Remove(dnaCore);
					i--;
				}
			}
		}
		base.player.lastDeathWasVileMK2 = character.isVileMK2;
		base.player.lastDeathWasLastStand = character.isLastStand;
		base.player.lastDeathWasVileMK5 = character.isVileMK5;
		base.player.lastDeathWasSigmaHyper = character.isHyperSigma;
		base.player.lastDeathWasXHyper = character.isHyperX;
		base.player.lastDeathPos = character.getCenterPos();
		if (base.player.isAI)
		{
			base.player.selectedRAIndex = Helpers.randomRange(0, 3);
		}
		sigmaHasMavericks = base.player.isSigma && base.player.mavericks.Count > 0;
		if (!base.player.isSigma || !character.ownedByLocalPlayer || !character.isHyperSigma)
		{
			return;
		}
		base.player.destroyCharacter();
		Global.serverClient?.rpc(RPC.destroyCharacter, (byte)base.player.id);
		if (base.player.isSigma1())
		{
			Anim anim2 = new Anim(character.pos, "sigma_wolf_head_drop", 1, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			anim2.useGravity = true;
			anim2.ttl = 3f;
			anim2.blink = true;
			anim2.collider.wallOnly = true;
			ExplodeDieEffect ede4 = new ExplodeDieEffect(base.player, character.pos, character.pos, "empty", 1, character.zIndex, isExploderVisible: false, 20, 3f, isMaverick: false);
			ede4.host = anim2;
			Global.level.addEffect(ede4);
		}
		else if (base.player.isSigma2())
		{
			Anim anim = new Anim(character.pos, character.lastHyperSigmaSprite, 1, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
			anim.ttl = 3f;
			anim.blink = true;
			anim.frameIndex = character.lastHyperSigmaFrameIndex;
			anim.frameSpeed = 0f;
			anim.angle = character.lastViralSigmaAngle;
			ExplodeDieEffect ede3 = new ExplodeDieEffect(base.player, character.pos, character.pos, "empty", 1, character.zIndex, isExploderVisible: false, 20, 3f, isMaverick: false);
			ede3.host = anim;
			Global.level.addEffect(ede3);
		}
		else
		{
			if (!base.player.isSigma3())
			{
				return;
			}
			string deathSprite = "";
			if (character.lastHyperSigmaSprite.StartsWith("sigma3_kaiser_virus"))
			{
				deathSprite = character.lastHyperSigmaSprite;
				Point explodeCenterPos2 = character.pos.addxy(0f, -16f);
				ExplodeDieEffect ede2 = new ExplodeDieEffect(base.player, explodeCenterPos2, explodeCenterPos2, "empty", 1, character.zIndex, isExploderVisible: false, 16, 3f, isMaverick: false);
				Global.level.addEffect(ede2);
			}
			else
			{
				deathSprite = character.lastHyperSigmaSprite + "_body";
				if (!Global.sprites.ContainsKey(deathSprite))
				{
					deathSprite = "sigma3_kaiser_idle";
				}
				Point explodeCenterPos = character.pos.addxy(0f, -55f);
				ExplodeDieEffect ede = new ExplodeDieEffect(base.player, explodeCenterPos, explodeCenterPos, "empty", 1, character.zIndex, isExploderVisible: false, 60, 3f, isMaverick: false);
				Global.level.addEffect(ede);
				Anim anim3 = new Anim(character.pos, character.lastHyperSigmaSprite, 1, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true);
				anim3.ttl = 3f;
				anim3.blink = true;
				anim3.setFrameIndexSafe(character.lastHyperSigmaFrameIndex);
				anim3.xDir = character.lastHyperSigmaXDir;
				anim3.frameSpeed = 0f;
			}
			Anim anim4 = new Anim(character.pos, deathSprite, 1, base.player.getNextActorNetId(), destroyOnEnd: false, sendRpc: true, ownedByLocalPlayer: true, null, -2999000L);
			anim4.ttl = 3f;
			anim4.blink = true;
			anim4.setFrameIndexSafe(character.lastHyperSigmaFrameIndex);
			anim4.xDir = character.lastHyperSigmaXDir;
			anim4.frameSpeed = 0f;
		}
	}

	public override void update()
	{
		character.xPushVel = 0f;
		character.vel.x = 0f;
		character.vel.y = 0f;
		base.update();
		if (sigmaHasMavericks)
		{
			if (stateTime > 0.75f && !once)
			{
				once = true;
				base.player.destroySigmaEffect();
				character.visible = false;
				giveMaverickKills();
			}
			if (!once)
			{
				return;
			}
			if (!base.player.isTagTeam())
			{
				foreach (Weapon item in new List<Weapon>(base.player.weapons))
				{
					if (item is MaverickWeapon mw && mw.maverick != null)
					{
						mw.maverick.changeState(new MExit(mw.maverick.pos, isRecall: true), ignoreCooldown: true);
					}
				}
			}
			base.player.destroySigma();
		}
		else if (base.player.isVile || base.player.isSigma)
		{
			if (stateTime > 0.75f && !once)
			{
				once = true;
				character.visible = false;
				base.player.explodeDieStart();
				giveMaverickKills();
			}
			if (stateTime > 2.25f)
			{
				/*
				if (isLastStand) {
					Point pos = new(character.pos.x, character.pos.y - 20);
					new NecroBurstProj(new VileLaser(VileLaserType.NecroBurst), pos, character.xDir, character.player, character.player.getNextActorNetId(), rpc: true);
					character.playSound("necroburst", forcePlay: false, sendRpc: true);
				}
				*/
				destroyRideArmor();
				base.player.explodeDieEnd();
			}
		}
		else if (stateTime > 0.75f)
		{
			destroyRideArmor();
			base.player.destroyCharacter();
			Global.serverClient?.rpc(RPC.destroyCharacter, (byte)base.player.id);
		}
	}

	public void destroyRideArmor() {
		if (!character.ownedByLocalPlayer) {
			return;
		}
		if (character.vileStartRideArmor != null) {
			if (character.vileStartRideArmor.isPilotRide) {
				character.vileStartRideArmor.damageHistory = rideDeathHistory;
				if (character.ownedByLocalPlayer) {
					character.vileStartRideArmor.rideDeathAward(null);
				}
				character.vileStartRideArmor.explode();
			} else if (character.vileStartRideArmor.raNum == 5) {
				character.vileStartRideArmor.explode();
			}
		}
		character.vileStartRideArmor = null;
	}

	public void saveRideArmorKill() {
		if (character.vileStartRideArmor != null && character.ownedByLocalPlayer) {
			rideDeathHistory = character.vileStartRideArmor.damageHistory;
			character.vileStartRideArmor.damageHistory = new List<DamageEvent>();
		}
	}

	public void giveMaverickKills() {
		if (!player.ownedByLocalPlayer) {
			return;
		}
		if (!player.isPuppeteer()) {
			return;
		}
		foreach (Weapon weapon in player.weapons) {
			if (weapon is MaverickWeapon mw) {
				float hpThreshold = MathF.Ceiling(player.getMaverickMaxHp(mw.maverickMode) * 0.6f);

				if (mw.maverick != null && mw.maverick.health < hpThreshold) {
					mw.maverick.shieldHealth = 0;
					mw.maverick.health = 0;
					mw.maverick.invulnTime = 0;
					mw.maverick.changeState(new MIdle());
					mw.maverick.applyDamage(null, null, 9000, null);
				}
				else if (mw.maverick == null && mw.lastHealth < hpThreshold) {
					mw.summon(player,
						character.pos.addxy(Helpers.randomRange(-30, 30), Helpers.randomRange(-30, 0)),
						character.pos, character.xDir
					);
					mw.maverick.shieldHealth = 0;
					mw.maverick.health = 0;
					mw.maverick.invulnTime = 0;
					mw.maverick.changeState(new MIdle());
					mw.maverick.applyDamage(null, null, 9000, null);
					mw.maverick.destroySelf();
				}
			}
		}
	}
}