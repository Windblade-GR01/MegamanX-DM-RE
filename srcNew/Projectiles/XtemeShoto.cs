using System;
using System.Collections.Generic;
using SFML.Graphics;

namespace MMXOnline;

public class Gadoken : Weapon {
	public static Gadoken defaultObj = new();
	public Gadoken() {
		ammo = 0f;
		index = (int)NewWeaponIds.Gadoken;
		weaponBarBaseIndex = 19;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 14;
	}
}


public class GadokenState : CharState {
	public bool fired;
	public bool isOverclock;

	public GadokenState(bool isRaidBoss)
		: base(!isRaidBoss ? "gadoken" : "hadouken", "", "", "") {
		superArmor = true;
	}

	public override void update() {
		base.update();
		if (character.frameIndex >= 2 && !fired && character.ownedByLocalPlayer) {
			Gadoken weapon = Gadoken.defaultObj;
			new GadokenProj(
				isOverclock, weapon,
				new Point(character.pos.x + 15 * character.xDir, character.pos.y - 20),
				character.xDir, base.player,
				base.player.getNextActorNetId(), rpc: true
			);
			character.playSound("Gadouken", forcePlay: false, sendRpc: true);
			fired = true;
		}
		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		character.stopCharge();
		if (character.hasFullOverclock()) {
			isOverclock = true;
		}
		character.useGravity = true;
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		character.hadoukenCooldownTime = character.maxGadoukenCooldownTime;
		character.useGravity = true;
	}
}

public class GadokenProj : Projectile {
	private float flameCreateTime = 0;
	private bool isFire = false;
	public static readonly float stunTime = 0.75f;

	public GadokenProj(bool overclock, Weapon weapon, Point pos, int xDir, Player player, ushort netProjId, bool rpc = false)
		: base(weapon, pos, xDir, 200f, 2, player, "proj_gadoken", 0, 0.5f, netProjId, player.ownedByLocalPlayer) {
		fadeSprite = "proj_gadoken_fade";
		reflectable = true;
		nonReflectableByFlameBurner = true;
		forceDeflect = true;
		destroyOnHit = false;
		projId = (int)NewProjIds.Gadoken;
		if (overclock) {
			projId = (int)NewProjIds.GadokenOverclock;
			isFire = true;
			damager.damage = 1;
			changeSprite("proj_gadoken_red", resetFrame: true);
			fadeSprite = "proj_gadoken_fade_red";
		}
		if (rpc) {
			rpcCreate(pos, player, netProjId, xDir);
		}
	}

	public override void update() {
		base.update();
		if (time > 0.6) {
			destroySelf(fadeSprite);
		}

		if (isFire && ownedByLocalPlayer) {
			flameCreateTime += Global.spf;
			if (flameCreateTime > 0.075f) {
				flameCreateTime = 0f;
				new MK2NapalmFlame(
					weapon, new Point(pos.x, pos.y + 10),
					xDir, base.owner, base.owner.getNextActorNetId(),
					rpc: true
				);
			}
		}
	}
}

public class KoryukennWeapon : Weapon {
	public KoryukennWeapon(Player player) {
		damager = new Damager(player, 4f, 26, 0.5f);
		if (player.character != null && player.character.hasFullOverclock()) {
			damager.damage = 3f;
		}
		ammo = 0f;
		index = 30;
		weaponBarBaseIndex = 32;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 32;
	}
}

public class KoryukennFlame : Weapon {
	public KoryukennFlame() {
		ammo = 0f;
		index = 30;
		weaponBarBaseIndex = 32;
		weaponBarIndex = weaponBarBaseIndex;
		killFeedIndex = 32;
	}
}

public class KoryukenState : CharState {
	public bool jumpedYet;
	private float timeInWall;
	private bool isFire;
	private Anim fireAnim;
	private float projTime;
	private float flameCreateTime;

	public KoryukenState() : base("shoryuken", "", "") {
		superArmor = true;
	}

	public override void update() {
		base.update();
		if (character.sprite.frameIndex >= 2 && !jumpedYet) {
			jumpedYet = true;
			character.dashedInAir++;
			character.vel.y = (0f - character.getJumpPower());
			character.playSound("Koryuken", forcePlay: false, sendRpc: true);
		}
		CollideData wallAbove = Global.level.checkCollisionActor(character, 0f, -10f);
		if (wallAbove != null && wallAbove.gameObject is Wall) {
			timeInWall += Global.spf;
			if (timeInWall > 0.1f) {
				if (character.vel.y < 1) {
					character.vel.y = 1;
				}
				character.changeToIdleOrFall();
				return;
			}
		}
		if (character.sprite.frameIndex == 2 && character.currentFrame.POIs.Count > 0) {
			character.move(new Point(character.xDir * 175, 0f));
			if (isFire) {
				Point firePos = character.pos.addxy(
					character.currentFrame.POIs[0].x * (float)character.xDir,
					character.currentFrame.POIs[0].y
				);
				if (fireAnim == null) {
					fireAnim = new Anim(firePos, "shoryuken",
						character.xDir, base.player.getNextActorNetId(),
						destroyOnEnd: false, sendRpc: true
					);
				}
				else {
					fireAnim.changePos(firePos);
				}
			}
		}
		else if (character.sprite.frameIndex > 2 && fireAnim != null) {
			fireAnim.destroySelf();
			fireAnim = null;
		}

		if (isFire) {
			projTime += Global.spf;
			if (projTime > 0.06f) {
				projTime = 0f;
				new Anim(character.getCenterPos(), "shoryuken_fade",
					character.xDir, base.player.getNextActorNetId(),
					destroyOnEnd: true, sendRpc: true
				).vel = new Point(-character.xDir * 50, 25f);
			}
		}

		if (isFire && character.ownedByLocalPlayer && character.currentFrame.POIs.Count > 0)  {
			flameCreateTime += Global.spf;
			if (flameCreateTime > 0.05) {
				flameCreateTime = 0;
				new QuakeBlazerFlamePart(
					new KoryukennFlame(),
					character.pos.addxy(
						character.currentFrame.POIs[0].x * (float)character.xDir,
						character.currentFrame.POIs[0].y + 15
					), character.xDir,
					new Point(0f, 0f), player,
					player.getNextActorNetId(),
					rpc: true
				);
			}
		}

		if (character.isAnimOver()) {
			character.changeToIdleOrFall();
		}
	}

	public override void onEnter(CharState oldState) {
		base.onEnter(oldState);
		if (character.hasFullOverclock()) {
			isFire = true;
		}
		character.useGravity = true;
	}

	public override void onExit(CharState newState) {
		base.onExit(newState);
		character.shoryukenCooldownTime = character.maxKoryukenCooldownTime;
		if (fireAnim != null) {
			fireAnim.destroySelf();
			fireAnim = null;
		}
		character.useGravity = true;
	}
}