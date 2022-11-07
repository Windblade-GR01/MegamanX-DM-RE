namespace MMXOnline;

public class HeadGunner: Hunter {
	public HeadGunner(Player owner, Point pos, ushort? netId, bool ownedByLocalPlayer, bool sendRpc = false)
	: base(owner, pos, netId, ownedByLocalPlayer, sendRpc) {
		maverickSpriteName = "head_gunner";
		changeSprite("idle", resetFrame: true);
		this.setMaxHealth();
		hpBarPos = 48;

		netActorCreateId = NetActorCreateId.HeadGunner;
		if (sendRpc) { createActorRpc(owner.id); }
	}

	public override void inputUpdate() {
		if (inputPressed("shoot") && hunterState.ctrl) {
			changeState(new HtHgShoot(this));
		} else if (inputPressed("special1") && hunterState.ctrl) {
			changeState(new HtHgGrenade(this));
		}
		base.inputUpdate();
	}

	public override bool pickAiAttack() {
		int randomRange = Helpers.randomRange(0, 1);
		if (randomRange == 0) {
			changeState(new HtHgShoot(this));
		} else {
			changeState(new HtHgGrenade(this));
		}
		return true;
	}
}

public class HtHgShoot : HunterState {
	bool hasShoot = false;
	
	public HtHgShoot(Hunter owner) {
		sprite = "shoot";
		groundSprite = "shoot";
		airSprite = "shootj";
		ctrl = false;
		hunter = owner;
	}

	public override void update() {
		base.update();
		if (!hunter.grounded) {
			hunter.walk();
		}
		if (hunter.ownedByLocalPlayer) {
			if (!hasShoot && hunter.sprite.frameIndex == 2) {
				hunter.playSound("torpedo", false, true);
				new HeadGunnerMissileProj(
					hunter.getFirstPOI() ?? new Point(hunter.pos.x, hunter.pos.y-32),
					true, hunter.xDir, hunter
				);
				new HeadGunnerMissileProj(
					hunter.getPoiNum(1) ?? new Point(hunter.pos.x, hunter.pos.y-28),
					false, hunter.xDir, hunter
				);
				hasShoot = true;
			}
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
	}
}

public class HeadGunnerMissileProj : Projectile {
	public Hunter hunter;

	public HeadGunnerMissileProj(
		Point pos, bool slowVer, int xDir, 
		Hunter hunter, bool sendRpc = false
	) : base(
		SnowRiderWeapon.obj, pos, xDir, 250f, damage: 1,
		hunter.player, "head_gunner_proj_missile", flinch: 5, hitCooldown: 1f/60f,
		hunter.player.getNextActorNetId(), hunter.player.ownedByLocalPlayer
	) {
		maxTime = 1f;
		if (slowVer) {
			this.speed = 200;
			vel = new Point(speed * (float)xDir, 0f);
			maxTime = 1.25f;
		}
		this.hunter = hunter;
		reflectable = true;		
		projId = (int)NewProjIds.HeadGunnerMissile;
		fadeSprite = "vile_proj_sharpnel";
	}

	public override void onHitWall(CollideData other) {
		destroySelf();
	}
}

public class HeadGunnerWeapon : Weapon {
	public static SnowRiderWeapon obj = new();

	public HeadGunnerWeapon() {
		index = 0;
		killFeedIndex = 0;
		weaponBarBaseIndex = 0;
		weaponBarIndex = weaponBarBaseIndex;
		weaponSlotIndex = 0;
		rateOfFire = 0.15f;
	}
}

public class HtHgGrenade : HunterState {
	bool hasShoot = false;
	
	public HtHgGrenade(Hunter owner) {
		sprite = "grenade";
		groundSprite = "grenade";
		airSprite = "grenadej";
		ctrl = false;
		hunter = owner;
	}

	public override void update() {
		base.update();
		if (!hunter.grounded) {
			hunter.walk();
		}
		if (hunter.ownedByLocalPlayer) {
			if (!hasShoot && hunter.sprite.frameIndex == 1) {
				hunter.playSound("magnetMine", false, true);
				new HeadGunnerGrenadeProj(
					hunter.getFirstPOI() ?? new Point(hunter.pos.x, hunter.pos.y-40),
					false, hunter.xDir, hunter
				);
				new HeadGunnerGrenadeProj(
					hunter.getPoiNum(1) ?? new Point(hunter.pos.x, hunter.pos.y-40),
					true, hunter.xDir, hunter
				);
				hasShoot = true;
			}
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
	}
}

public class HeadGunnerGrenadeProj : Projectile {
	public Hunter hunter;
	
	public HeadGunnerGrenadeProj(
		Point pos, bool isSlow, int xDir,
		Hunter hunter, bool sendRpc = false
	) : base(
		SnowRiderWeapon.obj, pos, xDir, 200f, damage: 1,
		hunter.player, "head_gunner_proj_grenade", flinch: 15, hitCooldown: 1f/60f,
		hunter.player.getNextActorNetId(), hunter.player.ownedByLocalPlayer
	) {
		vel.y = -180;
		maxTime = 2f;
		if (isSlow) {
			vel.x *= 0.85f;
		}
		this.hunter = hunter;
		useGravity = true;
		reflectable = false;		
		projId = (int)NewProjIds.HeadGunnerMissile;
		fadeSprite = "vile_proj_sharpnel";
	}

	public override void onHitWall(CollideData other) {
		destroySelf();
	}
}