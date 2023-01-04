namespace MMXOnline;

public class SnowRider : Hunter {
	public bool canDoubleShoot = false;

	public SnowRider(Player owner, Point pos, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
	: base(owner, pos, netId, ownedByLocalPlayer, sendRpc) {
		maverickSpriteName = "snow_rider";
		changeSprite("idle", resetFrame: true);
		this.setMaxHealth();

		netActorCreateId = NetActorCreateId.SnowRider;
		if (sendRpc) { createActorRpc(owner.id); }
	}

	public override void inputUpdate() {
		if (inputPressed("shoot") && (hunterState.ctrl || hunterState.ctrlAlt)) {
			changeState(new HtSrShoot(this));
		}
		base.inputUpdate();
	}

	public override bool pickAiAttack() {
		changeState(new HtSrShoot(this));
		return true;
	}
}

public class HtSrShoot : HunterState {
	bool hasShoot = false;

	public HtSrShoot(Hunter owner) {
		sprite = "shoot";
		groundSprite = "shoot";
		airSprite = "shootj";
		ctrl = false;
		ctrlAlt = false;
		hunter = owner;
	}

	public override void update() {
		base.update();
		if (!hunter.grounded) {
			hunter.walk();
		}
		if (hunter.ownedByLocalPlayer) {
			if (!hasShoot && stateTime > 4) {
				new SnowRiderProj(
					hunter.getFirstPOI() ?? new Point(hunter.pos.x, hunter.pos.y - 21),
					hunter.xDir, hunter
				);
				hasShoot = true;
			}
			if (!ctrlAlt && stateTime > 8) { ctrlAlt = true; }
			if (!ctrl && stateTime > 12) { ctrl = true; }
		}
		if (hunter.sprite.isAnimOver()) {
			if (hunter.grounded)
				hunter.changeState(new HtStandState(hunter));
			else
				hunter.changeState(new HtFallState(hunter));
		}
	}

	public override void onEnter(HunterState newState) {
		if (!hunter.grounded) sprite = "shootj";
		base.onEnter(newState);
		hunter.playSound("raygun", false, false);
	}
}

public class SnowRiderProj : Projectile {
	public bool canDoubleShoot = false;
	public Hunter hunter;

	public SnowRiderProj(
		Point pos, int xDir,
		Hunter hunter, bool sendRpc = false
	) : base(
		SnowRiderWeapon.obj, pos, xDir, 350f, damage: 1,
		hunter.player, "snow_rider_proj", flinch: 0, hitCooldown: 2f / 60f,
		hunter.player.getNextActorNetId(), hunter.player.ownedByLocalPlayer
	) {
		this.hunter = hunter;
		reflectable = true;
		maxTime = 0.65f;
		projId = (int)NewProjIds.SnowRiderProj;
	}
}

public class SnowRiderWeapon : Weapon {
	public static SnowRiderWeapon obj = new();

	public SnowRiderWeapon() {
		index = 0;
		killFeedIndex = 0;
		weaponBarBaseIndex = 0;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 0;
		rateOfFire = 0.15f;
	}
}