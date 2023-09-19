using System.Collections.Generic;

namespace MMXOnline;

// TAG: X Weapon
public class BubbleSplash : Weapon {
	public List<BubbleSplashProj> bubblesOnField = new List<BubbleSplashProj>();

	public List<float> bubbleAfterlifeTimes = new List<float>();

	public float hyperChargeDelay;

	public BubbleSplash() {
		shootSounds = new List<string> { "bubbleSplash", "bubbleSplash", "bubbleSplash", "bubbleSplashCharged" };
		rateOfFire = 0.1f;
		isStream = true;
		index = 10;
		weaponBarBaseIndex = 10;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 10;
		killFeedIndex = 21;
		weaknessIndex = 12;
		maxStreams = 3;
		streamCooldown = 0.125f;
		switchCooldown = 0.125f;
		maxAmmo = 60;
		ammo = maxAmmo;
		allowSmallBar = false;
		ammoDisplayScale = 2;
		ammoDisplayScaleSmall = 4;
	}

	public override float getAmmoUsage(int chargeLevel) {
		if (chargeLevel >= 3) {
			return 10;
		}
		return 1;
	}

	public override bool canShoot(int chargeLevel, Player player) {
		if (!base.canShoot(chargeLevel, player)) {
			return false;
		}
		if (hyperChargeDelay > 0f) {
			return false;
		}
		return bubblesOnField.Count + bubbleAfterlifeTimes.Count < maxStreams;
	}

	public override void update() {
		base.update();
		Helpers.decrementTime(ref hyperChargeDelay);
		for (int i = bubblesOnField.Count - 1; i >= 0; i--) {
			if (bubblesOnField[i].destroyed) {
				float afterLifeTime = bubblesOnField[i].maxTime - bubblesOnField[i].time;
				if (afterLifeTime > 0.1) {
					bubbleAfterlifeTimes.Add(afterLifeTime);
				}
				bubblesOnField.RemoveAt(i);
			}
		}
		for (int j = bubbleAfterlifeTimes.Count - 1; j >= 0; j--) {
			bubbleAfterlifeTimes[j] -= Global.spf;
			if (bubbleAfterlifeTimes[j] <= 0f) {
				bubbleAfterlifeTimes.RemoveAt(j);
			}
		}
	}

	public override void getProjectile(Point pos, int xDir, Player player, float chargeLevel, ushort netProjId) {
		if (chargeLevel != 3f) {
			BubbleSplashProj proj = new BubbleSplashProj(this, pos, xDir, player, netProjId);
			bubblesOnField.Add(proj);
		} else if (chargeLevel == 3f) {
			player.setNextActorNetId(netProjId);
			player.character.popAllBubbles();
			player.character.chargedBubbles.Add(new BubbleSplashProjCharged(
				1, this, pos, xDir, player, 0f, player.getNextActorNetId(allowNonMainPlayer: true
			)));
			var proj = new BubbleSplashProjCharged(
				0, this, pos, xDir, player, 0.2f, player.getNextActorNetId(allowNonMainPlayer: true)
			);
			player.character.chargedBubbles.Add(proj);
			if (player.hasPlasma()) {
				proj.releasePlasma = true;
			}
			player.character.chargedBubbles.Add(new BubbleSplashProjCharged(
				2, this, pos, xDir, player, 0.4f,
				player.getNextActorNetId(allowNonMainPlayer: true)
			));
			player.character.chargedBubbles.Add(new BubbleSplashProjCharged(
				1, this, pos, xDir, player, 0.6f,
				player.getNextActorNetId(allowNonMainPlayer: true)
			));
			player.character.chargedBubbles.Add(new BubbleSplashProjCharged(
				0, this, pos, xDir, player, 0.8f, player.getNextActorNetId(allowNonMainPlayer: true)
			));
			player.character.chargedBubbles.Add(new BubbleSplashProjCharged(
				2, this, pos, xDir, player, 1f, player.getNextActorNetId(allowNonMainPlayer: true)
			));
		}
	}
}
