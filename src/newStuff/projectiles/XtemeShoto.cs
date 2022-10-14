using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class Gadoken : Weapon {
	public static Gadoken defaultObj = new();
	public static float stunTime = 1;
	public static float stunTimeOverclock = 2;

	public Gadoken() {
		ammo = 0f;
		index = (int)NewWeaponIds.Gadoken;
		weaponBarBaseIndex = 19;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 14;
	}
}


public class GadokenState : CharState {
	private bool fired;
	private bool isOverclock;

	public GadokenState()
		: base("hadouken", "", "", "") {
		superArmor = true;
	}

	public override void update() {
		base.update();
		if (character.frameIndex >= 2 && !fired) {
			Gadoken weapon = Gadoken.defaultObj;
			new GadokenProj(
				isOverclock, weapon,
				new Point(character.pos.x + 20 * character.xDir, character.pos.y - 20),
				character.xDir, base.player,
				base.player.getNextActorNetId(), rpc: true
			);
			character.playSound("hadouken", forcePlay: false, sendRpc: true);
			fired = true;
		}
		if (character.isAnimOver()) {
			character.changeState(new Idle());
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.stopCharge();
		if (character.hasOverclock(ArmorP.Boots) && character.hasOverclock(ArmorP.Body)
		&& character.hasOverclock(ArmorP.Helm) && character.hasOverclock(ArmorP.Arm)
		) {
			isOverclock = true;
		}
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
	}
}


public class GadokenProj : Projectile {
	public GadokenProj(bool overclock, Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 250f, 1, player, "hadouken", 0, 0.5f, netProjId, player.ownedByLocalPlayer) {
		fadeSprite = "hadouken_fade";
		reflectable = true;
		destroyOnHit = false;
		projId = (int)NewProjIds.Gadoken;
		if (overclock) {
			projId = (int)NewProjIds.GadokenOverclock;
			damager.damage *= 2;
		}
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update() {
		base.update();
		if (time > 0.4) {
			destroySelf(fadeSprite);
		}
	}
}